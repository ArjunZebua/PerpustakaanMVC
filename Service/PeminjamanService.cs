using Microsoft.EntityFrameworkCore;
using Perpustakaan.Interface;
using Perpustakaan.Models;
using Perpustakaan.Models.DB;
using Perpustakaan.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Perpustakaan.Service
{
    public class PeminjamanService : IPeminjaman
    {
        private readonly ApplicationContext _context;

        public PeminjamanService(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<bool> PinjamBukuAsync(PeminjamanDTO dto)
        {
            // Cek apakah user sudah meminjam buku yang belum dikembalikan
            var peminjamanAktif = await _context.Peminjamans
                .Where(p => p.UserId == dto.UserId && p.TanggalKembali == null)
                .FirstOrDefaultAsync();

            if (peminjamanAktif != null)
            {
                throw new InvalidOperationException("Anda masih memiliki buku yang dipinjam. Kembalikan terlebih dahulu sebelum meminjam buku baru.");
            }

            // Cek apakah buku tersedia
            var buku = await _context.Bukus.FindAsync(dto.BukuId);
            if (buku == null)
            {
                throw new InvalidOperationException("Buku tidak ditemukan.");
            }

            if (buku.Status != "Tersedia")
            {
                throw new InvalidOperationException("Buku sedang tidak tersedia.");
            }

            // Buat peminjaman baru
            var peminjaman = new Peminjaman
            {
                UserId = dto.UserId,
                BukuId = dto.BukuId,
                TanggalPinjam = DateTime.Now,
                Status = "Dipinjam"
            };

            // Update status buku
            buku.Status = "Dipinjam";

            _context.Peminjamans.Add(peminjaman);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> KembalikanBukuAsync(int peminjamanId)
        {
            var peminjaman = await _context.Peminjamans
                .Include(p => p.Buku)
                .FirstOrDefaultAsync(p => p.PeminjamanId == peminjamanId);

            if (peminjaman == null)
            {
                throw new InvalidOperationException("Peminjaman tidak ditemukan.");
            }

            if (peminjaman.TanggalKembali != null)
            {
                throw new InvalidOperationException("Buku sudah dikembalikan sebelumnya.");
            }

            // Update peminjaman
            peminjaman.TanggalKembali = DateTime.Now;
            peminjaman.Status = "Dikembalikan";

            // Update status buku
            peminjaman.Buku.Status = "Tersedia";

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<PeminjamanDetailDTO>> GetPeminjamanAktifByUserAsync(int userId)
        {
            return await _context.Peminjamans
                .Where(p => p.UserId == userId && p.TanggalKembali == null)
                .Include(p => p.Buku)
                .Include(p => p.User)
                .Select(p => new PeminjamanDetailDTO
                {
                    PeminjamanId = p.PeminjamanId,
                    UserId = p.UserId,
                    Username = p.User.Username,
                    BukuId = p.BukuId,
                    JudulBuku = p.Buku.Judul,
                    TanggalPinjam = p.TanggalPinjam,
                    TanggalKembali = p.TanggalKembali,
                    Status = p.Status
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<PeminjamanDetailDTO>> GetRiwayatPeminjamanByUserAsync(int userId)
        {
            return await _context.Peminjamans
                .Where(p => p.UserId == userId)
                .Include(p => p.Buku)
                .Include(p => p.User)
                .OrderByDescending(p => p.TanggalPinjam)
                .Select(p => new PeminjamanDetailDTO
                {
                    PeminjamanId = p.PeminjamanId,
                    UserId = p.UserId,
                    Username = p.User.Username,
                    BukuId = p.BukuId,
                    JudulBuku = p.Buku.Judul,
                    TanggalPinjam = p.TanggalPinjam,
                    TanggalKembali = p.TanggalKembali,
                    Status = p.Status
                })
                .ToListAsync();
        }

        public async Task<bool> UserMemilikiPeminjamanAktifAsync(int userId)
        {
            return await _context.Peminjamans
                .AnyAsync(p => p.UserId == userId && p.TanggalKembali == null);
        }

        public async Task<PeminjamanDetailDTO> GetPeminjamanAktifByUserAndBukuAsync(int userId, int bukuId)
        {
            return await _context.Peminjamans
                .Where(p => p.UserId == userId && p.BukuId == bukuId && p.TanggalKembali == null)
                .Include(p => p.Buku)
                .Include(p => p.User)
                .Select(p => new PeminjamanDetailDTO
                {
                    PeminjamanId = p.PeminjamanId,
                    UserId = p.UserId,
                    Username = p.User.Username,
                    BukuId = p.BukuId,
                    JudulBuku = p.Buku.Judul,
                    TanggalPinjam = p.TanggalPinjam,
                    TanggalKembali = p.TanggalKembali,
                    Status = p.Status
                })
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<PeminjamanDetailDTO>> GetAllPeminjamanAktifAsync()
        {
            return await _context.Peminjamans
                .Where(p => p.TanggalKembali == null)
                .Include(p => p.Buku)
                .Include(p => p.User)
                .Select(p => new PeminjamanDetailDTO
                {
                    PeminjamanId = p.PeminjamanId,
                    UserId = p.UserId,
                    Username = p.User.Username,
                    BukuId = p.BukuId,
                    JudulBuku = p.Buku.Judul,
                    TanggalPinjam = p.TanggalPinjam,
                    TanggalKembali = p.TanggalKembali,
                    Status = p.Status
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<PeminjamanDetailDTO>> GetPeminjamanTerlambatAsync()
        {
            var batasWaktu = DateTime.Now.AddDays(-7); // Asumsi batas peminjaman 7 hari
            return await _context.Peminjamans
                .Where(p => p.TanggalKembali == null && p.TanggalPinjam < batasWaktu)
                .Include(p => p.Buku)
                .Include(p => p.User)
                .Select(p => new PeminjamanDetailDTO
                {
                    PeminjamanId = p.PeminjamanId,
                    UserId = p.UserId,
                    Username = p.User.Username,
                    BukuId = p.BukuId,
                    JudulBuku = p.Buku.Judul,
                    TanggalPinjam = p.TanggalPinjam,
                    TanggalKembali = p.TanggalKembali,
                    Status = "Terlambat"
                })
                .ToListAsync();
        }
    }
}