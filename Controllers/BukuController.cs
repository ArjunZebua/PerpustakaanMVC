using Microsoft.AspNetCore.Mvc;
using Perpustakaan.Interface;
using Perpustakaan.Models.DTO;

namespace Perpustakaan.Controllers
{
    public class BukuController : Controller
    {
        private readonly IBuku _bukuService;

        public BukuController(IBuku bukuService)
        {
            _bukuService = bukuService;
        }

        // GET: Buku
        public async Task<IActionResult> Index()
        {
            var listBuku = await _bukuService.GetAllAsync();
            return View(listBuku);
        }

        // GET: Buku/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var buku = await _bukuService.GetByIdAsync(id);
            if (buku == null)
            {
                return NotFound();
            }
            return View(buku);
        }

        // GET: Buku/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Buku/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateBukuDTO bukuDTO)
        {
            if (ModelState.IsValid)
            {
                var result = await _bukuService.AddAsync(bukuDTO);
                if (result)
                    return RedirectToAction(nameof(Index));
            }
            return View(bukuDTO);
        }

        // GET: Buku/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var buku = await _bukuService.GetByIdAsync(id);
            if (buku == null)
            {
                return NotFound();
            }

            var updateDTO = new UpdateBukuDTO
            {
                BukuId = buku.BukuId,
                Judul = buku.Judul,
                Penulis = buku.Penulis,
                TahunTerbit = buku.TahunTerbit
            };

            return View(updateDTO);
        }

        // POST: Buku/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateBukuDTO bukuDTO)
        {
            if (ModelState.IsValid)
            {
                var result = await _bukuService.UpdateAsync(bukuDTO);
                if (result)
                    return RedirectToAction(nameof(Index));
            }
            return View(bukuDTO);
        }

        // GET: Buku/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var buku = await _bukuService.GetByIdAsync(id);
            if (buku == null)
            {
                return NotFound();
            }
            return View(buku);
        }

        // POST: Buku/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _bukuService.DeleteAsync(id);
            if (result)
                return RedirectToAction(nameof(Index));

            return NotFound();
        }
    }
}
