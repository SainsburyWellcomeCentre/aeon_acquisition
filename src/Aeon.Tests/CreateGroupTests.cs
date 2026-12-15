using System;
using System.Linq;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Aeon.Acquisition;
using Bonsai;
using Bonsai.Expressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Aeon.Tests
{
    [TestClass]
    public class CreateGroupTests
    {
        static readonly Tuple<int, string>[] Elements = { Tuple.Create(1, "a"), Tuple.Create(2, "b") };

        [Combinator]
        class SequenceSource<T>
        {
            public SequenceSource(IObservable<T> sequence)
            {
                Sequence = sequence;
            }

            IObservable<T> Sequence { get; }

            public IObservable<T> Process()
            {
                return Sequence;
            }
        }

        static ExpressionBuilderGraph CreateWorkflow<TSource>(IObservable<TSource> source, string? keySelector)
        {
            var groupWorkflow = new ExpressionBuilderGraph();
            var groupInput = groupWorkflow.Add(new WorkflowInputBuilder());
            var groupOutput = groupWorkflow.Add(new WorkflowOutputBuilder());
            groupWorkflow.AddEdge(groupInput, groupOutput, new ExpressionBuilderArgument());

            var workflow = new ExpressionBuilderGraph();
            var sequence = workflow.Add(new CombinatorBuilder { Combinator = new SequenceSource<TSource>(source) });
            var createGroup = workflow.Add(new CreateGroup(groupWorkflow) { KeySelector = keySelector });
            var output = workflow.Add(new WorkflowOutputBuilder());
            workflow.AddEdge(sequence, createGroup, new ExpressionBuilderArgument());
            workflow.AddEdge(createGroup, output, new ExpressionBuilderArgument());
            return workflow;
        }

        static IObservable<IGroupedObservable<TKey, TElement>> BuildGroups<TSource, TKey, TElement>(
            IObservable<TSource> source,
            string? keySelector)
        {
            return CreateWorkflow(source, keySelector).BuildObservable<IGroupedObservable<TKey, TElement>>();
        }

        [TestMethod]
        public async Task KeySelector_SelectsGroupKey()
        {
            var groups = await BuildGroups<Tuple<int, string>, int, Tuple<int, string>>(Elements.ToObservable(), "Item1").ToList();
            Assert.AreSequenceEqual(new[] { 1, 2 }, groups.Select(group => group.Key).ToArray());
        }

        [TestMethod]
        public async Task KeySelector_PassesWholeElementToGroup()
        {
            var groups = await BuildGroups<Tuple<int, string>, int, Tuple<int, string>>(Elements.ToObservable(), "Item1").ToList();
            var groupElements = await Task.WhenAll(groups.Select(async group => await group.FirstAsync()));
            Assert.AreSequenceEqual(Elements, groupElements);
        }

        [TestMethod]
        public async Task KeySelectorMultipleMembers_CreatesCompositeKey()
        {
            var groups = await BuildGroups<Tuple<int, string>, Tuple<int, string>, Tuple<int, string>>(Elements.ToObservable(), "Item1,Item2").ToList();
            Assert.AreSequenceEqual(Elements, groups.Select(group => group.Key).ToArray());
        }

        [TestMethod]
        public async Task KeySelectorNotSet_UsesElementAsKey()
        {
            var groups = await BuildGroups<int, int, int>(Observable.Range(1, 2), null).ToList();
            Assert.AreSequenceEqual(new[] { 1, 2 }, groups.Select(group => group.Key).ToArray());
        }

        [TestMethod]
        public void GroupedSourceKeySelector_FailsBuild()
        {
            var workflow = CreateWorkflow(Observable.Range(1, 2).GroupBy(value => value), "Key");
            Assert.Throws<WorkflowBuildException>(() => workflow.Build());
        }
    }
}
