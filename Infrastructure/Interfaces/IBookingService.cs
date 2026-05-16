using Domain.DTOs;
using Domain.Models;

namespace Infrastructure.Interfaces;

public interface IBookingService
{
    public Task<List<Booking>> GetCompanyBookingsAsync(int companyId);

    public Task<bool> CreateBookingAsync(CreateBookingDto bookingDto);

    public Task<bool> UpdateBookingStatusAsync(int id, string status);

    public Task<List<Booking>> GetBookingsByDateAsync(DateTime date);

    public Task<BookingStatisticsDto?> GetBookingStatisticsAsync();


}
