using System.ComponentModel.DataAnnotations;
using NorbitPractice.WorkoutTracker.Validation;

namespace NorbitPractice.WorkoutTracker.Contracts;

/// <summary>
/// Данные для сохранения активности.
/// </summary>
public sealed class ActivityRequest
{
    /// <summary>
    /// Идентификатор упражнения.
    /// </summary>
    [Range(1, int.MaxValue)]
    public required int ExerciseId { get; init; }

    /// <summary>
    /// Дата в формате yyyy-MM-dd.
    /// </summary>
    public required DateOnly Date { get; init; }

    /// <summary>
    /// Положительная длительность до 1440 минут.
    /// </summary>
    [PositiveMinutes]
    public required decimal Minutes { get; init; }

    /// <summary>
    /// Однострочное примечание.
    /// </summary>
    [SingleLine]
    public string? Notes { get; init; }
}
