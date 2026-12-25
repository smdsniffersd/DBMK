using Microsoft.Data.Sqlite;

namespace MauiApp2;

public class Database
{
    private readonly string _connectionString;

    public Database()
    {

        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "WMS.db");

        if (!File.Exists(dbPath))
        {
            using var stream = FileSystem.OpenAppPackageFileAsync("WMS.db").Result;
            using var file = File.Create(dbPath);
            stream.CopyTo(file);
        }

        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = dbPath,
            Mode = SqliteOpenMode.ReadWriteCreate
        }.ToString();
    }

    public List<Part> GetParts()
    {
        var parts = new List<Part>();
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT PartId, SerialNumber, Description, Price FROM Parts ORDER BY PartId";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            parts.Add(new Part
            {
                PartId = reader.GetInt32(0),
                SerialNumber = reader.GetString(1),
                Description = reader.GetString(2),
                Price = reader.GetDecimal(3)
            });
        }
        return parts;
    }

    public List<Part> SearchParts(string query)
    {
        var parts = new List<Part>();
        if (string.IsNullOrWhiteSpace(query))
            return GetParts();

        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT PartId, SerialNumber, Description, Price
                            FROM Parts
                            WHERE LOWER(Description) LIKE '%' || LOWER(@q) || '%'
                            ORDER BY PartId";
        cmd.Parameters.AddWithValue("@q", query.Trim());
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            parts.Add(new Part
            {
                PartId = reader.GetInt32(0),
                SerialNumber = reader.GetString(1),
                Description = reader.GetString(2),
                Price = reader.GetDecimal(3)
            });
        }
        return parts;
    }
}
