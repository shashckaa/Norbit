using NorbitPractice.Linq.Models;

namespace NorbitPractice.Linq.Data;

/// <summary>
/// Создаёт воспроизводимые демонстрационные данные.
/// </summary>
public static class TestDataFactory
{
    /// <summary>
    /// Создаёт полный набор демонстрационных данных.
    /// </summary>
    internal static DemoData Create() => new(
        CreateCategories(), CreateSuppliers(),
        CreateProducts(), CreateOrders());

    /// <summary>
    /// Возвращает категории, включая пустую категорию.
    /// </summary>
    public static Category[] CreateCategories() =>
    [
        new(1, "Электроника"),
        new(2, "Дом"),
        new(3, "Книги"),
        new(4, "Спорт")
    ];

    /// <summary>
    /// Возвращает поставщиков, включая поставщика без товаров.
    /// </summary>
    public static Supplier[] CreateSuppliers() =>
    [
        new(1, "Техно", 4.8m),
        new(2, "Комфорт", 4.5m),
        new(3, "Книжный мир", 4.9m),
        new(4, "Универсал", 4.2m),
        new(5, "Резерв", 4.0m)
    ];

    /// <summary>
    /// Возвращает двадцать товаров с разными остатками.
    /// </summary>
    public static List<Product> CreateProducts()
    {
        var date = new DateTime(2026, 1, 15);

        return
        [
            new(1, "Мышь", 1, 1, 1000m, 12, true, date),
            new(2, "Мышь", 1, 1, 1000m, 4, true, date),
            new(3, "Клавиатура", 1, 1, 2000m, 8, true, date),
            new(4, "Монитор", 1, 1, 15000m, 3, true, date),
            new(5, "Кабель", 1, null, 300m, 20, true, date),
            new(6, "Наушники", 1, 4, 2500m, 0, true, date),
            new(7, "Колонка", 1, 4, 3500m, 5, false, date),
            new(8, "Чайник", 2, 2, 1800m, 7, true, date),
            new(9, "Кружка", 2, 2, 500m, 15, true, date),
            new(10, "Тарелка", 2, 2, 500m, 10, true, date),
            new(11, "Лампа", 2, 4, 1200m, 2, true, date),
            new(12, "Плед", 2, 2, 1600m, 0, false, date),
            new(13, "Ваза", 2, null, 750m, 6, true, date),
            new(14, "C#", 3, 3, 1400m, 9, true, date),
            new(15, "LINQ", 3, 3, 1100m, 4, true, date),
            new(16, "SQL", 3, 3, 1100m, 8, true, date),
            new(17, "Алгоритмы", 3, 3, 2100m, 3, true, date),
            new(18, "Роман", 3, 3, 450m, 0, true, date),
            new(19, "Справочник", 3, 3, 950m, 1, true, date),
            new(20, "Образец", 99, 4, 200m, 2, true, date)
        ];
    }

    /// <summary>
    /// Возвращает восемь заказов с 24 строками.
    /// </summary>
    public static Order[] CreateOrders()
    {
        var date = new DateTime(2026, 2, 1);

        return
        [
            new(1, 101, date,
            [
                new(1, 2, 950m),
                new(1, 1, 950m),
                new(4, 1, 15000m)
            ]),
            new(2, 102, date.AddDays(1),
            [
                new(3, 2, 2000m),
                new(5, 3, 300m),
                new(9, 2, 500m)
            ]),
            new(3, 103, date.AddDays(2),
            [
                new(4, 2, 14500m),
                new(8, 1, 1800m),
                new(14, 1, 1400m)
            ]),
            new(4, 104, date.AddDays(3),
            [
                new(1, 4, 1000m),
                new(3, 1, 1900m),
                new(15, 2, 1100m)
            ]),
            new(5, 101, date.AddDays(4),
            [
                new(8, 3, 1700m),
                new(10, 4, 500m),
                new(16, 2, 1100m)
            ]),
            new(6, 105, date.AddDays(5),
            [
                new(4, 1, 15000m),
                new(3, 3, 2000m),
                new(11, 2, 1200m)
            ]),
            new(7, 106, date.AddDays(6),
            [
                new(1, 2, 1000m),
                new(14, 3, 1400m),
                new(17, 2, 2100m)
            ]),
            new(8, 107, date.AddDays(7),
            [
                new(8, 1, 1800m),
                new(5, 5, 280m),
                new(9, 6, 500m)
            ])
        ];
    }
}
