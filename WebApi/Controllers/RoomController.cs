using Domain.DTOs;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;



[ApiController]
[Route("api/rooms")]

public class RoomController(IRoomService roomService) 
{


    [HttpPost]

    public async Task<bool> AddRoomAsync(RoomDto roomDto)
    {
        return await roomService.AddRoomAsync(roomDto);
    }

    [HttpDelete("{id:int}")]

    public async Task<bool> DeleteRoomAsync(int id)
    {
        return await roomService.DeleteRoomAsync(id);
    }

    [HttpGet("{id:int}")]

    public async Task<RoomDto?> GetRoomByIdAsync(int id)
    {
        return await roomService.GetRoomByIdAsync(id);
    }

    [HttpGet]

    public async Task<List<RoomDto>> GetRoomsAsync()
    {
        return await roomService.GetRoomsAsync();
    }

    [HttpPut("{id:int}")]
    public async Task<bool> UpdateRoomAsync(int id, RoomDto roomDto)
    {
        return await roomService.UpdateRoomAsync(id , roomDto);
    }

}
