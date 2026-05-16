using Domain.DTOs;
using Domain.Models;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;


[ApiController]
[Route("api/booking")]

public class BookingController(IBookingService bookingService) 
{
    [HttpPost]
    public async Task<bool> CreateBookingAsync(CreateBookingDto bookingDto)
    {
        return await bookingService.CreateBookingAsync(bookingDto);
    }

    [HttpGet("{date}")]

    public async Task<List<Booking>> GetBookingsByDateAsync(DateTime date)
    {
        return await bookingService.GetBookingsByDateAsync(date);
    }

    [HttpGet("statistics")]

    public async Task<BookingStatisticsDto> GetBookingStatisticsAsync()
    {
        return await bookingService.GetBookingStatisticsAsync();
    }


    [HttpGet("company/{companyId:int}")]

    public async Task<List<Booking>> GetCompanyBookingsAsync(int companyId)
    {
        return await bookingService.GetCompanyBookingsAsync(companyId);
    }

    [HttpPut("{id:int}/status")]

    public async Task<bool> UpdateBookingStatusAsync(int id, string status)
    {
        return await bookingService.UpdateBookingStatusAsync(id , status);
    }

}
