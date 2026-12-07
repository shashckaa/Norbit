using System.ComponentModel.DataAnnotations;

namespace NorbitPractice.WorkoutTracker.Validation;

/// <summary>
/// Запрещает переносы строк в текстовом поле.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class SingleLineAttribute : ValidationAttribute
{
    /// <summary>
    /// Проверяет отсутствие переносов строк.
    /// </summary>
    /// <param name="value">Проверяемый текст.</param>
    /// <returns>Признак однострочного значения.</returns>
    public override bool IsValid(object? value) =>
        value is null || value is string text &&
        text.IndexOfAny(['\r', '\n', '\v', '\f',
            '\u0085', '\u2028', '\u2029']) < 0;

    /// <summary>
    /// Возвращает сообщение об ошибке валидации.
    /// </summary>
    /// <param name="name">Название поля.</param>
    /// <returns>Сообщение об ошибке.</returns>
    public override string FormatErrorMessage(string name) =>
        $"Поле {name} должно быть однострочным.";
}
