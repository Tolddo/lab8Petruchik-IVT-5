using Lab8Petruchik.Configuration;
using Lab8Petruchik.Core;
using MySqlConnector;

namespace Lab8Petruchik.Data;

public sealed class MySqlRepository
{
    private readonly DatabaseConfig _config;

    private readonly Dictionary<string, string[]> _tables = new(StringComparer.OrdinalIgnoreCase)
    {
        ["car_brands"] = ["id", "name", "created_at", "updated_at"],
        ["car_models"] = ["id", "brand_id", "name", "body_type", "created_at", "updated_at"],
        ["cars"] =
        [
            "id", "car_model_id", "manufacture_year", "color", "vin", "registration_number",
            "daily_price", "mileage", "fuel_type", "transmission", "status", "created_at", "updated_at"
        ],
        ["uploaded_files"] =
        [
            "id", "original_name", "stored_name", "path", "mime_type", "size",
            "imported_rows", "created_at", "updated_at"
        ]
    };

    public MySqlRepository(DatabaseConfig config)
    {
        _config = config;
    }

    public IReadOnlyCollection<string> AllowedTables => _tables.Keys.ToArray();

    public async Task<object> GetAsync(string table, long? id)
    {
        var columns = RequireTable(table);
        await using var connection = new MySqlConnection(ConnectionString);
        await connection.OpenAsync();

        var sql = id == null
            ? $"select {ColumnList(columns)} from `{table}` order by `id`"
            : $"select {ColumnList(columns)} from `{table}` where `id` = @id limit 1";

        await using var command = new MySqlCommand(sql, connection);
        if (id != null)
        {
            command.Parameters.AddWithValue("@id", id);
        }

        await using var reader = await command.ExecuteReaderAsync();
        var rows = new List<Dictionary<string, object?>>();

        while (await reader.ReadAsync())
        {
            rows.Add(ReadRow(reader));
        }

        if (id != null && rows.Count == 0)
        {
            throw new HttpException(404, "Record not found.");
        }

        return id == null ? rows : rows[0];
    }

    public async Task<object> UpdateAsync(string table, long id, Dictionary<string, object?> values)
    {
        var columns = RequireTable(table);
        var editable = columns
            .Where(column => column is not "id" and not "created_at" and not "updated_at")
            .Where(values.ContainsKey)
            .ToArray();

        if (editable.Length == 0)
        {
            throw new HttpException(400, "No allowed fields for update.");
        }

        await using var connection = new MySqlConnection(ConnectionString);
        await connection.OpenAsync();

        var set = editable.Select(column => $"`{column}` = @{column}").ToList();
        if (columns.Contains("updated_at"))
        {
            set.Add("`updated_at` = now()");
        }

        var sql = $"update `{table}` set {string.Join(", ", set)} where `id` = @id";
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        foreach (var column in editable)
        {
            command.Parameters.AddWithValue($"@{column}", values[column] ?? DBNull.Value);
        }

        var affected = await command.ExecuteNonQueryAsync();
        if (affected == 0)
        {
            throw new HttpException(404, "Record not found.");
        }

        return new
        {
            table,
            id,
            updated = affected,
            item = await GetAsync(table, id)
        };
    }

    public async Task<object> DeleteAsync(string table, long id)
    {
        RequireTable(table);
        await using var connection = new MySqlConnection(ConnectionString);
        await connection.OpenAsync();

        await using var command = new MySqlCommand($"delete from `{table}` where `id` = @id", connection);
        command.Parameters.AddWithValue("@id", id);

        var affected = await command.ExecuteNonQueryAsync();
        if (affected == 0)
        {
            throw new HttpException(404, "Record not found.");
        }

        return new
        {
            table,
            id,
            deleted = affected
        };
    }

    public async Task<object> TestConnectionAsync()
    {
        await using var connection = new MySqlConnection(ConnectionString);
        await connection.OpenAsync();

        return new
        {
            ok = true,
            database = _config.Database,
            tables = AllowedTables
        };
    }

    private string ConnectionString =>
        $"Server={_config.Host};Port={_config.Port};Database={_config.Database};User ID={_config.User};Password={_config.Password};CharSet=utf8mb4;";

    private string[] RequireTable(string table)
    {
        if (!_tables.TryGetValue(table, out var columns))
        {
            throw new HttpException(400, "Table is not allowed.");
        }

        return columns;
    }

    private static string ColumnList(IEnumerable<string> columns)
    {
        return string.Join(", ", columns.Select(column => $"`{column}`"));
    }

    private static Dictionary<string, object?> ReadRow(MySqlDataReader reader)
    {
        var row = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < reader.FieldCount; i++)
        {
            var value = reader.IsDBNull(i) ? null : reader.GetValue(i);
            row[reader.GetName(i)] = value switch
            {
                DateTime date => date.ToString("yyyy-MM-dd HH:mm:ss"),
                decimal number => number,
                _ => value
            };
        }

        return row;
    }
}
