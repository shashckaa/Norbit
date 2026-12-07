using Microsoft.AspNetCore.Mvc;
using NorbitPractice.WorkoutTracker.Contracts;
using NorbitPractice.WorkoutTracker.Models;
using NorbitPractice.WorkoutTracker.Services;
using NorbitPractice.WorkoutTracker.Validation;

namespace NorbitPractice.WorkoutTracker.Controllers;

/// <summary>
/// REST API для учёта выполненных активностей.
/// </summary>
[ApiController]
[Route("api/activities")]
public sealed class ActivitiesController : ControllerBase
{
    /// <summary>
    /// Сервис учёта активностей.
    /// </summary>
    private readonly ActivityService _service;

    /// <summary>
    /// Инициализирует контроллер активностей.
    /// </summary>
    /// <param name="service">Сервис активностей.</param>
    public ActivitiesController(ActivityService service)
    {
        _service = service;
    }

    #region Получение данных

    /// <summary>
    /// Возвращает все активности, записи дня или месяца.
    /// </summary>
    /// <param name="date">Дата в формате yyyy-MM-dd.</param>
    /// <param name="month">Месяц в формате yyyy-MM.</param>
    /// <returns>Список активностей.</returns>
    /// <response code="400">Некорректный фильтр.</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public ActionResult<IReadOnlyList<Activity>> GetAll(
        [FromQuery] DateOnly? date, [FromQuery] string? month)
    {
        return Ok(_service.GetActivities(date, month));
    }

    /// <summary>
    /// Возвращает одну активность.
    /// </summary>
    /// <param name="id">Идентификатор активности.</param>
    /// <returns>Найденная запись.</returns>
    /// <response code="404">Запись не найдена.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public ActionResult<Activity> GetById(int id) =>
        _service.GetActivity(id);

    /// <summary>
    /// Возвращает сумму минут и цвет стикера за день.
    /// </summary>
    /// <param name="date">Дата в формате yyyy-MM-dd.</param>
    /// <returns>Дневной итог.</returns>
    /// <response code="400">Неверная дата.</response>
    [HttpGet("day-summary")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public ActionResult<DailySummary> GetDaySummary(
        [FromQuery] DateOnly? date)
    {
        if (!date.HasValue)
        {
            throw new ApiException(
                StatusCodes.Status400BadRequest,
                "Укажите дату активности.");
        }

        return _service.GetDailySummary(date.Value);
    }

    #endregion

    #region Изменение данных

    /// <summary>
    /// Создаёт активность для активного упражнения.
    /// </summary>
    /// <param name="request">Данные активности.</param>
    /// <returns>Созданная активность.</returns>
    /// <response code="201">Активность создана.</response>
    /// <response code="400">Недопустимые данные.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Activity), 201)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public ActionResult<Activity> Create(ActivityRequest request)
    {
        Activity activity = _service.Save(request);

        return CreatedAtAction(nameof(GetById),
            new { id = activity.Id }, activity);
    }

    /// <summary>
    /// Изменяет активность с проверкой дневного лимита.
    /// </summary>
    /// <param name="id">Идентификатор активности.</param>
    /// <param name="request">Новые значения.</param>
    /// <returns>Сохранённая активность.</returns>
    /// <response code="400">Недопустимые данные.</response>
    /// <response code="404">Активность не найдена.</response>
    /// <response code="409">Смена запрещена.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public ActionResult<Activity> Update(
        int id, ActivityRequest request) =>
        _service.Save(request, id);

    /// <summary>
    /// Удаляет активность.
    /// </summary>
    /// <param name="id">Идентификатор активности.</param>
    /// <returns>HTTP-результат удаления.</returns>
    /// <response code="204">Активность удалена.</response>
    /// <response code="404">Активность не найдена.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public IActionResult Delete(int id)
    {
        _service.Delete(id);
        return NoContent();
    }

    #endregion
}
