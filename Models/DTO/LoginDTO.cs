using System.ComponentModel.DataAnnotations;

namespace Perpustakaan.Models.DTO
{
    public class LoginDTO
    {
        [Required(ErrorMessage = "Username wajib diisi")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password wajib diisi")]
        public string Password { get; set; }
    }
}
