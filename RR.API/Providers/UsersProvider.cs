using Microsoft.AspNetCore.Identity;

namespace RR.API.Providers
{
    public class UsersProvider
    {
        private readonly UserManager<IdentityUser> _userManager;

        public UsersProvider(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        public List<object> GetAllUsers()
        {
            return _userManager.Users
                .Select(user => (object)new
                {
                    Id = user.Id,
                    Email = user.Email
                })
                .ToList();
        }
    }
}
