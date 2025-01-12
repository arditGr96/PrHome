using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrHome.Data;
using PrHome.Models;

namespace PrHome.Controllers
{
    [Authorize]
    public class PaymentController : Controller
    {


        private readonly PrHomeDbContext _con;

        public PaymentController(PrHomeDbContext con)
        {
            _con = con;
        }

        public async Task<IActionResult> GetPayment()
        {
            var getPayment = _con.Payments.ToList();

            return View(getPayment);
        }

        public async Task<IActionResult> Create(Payment payment)
        {
            if (ModelState.IsValid)
            {
                await _con.AddAsync(payment);
                await _con.SaveChangesAsync();
                return RedirectToAction("GetPayment", "Payment");
            }
            return View();
        }



        [HttpPost]
        public async Task<IActionResult> Edit(int id, string kategoria, string meterKatror, float shuma)
        {
            // Retrieve the payment from the database
            var payment = await _con.Payments.FirstOrDefaultAsync(x => x.Id == id);

            if (payment == null)
            {
                return NotFound();
            }

            // Update the payment fields
            payment.Kategoria = kategoria;
            payment.MetraKatror = meterKatror;
            payment.Shuma = shuma;

            // Save changes to the database
            _con.Payments.Update(payment);
            await _con.SaveChangesAsync();

            return Ok(payment);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var payment = await _con.Payments.FindAsync(id);

            if (payment == null)
            {
                return NotFound();
            }

            _con.Payments.Remove(payment);
            await _con.SaveChangesAsync();

            return Ok();
        }



    }
}
