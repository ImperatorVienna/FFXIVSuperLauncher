using XIVLauncher.Linux.Frontend;
using XIVLauncher.Linux.Processes;
using Xunit;
namespace XIVLauncher.Linux.Tests;
public sealed class ArchitectureBoundaryTests
{
    [Fact]
    public void UnknownUnrelatedProcessesDoNotExtendKnownGameLifetime()
    {
        var tracker=new GameSessionTracker();
        var unknown=new ProcessFact(20,"ffxiv_dx11.exe",200,ProcessPresence.Unknown);
        Assert.False(tracker.Update(new([], [unknown]), (_,_)=>ProcessPresence.Unknown));
        var game=new ProcessFact(10,"ffxiv_dx11.exe",100,ProcessPresence.Alive);
        Assert.True(tracker.Update(new([game], []), (_,_)=>ProcessPresence.Alive));
        Assert.True(tracker.Update(new([], [unknown]), (_,_)=>ProcessPresence.Unknown));
        Assert.False(tracker.Update(new([], [unknown]), (_,_)=>ProcessPresence.Gone));
    }
}
