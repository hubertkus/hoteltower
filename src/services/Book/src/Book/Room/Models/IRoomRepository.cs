
namespace Room.Models;

public interface IRoomRepository
{
    List<Room> GetRooms();
    Task<Guid> GetRoomIdByName(string name);
}