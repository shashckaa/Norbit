namespace NorbitPractice.WorkoutTracker.Models;

/// <summary>
/// Факт выполнения упражнения.
/// </summary>
public sealed class Activity
{
    /// <summary>
    /// Идентификатор активности.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Идентификатор упражнения.
    /// </summary>
    public int ExerciseId { get; set; }

    /// <summary>
    /// Дата выполнения упражнения.
    /// </summary>
    public DateOnly Date { get; set; }

    /// <summary>
    /// Длительность в минутах.
    /// </summary>
    public decimal Minutes { get; set; }

    /// <summary>
    /// Примечания к активности.
    /// </summary>
    public string Notes { get; set; } = string.Empty;
}
