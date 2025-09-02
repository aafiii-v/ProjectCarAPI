using Microsoft.EntityFrameworkCore;
using ProjectCarAPI.Model;
using ProjectCarAPI.Model.DB;
using ProjectCarAPI.Model.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectCarAPI.Services
{
    public class BookingService
    {
        private readonly ApplicationContext _context;

        public BookingService(ApplicationContext context)
        {
            _context = context;
        }

        // ======================================
        // PRIVATE METHOD: UPDATE BOOKING & CAR
        // ======================================
        private async Task UpdateEndedBookingsAsync()
        {
            var today = DateTime.Today;

            // Ambil semua booking yang sudah berakhir tapi masih status "Booked"
            var endedBookings = await _context.Bookings
                .Include(b => b.Car)
                .Where(b => b.EndDate < today && b.Status == "Booked")
                .ToListAsync();

            foreach (var booking in endedBookings)
            {
                booking.Status = "Completed";          // ubah status booking
                if (booking.Car != null)
                {
                    booking.Car.IsAvailable = true;    // kembalikan mobil menjadi tersedia
                }
            }

            if (endedBookings.Any())
            {
                await _context.SaveChangesAsync();
            }
        }

        // ======================================
        // CREATE BOOKING
        // ======================================
        public async Task<BookingDTO> CreateBookingAsync(BookingRequestDTO request)
        {
            try
            {
                // Parse Ids
                if (!int.TryParse(request.UserId, out int userId))
                    throw new Exception("Invalid UserId");

                if (!int.TryParse(request.CarId, out int carId))
                    throw new Exception("Invalid CarId");

                // Parse dates
                if (!DateTime.TryParse(request.StartDate, out DateTime startDate))
                    throw new Exception("Invalid StartDate");

                if (!DateTime.TryParse(request.EndDate, out DateTime endDate))
                    throw new Exception("Invalid EndDate");

                if (endDate <= startDate)
                    throw new Exception("EndDate must be after StartDate");

                // Ambil user & car
                var user = await _context.Users.FindAsync(userId);
                if (user == null) throw new Exception("User not found");

                var car = await _context.Cars.Include(c => c.Bookings).FirstOrDefaultAsync(c => c.Id == carId);
                if (car == null) throw new Exception("Car not found");

                // Cek availability
                bool isAvailable = !car.Bookings.Any(b =>
                    b.Status != "Cancelled" &&
                    ((startDate >= b.StartDate && startDate < b.EndDate) ||
                     (endDate > b.StartDate && endDate <= b.EndDate) ||
                     (startDate <= b.StartDate && endDate >= b.EndDate))
                );

                if (!isAvailable || !car.IsAvailable)
                    throw new Exception("Car is not available for the selected dates");

                // Hitung total price
                var days = (endDate - startDate).Days;
                if (days <= 0) throw new Exception("Invalid booking duration");

                decimal totalPrice = days * car.RentalPricePerDay;

                // Buat booking
                var booking = new Booking
                {
                    UserId = userId,
                    CarId = carId,
                    StartDate = startDate,
                    EndDate = endDate,
                    TotalPrice = totalPrice,
                    Status = "Booked"
                };

                car.IsAvailable = false; // kunci mobil
                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();

                return new BookingDTO
                {
                    Id = booking.Id.ToString(),
                    UserId = booking.UserId.ToString(),
                    CarId = booking.CarId.ToString(),
                    StartDate = booking.StartDate.ToString("yyyy-MM-dd"),
                    EndDate = booking.EndDate.ToString("yyyy-MM-dd"),
                    TotalPrice = string.Format("Rp {0:N0}", booking.TotalPrice),
                    Status = booking.Status
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"CreateBooking failed: {ex.Message}");
            }
        }

        // ======================================
        // GET ALL BOOKINGS (ADMIN)
        // ======================================
        public async Task<List<BookingDTO>> GetAllBookingsAsync()
        {
            try
            {
                await UpdateEndedBookingsAsync(); // update otomatis sebelum fetch

                var bookings = await _context.Bookings.Include(b => b.User).Include(b => b.Car).ToListAsync();
                return bookings.Select(b => new BookingDTO
                {
                    Id = b.Id.ToString(),
                    UserId = b.UserId.ToString(),
                    CarId = b.CarId.ToString(),
                    UserName = b.User?.Name,
                    CarName = b.Car?.Name,
                    CarType = b.Car?.Type,
                    CarBrand = b.Car?.Brand,
                    CarImageUrl = b.Car?.ImageUrl,
                    StartDate = b.StartDate.ToString("yyyy-MM-dd"),
                    EndDate = b.EndDate.ToString("yyyy-MM-dd"),
                    TotalPrice = string.Format("Rp {0:N0}", b.TotalPrice),
                    Status = b.Status
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"GetAllBookings failed: {ex.Message}");
            }
        }

        // ======================================
        // GET BOOKINGS BY USER
        // ======================================
        public async Task<List<BookingDTO>> GetBookingsByUser(int userId)
        {
            try
            {
                await UpdateEndedBookingsAsync(); // update otomatis sebelum fetch

                var bookings = await _context.Bookings
                    .Where(b => b.UserId == userId)
                    .Include(b => b.Car)
                    .Include(b => b.User)
                    .ToListAsync();

                return bookings.Select(b => new BookingDTO
                {
                    Id = b.Id.ToString(),
                    UserId = b.UserId.ToString(),
                    CarId = b.CarId.ToString(),
                    UserName = b.User?.Name,
                    CarName = b.Car?.Name,
                    CarType = b.Car?.Type,
                    CarBrand = b.Car?.Brand,
                    CarImageUrl = b.Car?.ImageUrl,
                    StartDate = b.StartDate.ToString("yyyy-MM-dd"),
                    EndDate = b.EndDate.ToString("yyyy-MM-dd"),
                    TotalPrice = string.Format("Rp {0:N0}", b.TotalPrice),
                    Status = b.Status
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"GetBookingsByUser failed: {ex.Message}");
            }
        }

        // ======================================
        // UPDATE BOOKING STATUS
        // ======================================
        public async Task<BookingDTO> UpdateBooking(int bookingId, string status)
        {
            try
            {
                var booking = await _context.Bookings.FindAsync(bookingId);
                if (booking == null) throw new Exception("Booking not found");

                booking.Status = status;

                // Jika status diubah menjadi Cancelled atau Completed, kembalikan mobil tersedia
                if ((status == "Cancelled" || status == "Completed") && booking.CarId != 0)
                {
                    var car = await _context.Cars.FindAsync(booking.CarId);
                    if (car != null)
                        car.IsAvailable = true;
                }

                await _context.SaveChangesAsync();

                return new BookingDTO
                {
                    Id = booking.Id.ToString(),
                    UserId = booking.UserId.ToString(),
                    CarId = booking.CarId.ToString(),
                    StartDate = booking.StartDate.ToString("yyyy-MM-dd"),
                    EndDate = booking.EndDate.ToString("yyyy-MM-dd"),
                    TotalPrice = string.Format("Rp {0:N0}", booking.TotalPrice),
                    Status = booking.Status
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"UpdateBookingStatus failed: {ex.Message}");
            }
        }

        // ======================================
        // DELETE BOOKING
        // ======================================
        public async Task<bool> DeleteBookingAsync(int bookingId)
        {
            try
            {
                var booking = await _context.Bookings.FindAsync(bookingId);
                if (booking == null) throw new Exception("Booking not found");

                // kembalikan mobil jika booking dihapus
                if (booking.CarId != 0)
                {
                    var car = await _context.Cars.FindAsync(booking.CarId);
                    if (car != null)
                        car.IsAvailable = true;
                }

                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"DeleteBooking failed: {ex.Message}");
            }
        }
    }
}