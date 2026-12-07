using System.ComponentModel.DataAnnotations;
using NorbitPractice.WorkoutTracker.Validation;

namespace NorbitPractice.WorkoutTracker.Contracts;

/// <summary>
/// Данные для сохранения программы.
/// </summary>
public sealed class ProgramRequest
{
    /// <summary>
    /// Название программы.
    /// </summary>
    [Required]
    [SingleLine]
    public required string Name { get; init; }

    /// <summary>
    /// Тип программы.
    /// </summary>
    [Required]
    [SingleLine]
    public required string Type { get; init; }

    /// <summary>
    /// Признак активности. (Да или нет.)
    /// </summary>
    public required bool IsActive { get; init; }
}
