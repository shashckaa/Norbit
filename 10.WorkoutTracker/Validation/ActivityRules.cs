using NorbitPractice.WorkoutTracker.Contracts;

namespace NorbitPractice.WorkoutTracker.Validation;

/// <summary>
/// Общие правила длительности и дневной активности.
/// </summary>
public static class ActivityRules
{
    /// <summary>
    /// Максимальная длительность активностей за день.
    /// </summary>
    public const int MaxDailyMinutes = 1440;

    /// <summary>
    /// Проверяет допустимость длительности одной записи.
    /// </summary>
    /// <param name="minutes">Количество минут.</param>
    /// <returns>Признак корректности длительности.</returns>
    public static bool IsValidDuration(decimal minutes) =>
        minutes > 0 && minutes <= MaxDailyMinutes;

    /// <summary>
    /// Формирует дневной итог и цвет стикера.
    /// </summary>
    /// <param name="date">Выбранная дата.</param>
    /// <param name="total">Сумма минут за день.</param>
    /// <returns>Данные для визуализации.</returns>
    public static DailySummary CreateSummary(
        DateOnly date, decimal total)
    {
        return total switch
        {
            < 30 => new(date, total, "yellow",
                "Низкая активность"),
            <= 90 => new(date, total, "green",
                "Активность в норме"),
            _ => new(date, total, "red",
                "Высокая активность, возможно переутомление")
        };
    }
}
