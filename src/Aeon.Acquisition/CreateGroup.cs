using Bonsai;
using Bonsai.Expressions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Reactive.Subjects;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an operator that creates a sequence of grouped observables for each key in the
    /// input sequence.
    /// </summary>
    /// <remarks>
    /// Each element of the input sequence creates a new grouped observable from the nested workflow.
    /// The group key is the selected inner properties of the element. If the input sequence is a
    /// sequence of groups, each input group creates a new group with the same key, and the key
    /// selector must be empty.
    /// </remarks>
    [Description("Creates a sequence of grouped observables for each key in the input sequence.")]
    public sealed class CreateGroup : WorkflowExpressionBuilder
    {
        static readonly Range<int> argumentRange = Range.Create(lowerBound: 1, upperBound: 1);

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateGroup"/> class.
        /// </summary>
        public CreateGroup()
            : this(new ExpressionBuilderGraph())
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateGroup"/> class with the specified
        /// nested workflow.
        /// </summary>
        /// <param name="workflow">
        /// The nested workflow that specifies the sequence of elements in each group.
        /// </param>
        public CreateGroup(ExpressionBuilderGraph workflow)
            : base(workflow)
        {
        }

        /// <summary>
        /// Gets or sets the inner properties used as key for each group.
        /// </summary>
        [Externalizable(false)]
        [Description("Specifies the inner properties used as key for each group.")]
        public string KeySelector { get; set; }

        /// <inheritdoc/>
        public override Range<int> ArgumentRange => argumentRange;

        /// <inheritdoc/>
        public override Expression Build(IEnumerable<Expression> arguments)
        {
            var source = arguments.FirstOrDefault();
            if (source == null)
            {
                throw new InvalidOperationException("There must be at least one input to the create group operator.");
            }

            var keySelector = KeySelector;
            var sourceType = source.Type.GetGenericArguments()[0];
            var selectorParameter = Expression.Parameter(source.Type);
            if (sourceType.IsGenericType && sourceType.GetGenericTypeDefinition() == typeof(IGroupedObservable<,>))
            {
                if (!string.IsNullOrEmpty(keySelector))
                {
                    throw new InvalidOperationException("A key selector cannot be specified for a sequence of groups.");
                }

                var sourceTypeArguments = sourceType.GetGenericArguments();
                return BuildWorkflow(new[] { selectorParameter }, null, selectorBody => Expression.Call(
                    typeof(CreateGroup),
                    nameof(Process),
                    new[] { sourceTypeArguments[0], sourceTypeArguments[1], selectorBody.Type.GetGenericArguments()[0] },
                    source,
                    Expression.Lambda(selectorBody, selectorParameter)));
            }

            var keyParameter = Expression.Parameter(sourceType);
            var keySelectorLambda = Expression.Lambda(SelectKey(keyParameter, keySelector), keyParameter);
            return BuildWorkflow(new[] { selectorParameter }, null, selectorBody => Expression.Call(
                typeof(CreateGroup),
                nameof(Process),
                new[] { sourceType, keySelectorLambda.ReturnType, selectorBody.Type.GetGenericArguments()[0] },
                source,
                keySelectorLambda,
                Expression.Lambda(selectorBody, selectorParameter)));
        }

        static Expression SelectKey(Expression element, string keySelector)
        {
            var members = ExpressionHelper.SelectMembers(element, keySelector).ToArray();
            return members.Length == 1
                ? members[0]
                : Expression.Call(typeof(Tuple), nameof(Tuple.Create), Array.ConvertAll(members, member => member.Type), members);
        }

        static IObservable<IGroupedObservable<TKey, TResult>> Process<TSource, TKey, TResult>(
            IObservable<TSource> source,
            Func<TSource, TKey> keySelector,
            Func<IObservable<TSource>, IObservable<TResult>> selector)
        {
            return Observable.Create<IGroupedObservable<TKey, TResult>>(observer =>
            {
                var outerDisposable = new SingleAssignmentDisposable();
                var groupDisposable = new CompositeDisposable(outerDisposable);

                var elementObserver = Observer.Create<TSource>(
                    element =>
                    {
                        var innerObservable = new GroupedObservable<TKey, TResult>(keySelector(element), selector(Observable.Return(element)));
                        observer.OnNext(innerObservable);

                        var innerDisposable = new SingleAssignmentDisposable();
                        var innerObserver = Observer.Create<TResult>(
                            _ => { },
                            observer.OnError,
                            () =>
                            {
                                groupDisposable.Remove(innerDisposable);
                                if (outerDisposable.IsDisposed && groupDisposable.Count == 0)
                                {
                                    observer.OnCompleted();
                                }
                            });

                        groupDisposable.Add(innerDisposable);
                        innerObservable.SubscribeSafe(innerObserver);
                        innerDisposable.Disposable = innerObservable.Source.Connect();
                    },
                    observer.OnError,
                    () =>
                    {
                        groupDisposable.Remove(outerDisposable);
                        if (groupDisposable.Count == 0)
                        {
                            observer.OnCompleted();
                        }
                    });

                outerDisposable.Disposable = source.SubscribeSafe(elementObserver);
                return groupDisposable;
            });
        }

        static IObservable<IGroupedObservable<TKey, TResult>> Process<TKey, TSource, TResult>(
            IObservable<IGroupedObservable<TKey, TSource>> source,
            Func<IObservable<IGroupedObservable<TKey, TSource>>, IObservable<TResult>> selector)
        {
            return source.Select(group => new GroupedObservable<TKey, TResult>(
                group.Key,
                selector(Observable.Return(group))));
        }

        class GroupedObservable<TKey, TElement> : IGroupedObservable<TKey, TElement>
        {
            public GroupedObservable(TKey key, IObservable<TElement> source)
            {
                Key = key;
                if (source is null)
                    throw new ArgumentNullException(nameof(source));

                Source = source.Multicast(new ReplaySubject<TElement>(1));
            }

            public TKey Key { get; private set; }

            public IConnectableObservable<TElement> Source { get; set; }

            public IDisposable Subscribe(IObserver<TElement> observer)
            {
                return Source.Subscribe(observer);
            }
        }
    }
}
