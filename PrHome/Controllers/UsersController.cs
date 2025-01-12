using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrHome.Data;
using PrHome.Models;

namespace PrHome.Controllers
{
    [Authorize]
    public class UsersController : Controller
    {

        private readonly PrHomeDbContext _con;

        public UsersController( PrHomeDbContext con)
        {
            _con = con;
        }

        public async Task<IActionResult> UserList()
        {
            var user = await _con.Users
                .Where(x => x.IsActive)
                .Select(u => new Users
                {
                    Id=u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    UserName = u.UserName,
                    Email = u.Email,
                    PhoneNumber = u.PhoneNumber,
                    IsActive = u.IsActive
                })
                .ToListAsync();

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser([FromBody] DeleteUserRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request?.UserId))
                {
                    return Json(new { success = false, message = "Invalid user ID." });
                }

                var userEntity = await _con.Users.FindAsync(request.UserId);
                if (userEntity != null)
                {
                    userEntity.IsActive = false;
                    await _con.SaveChangesAsync();
                    return Json(new { success = true });
                }
                return Json(new { success = false, message = "User not found." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


    }
    public class DeleteUserRequest
    {
        public string UserId { get; set; }
    }
}
