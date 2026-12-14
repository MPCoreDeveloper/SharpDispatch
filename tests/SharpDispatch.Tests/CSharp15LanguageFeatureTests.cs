// Exercises the C# 15 language features SharpDispatch is compiled with:
// union types, closed hierarchies, collection-expression arguments,
// extension indexers and labeled break/continue.
using Xunit;

namespace SharpDispatch.Tests;

/// <summary>C# 15 union over two existing command types.</summary>
public union SampleCommand(PingCommand, CreateUserCommand);

/// <summary>C# 15 closed hierarchy — direct subtypes are fixed to this assembly.</summary>
public closed record class JobState;

/// <summary>Job has not started yet.</summary>
public sealed record class Waiting : JobState;

/// <summary>Job is running with a completion percentage.</summary>
public sealed record class Processing(int Percent) : JobState;

/// <summary>Job finished after a duration.</summary>
public sealed record class Finished(TimeSpan Elapsed) : JobState;

/// <summary>A log with no indexing members of its own; the extension block adds them.</summary>
public sealed class DispatchLog(IEnumerable<string> entries)
{
    public IReadOnlyList<string> Entries { get; } = [.. entries];
}

/// <summary>C# 15 extension indexers for <see cref="DispatchLog"/>.</summary>
public static class DispatchLogExtensions
{
    extension(DispatchLog log)
    {
        public int Count => log.Entries.Count;

        public string this[int index] => log.Entries[index];

        public DispatchLog Slice(int start, int length)
        {
            List<string> slice = [with(capacity: length)];

            for (var i = start; i < start + length; i++)
            {
                slice.Add(log.Entries[i]);
            }

            return new DispatchLog(slice);
        }
    }
}

public class CSharp15LanguageFeatureTests
{
    [Fact]
    public async Task UnionType_DispatchesEveryCaseExhaustively()
    {
        var dispatcher = new InMemoryCommandDispatcher();
        dispatcher.RegisterHandler(new PingCommandHandler());
        dispatcher.RegisterHandler(new CreateUserCommandHandler());

        SampleCommand ping = new PingCommand(3);
        SampleCommand create = new CreateUserCommand("zoe", 31);

        Assert.Equal("pong:3", (await DispatchAsync(dispatcher, ping)).Message);
        Assert.Contains("zoe", (await DispatchAsync(dispatcher, create)).Message);

        // No discard or default arm: the compiler proves the union is covered.
        static Task<CommandDispatchResult> DispatchAsync(
            ICommandDispatcher dispatcher,
            SampleCommand command)
            => command switch
            {
                PingCommand typed => dispatcher.DispatchAsync(typed),
                CreateUserCommand typed => dispatcher.DispatchAsync(typed),
            };
    }

    [Fact]
    public void ClosedHierarchy_SwitchIsExhaustive()
    {
        Assert.Equal("waiting", Describe(new Waiting()));
        Assert.Equal("50%", Describe(new Processing(50)));
        Assert.Equal(
            $"finished in {TimeSpan.FromSeconds(2).TotalSeconds:F1}s",
            Describe(new Finished(TimeSpan.FromSeconds(2))));

        // No discard or default arm: every direct descendant of JobState is handled.
        static string Describe(JobState state)
            => state switch
            {
                Waiting => "waiting",
                Processing(var percent) => $"{percent}%",
                Finished(var elapsed) => $"finished in {elapsed.TotalSeconds:F1}s",
            };
    }

    [Fact]
    public void CollectionExpressionArguments_PresizeList()
    {
        List<int> numbers = [with(capacity: 8), 1, 2, 3];

        Assert.Equal(8, numbers.Capacity);
        Assert.Equal(3, numbers.Count);

        List<int> empty = [with(capacity: 4)];

        Assert.Equal(4, empty.Capacity);
        Assert.Empty(empty);
    }

    [Fact]
    public void ExtensionIndexer_SupportsIndexRangeAndListPattern()
    {
        var log = new DispatchLog(["a", "b", "c", "d"]);

        Assert.Equal(4, log.Count);
        Assert.Equal("d", log[^1]);
        Assert.Equal("a", log[0..2][0]);
        Assert.Equal(2, log[0..2].Count);
        Assert.True(log is ["a", .., "d"]);
    }

    [Fact]
    public void LabeledBreak_ExitsNestedLoops()
    {
        List<int> visited = [];

        outer:
        for (var i = 0; i < 3; i++)
        {
            for (var j = 0; j < 3; j++)
            {
                var value = (i * 3) + j;
                visited.Add(value);

                if (value == 4)
                {
                    break outer;
                }
            }
        }

        Assert.Equal<int>([0, 1, 2, 3, 4], visited);
    }
}
