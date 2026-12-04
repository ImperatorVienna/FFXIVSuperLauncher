using XIVLauncher.GamePatchV3.Update.Models;
using Xunit;
namespace XIVLauncher.Linux.Tests;

public class ChinaPatchProgressTests
{
    [Fact]
    public void ParallelFileReportsKeepEachPackagePhaseOnce()
    {
        var messages = new List<string>();
        var progress = new ChinaGameUpdate.PatchProgress(messages.Add, (_, _) => { });
        Parallel.For(0, 100, i =>
        {
            foreach (var phase in new[] { "Preparing (package 1/2)", "Installing (package 1/2)", "Repairing (package 1/2)" })
                progress.Report(new GamePatchProgress { PhaseText = phase, CurrentFile = i.ToString() });
        });
        progress.Report(new GamePatchProgress { PhaseText = "Installing (package 2/2)" });
        Assert.Equal(4, messages.Count);
        Assert.Equal(4, messages.Distinct().Count());
        var nextOperation = new ChinaGameUpdate.PatchProgress(messages.Add, (_, _) => { });
        nextOperation.Report(new GamePatchProgress { PhaseText = "Installing (package 1/2)" });
        Assert.Equal(5, messages.Count);
    }

    [Fact]
    public void ReportsAreInlineAndByteProgressIsNotSuppressed()
    {
        var previous = SynchronizationContext.Current;
        var context = new QueuedContext();
        SynchronizationContext.SetSynchronizationContext(context);
        try
        {
            var messages = new List<string>();
            var bytes = new List<(long, long)>();
            var progress = new ChinaGameUpdate.PatchProgress(messages.Add, (received, total) => bytes.Add((received, total)));
            progress.Report(new GamePatchProgress { PhaseText = "Installing" });
            progress.Report(new GamePatchProgress { IsByteProgress = true, Progress = 1, Total = 2 });
            progress.Report(new GamePatchProgress { IsByteProgress = true, Progress = 2, Total = 2 });
            progress.Report(new GamePatchProgress { PhaseText = "Installing" });
            messages.Add("Completed");
            Assert.Equal(new[] { "Installing", "Completed" }, messages);
            Assert.Equal(new[] { (1L, 2L), (2L, 2L) }, bytes);
            Assert.Equal(0, context.Posts);
        }
        finally { SynchronizationContext.SetSynchronizationContext(previous); }
    }

    private sealed class QueuedContext : SynchronizationContext
    {
        public int Posts;
        public override void Post(SendOrPostCallback callback, object? state) => Posts++;
    }
}
