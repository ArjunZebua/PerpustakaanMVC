using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Perpustakaan.Interface;
using Perpustakaan.Models;
using Perpustakaan.Models.DB;
using System.Security.Claims;

namespace Perpustakaan.Controllers
{
    [Authorize(Roles = "admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationContext _context;
        private readonly IPeminjaman _peminjamanService;

        public AdminController(ApplicationContext context, IPeminjaman peminjamanService)
        {
            _context = context;
            _peminjamanService = peminjamanService;
        }

        public async Task<IActionResult> Dashboard()
        {
            // Statistik untuk dashboard
            ViewBag.TotalUser = await _context.Users.CountAsync();
            ViewBag.TotalBuku = await _context.Bukus.CountAsync();
            ViewBag.TotalPeminjaman = await _context.Peminjamans.CountAsync();
            ViewBag.PeminjamanAktif = await _context.Peminjamans.CountAsync(p => p.TanggalKembali == null);
            ViewBag.PeminjamanTerlambat = (await _peminjamanService.GetPeminjamanTerlambatAsync()).Count();

            ViewBag.Username = User.FindFirst(ClaimTypes.Name)?.Value ?? "Admin";
            ViewBag.Role = "Admin";

            return View();
        }

        public async Task<IActionResult> PeminjamanAktif()
        {
            var peminjamanAktif = await _peminjamanService.GetAllPeminjamanAktifAsync();
            return View(peminjamanAktif);
        }

        public async Task<IActionResult> PeminjamanTerlambat()
        {
            var peminjamanTerlambat = await _peminjamanService.GetPeminjamanTerlambatAsync();
            return View(peminjamanTerlambat);
        }

        public async Task<IActionResult> LaporanPeminjaman()
        {
            var semuaPeminjaman = await _context.Peminjamans
                .Include(p => p.Buku)
                .Include(p => p.User)
                .OrderByDescending(p => p.TanggalPinjam)
                .ToListAsync();

            return View(semuaPeminjaman);
        }
    }
}