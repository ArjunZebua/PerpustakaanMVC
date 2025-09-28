using Microsoft.AspNetCore.Mvc;
using Perpustakaan.Interface;
using Perpustakaan.Models.DTO;

namespace Perpustakaan.Controllers
{
    public class HalamanLoginDanRegister : Controller
    {
        private readonly IUser _userService;

        public HalamanLoginDanRegister(IUser userService)
        {
            _userService = userService;
        }

        // GET: /HalamanLoginDanRegister/HalamanLogin
        public IActionResult HalamanLogin()
        {
            return View();
        }

        // POST: /HalamanLoginDanRegister/HalamanLogin
        [HttpPost]
        public async Task<IActionResult> HalamanLogin(LoginDTO loginDTO)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Data login tidak valid.";
                return View(loginDTO);
            }

            try
            {
                var user = await _userService.LoginAsync(loginDTO);

                if (user == null)
                {
                    ViewBag.Error = "Username atau Password salah.";
                    return View(loginDTO);
                }

                var role = user.Role;
                if (role == "admin")
                {
                    return RedirectToAction("Index", "HomeAdmin");
                }
                else if (role == "user")
                {
                    return RedirectToAction("Index", "HomeUser");
                }

                ViewBag.Error = "Role tidak dikenali.";
                return View(loginDTO);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Terjadi kesalahan: {ex.Message}";
                return View(loginDTO);
            }
        }

        // GET: /HalamanLoginDanRegister/HalamanRegister
        public IActionResult HalamanRegister()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AccessDenied(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST: /HalamanLoginDanRegister/HalamanRegister
        [HttpPost]
        public async Task<IActionResult> HalamanRegister(RegisterDTO registerDTO)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Data registrasi tidak valid.";
                return View(registerDTO);
            }

            try
            {
                var result = await _userService.RegisterAsync(registerDTO);

                if (result)
                {
                    TempData["SuccessMessage"] = "Registrasi berhasil! Silakan login.";
                    return RedirectToAction("HalamanLogin");
                }
                else
                {
                    ViewBag.Error = "Gagal registrasi, coba lagi.";
                    return View(registerDTO);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(registerDTO);
            }
        }
    }
}