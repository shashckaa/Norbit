namespace NorbitPractice.Delegates;

/// <summary>
/// Рассчитывает итоговую стоимость товарной позиции.
/// </summary>
/// <param name="item">Товарная позиция.</param>
/// <param name="transformedUnitPrice">
/// Преобразованная цена единицы товара.
/// </param>
/// <returns>Итоговая стоимость позиции.</returns>
public delegate decimal ItemTotalCalculator(
    OrderItem item,
    decimal transformedUnitPrice);
