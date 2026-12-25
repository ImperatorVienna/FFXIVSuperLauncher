namespace XIVLauncher.Linux.Frontend;

// Owns update cancellation: a skip result is returned only after all writes stop.
internal static class UpdateWait
{
    internal enum Reason { Slow, Timeout, NetworkFailure }
    internal sealed record Result<T>(T? Value, string? Choice);
    internal static async Task<Result<T>> RunAsync<T>(Func<CancellationToken, Task<T>> run,
        Func<Reason, CancellationToken, Task<string>> choose, Action<string> log,
        CancellationToken token, TimeSpan? interval = null)
    {
        while (true)
        {
            using var update = CancellationTokenSource.CreateLinkedTokenSource(token);
            var work = run(update.Token);
            try
            {
                while (!work.IsCompleted)
                {
                    using var timer = CancellationTokenSource.CreateLinkedTokenSource(token);
                    var delay = Task.Delay(interval ?? TimeSpan.FromSeconds(60), timer.Token);
                    if (await Task.WhenAny(work, delay) == work) { timer.Cancel(); break; }
                    token.ThrowIfCancellationRequested();
                    using var prompt = CancellationTokenSource.CreateLinkedTokenSource(token);
                    var decision = choose(Reason.Slow, prompt.Token);
                    if (await Task.WhenAny(work, decision) == work)
                    {
                        prompt.Cancel();
                        try { await decision; } catch (OperationCanceledException) when (!token.IsCancellationRequested) { }
                        break;
                    }
                    var choice = await decision;
                    log("Dalamud update decision: " + choice + ".");
                    if (choice == "retry") continue; // The active download continues; no duplicate worker.
                    update.Cancel();
                    try { await work; } catch (Exception ex) when (ex is OperationCanceledException or IOException or HttpRequestException or TimeoutException) { log("Dalamud update stopped before fallback: " + ex.GetType().Name + "."); }
                    token.ThrowIfCancellationRequested();
                    return new(default, choice);
                }
                return new(await work, null);
            }
            catch (Exception ex) when (!token.IsCancellationRequested && (ex is HttpRequestException || LocalDalamud.IsTimeout(ex, token)))
            {
                var reason = LocalDalamud.IsTimeout(ex, token) ? Reason.Timeout : Reason.NetworkFailure;
                log($"Dalamud update {reason}: {ex.GetType().Name}, { (ex as HttpRequestException)?.HttpRequestError } { (ex as HttpRequestException)?.StatusCode }.");
                var choice = await choose(reason, token);
                log("Dalamud update decision: " + choice + ".");
                if (choice != "retry") return new(default, choice);
            }
            finally
            {
                update.Cancel();
                // Also drain writes when the user cancels while a prompt is open.
                try { await work; } catch { /* Observed by the paths above; preserve their result/error. */ }
            }
        }
    }
}
