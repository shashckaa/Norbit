namespace NorbitPractice.Linq.Models;

/// <summary>
/// Категория товаров.
/// </summary>
/// <param name="Id">Идентификатор.</param>
/// <param name="Name">Наименование.</param>
public sealed record Category(
    int Id,
    string Name);
