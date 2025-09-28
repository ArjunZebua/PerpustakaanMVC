using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Perpustakaan.Models.DTO
{
    public static class EmailDomainValidation
    {
        public static ValidationResult ValidateEmailDomain(string email, ValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(email))
                return new ValidationResult("Email wajib diisi");

            // Validasi format email dasar
            if (!new EmailAddressAttribute().IsValid(email))
                return new ValidationResult("Format email tidak valid");

            // Validasi domain email yang diperbolehkan
            var allowedDomains = new[] {
                "gmail.com", "hotmail.com", "yahoo.com",
                "outlook.com", "ymail.com", "icloud.com",
                "protonmail.com", "aol.com"
            };

            try
            {
                var emailParts = email.Split('@');
                if (emailParts.Length != 2)
                    return new ValidationResult("Format email tidak valid");

                var domain = emailParts[1].ToLower();

                // Cek apakah domain termasuk dalam yang diperbolehkan
                bool isValidDomain = allowedDomains.Any(allowedDomain =>
                    domain.Equals(allowedDomain) || domain.EndsWith("." + allowedDomain));

                if (!isValidDomain)
                {
                    return new ValidationResult($"Domain email harus berupa: {string.Join(", ", allowedDomains)}");
                }

                return ValidationResult.Success;
            }
            catch
            {
                return new ValidationResult("Format email tidak valid");
            }
        }
    }

    public static class PasswordValidation
    {
        public static ValidationResult ValidatePassword(string password, ValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(password))
                return new ValidationResult("Password wajib diisi");

            // Validasi panjang password
            if (password.Length < 8)
                return new ValidationResult("Password harus minimal 8 karakter");

            // Validasi alphanumeric dan tidak mengandung special karakter
            if (!Regex.IsMatch(password, @"^[a-zA-Z0-9]+$"))
                return new ValidationResult("Password harus alphanumeric dan tidak boleh mengandung special karakter");

            // Validasi minimal 1 huruf kapital
            if (!password.Any(char.IsUpper))
                return new ValidationResult("Password harus mengandung minimal 1 huruf kapital");

            // Validasi minimal 1 huruf kecil
            if (!password.Any(char.IsLower))
                return new ValidationResult("Password harus mengandung minimal 1 huruf kecil");

            // Validasi minimal 1 angka
            if (!password.Any(char.IsDigit))
                return new ValidationResult("Password harus mengandung minimal 1 angka");

            return ValidationResult.Success;
        }
    }
}