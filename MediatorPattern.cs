using System;
using System.Threading;
using System.Threading.Tasks;

namespace Lab05.Patterns
{
    public interface IRequest<TResponse> { }

    public interface IRequestHandler<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        Task<TResponse> HandleAsync(TRequest request, CancellationToken ct = default);
    }

    public interface IPipelineBehavior<TReq, TResp> where TReq : IRequest<TResp>
    {
        Task<TResp> HandleAsync(TReq request, Func<Task<TResp>> next, CancellationToken ct);
    }

    public record PluginCallRequest(string PluginName, string Query) : IRequest<PluginCallResponse>;
    public record PluginCallResponse(bool Success, string Result, long ElapsedMs);

    public class PluginCallHandler : IRequestHandler<PluginCallRequest, PluginCallResponse>
    {
        public async Task<PluginCallResponse> HandleAsync(PluginCallRequest request, CancellationToken ct = default)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            await Task.Delay(50, ct);
            sw.Stop();
            return new PluginCallResponse(true, $"Wynik z {request.PluginName}: {request.Query}", sw.ElapsedMilliseconds);
        }
    }

    public class LoggingBehavior<TReq, TResp> : IPipelineBehavior<TReq, TResp> where TReq : IRequest<TResp>
    {
        private readonly List<string> _log;
        public LoggingBehavior(List<string> log) => _log = log;

        public async Task<TResp> HandleAsync(TReq request, Func<Task<TResp>> next, CancellationToken ct = default)
        {
            _log.Add($" [Pipeline] >>> {typeof(TReq).Name}");
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var result = await next();
            sw.Stop();
            _log.Add($" [Pipeline] <<< {typeof(TReq).Name} ({sw.ElapsedMilliseconds} ms)");
            return result;
        }
    }
}
