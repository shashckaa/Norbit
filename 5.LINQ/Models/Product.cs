namespace NorbitPractice.Linq.Models;

/// <summary>
/// Товар интернет-магазина.
/// </summary>
/// <param name="Id">Идентификатор.</param>
/// <param name="Name">Наименование.</param>
/// <param name="CategoryId">Идентификатор категории.</param>
/// <param name="SupplierId">Идентификатор поставщика.</param>
/// <param name="Price">Цена товара.</param>
/// <param name="StockQuantity">Остаток товара.</param>
/// <param name="IsActive">Признак активности.</param>
/// <param name="CreatedAt">Дата создания.</param>
public sealed record Product(
    int Id,
    string Name,
    int CategoryId,
    int? SupplierId,
    decimal Price,
    int StockQuantity,
    bool IsActive,
    DateTime CreatedAt);
