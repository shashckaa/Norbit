using NorbitPractice.Linq.Models;
using NorbitPractice.Linq.Services;

namespace NorbitPractice.Linq.Data;

/// <summary>
/// Объединяет данные учебного примера и проверок.
/// </summary>
internal sealed record DemoData(
    Category[] Categories,
    Supplier[] Suppliers,
    List<Product> Products,
    Order[] Orders)
{
    /// <summary>
    /// Передаёт данные и параметры поиска в сервис отчётов.
    /// </summary>
    public StoreAnalyticsReport BuildReport(
        decimal? minPrice = null,
        decimal? maxPrice = null,
        int? categoryId = null,
        string? search = null,
        int page = 1,
        int size = 5)
    {
        return StoreAnalyticsService.BuildReport(
            Categories, Suppliers, Products, Orders,
            minPrice, maxPrice, categoryId, search, page, size);
    }
}
