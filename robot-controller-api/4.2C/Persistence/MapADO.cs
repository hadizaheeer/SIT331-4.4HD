using Npgsql;
using robot_controller_api.Models;

namespace robot_controller_api.Persistence;

public class MapADO : IMapDataAccess
{
    private const string ConnectionString = "Host=localhost;Database=sit331;Username=hadizaheer;Password=";

    public List<Map> GetMaps()
    {
        var maps = new List<Map>();

        using var conn = new NpgsqlConnection(ConnectionString);
        conn.Open();

        using var cmd = new NpgsqlCommand(
            @"SELECT id, name, description, columns, rows, created_date, modified_date
              FROM maps
              ORDER BY id;", conn);

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            maps.Add(new Map
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                Columns = reader.GetInt32(3),
                Rows = reader.GetInt32(4),
                CreatedDate = reader.GetDateTime(5),
                ModifiedDate = reader.GetDateTime(6)
            });
        }

        return maps;
    }

    public List<Map> GetSquareMaps()
    {
        return GetMaps()
            .Where(m => m.Columns == m.Rows)
            .ToList();
    }

    public Map? GetMapById(int id)
    {
        return GetMaps().FirstOrDefault(m => m.Id == id);
    }

    public Map InsertMap(Map map)
    {
        map.CreatedDate = DateTime.Now;
        map.ModifiedDate = DateTime.Now;

        using var conn = new NpgsqlConnection(ConnectionString);
        conn.Open();

        using var cmd = new NpgsqlCommand(
            @"INSERT INTO maps
              (name, description, columns, rows, created_date, modified_date)
              VALUES (@name, @description, @columns, @rows, @created_date, @modified_date)
              RETURNING id;", conn);

        cmd.Parameters.AddWithValue("@name", map.Name);
        cmd.Parameters.AddWithValue("@description", (object?)map.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@columns", map.Columns);
        cmd.Parameters.AddWithValue("@rows", map.Rows);
        cmd.Parameters.AddWithValue("@created_date", map.CreatedDate);
        cmd.Parameters.AddWithValue("@modified_date", map.ModifiedDate);

        map.Id = Convert.ToInt32(cmd.ExecuteScalar());

        return map;
    }

    public Map UpdateMap(Map map)
    {
        map.ModifiedDate = DateTime.Now;

        using var conn = new NpgsqlConnection(ConnectionString);
        conn.Open();

        using var cmd = new NpgsqlCommand(
            @"UPDATE maps
              SET name = @name,
                  description = @description,
                  columns = @columns,
                  rows = @rows,
                  modified_date = @modified_date
              WHERE id = @id;", conn);

        cmd.Parameters.AddWithValue("@id", map.Id);
        cmd.Parameters.AddWithValue("@name", map.Name);
        cmd.Parameters.AddWithValue("@description", (object?)map.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@columns", map.Columns);
        cmd.Parameters.AddWithValue("@rows", map.Rows);
        cmd.Parameters.AddWithValue("@modified_date", map.ModifiedDate);

        cmd.ExecuteNonQuery();

        return map;
    }

    public bool DeleteMap(int id)
    {
        using var conn = new NpgsqlConnection(ConnectionString);
        conn.Open();

        using var cmd = new NpgsqlCommand(
            @"DELETE FROM maps WHERE id = @id;", conn);

        cmd.Parameters.AddWithValue("@id", id);

        return cmd.ExecuteNonQuery() > 0;
    }
}