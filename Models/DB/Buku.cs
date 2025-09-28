using System.ComponentModel.DataAnnotations;

namespace Perpustakaan.Models.DB
{
    public class Buku
    {
        public int BukuId { get; set; }

        [Required]
        [StringLength(200)]
        public string Judul { get; set; }

        [Required]
        [StringLength(100)]
        public string Penulis { get; set; }

        public int TahunTerbit { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Tersedia"; // Tersedia, Dipinjam

        // Navigation Properties
        public ICollection<Peminjaman> Peminjaman { get; set; }
    }
}