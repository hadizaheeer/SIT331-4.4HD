using Microsoft.AspNetCore.Mvc;
using Npgsql;
using robot_controller_api.Models;
using robot_controller_api.Persistence;

namespace robot_controller_api.Controllers;

[ApiController]
[Route("api/maps")]
public class MapsController : ControllerBase
{
    private readonly IMapDataAccess _mapDataAccess;

    public MapsController(IMapDataAccess mapDataAccess)
    {
        _mapDataAccess = mapDataAccess;
    }

    [HttpGet]
    public IActionResult GetMaps()
    {
        return Ok(_mapDataAccess.GetMaps());
    }

    [HttpGet("square")]
    public IActionResult GetSquareMaps()
    {
        return Ok(_mapDataAccess.GetSquareMaps());
    }

    [HttpGet("{id}", Name = "GetMap")]
    public IActionResult GetMap(int id)
    {
        var map = _mapDataAccess.GetMapById(id);

        if (map == null)
            return NotFound();

        return Ok(map);
    }

    [HttpPost]
    public IActionResult AddMap(Map newMap)
    {
        if (!IsValidMap(newMap))
            return BadRequest();

        try
        {
            var created = _mapDataAccess.InsertMap(newMap);
            return CreatedAtRoute("GetMap", new { id = created.Id }, created);
        }
        catch (PostgresException ex) when (ex.SqlState == "23505")
        {
            return Conflict();
        }
    }

    [HttpPut("{id}")]
    public IActionResult UpdateMap(int id, Map updatedMap)
    {
        if (!IsValidMap(updatedMap) || id != updatedMap.Id)
            return BadRequest();

        try
        {
            var result = _mapDataAccess.UpdateMap(updatedMap);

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
    public IActionResult DeleteMap(int id)
    {
        var deleted = _mapDataAccess.DeleteMap(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }

    private static bool IsValidMap(Map? map)
    {
        if (map == null)
            return false;

        if (string.IsNullOrWhiteSpace(map.Name))
            return false;

        if (map.Columns <= 0 || map.Rows <= 0)
            return false;

        return true;
    }
}