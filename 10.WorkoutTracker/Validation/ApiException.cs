namespace NorbitPractice.WorkoutTracker.Validation;

/// <summary>
/// Описывает ожидаемое нарушение правил приложения.
/// </summary>
public sealed class ApiException : Exception
{
    /// <summary>
    /// HTTP-код ответа.
    /// </summary>
    public int StatusCode { get; }

    /// <summary>
    /// Создаёт исключение с кодом и описанием ошибки.
    /// </summary>
    /// <param name="statusCode">HTTP-код ответа.</param>
    /// <param name="message">Описание ошибки.</param>
    public ApiException(int statusCode, string message)
        : base(message)
    {
        StatusCode = statusCode;
    }
}
