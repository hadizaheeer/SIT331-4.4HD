using robot_controller_api.Models;

namespace robot_controller_api.Persistence;

public class MapEF : IMapDataAccess
{
    private readonly RobotContext _context;

    public MapEF(RobotContext context)
    {
        _context = context;
    }

    public List<Map> GetMaps()
    {
        return _context.Maps.ToList();
    }

    public List<Map> GetSquareMaps()
    {
        return _context.Maps
            .Where(map => map.Columns == map.Rows)
            .ToList();
    }

    public Map? GetMapById(int id)
    {
        return _context.Maps.FirstOrDefault(map => map.Id == id);
    }

    public Map InsertMap(Map map)
    {
        map.CreatedDate = DateTime.Now;
        map.ModifiedDate = DateTime.Now;

        _context.Maps.Add(map);
        _context.SaveChanges();

        return map;
    }

    public Map UpdateMap(Map map)
    {
        var existing = _context.Maps.FirstOrDefault(m => m.Id == map.Id);

        if (existing == null)
            return map;

        existing.Name = map.Name;
        existing.Description = map.Description;
        existing.Columns = map.Columns;
        existing.Rows = map.Rows;
        existing.ModifiedDate = DateTime.Now;

        _context.SaveChanges();

        return existing;
    }

    public bool DeleteMap(int id)
    {
        var existing = _context.Maps.FirstOrDefault(map => map.Id == id);

        if (existing == null)
            return false;

        _context.Maps.Remove(existing);
        _context.SaveChanges();

        return true;
    }
}