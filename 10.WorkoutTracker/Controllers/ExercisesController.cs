using Microsoft.AspNetCore.Mvc;
using NorbitPractice.WorkoutTracker.Contracts;
using NorbitPractice.WorkoutTracker.Models;
using NorbitPractice.WorkoutTracker.Services;

namespace NorbitPractice.WorkoutTracker.Controllers;

/// <summary>
/// REST API для учёта упражнений.
/// </summary>
[ApiController]
[Route("api/exercises")]
public sealed class ExercisesController : ControllerBase
{
    /// <summary>
    /// Сервис справочников.
    /// </summary>
    private readonly CatalogService _service;

    /// <summary>
    /// Инициализирует контроллер.
    /// </summary>
    /// <param name="service">Сервис справочников.</param>
    public ExercisesController(CatalogService service)
    {
        _service = service;
    }

    /// <summary>
    /// Возвращает список упражнений.
    /// </summary>
    /// <returns>Все записи, в том числе неактивные.</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<Exercise>> GetAll() =>
        Ok(_service.GetExercises());

    /// <summary>
    /// Возвращает упражнение по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <returns>Найденная запись.</returns>
    /// <response code="404">Запись не найдена.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public ActionResult<Exercise> GetById(int id) =>
        _service.GetExercise(id);

    /// <summary>
    /// Создаёт упражнение.
    /// </summary>
    /// <param name="request">Данные новой записи.</param>
    /// <returns>Созданная запись.</returns>
    /// <response code="201">Запись создана.</response>
    /// <response code="400">Некорректные данные.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Exercise), 201)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public ActionResult<Exercise> Create(ExerciseRequest request)
    {
        Exercise entity = _service.SaveExercise(request);

        return CreatedAtAction(nameof(GetById),
            new { id = entity.Id }, entity);
    }

    /// <summary>
    /// Изменяет упражнение.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="request">Новые данные.</param>
    /// <returns>Изменённая запись.</returns>
    /// <response code="400">Некорректные данные.</response>
    /// <response code="404">Запись не найдена.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public ActionResult<Exercise> Update(
        int id, ExerciseRequest request) =>
        _service.SaveExercise(request, id);

    /// <summary>
    /// Удаляет упражнение без связанных записей.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <returns>HTTP-результат удаления.</returns>
    /// <response code="204">Запись удалена.</response>
    /// <response code="404">Запись не найдена.</response>
    /// <response code="409">Есть связанные записи.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public IActionResult Delete(int id)
    {
        _service.DeleteExercise(id);
        return NoContent();
    }
}
