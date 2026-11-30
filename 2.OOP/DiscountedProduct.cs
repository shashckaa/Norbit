using System;

namespace NorbitPractice.Oop;

/// <summary>
/// Представляет товар со скидкой.
/// </summary>
public class DiscountedProduct : Product
{
    /// <summary>
    /// Размер скидки в процентах.
    /// </summary>
    public decimal Discount { get; }

    /// <summary>
    /// Цена товара с учётом скидки.
    /// </summary>
    public decimal DiscountedPrice =>
        Math.Round(
            Price * (1 - Discount / 100),
            2,
            MidpointRounding.AwayFromZero);

    /// <summary>
    /// Инициализирует экземпляр товара со скидкой.
    /// </summary>
    /// <param name="name">Наименование товара.</param>
    /// <param name="manufacturer">Производитель.</param>
    /// <param name="price">Цена товара.</param>
    /// <param name="shelfLifeDays">Срок годности.</param>
    /// <param name="productionDate">Дата производства.</param>
    /// <param name="discount">Размер скидки.</param>
    public DiscountedProduct(
        string name,
        string manufacturer,
        decimal price,
        int shelfLifeDays,
        DateOnly productionDate,
        decimal discount)
        : base(
            name,
            manufacturer,
            price,
            shelfLifeDays,
            productionDate)
    {
        #region Валидация

        ValidateDiscount(discount);

        #endregion

        Discount = discount;
    }

    /// <summary>
    /// Возвращает информацию о товаре со скидкой.
    /// </summary>
    /// <returns>Строковое представление товара.</returns>
    public override string ToString()
    {
        return $"""
            {base.ToString()}
            Размер скидки: {Discount}%
            Акционная цена: {DiscountedPrice:F2} руб.
            """;
    }

    /// <summary>
    /// Проверяет корректность размера скидки.
    /// </summary>
    /// <param name="discount">Размер скидки.</param>
    private static void ValidateDiscount(decimal discount)
    {
        if (discount < 0 || discount > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(discount),
                "Скидка должна быть от 0 до 100 процентов.");
        }
    }
}
