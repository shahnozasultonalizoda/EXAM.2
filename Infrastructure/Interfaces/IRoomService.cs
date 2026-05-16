using Domain.DTOs;

namespace Infrastructure.Interfaces;

public interface IRoomService
{
    public Task<List<RoomDto>> GetRoomsAsync();
    public Task<bool> AddRoomAsync(RoomDto roomDto);
    public Task<bool> UpdateRoomAsync(int id , RoomDto roomDto);
    public Task<RoomDto?> GetRoomByIdAsync(int id);
    public Task<bool> DeleteRoomAsync(int id);
}
