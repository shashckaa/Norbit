using System;
using System.Globalization;
using System.Text;

namespace NorbitPractice.DataTypes.Task1;

/// <summary>
///  Расчёта сложных процентов.
/// </summary>
public static class Program
{
    /// <summary>
    /// Точка входа в программу.
    /// </summary>
    public static void Main()
    {
        Console.WriteLine(
            CalculateCompoundInterest(1000m, 3, 10m));
    }

    /// <summary>
    /// Расчёта процентов по годам.
    /// </summary>
    /// <param name="initialDeposit">Начальный вклад.</param>
    /// <param name="years">Количество лет.</param>
    /// <param name="interestRate">Годовая ставка.</param>
    /// <returns>Суммы накоплений по годам.</returns>
    public static string CalculateCompoundInterest(
        decimal initialDeposit,
        int years,
        decimal interestRate)
    {
        #region Валидация

        CheckIsPositive(
            initialDeposit,
            nameof(initialDeposit),
            "Начальный вклад должен быть больше 0.");

        CheckIsPositive(
            years,
            nameof(years),
            "Количество лет должно быть больше 0.");

        CheckIsPositive(
            interestRate,
            nameof(interestRate),
            "Процентная ставка должна быть больше 0.");

        #endregion

        var result = new StringBuilder();
        decimal balance = initialDeposit;

        for (var year = 0; year < years; year++)
        {
            balance += balance * interestRate / 100m;

            string formattedBalance = balance.ToString(
                "F2", CultureInfo.InvariantCulture);

            if (year > 0)
            {
                result.AppendLine();
            }

            result.Append(
                $"Год {year + 1}: {formattedBalance} руб.");
        }

        return result.ToString();
    }

    /// <summary>
    /// Проверка на положительное значение.
    /// </summary>
    /// <param name="value">Проверяемое значение.</param>
    /// <param name="parameterName">Имя параметра.</param>
    /// <param name="message">Сообщение об ошибке.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Значение меньше или равно нулю.
    /// </exception>
    private static void CheckIsPositive(
        decimal value,
        string parameterName,
        string message)
    {
        if (value <= 0)
        {
            throw new ArgumentOutOfRangeException(
                parameterName, message);
        }
    }
}