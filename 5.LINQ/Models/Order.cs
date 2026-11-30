namespace NorbitPractice.Linq.Models;

/// <summary>
/// Заказ покупателя.
/// </summary>
/// <param name="Id">Идентификатор.</param>
/// <param name="CustomerId">Идентификатор покупателя.</param>
/// <param name="CreatedAt">Дата создания.</param>
/// <param name="Items">Позиции заказа.</param>
public sealed record Order(
    int Id,
    int CustomerId,
    DateTime CreatedAt,
    IReadOnlyList<OrderItem> Items);
