using XIVLauncher.Linux.Patching;
using XIVLauncher.Common.Http;
using XIVLauncher.Common;
using XIVLauncher.GamePatchV3;
using XIVLauncher.GamePatchV3.Update;
using XIVLauncher.GamePatchV3.Update.Models;
namespace XIVLauncher.Linux;
internal static class ChinaGameUpdate
{
    public static async Task RunAsync(DirectoryInfo game, string root, Action<string> progress, CancellationToken token)
    {
        progress("正在检查游戏更新…");
        var check = await XIVLauncher.GamePatchV3.Update.GameUpdater.Check(game, false, token);
        if (check.NeedsUpdate && check.UpdatePlan == null) throw new IOException("游戏更新计划缺失。");
        if (!check.NeedsUpdate) { progress("游戏已是最新版本。"); return; }
        var nativeWorker = Platforms.PlatformServices.Environment.PatchWorkerPath(AppContext.BaseDirectory);
        if (!File.Exists(nativeWorker)) throw new FileNotFoundException(Localization.T("缺少随包提供的 Linux 差分工具，请重新安装启动器。"), nativeWorker);
        var versionBackups = Enum.GetValues<Repository>().Select(repo => repo.GetVerFile(game).FullName)
            .Distinct().Where(File.Exists).ToDictionary(path => path, File.ReadAllBytes);
        var success = false;
        try
        {
            using var vcdiff = new VcdiffClient(nativeWorker);
            using var installer = new GamePatchInstaller();
            var downloads = DownloadScope.Current;
            await installer.InstallAsync(check.UpdatePlan, game,
                new DirectoryInfo(Path.Combine(root, "patches")), vcdiff, true,
                TimeSpan.FromMilliseconds(250), new PatchProgress(progress,
                    (received, total) => downloads?.ReportTotal(received, total)), token);
            success = true;
            progress("游戏更新完成。");
        }
        finally
        {
            // A cancelled parallel install must not advertise a fully updated client.
            if (!success)
                foreach (var (path, bytes) in versionBackups) File.WriteAllBytes(path, bytes);
        }
    }

    // InstallAsync joins its workers before returning. Inline delivery keeps their reports
    // before completion; per-operation phase keys retain each package without per-file spam.
    internal sealed class PatchProgress(Action<string> status, Action<long, long> bytes) : IProgress<GamePatchProgress>
    {
        private readonly object gate = new();
        private readonly HashSet<string> reportedPhases = new(StringComparer.Ordinal);
        public void Report(GamePatchProgress value)
        {
            lock (gate)
            {
                if (value.IsByteProgress) bytes((long)value.Progress, (long)value.Total);
                else if (!string.IsNullOrWhiteSpace(value.PhaseText) && reportedPhases.Add(value.PhaseText))
                    status(value.PhaseText);
            }
        }
    }
}
