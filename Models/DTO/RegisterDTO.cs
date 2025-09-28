using System.ComponentModel.DataAnnotations;

namespace Perpustakaan.Models.DTO
{
    public class RegisterDTO
    {
        [Required(ErrorMessage = "Username wajib diisi")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username harus antara 3-50 karakter")]
        [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "Username hanya boleh mengandung huruf dan angka")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Email wajib diisi")]
        [EmailAddress(ErrorMessage = "Format email tidak valid")]
        [CustomValidation(typeof(EmailDomainValidation), nameof(EmailDomainValidation.ValidateEmailDomain))]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password wajib diisi")]
        [CustomValidation(typeof(PasswordValidation), nameof(PasswordValidation.ValidatePassword))]
        public string Password { get; set; }

        [Required(ErrorMessage = "Konfirmasi password wajib diisi")]
        [Compare("Password", ErrorMessage = "Password dan konfirmasi password tidak sama")]
        public string ConfirmPassword { get; set; }
    }
}
