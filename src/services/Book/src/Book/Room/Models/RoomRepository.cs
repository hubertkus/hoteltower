using  Book.Data;
using Microsoft.EntityFrameworkCore;
using Room.Exceptions;

namespace Room.Models;

public class RoomRepository : IRoomRepository
{
    private readonly BookDbContext context;

    public RoomRepository(BookDbContext _context)
    {
        context = _context;
    }
    public List<Room> GetRooms()
    {
        List<Room> Rooms = new List<Room>();

        Rooms.Add(new Room("1", "Pokój 1 osobowy z lodówką"));
        Rooms.Add(new Room("1", "Pokój 1 osobowy z telewizorem"));
        Rooms.Add(new Room("2", "Pokój 2 osobowy z tarasem"));
        Rooms.Add(new Room("2", "Pokój 2 osobowy z mikorfalówką"));
        Rooms.Add(new Room("3", "Pokój 3 osobowy z balkonem"));
        Rooms.Add(new Room("4", "Pokój 4 osobowy z widokiem na morze"));

        return Rooms;
    }
    public async Task<Guid> GetRoomIdByName(string name)
    {
        var room = await context.Rooms.FirstOrDefaultAsync(r => r.Name == name);
        if (room == null)
            throw new InvalidRoomNameException(name);
        return room.Id;
    }
}