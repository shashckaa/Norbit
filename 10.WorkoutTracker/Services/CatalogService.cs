using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using NorbitPractice.WorkoutTracker.Contracts;
using NorbitPractice.WorkoutTracker.Data;
using NorbitPractice.WorkoutTracker.Models;
using NorbitPractice.WorkoutTracker.Validation;

namespace NorbitPractice.WorkoutTracker.Services;

/// <summary>
/// Управляет программами и упражнениями.
/// </summary>
public sealed class CatalogService
{
    /// <summary>
    /// Контекст базы данных.
    /// </summary>
    private readonly WorkoutContext _context;

    /// <summary>
    /// Инициализирует сервис справочников.
    /// </summary>
    /// <param name="context">Контекст базы.</param>
    public CatalogService(WorkoutContext context)
    {
        _context = context;
    }

    #region Тренировочные программы

    /// <summary>
    /// Возвращает список программ.
    /// </summary>
    /// <returns>Все программы.</returns>
    public IReadOnlyList<WorkoutProgram> GetPrograms() =>
        _context.Programs.AsNoTracking()
            .OrderBy(item => item.Id)
            .ToList();

    /// <summary>
    /// Возвращает программу по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор программы.</param>
    /// <returns>Найденная программа.</returns>
    public WorkoutProgram GetProgram(int id) =>
        _context.Programs.FindRequired(
            id, "Программа не найдена.");

    /// <summary>
    /// Создаёт или изменяет программу.
    /// </summary>
    /// <param name="request">Данные программы.</param>
    /// <param name="id">ID изменяемой записи.</param>
    /// <returns>Сохранённая программа.</returns>
    public WorkoutProgram SaveProgram(
        ProgramRequest request, int? id = null)
    {
        return Save(_context.Programs, id, GetProgram, entity =>
        {
            entity.Name = request.Name.Trim();
            entity.Type = request.Type.Trim();
            entity.IsActive = request.IsActive;
        });
    }

    /// <summary>
    /// Удаляет программу без связанных упражнений.
    /// </summary>
    /// <param name="id">Идентификатор программы.</param>
    public void DeleteProgram(int id) =>
        Delete(_context.Programs, id, GetProgram,
            () => _context.Exercises.Any(
                item => item.ProgramId == id),
            "Сначала удалите связанные упражнения.");

    #endregion

    #region Упражнения

    /// <summary>
    /// Возвращает список упражнений.
    /// </summary>
    /// <returns>Все упражнения.</returns>
    public IReadOnlyList<Exercise> GetExercises() =>
        _context.Exercises.AsNoTracking()
            .OrderBy(item => item.Id)
            .ToList();

    /// <summary>
    /// Возвращает упражнение по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор упражнения.</param>
    /// <returns>Найденное упражнение.</returns>
    public Exercise GetExercise(int id) =>
        _context.Exercises.FindRequired(
            id, "Упражнение не найдено.");

    /// <summary>
    /// Создаёт или изменяет упражнение.
    /// </summary>
    /// <param name="request">Данные упражнения.</param>
    /// <param name="id">ID изменяемой записи.</param>
    /// <returns>Сохранённое упражнение.</returns>
    public Exercise SaveExercise(
        ExerciseRequest request, int? id = null)
    {
        return Save(_context.Exercises, id, GetExercise,
            entity =>
            {
                _context.Programs.FindRequired(request.ProgramId,
                    "Выбранная программа не найдена.",
                    StatusCodes.Status400BadRequest);

                entity.Name = request.Name.Trim();
                entity.ProgramId = request.ProgramId;
                entity.IsActive = request.IsActive;
            });
    }

    /// <summary>
    /// Удаляет упражнение без связанных активностей.
    /// </summary>
    /// <param name="id">Идентификатор упражнения.</param>
    public void DeleteExercise(int id) =>
        Delete(_context.Exercises, id, GetExercise,
            () => _context.Activities.Any(
                item => item.ExerciseId == id),
            "Сначала удалите связанные активности.");

    #endregion

    #region Общие операции сохранения и удаления

    /// <summary>
    /// Выполняет создание или изменение сущности.
    /// </summary>
    /// <typeparam name="T">Тип сущности.</typeparam>
    /// <param name="entities">Набор сущностей.</param>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="find">Поиск существующей записи.</param>
    /// <param name="apply">Проверка и применение данных.</param>
    /// <returns>Сохранённая сущность.</returns>
    private T Save<T>(DbSet<T> entities, int? id,
        Func<int, T> find, Action<T> apply)
        where T : class, new()
    {
        using IDbContextTransaction transaction =
            _context.Database.BeginTransaction();
        T entity = id.HasValue ? find(id.Value) : new T();

        apply(entity);

        if (!id.HasValue)
        {
            entities.Add(entity);
        }

        _context.SaveChanges();
        transaction.Commit();

        return entity;
    }

    /// <summary>
    /// Удаляет сущность после проверки зависимых записей.
    /// </summary>
    /// <typeparam name="T">Тип сущности.</typeparam>
    /// <param name="entities">Набор сущностей.</param>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="find">Поиск записи.</param>
    /// <param name="hasDependencies">Проверка связей.</param>
    /// <param name="message">Сообщение об ошибке.</param>
    private void Delete<T>(DbSet<T> entities, int id,
        Func<int, T> find, Func<bool> hasDependencies,
        string message) where T : class
    {
        using IDbContextTransaction transaction =
            _context.Database.BeginTransaction();
        T entity = find(id);

        if (hasDependencies())
        {
            throw new ApiException(
                StatusCodes.Status409Conflict, message);
        }

        entities.Remove(entity);
        _context.SaveChanges();
        transaction.Commit();
    }

    #endregion
}
