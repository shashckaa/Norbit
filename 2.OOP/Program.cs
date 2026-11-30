using System;
using System.Globalization;

namespace NorbitPractice.Oop;

/// <summary>
/// Демонстрирует работу с товаром со скидкой.
/// </summary>
public static class Program
{
    /// <summary>
    /// Представляет метод преобразования строки в значение.
    /// </summary>
    /// <typeparam name="T">Тип результата.</typeparam>
    /// <param name="text">Введённая строка.</param>
    /// <param name="value">Результат преобразования.</param>
    /// <returns>Признак успешного преобразования.</returns>
    private delegate bool TryParseValue<T>(
        string text, out T value);

    /// <summary>
    /// Точка входа в приложение.
    /// </summary>
    public static void Main()
    {
        try
        {
            Product product = ReadProduct();

            Console.WriteLine();
            Console.WriteLine("Информация о товаре:");
            Console.WriteLine(product.ToString());
        }
        catch (FormatException exception)
        {
            Console.WriteLine(exception.Message);
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine(exception.Message);
        }
    }

    /// <summary>
    /// Считывает данные и создаёт товар со скидкой.
    /// </summary>
    /// <returns>Созданный товар.</returns>
    private static Product ReadProduct()
    {
        string name = ReadText(
            "Введите наименование товара: ");

        string manufacturer = ReadText(
            "Введите производителя: ");

        decimal price = ReadValue<decimal>(
            "Введите цену: ",
            "Некорректная цена.",
            decimal.TryParse);

        int shelfLifeDays = ReadValue<int>(
            "Введите срок годности в днях: ",
            "Некорректный срок годности.",
            int.TryParse);

        DateOnly productionDate = ReadValue<DateOnly>(
            "Введите дату производства (дд.мм.гггг): ",
            "Некорректная дата.",
            TryParseProductionDate);

        decimal discount = ReadValue<decimal>(
            "Введите размер скидки (%): ",
            "Некорректная скидка.",
            decimal.TryParse);

        return new DiscountedProduct(
            name,
            manufacturer,
            price,
            shelfLifeDays,
            productionDate,
            discount);
    }

    /// <summary>
    /// Считывает строку из консоли.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>Введённая строка.</returns>
    private static string ReadText(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    /// <summary>
    /// Считывает и преобразует введённое значение.
    /// </summary>
    /// <typeparam name="T">Тип результата.</typeparam>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <param name="errorMessage">Сообщение об ошибке.</param>
    /// <param name="tryParse">Метод преобразования.</param>
    /// <returns>Преобразованное значение.</returns>
    /// <exception cref="FormatException">
    /// Не удалось преобразовать введённую строку.
    /// </exception>
    private static T ReadValue<T>(
        string prompt,
        string errorMessage,
        TryParseValue<T> tryParse)
    {
        string text = ReadText(prompt);

        #region Валидация

        if (!tryParse(text, out T value))
        {
            throw new FormatException(errorMessage);
        }

        #endregion

        return value;
    }

    /// <summary>
    /// Преобразует строку в дату установленного формата.
    /// </summary>
    /// <param name="text">Введённая строка.</param>
    /// <param name="value">Результат преобразования.</param>
    /// <returns>Признак успешного преобразования.</returns>
    private static bool TryParseProductionDate(
        string text, out DateOnly value)
    {
        return DateOnly.TryParseExact(
            text,
            "dd.MM.yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out value);
    }
}
