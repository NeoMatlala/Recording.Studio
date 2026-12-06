using Microsoft.EntityFrameworkCore;
using RR.API.Data;
using RR.API.DTOs;
using RR.API.Models;

namespace RR.API.Providers
{
    public class BookingProvider
    {
        private readonly ApplicationDbContext _db;

        public BookingProvider(ApplicationDbContext db)
        {
            _db = db;
        }

        public List<BookingDTO> GetBookings()
        {
            return _db.Bookings
                .Include(booking => booking.User)
                .Include(booking => booking.BookingSlots)
                    .ThenInclude(bookingSlot => bookingSlot.Slot)
                .Select(booking => new BookingDTO
                {
                    BookingId = booking.BookingId,
                    UserId = booking.UserId,
                    UserName = booking.User.UserName,
                    Artist = booking.Artist,
                    Date = booking.Date,
                    PhoneNumber = booking.PhoneNumber,
                    Price = booking.Price,
                    BookingSlots = booking.BookingSlots.Select(bookingSlot => new BookingSlotDTO
                    {
                        SlotId = bookingSlot.Slot.SlotId
                    }).ToList()
                })
                .ToList();
        }

        public BookingDTO? GetBooking(int id)
        {
            var booking = _db.Bookings
                .Include(item => item.User)
                .Include(item => item.BookingSlots)
                    .ThenInclude(bookingSlot => bookingSlot.Slot)
                .FirstOrDefault(item => item.BookingId == id);

            if (booking == null)
            {
                return null;
            }

            return new BookingDTO
            {
                BookingId = booking.BookingId,
                UserId = booking.UserId,
                UserName = booking.User.UserName,
                Artist = booking.Artist,
                Date = booking.Date,
                PhoneNumber = booking.PhoneNumber,
                Price = booking.Price,
                BookingSlots = booking.BookingSlots.Select(bookingSlot => new BookingSlotDTO
                {
                    SlotId = bookingSlot.SlotId
                }).ToList()
            };
        }

        public Booking? UpdateBooking(int id, BookingWithSlotsModel model)
        {
            var booking = _db.Bookings
                .Include(item => item.User)
                .Include(item => item.BookingSlots)
                    .ThenInclude(bookingSlot => bookingSlot.Slot)
                .FirstOrDefault(item => item.BookingId == id);

            if (booking == null)
            {
                return null;
            }

            booking.UserId = model.UserId;
            booking.Artist = model.Artist;
            booking.Date = model.Date;
            booking.PhoneNumber = model.PhoneNumber;
            booking.Price = model.Price;

            _db.Bookings.Update(booking);
            _db.SaveChanges();
            booking.BookingSlots.Clear();

            foreach (var slotId in model.SlotIds)
            {
                _db.BookingSlots.Add(new BookingSlot
                {
                    BookingId = booking.BookingId,
                    SlotId = slotId
                });
            }

            _db.SaveChanges();
            return booking;
        }

        public List<BookingDTO> GetBookingsForUser(string userId)
        {
            return _db.Bookings
                .Include(booking => booking.BookingSlots)
                    .ThenInclude(bookingSlot => bookingSlot.Slot)
                .Where(booking => booking.UserId == userId)
                .Select(booking => new BookingDTO
                {
                    BookingId = booking.BookingId,
                    Artist = booking.Artist,
                    Date = booking.Date,
                    PhoneNumber = booking.PhoneNumber,
                    Price = booking.Price,
                    BookingSlots = booking.BookingSlots.Select(bookingSlot => new BookingSlotDTO
                    {
                        SlotId = bookingSlot.SlotId
                    }).ToList()
                })
                .ToList();
        }

        public Booking? DeleteBooking(int id)
        {
            var booking = _db.Bookings.Find(id);

            if (booking == null)
            {
                return null;
            }

            _db.Remove(booking);
            _db.SaveChanges();
            return booking;
        }

        public Booking CreateBooking(BookingWithSlotsModel model)
        {
            using var transaction = _db.Database.BeginTransaction();
            var booking = new Booking
            {
                UserId = model.UserId,
                Artist = model.Artist,
                Date = model.Date,
                PhoneNumber = model.PhoneNumber,
                Price = model.Price
            };

            _db.Bookings.Add(booking);
            _db.SaveChanges();

            foreach (var slotId in model.SlotIds)
            {
                _db.BookingSlots.Add(new BookingSlot
                {
                    BookingId = booking.BookingId,
                    SlotId = slotId
                });
            }

            _db.SaveChanges();
            transaction.Commit();
            return booking;
        }
    }
}
