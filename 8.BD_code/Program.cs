using System.Text;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace DanceSchoolCrud;

internal static class Program
{
    private static int Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        try
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .AddEnvironmentVariables()
                .Build();
            string connectionString = config.GetConnectionString(
                "DanceSchool") ?? throw new InvalidOperationException(
                    "Строка подключения не задана.");
            var builder = new NpgsqlConnectionStringBuilder(
                connectionString);
            if (string.IsNullOrWhiteSpace(builder.Password))
            {
                Console.Write("Пароль PostgreSQL: ");
                builder.Password = ReadPassword();
            }

            RunCrud("ADO.NET", new AdoNetRepository(
                builder.ConnectionString));
            using var context = new DanceSchoolContext(
                builder.ConnectionString);
            RunCrud("Entity Framework Core", new EfRepository(context));
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"Ошибка: {exception.Message}");
            return 1;
        }
    }

    private static string ReadPassword()
    {
        var password = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return password.ToString();
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password.Length--;
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password.Append(key.KeyChar);
            }
        }
    }

    private static void RunCrud(string title, IStyleRepository repository)
    {
        Console.WriteLine($"\n=== {title} ===");
        var style = new DanceStyle
        {
            Name = $"Test-{Guid.NewGuid():N}",
            Price = 600m,
            IsActive = true
        };
        style.Id = repository.Create(style);
        try
        {
            Console.WriteLine($"CREATE: ID = {style.Id}");
            PrintStyle("READ", repository.Read(style.Id));
            style.Price = 750m;
            repository.Update(style);
            PrintStyle("UPDATE", repository.Read(style.Id));
        }
        finally
        {
            repository.Delete(style.Id);
            Console.WriteLine($"DELETE: ID = {style.Id} удалён.");
        }
    }

    private static void PrintStyle(string operation, DanceStyle style)
    {
        Console.WriteLine($"{operation}: {style.Name}, " +
            $"цена = {style.Price:F2}, активность = {style.IsActive}");
    }
}
