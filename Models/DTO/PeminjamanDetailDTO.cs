namespace Perpustakaan.Models.DTO
{
    public class PeminjamanDetailDTO
    {
        public int PeminjamanId { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
        public int BukuId { get; set; }
        public string JudulBuku { get; set; }
        public DateTime TanggalPinjam { get; set; }
        public DateTime? TanggalKembali { get; set; }
        public string Status { get; set; }
    }
}
