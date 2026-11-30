using System;

namespace NorbitPractice.Oop;

/// <summary>
/// Представляет товар.
/// </summary>
public class Product
{
    /// <summary>
    /// Наименование товара.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Производитель товара.
    /// </summary>
    public string Manufacturer { get; }

    /// <summary>
    /// Цена товара.
    /// </summary>
    public decimal Price { get; }

    /// <summary>
    /// Срок годности в днях.
    /// </summary>
    public int ShelfLifeDays { get; }

    /// <summary>
    /// Дата производства.
    /// </summary>
    public DateOnly ProductionDate { get; }

    /// <summary>
    /// Инициализирует экземпляр товара.
    /// </summary>
    /// <param name="name">Наименование товара.</param>
    /// <param name="manufacturer">Производитель.</param>
    /// <param name="price">Цена товара.</param>
    /// <param name="shelfLifeDays">Срок годности.</param>
    /// <param name="productionDate">Дата производства.</param>
    public Product(
        string name,
        string manufacturer,
        decimal price,
        int shelfLifeDays,
        DateOnly productionDate)
    {
        #region Валидация

        ValidateParameters(
            name, manufacturer, price, shelfLifeDays);

        #endregion

        Name = name;
        Manufacturer = manufacturer;
        Price = price;
        ShelfLifeDays = shelfLifeDays;
        ProductionDate = productionDate;
    }

    /// <summary>
    /// Возвращает информацию о товаре.
    /// </summary>
    /// <returns>Строковое представление товара.</returns>
    public override string ToString()
    {
        return $"""
            Наименование: {Name}
            Производитель: {Manufacturer}
            Цена: {Price:F2} руб.
            Срок годности: {ShelfLifeDays} дней
            Дата производства: {ProductionDate:dd.MM.yyyy}
            """;
    }

    /// <summary>
    /// Проверяет корректность параметров товара.
    /// </summary>
    /// <param name="name">Наименование товара.</param>
    /// <param name="manufacturer">Производитель.</param>
    /// <param name="price">Цена товара.</param>
    /// <param name="shelfLifeDays">Срок годности.</param>
    private static void ValidateParameters(
        string name,
        string manufacturer,
        decimal price,
        int shelfLifeDays)
    {
        CheckIsNotEmpty(
            name,
            nameof(name),
            "Наименование не может быть пустым.");

        CheckIsNotEmpty(
            manufacturer,
            nameof(manufacturer),
            "Производитель не может быть пустым.");

        if (price < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(price),
                "Цена не может быть отрицательной.");
        }

        if (shelfLifeDays <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(shelfLifeDays),
                "Срок годности должен быть положительным.");
        }
    }

    /// <summary>
    /// Проверяет, что строка не является пустой.
    /// </summary>
    /// <param name="value">Проверяемая строка.</param>
    /// <param name="parameterName">Имя параметра.</param>
    /// <param name="message">Сообщение об ошибке.</param>
    /// <exception cref="ArgumentException">
    /// Строка пустая или содержит только пробелы.
    /// </exception>
    private static void CheckIsNotEmpty(
        string value,
        string parameterName,
        string message)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(message, parameterName);
        }
    }
}
