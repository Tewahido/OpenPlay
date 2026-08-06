using MediatR;
using System.Diagnostics;

namespace OpenPlay_API.Infrastructure.PipelineBehaviours;

public class LoggingBehaviour<TRequest, TResponse>(ILogger<LoggingBehaviour<TRequest, TResponse>> logger, IHostEnvironment env): IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var sw = Stopwatch.StartNew();
        var isDevelopment = env.IsDevelopment();

        if (isDevelopment)
        {
            logger.LogInformation("Handling {RequestName} with {@Request}", requestName, request);
        }

        try
        {
            var response = await next();
            sw.Stop();

            if (isDevelopment)
            {
                logger.LogInformation("Finished {RequestName} in {ElapsedMs}ms", requestName, sw.ElapsedMilliseconds);
            }

            return response;
        }
        catch (Exception ex)
        {
            sw.Stop();

            logger.LogError(ex, "Request {RequestName} failed after {ElapsedMs}ms", requestName, sw.ElapsedMilliseconds);

            throw;
        }
    }
}
