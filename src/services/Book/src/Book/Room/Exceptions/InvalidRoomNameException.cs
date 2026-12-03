
using BuildingBlocks.Exception;

namespace Room.Exceptions;

public class InvalidRoomNameException : BadRequestException
{
    public InvalidRoomNameException(string name) : base($"Room with name '{name}' not found.")
    { }
}