using CleanArchitecture.Aplication.Abstractions.Messaging;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CleanArchitecture.Aplication.Abstractions.Behaviours
{

    /// <summary>
    /// Escribirá los logs para todos los Handle de tipo Command
    /// </summary>
    public class LogBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IBaseCommand
    {
        private readonly ILogger<TRequest> _logger;

        public LogBehavior(ILogger<TRequest> logger)
        {
            _logger = logger;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var name = request.GetType().Name;

            try
            {
                _logger.LogInformation("Handling request {RequestName}: {Request}", name, request);
                var result = await next();
                _logger.LogInformation("Handled request {RequestName}: {Request} with result {Result}", name, request, result);

                return result;
            }
            // En caso de que la consulta haya tenido algún error pasará por aquí.
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling request {RequestName}: {Request}", name, request);
                throw;
            }
        }
    }
}
