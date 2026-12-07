using Microsoft.EntityFrameworkCore;
using NorbitPractice.WorkoutTracker.Models;

namespace NorbitPractice.WorkoutTracker.Data;

/// <summary>
/// Контекст реляционной базы тренировок.
/// </summary>
public sealed class WorkoutContext : DbContext
{
    /// <summary>
    /// Инициализирует контекст базы данных.
    /// </summary>
    /// <param name="options">Настройки подключения.</param>
    public WorkoutContext(
        DbContextOptions<WorkoutContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Тренировочные программы.
    /// </summary>
    public DbSet<WorkoutProgram> Programs =>
        Set<WorkoutProgram>();

    /// <summary>
    /// Упражнения.
    /// </summary>
    public DbSet<Exercise> Exercises => Set<Exercise>();

    /// <summary>
    /// Выполненные активности.
    /// </summary>
    public DbSet<Activity> Activities => Set<Activity>();

    /// <summary>
    /// Настраивает связи и ограничения таблиц.
    /// </summary>
    /// <param name="modelBuilder">Конструктор модели EF.</param>
    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Exercise>()
            .HasOne<WorkoutProgram>()
            .WithMany()
            .HasForeignKey(exercise => exercise.ProgramId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Activity>()
            .HasOne<Exercise>()
            .WithMany()
            .HasForeignKey(activity => activity.ExerciseId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Activity>()
            .HasIndex(activity => activity.Date);
    }
}
