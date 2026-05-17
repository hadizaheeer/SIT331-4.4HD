using Microsoft.AspNetCore.Mvc;
using Npgsql;
using robot_controller_api.Models;
using robot_controller_api.Persistence;

namespace robot_controller_api.Controllers;

[ApiController]
[Route("api/robot-commands")]
public class RobotCommandsController : ControllerBase
{
    private readonly IRobotCommandDataAccess _robotCommandDataAccess;

    public RobotCommandsController(IRobotCommandDataAccess robotCommandDataAccess)
    {
        _robotCommandDataAccess = robotCommandDataAccess;
    }

    [HttpGet]
    public IActionResult GetRobotCommands()
    {
        return Ok(_robotCommandDataAccess.GetRobotCommands());
    }

    [HttpGet("move")]
    public IActionResult GetMoveCommandsOnly()
    {
        return Ok(_robotCommandDataAccess.GetMoveCommandsOnly());
    }

    [HttpGet("{id}", Name = "GetRobotCommand")]
    public IActionResult GetRobotCommand(int id)
    {
        var robotCommand = _robotCommandDataAccess.GetRobotCommandById(id);

        if (robotCommand == null)
            return NotFound();

        return Ok(robotCommand);
    }

    [HttpPost]
    public IActionResult AddRobotCommand(RobotCommand newRobotCommand)
    {
        if (newRobotCommand == null || string.IsNullOrWhiteSpace(newRobotCommand.Name))
            return BadRequest();

        try
        {
            var created = _robotCommandDataAccess.InsertRobotCommand(newRobotCommand);
            return CreatedAtRoute("GetRobotCommand", new { id = created.Id }, created);
        }
        catch (PostgresException ex) when (ex.SqlState == "23505")
        {
            return Conflict();
        }
    }

    [HttpPut("{id}")]
    public IActionResult UpdateRobotCommand(int id, RobotCommand updatedRobotCommand)
    {
        if (updatedRobotCommand == null || id != updatedRobotCommand.Id || string.IsNullOrWhiteSpace(updatedRobotCommand.Name))
            return BadRequest();

        try
        {
            var result = _robotCommandDataAccess.UpdateRobotCommand(updatedRobotCommand);

            if (result == null)
                return NotFound();

            return NoContent();
        }
        catch (PostgresException ex) when (ex.SqlState == "23505")
        {
            return Conflict();
        }
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteRobotCommand(int id)
    {
        var deleted = _robotCommandDataAccess.DeleteRobotCommand(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}