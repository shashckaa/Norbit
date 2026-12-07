namespace NorbitPractice.WorkoutTracker.Models;

/// <summary>
/// Тренировочная программа.
/// </summary>
public sealed class WorkoutProgram
{
    /// <summary>
    /// Идентификатор программы.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название программы.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Тип программы.
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Признак активности программы.
    /// </summary>
    public bool IsActive { get; set; }
}
