using Perpustakaan.Models.DB;
using Perpustakaan.Models.DTO;

namespace Perpustakaan.Interface
{
    public interface IUser
    {
        Task<User?> LoginAsync(LoginDTO loginDTO);
        Task<bool> RegisterAsync(RegisterDTO registerDTO);


    }
}
