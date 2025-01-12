using Microsoft.AspNetCore.Identity;

namespace PrHome.Models
{
    public class Users: IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public bool IsActive {
            get;
            set;
        }
    }
}
