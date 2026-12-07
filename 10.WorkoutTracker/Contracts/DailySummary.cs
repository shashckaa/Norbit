namespace NorbitPractice.WorkoutTracker.Contracts;

/// <summary>
/// Суммарная активность за выбранный день.
/// </summary>
/// <param name="Date">Дата активности.</param>
/// <param name="TotalMinutes">Общее количество минут.</param>
/// <param name="Color">Цвет стикера.</param>
/// <param name="Label">Текст стикера.</param>
public sealed record DailySummary(
    DateOnly Date,
    decimal TotalMinutes,
    string Color,
    string Label);
