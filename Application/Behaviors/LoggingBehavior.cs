using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Behaviors
{
    public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
    {
        private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

        public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
        {
            _logger = logger;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var typeName = typeof(TRequest).Name;

            var stopWatch = new Stopwatch();
            _logger.LogInformation($"Handling {typeName} is just started", typeName);

            try
            {
                var response = await next();

                stopWatch.Stop();
                _logger.LogInformation($"Handling {typeName} took {stopWatch.ElapsedMilliseconds} time");

                if(stopWatch.ElapsedMilliseconds > 500)
                {
                    _logger.LogWarning($"Long running request:{typeName} took {stopWatch.ElapsedMilliseconds}");
                }

                return response;
            }
            catch (Exception ex)
            {
                stopWatch.Stop();

                _logger.LogError(ex, "Error handling {RequestName} after {ElapsedMilliseconds} ms", typeName, stopWatch.ElapsedMilliseconds);

                throw;
            }
        }
    }
}
