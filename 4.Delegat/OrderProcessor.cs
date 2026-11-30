using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace NorbitPractice.Delegates;

/// <summary>
/// Выполняет обработку заказов интернет-магазина.
/// </summary>
public sealed class OrderProcessor
{
    /// <summary>
    /// Возникает после успешной обработки заказа.
    /// </summary>
    public event EventHandler<OrderProcessedEventArgs>?
        OrderProcessed;

    /// <summary>
    /// Обрабатывает заказ и рассчитывает его стоимость.
    /// </summary>
    /// <param name="orderId">Идентификатор заказа.</param>
    /// <param name="items">Товарные позиции.</param>
    /// <param name="shouldProcess">Условие обработки.</param>
    /// <param name="transformPrice">Преобразование цены.</param>
    /// <param name="calculateItemTotal">
    /// Расчёт стоимости.
    /// </param>
    /// <param name="log">Метод журналирования.</param>
    /// <returns>Итоговая стоимость заказа.</returns>
    /// <exception cref="ArgumentNullException">
    /// Обязательный аргумент или позиция равны null.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Идентификатор, цена или количество недопустимы.
    /// </exception>
    public decimal Process(
        int orderId,
        IEnumerable<OrderItem> items,
        Predicate<OrderItem> shouldProcess,
        Func<decimal, decimal> transformPrice,
        ItemTotalCalculator calculateItemTotal,
        Action<string>? log = null)
    {
        ValidateArguments(
            orderId, items, shouldProcess,
            transformPrice, calculateItemTotal);

        var total = 0m;
        var processedItemsCount = 0;

        log?.Invoke($"Начата обработка заказа №{orderId}.");

        foreach (OrderItem item in items)
        {
            ValidateItem(item);

            if (!shouldProcess(item))
            {
                log?.Invoke($"Товар исключён: {item.Name}.");
                continue;
            }

            total += CalculatePositionTotal(
                item, transformPrice, calculateItemTotal, log);
            processedItemsCount++;
        }

        log?.Invoke(
            $"Заказ №{orderId} обработан. " +
            $"Итого: {total:F2} руб.");

        var eventArgs = new OrderProcessedEventArgs(
            orderId, total, processedItemsCount,
            DateTimeOffset.Now);

        OnOrderProcessed(eventArgs, log);

        return total;
    }

    /// <summary>
    /// Преобразует цену и рассчитывает стоимость позиции.
    /// </summary>
    /// <param name="item">Товарная позиция.</param>
    /// <param name="transformPrice">Преобразование цены.</param>
    /// <param name="calculateItemTotal">
    /// Расчёт стоимости.
    /// </param>
    /// <param name="log">Метод журналирования.</param>
    /// <returns>Стоимость товарной позиции.</returns>
    private static decimal CalculatePositionTotal(
        OrderItem item,
        Func<decimal, decimal> transformPrice,
        ItemTotalCalculator calculateItemTotal,
        Action<string>? log)
    {
        decimal transformedPrice = transformPrice(item.Price);

        log?.Invoke(
            $"{item.Name}: {item.Price:F2} -> " +
            $"{transformedPrice:F2} руб.");

        decimal itemTotal = calculateItemTotal(
            item, transformedPrice);

        log?.Invoke($"Стоимость позиции: {itemTotal:F2} руб.");

        return itemTotal;
    }

    #region Валидация

    /// <summary>
    /// Проверяет обязательные аргументы обработки заказа.
    /// </summary>
    /// <param name="orderId">Идентификатор заказа.</param>
    /// <param name="items">Товарные позиции.</param>
    /// <param name="shouldProcess">Условие обработки.</param>
    /// <param name="transformPrice">Преобразование цены.</param>
    /// <param name="calculateItemTotal">
    /// Расчёт стоимости.
    /// </param>
    private static void ValidateArguments(
        int orderId,
        IEnumerable<OrderItem> items,
        Predicate<OrderItem> shouldProcess,
        Func<decimal, decimal> transformPrice,
        ItemTotalCalculator calculateItemTotal)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(shouldProcess);
        ArgumentNullException.ThrowIfNull(transformPrice);
        ArgumentNullException.ThrowIfNull(calculateItemTotal);

        CheckIsPositive(
            orderId, nameof(orderId),
            "Идентификатор должен быть положительным.");
    }

    /// <summary>
    /// Проверяет корректность товарной позиции.
    /// </summary>
    /// <param name="item">Проверяемая позиция.</param>
    private static void ValidateItem(OrderItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (item.Price < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(item),
                $"Отрицательная цена: {item.Name}.");
        }

        CheckIsPositive(
            item.Quantity, nameof(item),
            $"Некорректное количество: {item.Name}.");
    }

    /// <summary>
    /// Проверяет, является ли целое число положительным.
    /// </summary>
    /// <param name="value">Проверяемое значение.</param>
    /// <param name="parameterName">Имя аргумента.</param>
    /// <param name="message">Сообщение об ошибке.</param>
    private static void CheckIsPositive(
        int value, string parameterName, string message)
    {
        if (value <= 0)
        {
            throw new ArgumentOutOfRangeException(
                parameterName, message);
        }
    }

    #endregion

    /// <summary>
    /// Независимо уведомляет подписчиков о завершении заказа.
    /// </summary>
    /// <param name="e">Данные события.</param>
    /// <param name="log">Метод журналирования ошибок.</param>
    private void OnOrderProcessed(
        OrderProcessedEventArgs e, Action<string>? log)
    {
        EventHandler<OrderProcessedEventArgs>? handlers =
            OrderProcessed;

        if (handlers is null)
        {
            return;
        }

        var errors = new List<string>();

        foreach (EventHandler<OrderProcessedEventArgs> handler
            in handlers.GetInvocationList())
        {
            try
            {
                handler(this, e);
            }
            catch (Exception exception)
            {
                errors.Add(
                    $"Ошибка обработчика: {exception.Message}");
            }
        }

        // Ошибки записываются после уведомления подписчиков.
        foreach (string error in errors)
        {
            if (log is null)
            {
                Trace.TraceError(error);
            }
            else
            {
                log(error);
            }
        }
    }
}
