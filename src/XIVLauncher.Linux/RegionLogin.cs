using XIVLauncher.Common;
using XIVLauncher.Common.Game;
using XIVLauncher.Login.Channels;
using XIVLauncher.Login.Client;
using XIVLauncher.Login.Models;
using XIVLauncher.Linux.Taiwan;
namespace XIVLauncher.Linux;

public sealed record RegionLoginContext(LinuxSettings Settings,
    LoginRequest Request, string Password, Action<string> Status,
    Func<Func<string, CancellationToken, Task<string>>, CancellationToken, Task<string>> AuthenticateWithCaptcha,
    Func<CancellationToken, Task<string>> RequestManualOtp, Func<CancellationToken, Task>? UpdateAfterLogin = null);
public interface IRegionLogin
{
    Task<string> AuthenticateAsync(RegionLoginContext context, CancellationToken token);
}
public static class RegionLogin
{
    // No other region is initialized as a side effect of selecting one provider.
    public static IRegionLogin For(string region) => region switch
    {
        "ffxiv_cn" => new ChinaLogin(), "ffxiv_tc" => new TraditionalChineseLogin(),
        "ffxiv" => new Global.GlobalLogin(RegionBackends.GlobalHttp),
        _ => throw new NotSupportedException("未知区服。")
    };
    private sealed class ChinaLogin : IRegionLogin
    {
        public async Task<string> AuthenticateAsync(RegionLoginContext context, CancellationToken token)
        {
            // CN endpoint discovery belongs to CN authentication, not the shared frontend contract.
            using var discovery = CancellationTokenSource.CreateLinkedTokenSource(token);
            discovery.CancelAfter(TimeSpan.FromSeconds(15));
            LoginArea[] servers;
            try { servers = await LoginArea.Get(discovery.Token); }
            catch (OperationCanceledException ex) when (!token.IsCancellationRequested)
            { throw new TimeoutException("CN server endpoint discovery timed out.", ex); }
            var area = servers.FirstOrDefault(x => x.AreaName == "陆行鸟")
                ?? throw new CredentialValidationException("The official server list does not contain the Chocobo login entry.", "官方服务器列表未包含陆行鸟登录入口，请稍后重试。");
            var result = await Task.Run(() => ChinaLoginSession.AuthenticateAsync(context.Settings, context.Request, context.Status, token), token);
            if (result.State != LoginState.Ok || result.OAuthLogin is not { } oauth) throw new IOException("登录未成功：" + result.State);
            token.ThrowIfCancellationRequested();
            if (string.IsNullOrEmpty(oauth.TGT) || string.IsNullOrEmpty(oauth.Guid)) throw new IOException("登录响应缺少会话票据。");
            if (context.UpdateAfterLogin != null) await context.UpdateAfterLogin(token);
            var sid = await new LoginChannelContext(context.Request.DeviceProfile).GetSessionIdAsync(oauth.TGT, oauth.Guid).WaitAsync(token);
            return new Launcher().CreateGameStartRequest(sid, oauth.SndaID, area.AreaLobby, area.AreaGM,
                area.AreaConfigUpload, "",
                new DirectoryInfo(context.Settings.GamePath)).Arguments;
        }
    }
    private sealed class TraditionalChineseLogin : IRegionLogin
    {
        public async Task<string> AuthenticateAsync(RegionLoginContext context, CancellationToken token)
        {
            var settings = context.Settings;
            if (string.IsNullOrWhiteSpace(settings.Account) || string.IsNullOrEmpty(context.Password)) throw new IOException("请输入台服账号和密码。");
            var otpSecret = await LoginCode.SavedSecretForLoginAsync(settings, token);
            context.Status("正在打开网页验证，请完成验证；关闭验证窗口可取消。");
            async Task<string> Authenticate(string captcha, CancellationToken verificationToken)
            {
                var otp = await LoginCode.GetAsync(otpSecret, context.RequestManualOtp, verificationToken);
                if (otp.Length != 0 && (otp.Length != 6 || otp.Any(c => c < '0' || c > '9'))) throw new IOException("2FA 验证码必须为六位数字。");
                context.Status("正在验证账号…");
                return await new TaiwanLogin(RegionBackends.TaiwanHttp).AuthenticateAsync(settings.Account, context.Password, otp, captcha, verificationToken);
            }
            var loginToken = await context.AuthenticateWithCaptcha(Authenticate, token);
            if (context.UpdateAfterLogin != null) await context.UpdateAfterLogin(token);
            var sid = await new TaiwanLogin(RegionBackends.TaiwanHttp).CompleteAsync(settings.GamePath, loginToken, token);
            return TaiwanLogin.GameArguments(sid);
        }
    }
}
