using Npgsql;

namespace DanceSchoolCrud;

/// <summary>Доступ к данным через ADO.NET.</summary>
public sealed class AdoNetRepository : IStyleRepository
{
    private readonly string _connectionString;

    public AdoNetRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    /// <inheritdoc />
    public int Create(DanceStyle style)
    {
        return Execute(
            "INSERT INTO public.dance_styles " +
            "(style_name, price, is_active) " +
            "VALUES (@name, @price, @active) RETURNING style_id",
            command =>
            {
                AddStyleParameters(command, style);
                return (int)command.ExecuteScalar()!;
            });
    }

    /// <inheritdoc />
    public DanceStyle Read(int id)
    {
        return Execute(
            "SELECT style_id, style_name, price, is_active " +
            "FROM public.dance_styles WHERE style_id = @id",
            command =>
            {
                command.Parameters.AddWithValue("id", id);
                using var reader = command.ExecuteReader();
                if (!reader.Read())
                {
                    throw new InvalidOperationException(
                        "Направление не найдено.");
                }

                return new DanceStyle
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Price = reader.GetDecimal(2),
                    IsActive = reader.GetBoolean(3)
                };
            });
    }

    /// <inheritdoc />
    public void Update(DanceStyle style)
    {
        Execute(
            "UPDATE public.dance_styles SET style_name = @name, " +
            "price = @price, is_active = @active " +
            "WHERE style_id = @id",
            command =>
            {
                AddStyleParameters(command, style);
                command.Parameters.AddWithValue("id", style.Id);
                return CheckAffected(command);
            });
    }

    /// <inheritdoc />
    public void Delete(int id)
    {
        Execute("DELETE FROM public.dance_styles WHERE style_id = @id",
            command =>
            {
                command.Parameters.AddWithValue("id", id);
                return CheckAffected(command);
            });
    }

    private T Execute<T>(string sql, Func<NpgsqlCommand, T> action)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        using var command = new NpgsqlCommand(sql, connection);
        return action(command);
    }

    private static void AddStyleParameters(
        NpgsqlCommand command, DanceStyle style)
    {
        command.Parameters.AddWithValue("name", style.Name);
        command.Parameters.AddWithValue("price", style.Price);
        command.Parameters.AddWithValue("active", style.IsActive);
    }

    private static int CheckAffected(NpgsqlCommand command)
    {
        int count = command.ExecuteNonQuery();
        if (count != 1)
        {
            throw new InvalidOperationException(
                "Направление не найдено.");
        }

        return count;
    }
}
