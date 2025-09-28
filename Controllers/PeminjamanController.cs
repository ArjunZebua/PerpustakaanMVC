using Microsoft.AspNetCore.Mvc;
using Perpustakaan.Interface;
using Perpustakaan.Models.DTO;

namespace Perpustakaan.Controllers
{
    public class PeminjamanController : Controller
    {
        private readonly IPeminjaman _peminjamanService;

        public PeminjamanController(IPeminjaman peminjamanService)
        {
            _peminjamanService = peminjamanService;
        }

        // GET: /Peminjaman/PeminjamanAktif
        public async Task<IActionResult> PeminjamanAktif()
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "UserId");
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    TempData["Error"] = "User ID tidak valid";
                    return RedirectToAction("Index", "HomeUser");
                }

                // Method ini HARUS mengembalikan IEnumerable<PeminjamanDetailDTO>
                var peminjamanAktif = await _peminjamanService.GetPeminjamanAktifByUserAsync(userId);
                return View(peminjamanAktif); // Mengirim ke view PeminjamanAktif.cshtml
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction("Index", "HomeUser");
            }
        }

        // POST: /Peminjaman/KembalikanBuku
        [HttpPost]
        public async Task<IActionResult> KembalikanBuku(int peminjamanId)
        {
            try
            {
                var result = await _peminjamanService.KembalikanBukuAsync(peminjamanId);

                if (result)
                {
                    TempData["Success"] = "Buku berhasil dikembalikan!";
                }
                else
                {
                    TempData["Error"] = "Gagal mengembalikan buku";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
            }

            return RedirectToAction("PeminjamanAktif");
        }

        // POST: /Peminjaman/PinjamBuku
        [HttpPost]
        public async Task<IActionResult> PinjamBuku(PeminjamanDTO dto)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "UserId");
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userIdFromClaim))
                {
                    TempData["Error"] = "User tidak terautentikasi dengan benar";
                    return RedirectToAction("Index", "HomeUser");
                }

                if (dto.UserId != userIdFromClaim)
                {
                    TempData["Error"] = "User ID tidak valid";
                    return RedirectToAction("Index", "HomeUser");
                }

                var result = await _peminjamanService.PinjamBukuAsync(dto);

                if (result)
                {
                    TempData["Success"] = "Buku berhasil dipinjam!";
                }
                else
                {
                    TempData["Error"] = "Gagal meminjam buku";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index", "HomeUser");
        }
    }
}