using MediatR;
using System.Diagnostics;

namespace OpenPlay_API.Infrastructure.Logging;

public class LoggingBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    private readonly ILogger<LoggingBehaviour<TRequest, TResponse>> _logger;
    private readonly IHostEnvironment _env;

    public LoggingBehaviour(
        ILogger<LoggingBehaviour<TRequest, TResponse>> logger,
        IHostEnvironment env)
    {
        _logger = logger;
        _env = env;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var sw = Stopwatch.StartNew();
        var isDevelopment = _env.IsDevelopment();

        if (isDevelopment)
        {
            _logger.LogInformation("Handling {RequestName} with {@Request}", requestName, request);
        }

        try
        {
            var response = await next();
            sw.Stop();

            if (isDevelopment)
            {
                _logger.LogInformation("Finished {RequestName} in {ElapsedMs}ms", requestName, sw.ElapsedMilliseconds);
            }

            return response;
        }
        catch (Exception ex)
        {
            sw.Stop();

            _logger.LogError(ex, "Request {RequestName} failed after {ElapsedMs}ms", requestName, sw.ElapsedMilliseconds);

            throw;
        }
    }
}
