namespace NorbitPractice.Linq.Models;

/// <summary>
/// Строка каталога.
/// </summary>
/// <param name="Id">Идентификатор.</param>
/// <param name="Name">Наименование.</param>
/// <param name="CategoryName">Наименование категории.</param>
/// <param name="SupplierName">Наименование поставщика.</param>
/// <param name="Price">Цена товара.</param>
/// <param name="PriceWithTax">Цена с НДС.</param>
/// <param name="StockStatus">Статус остатка.</param>
/// <param name="IsActive">Признак активности.</param>
public sealed record ProductCatalogItem(
    int Id,
    string Name,
    string CategoryName,
    string SupplierName,
    decimal Price,
    decimal PriceWithTax,
    string StockStatus,
    bool IsActive);

/// <summary>
/// Итоговый отчёт магазина.
/// </summary>
/// <param name="TotalProducts">Число всех товаров.</param>
/// <param name="ActiveProducts">Число активных товаров.</param>
/// <param name="OutOfStockProducts">
/// Число товаров без остатка.
/// </param>
/// <param name="TotalStockValue">Стоимость запасов.</param>
/// <param name="AverageActiveProductPrice">
/// Средняя цена активных товаров.
/// </param>
/// <param name="CatalogPage">Страница каталога.</param>
/// <param name="Categories">Отчёты по категориям.</param>
/// <param name="TopSellingProducts">Рейтинг продаж.</param>
public sealed record StoreAnalyticsReport(
    int TotalProducts,
    int ActiveProducts,
    int OutOfStockProducts,
    decimal TotalStockValue,
    decimal? AverageActiveProductPrice,
    IReadOnlyList<ProductCatalogItem> CatalogPage,
    IReadOnlyList<CategoryStockReport> Categories,
    IReadOnlyList<ProductSalesReport> TopSellingProducts);

/// <summary>
/// Отчёт по запасам категории.
/// </summary>
/// <param name="CategoryName">Наименование категории.</param>
/// <param name="ProductCount">Количество товаров.</param>
/// <param name="ActiveProductCount">
/// Количество активных товаров.
/// </param>
/// <param name="InStockProductCount">
/// Количество товаров в наличии.
/// </param>
/// <param name="TotalStockQuantity">Суммарный остаток.</param>
/// <param name="TotalStockValue">Стоимость запасов.</param>
/// <param name="AveragePrice">Средняя цена.</param>
/// <param name="MinPrice">Минимальная цена.</param>
/// <param name="MaxPrice">Максимальная цена.</param>
public sealed record CategoryStockReport(
    string CategoryName,
    int ProductCount,
    int ActiveProductCount,
    int InStockProductCount,
    int TotalStockQuantity,
    decimal TotalStockValue,
    decimal? AveragePrice,
    decimal? MinPrice,
    decimal? MaxPrice);

/// <summary>
/// Отчёт по продажам товара.
/// </summary>
/// <param name="ProductId">Идентификатор товара.</param>
/// <param name="ProductName">Наименование товара.</param>
/// <param name="TotalQuantity">
/// Количество проданных единиц.
/// </param>
/// <param name="OrdersCount">Число уникальных заказов.</param>
/// <param name="Revenue">Выручка.</param>
public sealed record ProductSalesReport(
    int ProductId,
    string ProductName,
    int TotalQuantity,
    int OrdersCount,
    decimal Revenue);
