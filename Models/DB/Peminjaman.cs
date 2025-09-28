using System;
using System.ComponentModel.DataAnnotations;

namespace Perpustakaan.Models.DB
{
    public class Peminjaman
    {
        public int PeminjamanId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int BukuId { get; set; }

        public DateTime TanggalPinjam { get; set; }
        public DateTime? TanggalKembali { get; set; }
        public string Status { get; set; } = "Dipinjam"; // Dipinjam, Dikembalikan

        // Navigation Properties
        public User User { get; set; }
        public Buku Buku { get; set; }
    }
}