using Bonsai.Expressions;
using System;
using System.ComponentModel;
using System.Linq.Expressions;
using System.Reactive.Subjects;

namespace Aeon.Acquisition
{
    /// <summary>
    /// Represents an expression builder that broadcasts the latest value of a sequence to all
    /// subscribed and future observers, and persists that value across different executions of
    /// the same workflow.
    /// </summary>
    /// <remarks>
    /// The subject starts with the value saved by the previous execution, or a new instance if
    /// there is no saved value, and saves its latest value when the workflow stops. The subject
    /// ignores completion and error notifications.
    /// </remarks>
    [Description("A subject that persists its state across different executions of the same workflow.")]
    public class StateRecoverySubject : SubjectBuilder
    {
        /// <inheritdoc/>
        protected override Expression BuildSubject(Expression expression)
        {
            var builderExpression = Expression.Constant(this);
            var parameterType = expression.Type.GetGenericArguments()[0];
            return Expression.Call(builderExpression, nameof(CreateSubject), new[] { parameterType });
        }

        StateRecoverySubject<TSource>.RecoverySubject CreateSubject<TSource>() where TSource : new()
        {
            return new StateRecoverySubject<TSource>.RecoverySubject(Name);
        }
    }

    /// <summary>
    /// Represents an expression builder that broadcasts the latest value from other sequences to
    /// all subscribed and future observers, and persists that value across different executions
    /// of the same workflow.
    /// </summary>
    /// <typeparam name="T">The type of the elements processed by the subject.</typeparam>
    /// <remarks>
    /// The subject starts with the value saved by the previous execution, or a new instance if
    /// there is no saved value, and saves its latest value when the workflow stops. The subject
    /// ignores completion and error notifications.
    /// </remarks>
    [DisplayName(nameof(StateRecoverySubject))]
    [Description("A subject that persists its state across different executions of the same workflow.")]
    public class StateRecoverySubject<T> : SubjectBuilder<T> where T : new()
    {
        /// <inheritdoc/>
        protected override ISubject<T> CreateSubject()
        {
            return new RecoverySubject(Name);
        }

        internal class RecoverySubject : ISubject<T>, IDisposable
        {
            readonly BehaviorSubject<T> subject;

            public RecoverySubject(string name)
            {
                var state = StateRecovery<T>.Deserialize(name);
                subject = new BehaviorSubject<T>(state);
                Name = name;
            }

            string Name { get; }

            public void OnCompleted()
            {
            }

            public void OnError(Exception error)
            {
            }

            public void OnNext(T value)
            {
                subject.OnNext(value);
            }

            public IDisposable Subscribe(IObserver<T> observer)
            {
                return subject.Subscribe(observer);
            }

            public void Dispose()
            {
                StateRecovery<T>.Serialize(Name, subject.Value);
                subject.Dispose();
            }
        }
    }
}
