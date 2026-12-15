using CarWebApi.Exceptions;
using FluentValidation;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CarWebApi.Meddleware
{
    /// <summary>
    /// Пользовательское промежуточное ПО обработки исключений
    /// </summary>
    public class CustomExceptionHandlerMiddleware
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        private readonly RequestDelegate _next;
        private readonly ILogger<CustomExceptionHandlerMiddleware> _logger;

        /// <summary>
        /// Пользовательское промежуточное ПО обработки исключений
        /// </summary>
        public CustomExceptionHandlerMiddleware(
            RequestDelegate next,
            ILogger<CustomExceptionHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        /// <summary>
        /// Пытается вызвать делегат и перехватывает и обрабатывает исключения, если они есть
        /// </summary>
        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception exception)
            {
                await HandleExceptionAsync(context, exception);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var problem = exception switch
            {
                ValidationException validationException => ValidationProblem(validationException),
                NotFoundException => NotFoundProblem(),
                _ => UnexpectedProblem(exception)
            };

            context.Response.ContentType = "application/problem+json";
            context.Response.StatusCode = problem.Status;
            return context.Response.WriteAsync(JsonSerializer.Serialize(problem, JsonOptions));
        }

        private ProblemBody ValidationProblem(ValidationException exception)
        {
            _logger.LogInformation("Request validation failed");
            return new ProblemBody(
                "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                "One or more validation errors occurred.",
                StatusCodes.Status400BadRequest,
                exception.Errors.Select(error => new ValidationError(error.PropertyName, error.ErrorMessage)));
        }

        private ProblemBody NotFoundProblem()
        {
            _logger.LogInformation("Requested resource was not found");
            return new ProblemBody(
                "https://tools.ietf.org/html/rfc9110#section-15.5.5",
                "The requested resource was not found.",
                StatusCodes.Status404NotFound,
                null);
        }

        private ProblemBody UnexpectedProblem(Exception exception)
        {
            _logger.LogError(exception, "Unhandled exception");
            return new ProblemBody(
                "https://tools.ietf.org/html/rfc9110#section-15.6.1",
                "An unexpected error occurred.",
                StatusCodes.Status500InternalServerError,
                null);
        }

        private sealed record ProblemBody(
            string Type,
            string Title,
            int Status,
            IEnumerable<ValidationError>? Errors);

        private sealed record ValidationError(string PropertyName, string ErrorMessage);
    }
}
