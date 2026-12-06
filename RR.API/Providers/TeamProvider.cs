using Microsoft.AspNetCore.Http;
using RR.API.Data;
using RR.API.Models;

namespace RR.API.Providers
{
    public class TeamProvider
    {
        private readonly ApplicationDbContext _db;

        public TeamProvider(ApplicationDbContext db)
        {
            _db = db;
        }

        public Team CreateTeamMember(Team model, IFormFile image)
        {
            using var stream = new MemoryStream();
            image.CopyTo(stream);

            var member = new Team
            {
                Name = model.Name,
                Surname = model.Surname,
                Title = model.Title,
                Bio = model.Bio,
                Image = stream.ToArray()
            };

            _db.Team.Add(member);
            _db.SaveChanges();
            return member;
        }

        public List<Team> GetTeamMembers()
        {
            return _db.Team.ToList();
        }

        public Team? GetTeamMember(int id)
        {
            return _db.Team.Find(id);
        }

        public Team? UpdateTeamMember(int id, Team model, IFormFile? image)
        {
            var member = _db.Team.Find(id);
            if (member == null)
            {
                return null;
            }

            if (!string.IsNullOrEmpty(model.Name))
            {
                member.Name = model.Name;
            }

            if (!string.IsNullOrEmpty(model.Surname))
            {
                member.Surname = model.Surname;
            }

            if (!string.IsNullOrEmpty(model.Title))
            {
                member.Title = model.Title;
            }

            if (!string.IsNullOrEmpty(model.Bio))
            {
                member.Bio = model.Bio;
            }

            if (image != null)
            {
                using var stream = new MemoryStream();
                image.CopyTo(stream);
                member.Image = stream.ToArray();
            }

            _db.Team.Update(member);
            _db.SaveChanges();
            return member;
        }

        public bool DeleteTeamMember(int id)
        {
            var member = _db.Team.Find(id);
            if (member == null)
            {
                return false;
            }

            _db.Team.Remove(member);
            _db.SaveChanges();
            return true;
        }
    }
}
