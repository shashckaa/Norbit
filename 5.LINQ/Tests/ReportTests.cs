using NorbitPractice.Linq.Data;
using NorbitPractice.Linq.Models;

namespace NorbitPractice.Linq.Tests;

/// <summary>
/// Проверяет отчёты без сторонних тестовых библиотек.
/// </summary>
public sealed class ReportTests
{
    /// <summary>
    /// Количество пройденных проверок.
    /// </summary>
    private int _passed;

    /// <summary>
    /// Запускает проверки и завершает работу при ошибке.
    /// </summary>
    public static void Run()
    {
        var tests = new ReportTests();
        DemoData data = TestDataFactory.Create();
        Product[] original = data.Products.ToArray();
        StoreAnalyticsReport report = data.BuildReport();

        tests.CheckGeneral(data, report);
        tests.CheckCatalog(report);
        tests.CheckCategories(report);
        tests.CheckSales(report);
        tests.CheckSearch(data, original);
        tests.CheckEmpty(data);
        tests.CheckValidation(data);

        Console.WriteLine($"Всего пройдено: {tests._passed}");
    }

    #region Проверки отчётов

    /// <summary>
    /// Проверяет тестовые данные и общие показатели.
    /// </summary>
    private void CheckGeneral(
        DemoData data, StoreAnalyticsReport report)
    {
        CheckAll(
            (data.Categories.Length == 4 &&
                data.Suppliers.Length == 5 &&
                data.Products.Count == 20 &&
                data.Orders.Length == 8 &&
                data.Orders.Sum(order =>
                    order.Items.Count) == 24,
                "Количество тестовых данных"),
            (!data.Products.Any(
                product => product.SupplierId == 5),
                "Поставщик без товаров"),
            (report.TotalProducts == 20, "Всего товаров"),
            (report.ActiveProducts == 18, "Активные товары"),
            (report.OutOfStockProducts == 3, "Нулевые остатки"),
            (report.TotalStockValue == 165950m,
                "Стоимость запасов"),
            (report.AverageActiveProductPrice == 33850m / 18,
                "Средняя цена активных товаров"));
    }

    /// <summary>
    /// Проверяет каталог, соединения, НДС и остатки.
    /// </summary>
    private void CheckCatalog(StoreAnalyticsReport report)
    {
        IReadOnlyList<ProductCatalogItem> catalog =
            report.CatalogPage;

        CheckAll(
            (catalog.Select(item => item.Id)
                .SequenceEqual(new[] { 20, 5, 9, 10, 13 }),
                "Первая страница каталога"),
            (catalog[0].CategoryName == "Неизвестная категория",
                "Отсутствующая категория"),
            (catalog[1].SupplierName == "Не указан",
                "Отсутствующий поставщик"),
            (catalog[1].PriceWithTax == 360m, "НДС"),
            (catalog[0].StockStatus == "Мало осталось" &&
                catalog[1].StockStatus == "В наличии",
                "Статусы остатков"));
    }

    /// <summary>
    /// Сравнивает отчёты категорий с эталонными DTO.
    /// </summary>
    private void CheckCategories(StoreAnalyticsReport report)
    {
        // Record сравнивает все поля по значениям.
        var expected = new[]
        {
            new CategoryStockReport(
                "Спорт", 0, 0, 0, 0, 0m, null, null, null),
            new CategoryStockReport(
                "Электроника", 7, 6, 6, 52, 100500m,
                25300m / 7, 300m, 15000m)
        };

        foreach (CategoryStockReport item in expected)
        {
            CategoryStockReport actual = report.Categories
                .Single(category =>
                    category.CategoryName == item.CategoryName);
            Check(actual == item, $"Отчёт: {item.CategoryName}");
        }
    }

    /// <summary>
    /// Проверяет рейтинг и подсчёт уникальных заказов.
    /// </summary>
    private void CheckSales(StoreAnalyticsReport report)
    {
        IReadOnlyList<ProductSalesReport> sales =
            report.TopSellingProducts;
        ProductSalesReport mouse = sales.Single(
            item => item.ProductId == 1);

        CheckAll(
            (sales.Select(item => item.ProductId)
                .SequenceEqual(new[] { 4, 3, 1, 8, 14 }),
                "Топ-5 продаж"),
            (mouse == new ProductSalesReport(
                1, "Мышь", 9, 3, 8850m),
                "Уникальные заказы и выручка"));
    }

    /// <summary>
    /// Проверяет фильтрацию и стабильность страниц.
    /// </summary>
    private void CheckSearch(DemoData data, Product[] original)
    {
        int[][] expectedPages = [[1], [2], []];

        for (var index = 0;
            index < expectedPages.Length; index++)
        {
            StoreAnalyticsReport report = data.BuildReport(
                1000m, 1000m, 1, "МЫШЬ", index + 1, 1);
            Check(report.CatalogPage.Select(item => item.Id)
                .SequenceEqual(expectedPages[index]),
                $"Поиск: страница {index + 1}");
        }

        CheckAll(
            (data.BuildReport(
                page: int.MaxValue, size: int.MaxValue)
                .CatalogPage.Count == 0, "Большое смещение"),
            (data.BuildReport(size: 100).CatalogPage.Count == 16,
                "Только активные товары в наличии"),
            (data.BuildReport(search: "несуществующий")
                .TotalProducts == 20,
                "Общие показатели не зависят от фильтра"),
            (data.Products.SequenceEqual(original),
                "Исходный список неизменён"));
    }

    /// <summary>
    /// Проверяет формирование отчёта без товаров и заказов.
    /// </summary>
    private void CheckEmpty(DemoData data)
    {
        var empty = data with { Products = [], Orders = [] };
        StoreAnalyticsReport report = empty.BuildReport();

        Check(report.AverageActiveProductPrice is null &&
            report.TotalStockValue == 0 &&
            report.CatalogPage.Count == 0 &&
            report.Categories.Count == 4 &&
            report.TopSellingProducts.Count == 0,
            "Пустые последовательности");
    }

    #endregion

    #region Проверки валидации

    /// <summary>
    /// Проверяет исключения при некорректных аргументах.
    /// </summary>
    private void CheckValidation(DemoData data)
    {
        CheckThrows<ArgumentOutOfRangeException>(
            (() => data.BuildReport(page: 0), "Номер страницы"),
            (() => data.BuildReport(size: 0),
                "Размер страницы"));
        CheckThrows<ArgumentException>(
            (() => data.BuildReport(100m, 10m), "Диапазон цен"));

        var nullCases = new[]
        {
            (data with { Categories = null! }, "categories"),
            (data with { Suppliers = null! }, "suppliers"),
            (data with { Products = null! }, "products"),
            (data with { Orders = null! }, "orders")
        };

        foreach (var (invalid, name) in nullCases)
        {
            CheckThrows<ArgumentNullException>(
                (() => invalid.BuildReport(), $"Null {name}"));
        }

        CheckInvalidProducts(data);
        CheckInvalidOrders(data);
    }

    /// <summary>
    /// Проверяет отрицательную цену и остаток товара.
    /// </summary>
    private void CheckInvalidProducts(DemoData data)
    {
        var cases = new[]
        {
            (data.Products[0] with { Price = -1m }, "Цена"),
            (data.Products[0] with { StockQuantity = -1 },
                "Остаток")
        };

        foreach (var (product, name) in cases)
        {
            var invalid = data with { Products = [product] };
            CheckThrows<ArgumentException>(
                (() => invalid.BuildReport(), name));
        }
    }

    /// <summary>
    /// Проверяет количество и цену строки заказа.
    /// </summary>
    private void CheckInvalidOrders(DemoData data)
    {
        var cases = new[]
        {
            (new OrderItem(1, 0, 10m), "Количество в заказе"),
            (new OrderItem(1, 1, -10m), "Цена в заказе")
        };

        foreach (var (item, name) in cases)
        {
            var order = data.Orders[0] with { Items = [item] };
            var invalid = data with { Orders = [order] };
            CheckThrows<ArgumentException>(
                (() => invalid.BuildReport(), name));
        }
    }

    #endregion

    #region Общие методы проверок

    /// <summary>
    /// Проверяет набор условий одним циклом.
    /// </summary>
    private void CheckAll(
        params (bool Condition, string Name)[] cases)
    {
        foreach (var (condition, name) in cases)
        {
            Check(condition, name);
        }
    }

    /// <summary>
    /// Проверяет сценарии с ожидаемым типом исключения.
    /// </summary>
    private void CheckThrows<TException>(
        params (Action Action, string Name)[] cases)
        where TException : Exception
    {
        foreach (var (action, name) in cases)
        {
            Check(Throws<TException>(action), name);
        }
    }

    /// <summary>
    /// Проверяет точный тип ожидаемого исключения.
    /// </summary>
    private static bool Throws<TException>(Action action)
        where TException : Exception
    {
        try
        {
            action();
            return false;
        }
        catch (TException exception)
        {
            return exception.GetType() == typeof(TException);
        }
    }

    /// <summary>
    /// Регистрирует успех или прерывает выполнение при ошибке.
    /// </summary>
    private void Check(bool condition, string name)
    {
        if (!condition)
        {
            throw new InvalidOperationException(
                $"Проверка не пройдена: {name}");
        }

        _passed++;
        Console.WriteLine($"OK: {name}");
    }

    #endregion
}
