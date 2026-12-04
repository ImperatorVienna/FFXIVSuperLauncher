using XIVLauncher.Linux.Frontend;
using XIVLauncher.Linux.Processes;
using Xunit;
namespace XIVLauncher.Linux.Tests;
public sealed class CleanupOwnershipTests : IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"cleanup-owner-"+Guid.NewGuid());
    [Theory]
    [InlineData("travel.start")]
    [InlineData("travel.close")]
    [InlineData("game-auth.check")]
    [InlineData("game-auth.start")]
    public async Task RetiredTravelMethodsCannotBeInvoked(string method)
    {
        var input=System.Text.Json.JsonSerializer.Serialize(new {id="removed",method,@params=new {}});
        var output=new StringWriter();
        await FrontendHost.RunAsync(root,new StringReader(input),output);
        using var result=System.Text.Json.JsonDocument.Parse(output.ToString());
        Assert.Equal("unknown-method",result.RootElement.GetProperty("error").GetProperty("code").GetString());
    }
    [Fact]
    public void DeadOwnerMarkerIsRemovedButLiveAndUnknownOwnersAreProtected()
    {
        Directory.CreateDirectory(root);var marker=Path.Combine(root,"package.in-use");
        ProcessFileOwner.Publish(marker,Environment.ProcessId);Assert.True(ProcessFileOwner.IsProtected(marker));
        File.WriteAllText(marker,$"{Environment.ProcessId} 0");Assert.False(ProcessFileOwner.IsProtected(marker));Assert.False(File.Exists(marker));
        File.WriteAllText(marker,"legacy");Assert.True(ProcessFileOwner.IsProtected(marker));
    }
    [Fact]
    public void HelperOwnedLogIsSkippedUntilOwnerIsGone()
    {
        var directory=Path.Combine(root,"logs");Directory.CreateDirectory(directory);
        var path=Path.Combine(directory,"launcher-20000101-000000-2147483647.log");File.WriteAllText(path,"data");
        ProcessFileOwner.Publish(path+".in-use",Environment.ProcessId);
        Assert.Equal(1,FrontendCleanup.Clean(root,"logs","",default).Skipped);Assert.True(File.Exists(path));
        File.WriteAllText(path+".in-use",$"{Environment.ProcessId} 0");
        Assert.Equal(1,FrontendCleanup.Clean(root,"logs","",default).Deleted);Assert.False(File.Exists(path));
    }
    public void Dispose(){if(Directory.Exists(root))Directory.Delete(root,true);}
}
