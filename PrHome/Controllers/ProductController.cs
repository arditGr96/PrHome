using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using PrHome.Data;
using PrHome.Models;

namespace PrHome.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly PrHomeDbContext _con;
        public ProductController(PrHomeDbContext con)
        {
            _con = con;
        }
        public async Task<IActionResult> GetProduct(int objectId)
        {

            TempData["CurrentObjectId"] = objectId;

            var getProduct = await _con.Product.ToListAsync();

            return View(getProduct);
        }

        public async Task<IActionResult> Create()
        {
            var ent = new Product();
            return await Task.FromResult(View(ent));
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                await _con.AddAsync
                    (product);
                await _con.SaveChangesAsync();
                return RedirectToAction("GetProduct", "Product");
            }
            return View();
        }



        [HttpPost]
        public async Task<IActionResult> Edit(int id, string bloku, int kati, string nrBaneses, float siperfaqja)
        {
            // Retrieve the product from the database
            var product = await _con.Product.FirstOrDefaultAsync(x => x.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            // Update product properties
            product.Bloku = bloku;
            product.Kati = kati;
            product.NrBaneses = nrBaneses;
            product.Siperfaqja = siperfaqja;
            // Uncomment the following if you decide to use them in the future
            // product.HasParking = hasParking;
            // product.HasElevator = hasElevator;

            // Update the product in the database
            _con.Product.Update(product);
            await _con.SaveChangesAsync();

            return Ok(product);
        }



        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _con.Product.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            _con.Product.Remove(product);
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

                        var blloku = currentRow.GetCell(0)?.ToString();
                        var katiCell = currentRow.GetCell(1);
                        var nrBaneses = (currentRow.GetCell(2)?.ToString()) ?? string.Empty;
                        var siperfaqjaCell = currentRow.GetCell(3);
                        
                        int kati = katiCell != null && katiCell.CellType == CellType.Numeric
                            ? (int)katiCell.NumericCellValue : 0;
                        double siperfaqja = siperfaqjaCell != null && siperfaqjaCell.CellType == CellType.Numeric
                            ? siperfaqjaCell.NumericCellValue : 0;
                        if (!string.IsNullOrEmpty(blloku))
                        {
                            var clientName = _con.Product.FirstOrDefault(x => x.NrBaneses == nrBaneses);
                            if (clientName == null)
                            {
                                var product = new Product()
                                {
                                    Bloku = blloku,
                                    Kati = kati,
                                    NrBaneses = nrBaneses,
                                    Siperfaqja = (float)siperfaqja
                                };
                                _con.Product.Add(product);
                                _con.SaveChanges();
                            }
                        }
                    }
                }
            }

            return RedirectToAction("GetProduct");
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
            string[] headers = { "Blloku", "Kati", "Nr. Baneses", "Siperfaqja" };

            for (int i = 0; i < headers.Length; i++)
            {
                ICell cell = headerRow.CreateCell(i);
                cell.SetCellValue(headers[i]);
                cell.CellStyle = headerStyle;
            }

            for (int i = 0; i < headers.Length; i++)
            {
                sheet.SetColumnWidth(i, 3840); 
            }

            sheet.SetMargin(MarginType.LeftMargin, 0.97); 
            sheet.SetMargin(MarginType.RightMargin, 0.97); 
            sheet.SetMargin(MarginType.TopMargin, 0.97);   
            sheet.SetMargin(MarginType.BottomMargin, 0.97); 

            using (var stream = new MemoryStream())
            {
                workbook.Write(stream);
                var content = stream.ToArray();
                return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Banoret.xlsx");
            }
        }



    }
}
