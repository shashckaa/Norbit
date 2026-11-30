namespace NorbitPractice.Delegates;

/// <summary>
/// Представляет товарную позицию заказа.
/// </summary>
public sealed class OrderItem
{
    /// <summary>
    /// Наименование товара.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Цена единицы товара.
    /// </summary>
    public decimal Price { get; }

    /// <summary>
    /// Количество товара.
    /// </summary>
    public int Quantity { get; }

    /// <summary>
    /// Инициализирует товарную позицию.
    /// </summary>
    /// <param name="name">Наименование товара.</param>
    /// <param name="price">Цена единицы товара.</param>
    /// <param name="quantity">Количество товара.</param>
    public OrderItem(
        string name,
        decimal price,
        int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }
}
