using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ntt_231230902_de02.Models;

namespace ntt_231230902_de02.Controllers
{
    public class NttCatalogsController : Controller
    {
        private readonly NgoThiThanh231230902De02Context _context;

        public NttCatalogsController(NgoThiThanh231230902De02Context context)
        {
            _context = context;
        }

        // GET: NttCatalogs
        public async Task<IActionResult> nttIndex()
        {
            return View(await _context.NttCatalogs.ToListAsync());
        }

        // GET: NttCatalogs/Details/5
        public async Task<IActionResult> nttDetails(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nttCatalog = await _context.NttCatalogs
                .FirstOrDefaultAsync(m => m.NttId == id);
            if (nttCatalog == null)
            {
                return NotFound();
            }

            return View(nttCatalog);
        }

        // GET: NttCatalogs/Create
        public IActionResult nttCreate()
        {
            return View();
        }

        // POST: NttCatalogs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> nttCreate([Bind("NttId,NttCateName,NttCatePrice,NttCateQty,NttPicture,NttCateActive")] NttCatalog nttCatalog)
        {
            if (ModelState.IsValid)
            {
                if (nttCatalog.UploadImage != null && nttCatalog.UploadImage.Length > 0)
                {
                    // Đường dẫn lưu ảnh vào thư mục wwwroot/images
                    var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                    if (!Directory.Exists(uploadFolder))
                        Directory.CreateDirectory(uploadFolder);

                    // Tên file duy nhất
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(nttCatalog.UploadImage.FileName);
                    var filePath = Path.Combine(uploadFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await nttCatalog.UploadImage.CopyToAsync(stream);
                    }

                    // Lưu tên file vào DB
                    nttCatalog.NttPicture = fileName;
                }
                _context.Add(nttCatalog);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(nttIndex));
            }
            return View(nttCatalog);
        }

        // GET: NttCatalogs/Edit/5
        public async Task<IActionResult> nttEdit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nttCatalog = await _context.NttCatalogs.FindAsync(id);
            if (nttCatalog == null)
            {
                return NotFound();
            }
            return View(nttCatalog);
        }

        // POST: NttCatalogs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> nttEdit(string id, [Bind("NttId,NttCateName,NttCatePrice,NttCateQty,NttPicture,NttCateActive")] NttCatalog nttCatalog)
        {
            if (id != nttCatalog.NttId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(nttCatalog);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NttCatalogExists(nttCatalog.NttId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(nttIndex));
            }
            return View(nttCatalog);
        }

        // GET: NttCatalogs/Delete/5
        public async Task<IActionResult> nttDelete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nttCatalog = await _context.NttCatalogs
                .FirstOrDefaultAsync(m => m.NttId == id);
            if (nttCatalog == null)
            {
                return NotFound();
            }

            return View(nttCatalog);
        }

        // POST: NttCatalogs/Delete/5
        [HttpPost, ActionName("nttDelete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var nttCatalog = await _context.NttCatalogs.FindAsync(id);
            if (nttCatalog != null)
            {
                _context.NttCatalogs.Remove(nttCatalog);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(nttIndex));
        }

        private bool NttCatalogExists(string id)
        {
            return _context.NttCatalogs.Any(e => e.NttId == id);
        }
    }
}
