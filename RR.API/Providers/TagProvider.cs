using RR.API.Data;
using RR.API.DTOs;
using RR.API.Models;

namespace RR.API.Providers
{
    public class TagProvider
    {
        private readonly ApplicationDbContext _db;

        public TagProvider(ApplicationDbContext db)
        {
            _db = db;
        }

        public List<object> GetTags()
        {
            return _db.Tags
                .Select(tag => (object)new { tag.TagId, tag.TagName })
                .ToList();
        }

        public object? GetTag(int id)
        {
            var tag = _db.Tags.Find(id);
            return tag == null ? null : new { tag.TagId, tag.TagName };
        }

        public Tag CreateTag(CreateTagDTO model)
        {
            var tag = new Tag
            {
                TagName = model.TagName
            };

            _db.Tags.Add(tag);
            _db.SaveChanges();
            return tag;
        }

        public Tag? UpdateTag(int id, CreateTagDTO model)
        {
            var tag = _db.Tags.Find(id);
            if (tag == null)
            {
                return null;
            }

            if (!string.IsNullOrEmpty(model.TagName))
            {
                tag.TagName = model.TagName;
            }

            _db.Tags.Update(tag);
            _db.SaveChanges();
            return tag;
        }

        public Tag? DeleteTag(int id)
        {
            var tag = _db.Tags.Find(id);
            if (tag == null)
            {
                return null;
            }

            _db.Tags.Remove(tag);
            _db.SaveChanges();
            return tag;
        }
    }
}
