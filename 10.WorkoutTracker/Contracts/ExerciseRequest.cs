using System.ComponentModel.DataAnnotations;
using NorbitPractice.WorkoutTracker.Validation;

namespace NorbitPractice.WorkoutTracker.Contracts;

/// <summary>
/// Данные для сохранения упражнения.
/// </summary>
public sealed class ExerciseRequest
{
    /// <summary>
    /// Название упражнения.
    /// </summary>
    [Required]
    [SingleLine]
    public required string Name { get; init; }

    /// <summary>
    /// Идентификатор программы.
    /// </summary>
    [Range(1, int.MaxValue)]
    public required int ProgramId { get; init; }

    /// <summary>
    /// Признак активности. (Да или нет.)
    /// </summary>
    public required bool IsActive { get; init; }
}
