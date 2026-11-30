namespace NorbitPractice.Linq.Models;

/// <summary>
/// Строка заказа.
/// </summary>
/// <param name="ProductId">Идентификатор товара.</param>
/// <param name="Quantity">Количество единиц.</param>
/// <param name="UnitPrice">Цена единицы.</param>
public sealed record OrderItem(
    int ProductId,
    int Quantity,
    decimal UnitPrice);
