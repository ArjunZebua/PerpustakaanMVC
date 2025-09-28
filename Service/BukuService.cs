using Microsoft.EntityFrameworkCore;
using Perpustakaan.Interface;
using Perpustakaan.Models;
using Perpustakaan.Models.DB;
using Perpustakaan.Models.DTO;

namespace Perpustakaan.Service
{
    public class BukuService : IBuku
    {
        private readonly ApplicationContext _context;

        public BukuService(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BukuDTO>> GetAllAsync()
        {
            return await _context.Bukus
                .Select(b => new BukuDTO
                {
                    BukuId = b.BukuId,
                    Judul = b.Judul,
                    Penulis = b.Penulis,
                    TahunTerbit = b.TahunTerbit
                })
                .ToListAsync();
        }

        public async Task<BukuDTO?> GetByIdAsync(int id)
        {
            return await _context.Bukus
                .Where(b => b.BukuId == id)
                .Select(b => new BukuDTO
                {
                    BukuId = b.BukuId,
                    Judul = b.Judul,
                    Penulis = b.Penulis,
                    TahunTerbit = b.TahunTerbit
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> AddAsync(CreateBukuDTO bukuDTO)
        {
            try
            {
                var buku = new Buku
                {
                    Judul = bukuDTO.Judul,
                    Penulis = bukuDTO.Penulis,
                    TahunTerbit = bukuDTO.TahunTerbit
                };

                _context.Bukus.Add(buku);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AddAsync Error] {ex}");
                return false;
            }
        }

        public async Task<bool> UpdateAsync(UpdateBukuDTO bukuDTO)
        {
            try
            {
                var buku = await _context.Bukus.FindAsync(bukuDTO.BukuId);
                if (buku == null) return false;

                buku.Judul = bukuDTO.Judul;
                buku.Penulis = bukuDTO.Penulis;
                buku.TahunTerbit = bukuDTO.TahunTerbit;

                _context.Bukus.Update(buku);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UpdateAsync Error] {ex}");
                return false;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var buku = await _context.Bukus.FindAsync(id);
                if (buku == null) return false;

                _context.Bukus.Remove(buku);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DeleteAsync Error] {ex}");
                return false;
            }
        }
    }
}
