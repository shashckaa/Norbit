using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using NorbitPractice.WorkoutTracker.Contracts;
using NorbitPractice.WorkoutTracker.Data;
using NorbitPractice.WorkoutTracker.Models;
using NorbitPractice.WorkoutTracker.Validation;

namespace NorbitPractice.WorkoutTracker.Services;

/// <summary>
/// Выполняет учёт и проверку тренировочных активностей.
/// </summary>
public sealed class ActivityService
{
    /// <summary>
    /// Контекст базы данных.
    /// </summary>
    private readonly WorkoutContext _context;

    /// <summary>
    /// Инициализирует сервис активностей.
    /// </summary>
    /// <param name="context">Контекст базы.</param>
    public ActivityService(WorkoutContext context)
    {
        _context = context;
    }

    #region Получение данных

    /// <summary>
    /// Возвращает все активности или записи дня либо месяца.
    /// </summary>
    /// <param name="date">Выбранный день.</param>
    /// <param name="month">Месяц в формате yyyy-MM.</param>
    /// <returns>Отсортированный список активностей.</returns>
    public IReadOnlyList<Activity> GetActivities(
        DateOnly? date, string? month)
    {
        IQueryable<Activity> query = _context.Activities
            .AsNoTracking();

        if (date.HasValue && month is not null)
        {
            throw new ApiException(
                StatusCodes.Status400BadRequest,
                "Выберите либо день, либо месяц.");
        }

        if (date.HasValue)
        {
            query = query.Where(item => item.Date == date.Value);
        }
        else if (month is not null)
        {
            (DateOnly start, DateOnly end) =
                GetMonthRange(month);
            query = query.Where(item =>
                item.Date >= start && item.Date <= end);
        }

        return query.OrderByDescending(item => item.Date)
            .ThenBy(item => item.Id)
            .ToList();
    }

    /// <summary>
    /// Возвращает активность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор активности.</param>
    /// <returns>Найденная активность.</returns>
    public Activity GetActivity(int id) =>
        _context.Activities.FindRequired(
            id, "Активность не найдена.");

    /// <summary>
    /// Рассчитывает суммарную активность дня.
    /// </summary>
    /// <param name="date">Выбранная дата.</param>
    /// <returns>Длительность и цвет стикера.</returns>
    public DailySummary GetDailySummary(DateOnly date) =>
        ActivityRules.CreateSummary(date, SumForDay(date));

    /// <summary>
    /// Определяет границы календарного месяца.
    /// </summary>
    /// <param name="month">Месяц в формате yyyy-MM.</param>
    /// <returns>Первый и последний день месяца.</returns>
    private static (DateOnly Start, DateOnly End) GetMonthRange(
        string month)
    {
        if (month.Length != 7 || !DateOnly.TryParseExact(
            $"{month}-01", "yyyy-MM-dd",
            CultureInfo.InvariantCulture, DateTimeStyles.None,
            out DateOnly start))
        {
            throw new ApiException(
                StatusCodes.Status400BadRequest,
                "Месяц должен иметь формат yyyy-MM.");
        }

        int lastDay = DateTime.DaysInMonth(
            start.Year, start.Month);
        var end = new DateOnly(start.Year, start.Month, lastDay);

        return (start, end);
    }

    #endregion

    #region Сохранение и удаление

    /// <summary>
    /// Создаёт новую или изменяет существующую активность.
    /// </summary>
    /// <param name="request">Новые значения активности.</param>
    /// <param name="id">ID изменяемой записи.</param>
    /// <returns>Сохранённая активность.</returns>
    public Activity Save(ActivityRequest request, int? id = null)
    {
        // SQLite начинает недеферированную транзакцию записи.
        // Проверка суммы и сохранение выполняются атомарно.
        using IDbContextTransaction transaction =
            _context.Database.BeginTransaction();

        Activity? existing = id.HasValue
            ? GetActivity(id.Value)
            : null;

        ValidateRequest(request, existing);

        Activity activity = existing ?? new Activity();
        activity.ExerciseId = request.ExerciseId;
        activity.Date = request.Date;
        activity.Minutes = request.Minutes;
        activity.Notes = request.Notes ?? string.Empty;

        if (existing is null)
        {
            _context.Activities.Add(activity);
        }

        _context.SaveChanges();
        transaction.Commit();

        return activity;
    }

    /// <summary>
    /// Удаляет запись активности.
    /// </summary>
    /// <param name="id">Идентификатор активности.</param>
    public void Delete(int id)
    {
        using IDbContextTransaction transaction =
            _context.Database.BeginTransaction();
        _context.Activities.Remove(GetActivity(id));
        _context.SaveChanges();
        transaction.Commit();
    }

    #endregion

    #region Валидация и подсчёт минут

    /// <summary>
    /// Проверяет длительность и доступность упражнения.
    /// </summary>
    /// <param name="request">Входные данные.</param>
    /// <param name="existing">Редактируемая активность.</param>
    private void ValidateRequest(
        ActivityRequest request, Activity? existing)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!ActivityRules.IsValidDuration(request.Minutes))
        {
            throw new ApiException(
                StatusCodes.Status400BadRequest,
                "Длительность должна быть больше 0 и до 1440.");
        }

        ValidateExercise(request.ExerciseId, existing);

        decimal total = SumForDay(request.Date, existing?.Id);

        decimal remaining =
            ActivityRules.MaxDailyMinutes - total;

        if (request.Minutes > remaining)
        {
            throw new ApiException(
                StatusCodes.Status400BadRequest,
                "Общая длительность превышает 1440 минут.");
        }
    }

    /// <summary>
    /// Проверяет возможность выбрать или сменить упражнение.
    /// </summary>
    /// <param name="exerciseId">Выбранное упражнение.</param>
    /// <param name="existing">Редактируемая активность.</param>
    private void ValidateExercise(
        int exerciseId, Activity? existing)
    {
        if (existing is not null)
        {
            Exercise current = FindExercise(existing.ExerciseId);

            if (current.Id == exerciseId)
            {
                return;
            }

            if (!current.IsActive)
            {
                throw new ApiException(
                    StatusCodes.Status409Conflict,
                    "Нельзя менять неактивное упражнение.");
            }
        }

        if (!FindExercise(exerciseId).IsActive)
        {
            throw new ApiException(
                StatusCodes.Status400BadRequest,
                "Нельзя выбрать неактивное упражнение.");
        }
    }

    /// <summary>
    /// Ищет упражнение для записи активности.
    /// </summary>
    /// <param name="id">Идентификатор упражнения.</param>
    /// <returns>Найденное упражнение.</returns>
    private Exercise FindExercise(int id) =>
        _context.Exercises.FindRequired(id,
            "Выбранное упражнение не найдено.",
            StatusCodes.Status400BadRequest);

    /// <summary>
    /// Суммирует минуты дня, исключая редактируемую запись.
    /// </summary>
    /// <param name="date">Дата активности.</param>
    /// <param name="excludedId">Исключаемая запись.</param>
    /// <returns>Суммарная длительность в минутах.</returns>
    private decimal SumForDay(
        DateOnly date, int? excludedId = null)
    {
        IQueryable<Activity> query = _context.Activities
            .AsNoTracking()
            .Where(item => item.Date == date);

        if (excludedId.HasValue)
        {
            query = query.Where(item => item.Id != excludedId);
        }

        // EF Core 8 SQLite не переводит Sum(decimal) в SQL.
        // Фильтрация выполняется в БД, сумма — в памяти.
        return query.Select(item => item.Minutes)
            .AsEnumerable()
            .Sum();
    }

    #endregion
}
