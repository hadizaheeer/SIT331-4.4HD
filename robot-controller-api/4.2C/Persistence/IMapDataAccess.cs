using robot_controller_api.Models;

namespace robot_controller_api.Persistence;

public interface IMapDataAccess
{
    List<Map> GetMaps();
    List<Map> GetSquareMaps();
    Map? GetMapById(int id);
    Map InsertMap(Map map);
    Map? UpdateMap(Map map);
    bool DeleteMap(int id);
}