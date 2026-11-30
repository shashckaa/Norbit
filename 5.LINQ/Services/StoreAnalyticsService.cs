using NorbitPractice.Linq.Models;

namespace NorbitPractice.Linq.Services;

/// <summary>
/// Формирует аналитические отчёты интернет-магазина.
/// </summary>
public static class StoreAnalyticsService
{
    /// <summary>
    /// Формирует каталог, отчёты и общие показатели.
    /// </summary>
    /// <param name="categories">Категории.</param>
    /// <param name="suppliers">Поставщики.</param>
    /// <param name="products">Товары.</param>
    /// <param name="orders">Заказы.</param>
    /// <param name="minPrice">Минимальная цена.</param>
    /// <param name="maxPrice">Максимальная цена.</param>
    /// <param name="categoryId">Фильтр категории.</param>
    /// <param name="searchText">Поисковая строка.</param>
    /// <param name="pageNumber">Номер страницы.</param>
    /// <param name="pageSize">Размер страницы.</param>
    /// <returns>Итоговый отчёт.</returns>
    public static StoreAnalyticsReport BuildReport(
        IEnumerable<Category> categories,
        IEnumerable<Supplier> suppliers,
        IEnumerable<Product> products,
        IEnumerable<Order> orders,
        decimal? minPrice,
        decimal? maxPrice,
        int? categoryId,
        string? searchText,
        int pageNumber,
        int pageSize)
    {
        ValidateArguments(
            categories, suppliers, products, orders,
            minPrice, maxPrice, pageNumber, pageSize);

        // Снимки нужны для проверки и повторных запросов.
        // Каждая исходная последовательность читается один раз.
        Category[] categorySnapshot = categories.ToArray();
        Supplier[] supplierSnapshot = suppliers.ToArray();
        Product[] productSnapshot = products.ToArray();
        Order[] orderSnapshot = orders.ToArray();

        ValidateData(productSnapshot, orderSnapshot);

        List<ProductCatalogItem> catalog = BuildCatalog(
            categorySnapshot, supplierSnapshot, productSnapshot,
            minPrice, maxPrice, categoryId, searchText,
            pageNumber, pageSize);

        List<CategoryStockReport> categoryReports =
            BuildCategoryReports(
                categorySnapshot, productSnapshot);

        List<ProductSalesReport> salesReports =
            BuildSalesReports(productSnapshot, orderSnapshot);

        // Any: False означает отсутствие нулевых остатков.
        // В таком случае число отсутствующих товаров равно 0.
        bool hasOutOfStock = productSnapshot.Any(
            IsOutOfStock);

        int outOfStockCount = hasOutOfStock
            ? productSnapshot.Count(
                IsOutOfStock)
            : 0;

        return new StoreAnalyticsReport(
            productSnapshot.Length,
            productSnapshot.Count(
                static product => product.IsActive),
            outOfStockCount,
            productSnapshot.Sum(GetStockValue),
            productSnapshot
                .Where(static product => product.IsActive)
                .Average(static product =>
                    (decimal?)product.Price),
            catalog,
            categoryReports,
            salesReports);
    }

    #region Каталог

    /// <summary>
    /// Формирует отфильтрованную страницу каталога.
    /// </summary>
    private static List<ProductCatalogItem> BuildCatalog(
        IEnumerable<Category> categories,
        IEnumerable<Supplier> suppliers,
        IEnumerable<Product> products,
        decimal? minPrice,
        decimal? maxPrice,
        int? categoryId,
        string? searchText,
        int pageNumber,
        int pageSize)
    {
        IEnumerable<Product> filteredProducts = FilterProducts(
            products, minPrice, maxPrice,
            categoryId, searchText);

        // Query syntax: два левых соединения.
        var catalog =
            from product in filteredProducts
            join category in categories
                on product.CategoryId equals category.Id
                into categoryGroup
            from category in categoryGroup.DefaultIfEmpty()
            join supplier in suppliers
                on product.SupplierId equals (int?)supplier.Id
                into supplierGroup
            from supplier in supplierGroup.DefaultIfEmpty()
            select new ProductCatalogItem(
                product.Id,
                product.Name,
                GetCategoryName(category),
                supplier?.Name ?? "Не указан",
                product.Price,
                decimal.Round(
                    product.Price * 1.2m,
                    2,
                    MidpointRounding.AwayFromZero),
                GetStockStatus(product.StockQuantity),
                product.IsActive);

        // long предотвращает переполнение при расчёте смещения.
        long offset = (long)(pageNumber - 1) * pageSize;
        if (offset > int.MaxValue)
        {
            return new List<ProductCatalogItem>();
        }

        // Без сортировки страницы не имеют устойчивого порядка.
        // Id разрешает совпадения цены и названия.
        // Ранний ToList создал бы лишний полный список до
        // фильтрации и сортировки и не ограничил бы размер
        // результата одной страницей.
        return catalog
            .OrderBy(static item => item.Price)
            .ThenBy(static item => item.Name)
            .ThenBy(static item => item.Id)
            .Skip((int)offset)
            .Take(pageSize)
            .ToList();
    }

    /// <summary>
    /// Последовательно добавляет условия к запросу каталога.
    /// </summary>
    private static IEnumerable<Product> FilterProducts(
        IEnumerable<Product> products,
        decimal? minPrice,
        decimal? maxPrice,
        int? categoryId,
        string? searchText)
    {
        IEnumerable<Product> filteredProducts = products;

        filteredProducts = filteredProducts.Where(
            static product => product.IsActive);

        if (minPrice.HasValue)
        {
            filteredProducts = filteredProducts.Where(
                product => product.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            filteredProducts = filteredProducts.Where(
                product => product.Price <= maxPrice.Value);
        }

        if (categoryId.HasValue)
        {
            filteredProducts = filteredProducts.Where(
                product =>
                    product.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            filteredProducts = filteredProducts.Where(
                product => product.Name.Contains(
                    searchText,
                    StringComparison.OrdinalIgnoreCase));
        }

        filteredProducts = filteredProducts.Where(
            static product => product.StockQuantity > 0);

        return filteredProducts;
    }

    /// <summary>
    /// Возвращает текстовый статус остатка товара.
    /// </summary>
    private static string GetStockStatus(int quantity)
    {
        return quantity switch
        {
            0 => "Нет в наличии",
            <= 5 => "Мало осталось",
            _ => "В наличии"
        };
    }

    #endregion

    #region Отчёты по категориям и продажам

    /// <summary>
    /// Формирует отчёт по всем категориям товаров.
    /// </summary>
    private static List<CategoryStockReport>
        BuildCategoryReports(
        IEnumerable<Category> categories,
        IEnumerable<Product> products)
    {
        return categories
            .GroupJoin(
                products,
                static category => category.Id,
                static product => product.CategoryId,
                static (category, categoryProducts) =>
                    new CategoryStockReport(
                        category.Name,
                        categoryProducts.Count(),
                        categoryProducts.Count(
                            product => product.IsActive),
                        categoryProducts.Count(
                            product =>
                                product.StockQuantity > 0),
                        categoryProducts.Sum(
                            product => product.StockQuantity),
                        categoryProducts.Sum(GetStockValue),
                        categoryProducts.Average(
                            product => (decimal?)product.Price),
                        categoryProducts.Min(
                            product => (decimal?)product.Price),
                        categoryProducts.Max(
                            product => (decimal?)product.Price)))
            .OrderBy(static report => report.CategoryName)
            .ToList();
    }

    /// <summary>
    /// Формирует рейтинг пяти товаров по выручке.
    /// </summary>
    private static List<ProductSalesReport> BuildSalesReports(
        IEnumerable<Product> products,
        IEnumerable<Order> orders)
    {
        // SelectMany разворачивает вложенные строки заказов
        // в одну последовательность. Select оставил бы вложения.
        var orderLines = orders.SelectMany(
            static order => order.Items,
            static (order, item) => new
            {
                OrderId = order.Id,
                OrderDate = order.CreatedAt,
                item.ProductId,
                item.Quantity,
                item.UnitPrice,
                LineTotal = item.Quantity * item.UnitPrice
            });

        // Внутренний Join исключает товары без строк продаж.
        return orderLines
            .Join(
                products,
                static line => line.ProductId,
                static product => product.Id,
                static (line, product) => new
                {
                    line.OrderId,
                    line.Quantity,
                    line.LineTotal,
                    ProductId = product.Id,
                    ProductName = product.Name
                })
            .GroupBy(static item => new
            {
                item.ProductId,
                item.ProductName
            })
            .Select(static group => new ProductSalesReport(
                group.Key.ProductId,
                group.Key.ProductName,
                group.Sum(item => item.Quantity),
                // Distinct считает заказ один раз, даже если
                // товар встречается в нескольких его строках.
                group.Select(item => item.OrderId)
                    .Distinct()
                    .Count(),
                group.Sum(item => item.LineTotal)))
            .OrderByDescending(static item => item.Revenue)
            .ThenByDescending(static item => item.TotalQuantity)
            .ThenBy(static item => item.ProductName)
            .ThenBy(static item => item.ProductId)
            .Take(5)
            .ToList();
    }

    /// <summary>
    /// Группирует товары по категории и диапазону цен.
    /// </summary>
    public static IEnumerable<(string Category,
        decimal LowerBound, int Count)> BuildPriceGroups(
        IEnumerable<Product> products,
        IEnumerable<Category> categories)
    {
        ArgumentNullException.ThrowIfNull(products);
        ArgumentNullException.ThrowIfNull(categories);

        return from product in products
            join category in categories
                on product.CategoryId equals category.Id
                into categoryGroup
            from category in categoryGroup.DefaultIfEmpty()
            group product by new
            {
                product.CategoryId,
                Category = GetCategoryName(category),
                LowerBound = decimal.Floor(product.Price / 500m)
                    * 500m
            }
            into priceGroup
            orderby priceGroup.Key.Category,
                priceGroup.Key.CategoryId,
                priceGroup.Key.LowerBound
            select (priceGroup.Key.Category,
                priceGroup.Key.LowerBound, priceGroup.Count());
    }

    #endregion

    /// <summary>
    /// Рассчитывает стоимость запасов товара.
    /// </summary>
    private static decimal GetStockValue(Product product) =>
        product.Price * product.StockQuantity;

    /// <summary>
    /// Возвращает название категории или текст по умолчанию.
    /// </summary>
    private static string GetCategoryName(Category? category) =>
        category?.Name ?? "Неизвестная категория";

    /// <summary>
    /// Проверяет отсутствие товара на складе.
    /// </summary>
    private static bool IsOutOfStock(Product product) =>
        product.StockQuantity == 0;

    #region Валидация

    /// <summary>
    /// Проверяет входные аргументы формирования отчёта.
    /// </summary>
    private static void ValidateArguments(
        IEnumerable<Category> categories,
        IEnumerable<Supplier> suppliers,
        IEnumerable<Product> products,
        IEnumerable<Order> orders,
        decimal? minPrice,
        decimal? maxPrice,
        int pageNumber,
        int pageSize)
    {
        ArgumentNullException.ThrowIfNull(categories);
        ArgumentNullException.ThrowIfNull(suppliers);
        ArgumentNullException.ThrowIfNull(products);
        ArgumentNullException.ThrowIfNull(orders);
        ArgumentOutOfRangeException.ThrowIfLessThan(
            pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(
            pageSize, 1);

        if (minPrice.HasValue && maxPrice.HasValue &&
            minPrice.Value > maxPrice.Value)
        {
            throw new ArgumentException(
                "Минимальная цена больше максимальной.",
                nameof(minPrice));
        }
    }

    /// <summary>
    /// Проверяет корректность товаров и строк заказов.
    /// </summary>
    private static void ValidateData(
        Product[] products,
        Order[] orders)
    {
        // All: True означает, что все цены неотрицательны.
        // False приводит к исключению до построения отчёта.
        bool allPricesValid = products.All(
            static product => product.Price >= 0);

        if (!allPricesValid)
        {
            throw new ArgumentException(
                "Цена товара не может быть отрицательной.",
                nameof(products));
        }

        if (products.Any(
            static product => product.StockQuantity < 0))
        {
            throw new ArgumentException(
                "Остаток товара не может быть отрицательным.",
                nameof(products));
        }

        bool hasInvalidItems = orders
            .SelectMany(static order => order.Items)
            .Any(static item =>
                item.Quantity <= 0 || item.UnitPrice < 0);

        if (hasInvalidItems)
        {
            throw new ArgumentException(
                "Некорректное количество или цена в заказе.",
                nameof(orders));
        }
    }

    #endregion
}
