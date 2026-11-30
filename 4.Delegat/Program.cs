using System;
using System.Text;

namespace NorbitPractice.Delegates;

/// <summary>
/// Демонстрирует обработку заказов.
/// </summary>
public static class Program
{
    /// <summary>
    /// Точка входа в приложение.
    /// </summary>
    public static void Main()
    {
        var items = new[]
        {
            new OrderItem("Клавиатура", 1000m, 2),
            new OrderItem("Мышь", 500m, 1),
            new OrderItem("Подарок", 0m, 1)
        };

        var journal = new StringBuilder();
        Action<string> log = Console.WriteLine;
        log += message => journal.AppendLine(message);

        ProcessOrders(items, log);
        Console.WriteLine("=== Полный журнал ===");
        Console.WriteLine(journal.ToString());
    }

    /// <summary>
    /// Демонстрирует обработку двух заказов с разной скидкой.
    /// </summary>
    /// <param name="items">Товарные позиции.</param>
    /// <param name="log">Метод журналирования.</param>
    private static void ProcessOrders(
        OrderItem[] items, Action<string> log)
    {
        var processor = new OrderProcessor();

        Predicate<OrderItem> shouldProcess =
            static item => item.Price > 0;

        var discount = 0m;

        Func<decimal, decimal> transformPrice =
            price => Math.Round(
                price * (1 - discount / 100),
                2,
                MidpointRounding.AwayFromZero);

        ItemTotalCalculator calculateItemTotal =
            static (item, transformedUnitPrice) =>
                transformedUnitPrice * item.Quantity;

        EventHandler<OrderProcessedEventArgs> firstHandlers =
            ShowNotification;
        firstHandlers += BrokenHandler;

        processor.OrderProcessed += firstHandlers;
        processor.OrderProcessed += ShowReport;

        var scenarios = new[]
        {
            (OrderId: 1, Discount: 10m, Title: "Первый"),
            (OrderId: 2, Discount: 20m, Title: "Второй")
        };

        foreach (var scenario in scenarios)
        {
            // Один делегат захватывает изменяемую скидку.
            discount = scenario.Discount;

            Console.WriteLine($"=== {scenario.Title} заказ ===");

            decimal total = processor.Process(
                scenario.OrderId, items, shouldProcess,
                transformPrice, calculateItemTotal, log);

            Console.WriteLine($"Результат: {total:F2} руб.");
            Console.WriteLine();

            if (scenario.OrderId == 1)
            {
                processor.OrderProcessed -= firstHandlers;
            }
        }

        processor.OrderProcessed -= ShowReport;
    }

    #region Обработчики события

    /// <summary>
    /// Выводит уведомление об обработанном заказе.
    /// </summary>
    /// <param name="sender">Источник события.</param>
    /// <param name="e">Данные обработанного заказа.</param>
    private static void ShowNotification(
        object? sender, OrderProcessedEventArgs e)
    {
        Console.WriteLine(
            $"[Уведомление] Заказ №{e.OrderId} обработан.");
    }

    /// <summary>
    /// Имитирует ошибку подписчика события.
    /// </summary>
    /// <param name="sender">Источник события.</param>
    /// <param name="e">Данные обработанного заказа.</param>
    private static void BrokenHandler(
        object? sender, OrderProcessedEventArgs e)
    {
        throw new InvalidOperationException(
            "Сервис уведомлений недоступен.");
    }

    /// <summary>
    /// Выводит отчёт об обработанном заказе.
    /// </summary>
    /// <param name="sender">Источник события.</param>
    /// <param name="e">Данные обработанного заказа.</param>
    private static void ShowReport(
        object? sender, OrderProcessedEventArgs e)
    {
        Console.WriteLine(
            $"[Отчёт] Позиций: {e.ProcessedItemsCount}.");
        Console.WriteLine($"[Отчёт] Сумма: {e.Total:F2} руб.");
    }

    #endregion
}
