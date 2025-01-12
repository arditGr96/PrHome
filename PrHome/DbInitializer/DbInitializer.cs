using Microsoft.AspNetCore.Identity;
using PrHome.Data;
using PrHome.Helpers;
using PrHome.Models;

namespace PrHome.DbInitializer
{
    public class DbInitializer : IDbInitializer
    {

        private readonly PrHomeDbContext _con;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<Users> _userManager;

        public DbInitializer(
            UserManager<Users> userManager,
            RoleManager<IdentityRole> roleManager,
            PrHomeDbContext con)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _con = con;
        }


        public void Initialize()
        {
            _con.Database.EnsureCreated();
            if (_con.Roles.Any(r => r.Name == Sd.RoleAdmin))
            {
                return;
            }

            _roleManager.CreateAsync(new IdentityRole(Sd.RoleAdmin)).GetAwaiter().GetResult();
            _roleManager.CreateAsync(new IdentityRole(Sd.RoleEmployer)).GetAwaiter().GetResult();

            _userManager.CreateAsync(new Users
            {
                UserName = "v@b.co",
                Email = "v@b.co",
                FirstName = "Vrullim",
                LastName = "Buja",
                PhoneNumber = "049111111",
                IsActive = true
            }, "Test123!").GetAwaiter().GetResult();
        }
    }
}