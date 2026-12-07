using System.ComponentModel.DataAnnotations;

namespace NorbitPractice.WorkoutTracker.Validation;

/// <summary>
/// Проверяет длительность активности.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class PositiveMinutesAttribute
    : ValidationAttribute
{
    /// <summary>
    /// Проверяет, входит ли длительность в допустимый диапазон.
    /// </summary>
    /// <param name="value">Проверяемое значение.</param>
    /// <returns>Признак корректности значения.</returns>
    public override bool IsValid(object? value) =>
        value is decimal minutes &&
        ActivityRules.IsValidDuration(minutes);

    /// <summary>
    /// Формирует сообщение о недопустимой длительности.
    /// </summary>
    /// <param name="name">Название поля.</param>
    /// <returns>Сообщение об ошибке.</returns>
    public override string FormatErrorMessage(string name) =>
        "Длительность должна быть больше 0 и не более " +
        $"{ActivityRules.MaxDailyMinutes} минут.";
}
