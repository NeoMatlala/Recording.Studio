using RR.API.Data;
using RR.API.Models;

namespace RR.API.Providers
{
    public class SlotProvider
    {
        private readonly ApplicationDbContext _db;

        public SlotProvider(ApplicationDbContext db)
        {
            _db = db;
        }

        public List<Slot> GetSlots()
        {
            return _db.Slots.OrderBy(slot => slot.Name).ToList();
        }

        public Slot? GetSlot(int id)
        {
            return _db.Slots.Find(id);
        }

        public List<Slot> CreateSlot(Slot model)
        {
            var slot = new Slot
            {
                Name = model.Name,
                Time = model.Time,
                Price = model.Price
            };

            _db.Slots.Add(slot);
            _db.SaveChanges();
            return _db.Slots.ToList();
        }

        public Slot? UpdateSlot(int id, Slot model)
        {
            var slot = _db.Slots.Find(id);
            if (slot == null)
            {
                return null;
            }

            slot.Name = model.Name;
            slot.Time = model.Time;
            slot.Price = model.Price;
            _db.SaveChanges();
            return slot;
        }

        public List<Slot>? DeleteSlot(int id)
        {
            var slot = _db.Slots.Find(id);
            if (slot == null)
            {
                return null;
            }

            _db.Slots.Remove(slot);
            _db.SaveChanges();
            return _db.Slots.ToList();
        }
    }
}
