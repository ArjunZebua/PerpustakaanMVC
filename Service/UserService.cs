using Microsoft.EntityFrameworkCore;
using Perpustakaan.Interface;
using Perpustakaan.Models;
using Perpustakaan.Models.DB;
using Perpustakaan.Models.DTO;

namespace Perpustakaan.Service
{
    public class UserService : IUser
    {
        private readonly ApplicationContext _context;

        public UserService(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<User?> LoginAsync(LoginDTO loginDTO)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Username == loginDTO.Username);

                // Verifikasi password (dalam production, gunakan hashing!)
                if (user != null && user.Password == loginDTO.Password)
                {
                    return user;
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[LoginAsync Error] {ex}");
                throw new Exception("Terjadi kesalahan saat login", ex);
            }
        }

        public async Task<bool> RegisterAsync(RegisterDTO registerDTO)
        {
            try
            {
                // Validasi email unik
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == registerDTO.Email || u.Username == registerDTO.Username);

                if (existingUser != null)
                {
                    if (existingUser.Email == registerDTO.Email)
                        throw new Exception("Email sudah terdaftar");

                    if (existingUser.Username == registerDTO.Username)
                        throw new Exception("Username sudah terdaftar");
                }

                var user = new User
                {
                    Username = registerDTO.Username,
                    Email = registerDTO.Email,
                    Password = registerDTO.Password, // Dalam production, gunakan hashing!
                    Role = "user" // default role
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"[RegisterAsync DB Error] {ex}");
                throw new Exception("Terjadi kesalahan database saat registrasi", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[RegisterAsync Error] {ex}");
                throw;
            }
        }
    }
}