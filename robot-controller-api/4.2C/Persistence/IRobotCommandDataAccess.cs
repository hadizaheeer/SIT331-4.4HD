using robot_controller_api.Models;

namespace robot_controller_api.Persistence;

public interface IRobotCommandDataAccess
{
    List<RobotCommand> GetRobotCommands();
    List<RobotCommand> GetMoveCommandsOnly();
    RobotCommand? GetRobotCommandById(int id);
    RobotCommand InsertRobotCommand(RobotCommand robotCommand);
    RobotCommand? UpdateRobotCommand(RobotCommand robotCommand);
    bool DeleteRobotCommand(int id);
}