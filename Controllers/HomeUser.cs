using Microsoft.AspNetCore.Mvc;
using Perpustakaan.Interface;
using Perpustakaan.Service;

namespace Perpustakaan.Controllers
{
    public class HomeUser : Controller
    {
        private readonly IBuku _bukuService;

        public HomeUser(IBuku buku)
        {
            _bukuService = buku;
        }
        //public IActionResult Index()
        //{
        //    var listBuku = await _bukuService.GetAllAsync();
        //    return View(listBuku);
        //}

        public async Task<IActionResult> Index()
        {
            var listBuku = await _bukuService.GetAllAsync();
            return View(listBuku); // View = daftar buku
        }
    }
}
