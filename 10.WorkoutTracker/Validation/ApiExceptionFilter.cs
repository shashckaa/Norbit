using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace NorbitPractice.WorkoutTracker.Validation;

/// <summary>
/// Преобразует ожидаемые ошибки в HTTP-ответы.
/// </summary>
public sealed class ApiExceptionFilter : IExceptionFilter
{
    /// <summary>
    /// Возвращает ProblemDetails при нарушении бизнес-правил.
    /// </summary>
    /// <param name="context">Контекст исключения.</param>
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not ApiException exception)
        {
            return;
        }

        context.Result = new ObjectResult(new ProblemDetails
        {
            Status = exception.StatusCode,
            Title = "Не удалось выполнить запрос.",
            Detail = exception.Message
        })
        {
            StatusCode = exception.StatusCode
        };

        context.ExceptionHandled = true;
    }
}
