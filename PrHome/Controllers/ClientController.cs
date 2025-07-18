using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Diagnostics;
using PrHome.Data;
using PrHome.Models;

using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Microsoft.AspNetCore.Authorization;

namespace PrHome.Controllers
{
    [Authorize]
    public class ClientController : Controller
    {
        private readonly PrHomeDbContext _con;
        public ClientController(PrHomeDbContext con) :base()
        {
            _con = con;
        }

        public async Task<IActionResult> GetClient(int objectId)
        {

            TempData["CurrentObjectId"] = objectId;

            var clients =await _con.Clients.ToListAsync();
            return View(clients);
        }

        public async Task<IActionResult> Create(int objectId)
        {

            TempData["CurrentObjectId"] = objectId;

            var ent = new Client();
            return await Task.FromResult(View(ent));
        }


        [HttpPost]
        public async Task<IActionResult> Create(Client client,int objectId)
        {

            TempData["CurrentObjectId"] = objectId;

            if (ModelState.IsValid)
            {
                _con.Add(client);
                await _con.SaveChangesAsync();
                return RedirectToAction("GetClient", "Client");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, string name, string qeramarresi, string number,string email, int objectId)
        {

            TempData["CurrentObjectId"] = objectId;
            // Retrieve the client by its ID
            var client = await _con.Clients.FirstOrDefaultAsync(x => x.Id == id);

            // Check if the client exists
            if (client == null)
            {
                return NotFound();
            }

            // Update other client properties
            client.Pronari = name;         
            client.QeraMarresi = qeramarresi; 
            client.Email = email;
            client.TelNr = number;

            _con.Clients.Update(client);
            await _con.SaveChangesAsync();

            // Return the updated client as a response
            return Ok(client);
        }


        [HttpPost]
        public async Task<IActionResult> Delete(int id, int objectId)
        {

            TempData["CurrentObjectId"] = objectId;

            var client = await _con.Clients.FindAsync(id);

            if (client == null)
            {
                return NotFound();
            }

            _con.Clients.Remove(client);
            await _con.SaveChangesAsync();

            return Ok(); 
        }

        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                using (var stream = new MemoryStream())
                {
                    file.CopyTo(stream);
                    stream.Position = 0;
                    IWorkbook workbook = WorkbookFactory.Create(stream);
                    ISheet worksheet = workbook.GetSheetAt(0);

                    HashSet<string> uniqueClientNames = new HashSet<string>();

                    for (int row = 1; row <= worksheet.LastRowNum; row++)
                    {
                        IRow currentRow = worksheet.GetRow(row);
                        if (currentRow == null) continue;

                        var pronari = currentRow.GetCell(0)?.ToString();
                        var qeramarresi = currentRow.GetCell(1)?.ToString();
                        var numriTelit = (currentRow.GetCell(2)?.ToString()) ?? string.Empty;
                        var email = currentRow.GetCell(3)?.ToString();

                        if (!string.IsNullOrEmpty(pronari))
                        {
                            var clientName = _con.Clients.FirstOrDefault(x => x.Pronari == pronari);
                            if (clientName == null)
                            {
                                var client = new Client
                                {
                                    Pronari = pronari,
                                    QeraMarresi = qeramarresi,
                                    TelNr = numriTelit,
                                    Email = email
                                };
                                _con.Clients.Add(client);
                                _con.SaveChanges();
                            }
                        }
                    }
                }
            }

            return RedirectToAction("GetClient");
        }

        public async Task<IActionResult> DownloadExcel()
        {
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("Clients");

            ICellStyle headerStyle = workbook.CreateCellStyle();
            IFont boldFont = workbook.CreateFont();
            boldFont.IsBold = true;
            headerStyle.SetFont(boldFont);
            headerStyle.Alignment = HorizontalAlignment.Center;
            headerStyle.BorderBottom = BorderStyle.Thin;
            headerStyle.BorderTop = BorderStyle.Thin;
            headerStyle.BorderLeft = BorderStyle.Thin;
            headerStyle.BorderRight = BorderStyle.Thin;

            IRow headerRow = sheet.CreateRow(0);
            string[] headers = { "Pronari", "Qeramarresi", "Tel.", "Email" };

            for (int i = 0; i < headers.Length; i++)
            {
                ICell cell = headerRow.CreateCell(i);
                cell.SetCellValue(headers[i]);
                cell.CellStyle = headerStyle;
            }

            for (int i = 0; i < headers.Length; i++)
            {
                sheet.SetColumnWidth(i, 3840); // Set width for each column
            }

            sheet.SetMargin(MarginType.LeftMargin, 0.97);  // Left margin
            sheet.SetMargin(MarginType.RightMargin, 0.97); // Right margin
            sheet.SetMargin(MarginType.TopMargin, 0.97);   // Top margin
            sheet.SetMargin(MarginType.BottomMargin, 0.97); // Bottom margin

            using (var stream = new MemoryStream())
            {
                workbook.Write(stream);
                var content = stream.ToArray();
                return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Clients.xlsx");
            }
        }



    }
}
