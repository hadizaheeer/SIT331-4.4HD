using Npgsql;
using robot_controller_api.Models;

namespace robot_controller_api.Persistence;

public class RobotCommandRepository : IRobotCommandDataAccess
{
    private const string ConnectionString = "Host=localhost;Database=sit331;Username=hadizaheer;Password=";

    public List<RobotCommand> GetRobotCommands()
    {
        var commands = new List<RobotCommand>();

        using var conn = new NpgsqlConnection(ConnectionString);
        conn.Open();

        using var cmd = new NpgsqlCommand(
            @"SELECT id, name, description, is_move_command, created_date, modified_date
              FROM robot_commands
              ORDER BY id;", conn);

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
            commands.Add(reader.MapTo<RobotCommand>());

        return commands;
    }

    public List<RobotCommand> GetMoveCommandsOnly()
    {
        return GetRobotCommands()
            .Where(c => c.IsMoveCommand)
            .ToList();
    }

    public RobotCommand? GetRobotCommandById(int id)
    {
        using var conn = new NpgsqlConnection(ConnectionString);
        conn.Open();

        using var cmd = new NpgsqlCommand(
            @"SELECT id, name, description, is_move_command, created_date, modified_date
              FROM robot_commands
              WHERE id = @id;", conn);

        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();

        return reader.Read() ? reader.MapTo<RobotCommand>() : null;
    }

    public RobotCommand InsertRobotCommand(RobotCommand command)
    {
        command.CreatedDate = DateTime.Now;
        command.ModifiedDate = DateTime.Now;

        using var conn = new NpgsqlConnection(ConnectionString);
        conn.Open();

        using var cmd = new NpgsqlCommand(
            @"INSERT INTO robot_commands
              (name, description, is_move_command, created_date, modified_date)
              VALUES (@name, @description, @is_move_command, @created_date, @modified_date)
              RETURNING id;", conn);

        cmd.Parameters.AddWithValue("@name", command.Name);
        cmd.Parameters.AddWithValue("@description", (object?)command.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@is_move_command", command.IsMoveCommand);
        cmd.Parameters.AddWithValue("@created_date", command.CreatedDate);
        cmd.Parameters.AddWithValue("@modified_date", command.ModifiedDate);

        command.Id = Convert.ToInt32(cmd.ExecuteScalar());

        return command;
    }

    public RobotCommand UpdateRobotCommand(RobotCommand command)
    {
        command.ModifiedDate = DateTime.Now;

        using var conn = new NpgsqlConnection(ConnectionString);
        conn.Open();

        using var cmd = new NpgsqlCommand(
            @"UPDATE robot_commands
              SET name = @name,
                  description = @description,
                  is_move_command = @is_move_command,
                  modified_date = @modified_date
              WHERE id = @id;", conn);

        cmd.Parameters.AddWithValue("@id", command.Id);
        cmd.Parameters.AddWithValue("@name", command.Name);
        cmd.Parameters.AddWithValue("@description", (object?)command.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@is_move_command", command.IsMoveCommand);
        cmd.Parameters.AddWithValue("@modified_date", command.ModifiedDate);

        cmd.ExecuteNonQuery();

        return command;
    }

    public bool DeleteRobotCommand(int id)
    {
        using var conn = new NpgsqlConnection(ConnectionString);
        conn.Open();

        using var cmd = new NpgsqlCommand(
            @"DELETE FROM robot_commands WHERE id = @id;", conn);

        cmd.Parameters.AddWithValue("@id", id);

        return cmd.ExecuteNonQuery() > 0;
    }
}