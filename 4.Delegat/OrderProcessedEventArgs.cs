using System;

namespace NorbitPractice.Delegates;

/// <summary>
/// Содержит данные обработанного заказа.
/// </summary>
public sealed class OrderProcessedEventArgs : EventArgs
{
    /// <summary>
    /// Идентификатор заказа.
    /// </summary>
    public int OrderId { get; }

    /// <summary>
    /// Итоговая стоимость заказа.
    /// </summary>
    public decimal Total { get; }

    /// <summary>
    /// Количество обработанных товарных позиций.
    /// </summary>
    public int ProcessedItemsCount { get; }

    /// <summary>
    /// Время завершения обработки.
    /// </summary>
    public DateTimeOffset ProcessedAt { get; }

    /// <summary>
    /// Инициализирует данные события.
    /// </summary>
    /// <param name="orderId">Идентификатор заказа.</param>
    /// <param name="total">Итоговая стоимость.</param>
    /// <param name="processedItemsCount">
    /// Количество обработанных позиций.
    /// </param>
    /// <param name="processedAt">Время обработки.</param>
    public OrderProcessedEventArgs(
        int orderId,
        decimal total,
        int processedItemsCount,
        DateTimeOffset processedAt)
    {
        OrderId = orderId;
        Total = total;
        ProcessedItemsCount = processedItemsCount;
        ProcessedAt = processedAt;
    }
}
