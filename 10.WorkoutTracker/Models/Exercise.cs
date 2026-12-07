namespace NorbitPractice.WorkoutTracker.Models;

/// <summary>
/// Упражнение тренировочной программы.
/// </summary>
public sealed class Exercise
{
    /// <summary>
    /// Идентификатор упражнения.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название упражнения.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор программы.
    /// </summary>
    public int ProgramId { get; set; }

    /// <summary>
    /// Признак активности упражнения.
    /// </summary>
    public bool IsActive { get; set; }
}
