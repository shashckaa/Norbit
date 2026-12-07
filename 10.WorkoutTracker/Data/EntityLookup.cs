using Microsoft.EntityFrameworkCore;
using NorbitPractice.WorkoutTracker.Validation;

namespace NorbitPractice.WorkoutTracker.Data;

/// <summary>
/// Общий поиск сущности по первичному ключу.
/// </summary>
public static class EntityLookup
{
    /// <summary>
    /// Возвращает сущность или формирует ошибку HTTP.
    /// </summary>
    /// <typeparam name="T">Тип сущности.</typeparam>
    /// <param name="entities">Набор сущностей.</param>
    /// <param name="id">Идентификатор.</param>
    /// <param name="message">Сообщение об ошибке.</param>
    /// <param name="statusCode">Код ошибки.</param>
    /// <returns>Найденная сущность.</returns>
    public static T FindRequired<T>(
        this DbSet<T> entities, int id, string message,
        int statusCode = StatusCodes.Status404NotFound)
        where T : class
    {
        return entities.Find(id)
            ?? throw new ApiException(statusCode, message);
    }
}
