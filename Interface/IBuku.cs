using Perpustakaan.Models.DTO;

namespace Perpustakaan.Interface
{
    public interface IBuku
    {
        Task<IEnumerable<BukuDTO>> GetAllAsync();
        Task<BukuDTO?> GetByIdAsync(int id);
        Task<bool> AddAsync(CreateBukuDTO bukuDTO);
        Task<bool> UpdateAsync(UpdateBukuDTO bukuDTO);
        Task<bool> DeleteAsync(int id);
    }
}
