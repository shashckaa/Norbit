namespace NorbitPractice.Linq.Models;

/// <summary>
/// Поставщик товаров.
/// </summary>
/// <param name="Id">Идентификатор.</param>
/// <param name="Name">Наименование.</param>
/// <param name="Rating">Рейтинг поставщика.</param>
public sealed record Supplier(
    int Id,
    string Name,
    decimal Rating);
