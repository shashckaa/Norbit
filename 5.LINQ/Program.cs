using NorbitPractice.Linq.Data;
using NorbitPractice.Linq.Models;
using NorbitPractice.Linq.Services;
using NorbitPractice.Linq.Tests;

namespace NorbitPractice.Linq;

/// <summary>
/// Демонстрирует аналитику магазина и возможности LINQ.
/// </summary>
public static class Program
{
    /// <summary>
    /// Запускает демонстрацию или автоматические проверки.
    /// </summary>
    /// <param name="args">Аргументы командной строки.</param>
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        if (args.Contains("--test"))
        {
            ReportTests.Run();
            return;
        }

        DemoData data = TestDataFactory.Create();
        StoreAnalyticsReport report = data.BuildReport();

        PrintReport(report);
        ShowPriceGroups(data);
        ShowChecks(data, report);
        ShowDeferredExecution(data.Products);
        ShowProviderDifferences(data.Products);
        ShowSearch(data);

        if (args.Contains("--interactive"))
        {
            RunSearch(data);
        }
    }

    #region Вывод отчётов

    /// <summary>
    /// Выводит общие показатели, каталог и отчёты.
    /// </summary>
    private static void PrintReport(StoreAnalyticsReport report)
    {
        PrintSection("Общие показатели",
        [
            $"Всего товаров: {report.TotalProducts}",
            $"Активных: {report.ActiveProducts}",
            $"Нет в наличии: {report.OutOfStockProducts}",
            $"Стоимость запасов: {report.TotalStockValue:F2}",
            "Средняя цена активных: " +
                FormatNullable(report.AverageActiveProductPrice)
        ]);

        PrintSection("Каталог: страница 1",
            report.CatalogPage.Select(FormatCatalogItem));
        PrintSection("Отчёт по категориям",
            report.Categories.Select(FormatCategory));
        PrintSection("Топ-5 по выручке",
            report.TopSellingProducts.Select(FormatSales));
    }

    /// <summary>
    /// Форматирует товар каталога.
    /// </summary>
    private static string FormatCatalogItem(
        ProductCatalogItem item)
    {
        return $"""
            #{item.Id} {item.Name}
              Категория: {item.CategoryName}
              Поставщик: {item.SupplierName}
              Цена: {item.Price:F2}
              С НДС: {item.PriceWithTax:F2}
              {item.StockStatus}; активен: {item.IsActive}
            """;
    }

    /// <summary>
    /// Форматирует показатели одной категории.
    /// </summary>
    private static string FormatCategory(
        CategoryStockReport item)
    {
        return $"""
            {item.CategoryName}
              Товаров: {item.ProductCount}
              Активных: {item.ActiveProductCount}
              В наличии: {item.InStockProductCount}
              Остаток: {item.TotalStockQuantity}
              Стоимость запасов: {item.TotalStockValue:F2}
              Средняя цена: {FormatNullable(item.AveragePrice)}
              Минимальная цена: {FormatNullable(item.MinPrice)}
              Максимальная цена: {FormatNullable(item.MaxPrice)}
            """;
    }

    /// <summary>
    /// Форматирует строку рейтинга продаж.
    /// </summary>
    private static string FormatSales(ProductSalesReport item)
    {
        return $"""
            {item.ProductName} (#{item.ProductId})
              Продано: {item.TotalQuantity}
              Заказов: {item.OrdersCount}
              Выручка: {item.Revenue:F2}
            """;
    }

    /// <summary>
    /// Форматирует nullable-агрегат для консоли.
    /// </summary>
    private static string FormatNullable(decimal? value) =>
        value?.ToString("F2") ?? "нет данных";

    /// <summary>
    /// Выводит заголовок и строки любого раздела.
    /// </summary>
    private static void PrintSection(
        string title, IEnumerable<string> lines)
    {
        Console.WriteLine($"\n=== {title} ===");
        Console.WriteLine(
            string.Join(Environment.NewLine, lines));
    }

    #endregion

    #region Демонстрация LINQ

    /// <summary>
    /// Показывает группировку по категории и диапазону цен.
    /// </summary>
    private static void ShowPriceGroups(DemoData data)
    {
        var groups = StoreAnalyticsService.BuildPriceGroups(
            data.Products, data.Categories);

        PrintSection("Ценовые группы (шаг 500)", groups.Select(
            static group => $"{group.Category}: " +
                $"[{group.LowerBound}; " +
                $"{group.LowerBound + 500m})" +
                $" — {group.Count} шт."));
    }

    /// <summary>
    /// Показывает результаты Any, All, FirstOrDefault и Single.
    /// </summary>
    private static void ShowChecks(
        DemoData data, StoreAnalyticsReport report)
    {
        Product? expensive = data.Products
            .FirstOrDefault(IsExpensive);
        Category category = data.Categories.Single(
            static item => item.Id == 1);

        // Any и All уже применены в сервисе.
        // Успешный BuildReport означает, что All вернул true.
        PrintSection("Проверки LINQ",
        [
            "Есть нулевой остаток: " +
                $"{report.OutOfStockProducts > 0}",
            "Цены неотрицательны: True (BuildReport)",
            "Товар дороже 100000: " +
                (expensive?.Name ?? "не найден"),
            $"Категория #1: {category.Name}"
        ]);
    }

    /// <summary>
    /// Сравнивает отложенный запрос и снимок результатов.
    /// </summary>
    private static void ShowDeferredExecution(
        List<Product> products)
    {
        // Изменяем отдельную копию, а не исходные данные.
        var demoProducts = new List<Product>(products);
        var query = demoProducts.Where(IsExpensive);
        List<Product> snapshot = query.ToList();

        demoProducts.Add(new Product(
            100, "Демонстрационный товар", 1, 1,
            110_000m, 1, true, new DateTime(2026, 1, 15)));

        PrintSection("Отложенное выполнение",
        [
            $"Снимок: {snapshot.Count}",
            $"Отложенный запрос: {query.Count()}"
        ]);
    }

    /// <summary>
    /// Проверяет условие поиска дорогого товара.
    /// </summary>
    private static bool IsExpensive(Product product) =>
        product.Price > 100_000m;

    /// <summary>
    /// Объясняет переходы между LINQ to Objects и IQueryable.
    /// </summary>
    private static void ShowProviderDifferences(
        List<Product> products)
    {
        IEnumerable<Product> enumerable = products;
        IQueryable<Product> queryable = products.AsQueryable();

        // Enumerable.Where принимает делегат, Queryable.Where
        // принимает дерево выражения. Повтор условия намеренный.
        var localQuery = enumerable.Where(
            static product => product.IsActive);
        var expressionQuery = queryable.Where(
            product => product.IsActive);

        // AsQueryable над списком не создаёт SQL-запрос.
        // AsEnumerable переключает дальнейшие операции на .NET,
        // но не выполняет запрос и не материализует результат.
        var localTail = expressionQuery.AsEnumerable().Where(
            static product => product.StockQuantity > 0);

        PrintSection("IEnumerable и IQueryable",
        [
            $"IEnumerable: {localQuery.Count()}",
            $"IQueryable: {expressionQuery.Count()}",
            $"AsEnumerable: {localTail.Count()}",
            "Все три запроса работают в памяти."
        ]);
    }

    #endregion

    #region Поиск и пагинация

    /// <summary>
    /// Демонстрирует поиск с двумя страницами результатов.
    /// </summary>
    private static void ShowSearch(DemoData data)
    {
        for (var page = 1; page <= 2; page++)
        {
            StoreAnalyticsReport report = data.BuildReport(
                500m, 1500m, 1, "МЫШЬ", page, 1);
            PrintSection($"Поиск МЫШЬ: страница {page}",
                report.CatalogPage.Select(FormatCatalogItem));
        }
    }

    /// <summary>
    /// Позволяет искать товары и выбирать страницу из консоли.
    /// </summary>
    private static void RunSearch(DemoData data)
    {
        Console.Write("Поиск по названию: ");
        string? search = Console.ReadLine();

        if (!TryReadPositiveInt(
                "Номер страницы", out int page) ||
            !TryReadPositiveInt("Размер страницы", out int size))
        {
            return;
        }

        StoreAnalyticsReport report = data.BuildReport(
            search: search, page: page, size: size);
        IEnumerable<string> lines = report.CatalogPage.Count == 0
            ? new[] { "Нет подходящих товаров." }
            : report.CatalogPage.Select(FormatCatalogItem);
        PrintSection($"Результаты: страница {page}", lines);
    }

    /// <summary>
    /// Считывает и проверяет положительное целое число.
    /// </summary>
    private static bool TryReadPositiveInt(
        string prompt, out int value)
    {
        Console.Write($"{prompt}: ");
        if (int.TryParse(Console.ReadLine(), out value) &&
            value > 0)
        {
            return true;
        }

        Console.WriteLine(
            $"{prompt}: требуется число больше 0.");
        return false;
    }

    #endregion
}
