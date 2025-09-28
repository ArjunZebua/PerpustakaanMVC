using Perpustakaan.Models.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Perpustakaan.Interface
{
    public interface IPeminjaman
    {
        Task<bool> PinjamBukuAsync(PeminjamanDTO dto);
        Task<bool> KembalikanBukuAsync(int peminjamanId);
        Task<IEnumerable<PeminjamanDetailDTO>> GetPeminjamanAktifByUserAsync(int userId);
        Task<IEnumerable<PeminjamanDetailDTO>> GetRiwayatPeminjamanByUserAsync(int userId);
        Task<bool> UserMemilikiPeminjamanAktifAsync(int userId);
        Task<PeminjamanDetailDTO> GetPeminjamanAktifByUserAndBukuAsync(int userId, int bukuId);
        Task<IEnumerable<PeminjamanDetailDTO>> GetAllPeminjamanAktifAsync(); // Untuk admin
        Task<IEnumerable<PeminjamanDetailDTO>> GetPeminjamanTerlambatAsync(); // Untuk admin
    }
}