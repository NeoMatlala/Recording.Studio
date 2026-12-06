using Microsoft.EntityFrameworkCore;
using RR.API.Data;
using RR.API.DTOs;
using RR.API.Models;

namespace RR.API.Providers
{
    public class PaymentProvider
    {
        private readonly ApplicationDbContext _db;

        public PaymentProvider(ApplicationDbContext db)
        {
            _db = db;
        }

        public List<PaymentDTO> GetPayments()
        {
            return _db.Payments
                .Include(payment => payment.User)
                .Include(payment => payment.PaymentSlots)
                    .ThenInclude(paymentSlot => paymentSlot.Slot)
                .Select(payment => new PaymentDTO
                {
                    PaymentId = payment.PaymentId,
                    UserName = payment.User.UserName,
                    Amount = payment.Amount,
                    Date = payment.Date,
                    PaymentSlots = payment.PaymentSlots.Select(paymentSlot => new PaymentSlotDTO
                    {
                        SlotId = paymentSlot.Slot.SlotId
                    }).ToList()
                })
                .ToList();
        }

        public PaymentDTO? GetPayment(int id)
        {
            var payment = _db.Payments
                .Include(item => item.User)
                .Include(item => item.PaymentSlots)
                .FirstOrDefault(item => item.PaymentId == id);

            if (payment == null)
            {
                return null;
            }

            return new PaymentDTO
            {
                PaymentId = payment.PaymentId,
                UserName = payment.User.UserName,
                Amount = payment.Amount,
                Date = payment.Date,
                PaymentSlots = payment.PaymentSlots.Select(paymentSlot => new PaymentSlotDTO
                {
                    SlotId = paymentSlot.SlotId
                }).ToList()
            };
        }

        public Payment CreatePayment(PaymentWithSlot model)
        {
            var payment = new Payment
            {
                PaymentId = model.PaymentId,
                UserId = model.UserId,
                Amount = model.Amount,
                Date = model.Date
            };

            _db.Payments.Add(payment);
            _db.SaveChanges();

            foreach (var slotId in model.SlotIds)
            {
                _db.PaymentSlots.Add(new PaymentSlot
                {
                    PaymentId = payment.PaymentId,
                    SlotId = slotId
                });
            }

            _db.SaveChanges();
            return payment;
        }
    }
}
