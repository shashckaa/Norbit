using System;
using System.Text;

namespace NorbitPractice.DataTypes.Task2;

/// <summary>
/// Построение ромба из символов X.
/// </summary>
public static class Program
{
    /// <summary>
    /// Точка входа в программу.
    /// </summary>
    public static void Main()
    {
        Console.WriteLine(CreateDiamond(5));
    }

    /// <summary>
    /// Формирует ромб.
    /// </summary>
    /// <param name="size">Длина диагонали ромба.</param>
    /// <returns>Строковое представление ромба.</returns>
    public static string CreateDiamond(int size)
    {
        #region Валидация

        ValidateSize(size);

        #endregion

        if (size == 1)
        {
            return " ";
        }

        var result = new StringBuilder();
        int center = size / 2;

        for (var row = 0; row < size; row++)
        {
            int outerSpaces = Math.Abs(center - row);
            int innerSpaces = size - 2 * outerSpaces - 2;

            var padding = new string(' ', outerSpaces);

            if (row > 0)
            {
                result.AppendLine();
            }

            if (innerSpaces < 0)
            {
                result.Append($"{padding}X");
            }
            else
            {
                var gap = new string(' ', innerSpaces);

                result.Append($"{padding}X{gap}X");
            }
        }

        return result.ToString();
    }

    /// <summary>
    /// Проверка на корректность размера ромба.
    /// </summary>
    /// <param name="size">Длина диагонали ромба.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Размер меньше или равен нулю.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Размер является чётным числом.
    /// </exception>
    private static void ValidateSize(int size)
    {
        if (size <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(size),
                "Размер должен быть больше 0.");
        }

        if (size % 2 == 0)
        {
            throw new ArgumentException(
                "Размер должен быть нечётным.",
                nameof(size));
        }
    }
}
