using Microsoft.AspNetCore.Mvc;
using NorbitPractice.WorkoutTracker.Contracts;
using NorbitPractice.WorkoutTracker.Models;
using NorbitPractice.WorkoutTracker.Services;

namespace NorbitPractice.WorkoutTracker.Controllers;

/// <summary>
/// REST API для учёта программ.
/// </summary>
[ApiController]
[Route("api/programs")]
public sealed class ProgramsController : ControllerBase
{
    /// <summary>
    /// Сервис справочников.
    /// </summary>
    private readonly CatalogService _service;

    /// <summary>
    /// Инициализирует контроллер.
    /// </summary>
    /// <param name="service">Сервис справочников.</param>
    public ProgramsController(CatalogService service)
    {
        _service = service;
    }

    /// <summary>
    /// Возвращает список программ.
    /// </summary>
    /// <returns>Все записи, в том числе неактивные.</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<WorkoutProgram>>
        GetAll() =>
        Ok(_service.GetPrograms());

    /// <summary>
    /// Возвращает программу по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <returns>Найденная запись.</returns>
    /// <response code="404">Запись не найдена.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public ActionResult<WorkoutProgram> GetById(int id) =>
        _service.GetProgram(id);

    /// <summary>
    /// Создаёт программу.
    /// </summary>
    /// <param name="request">Данные новой записи.</param>
    /// <returns>Созданная запись.</returns>
    /// <response code="201">Запись создана.</response>
    /// <response code="400">Некорректные данные.</response>
    [HttpPost]
    [ProducesResponseType(typeof(WorkoutProgram), 201)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public ActionResult<WorkoutProgram> Create(
        ProgramRequest request)
    {
        WorkoutProgram entity = _service.SaveProgram(request);

        return CreatedAtAction(nameof(GetById),
            new { id = entity.Id }, entity);
    }

    /// <summary>
    /// Изменяет программу.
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
    public ActionResult<WorkoutProgram> Update(
        int id, ProgramRequest request) =>
        _service.SaveProgram(request, id);

    /// <summary>
    /// Удаляет программу без связанных записей.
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
        _service.DeleteProgram(id);
        return NoContent();
    }
}
