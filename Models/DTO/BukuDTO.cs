namespace Perpustakaan.Models.DTO
{
    public class BukuDTO
    {
        public int BukuId { get; set; } 
        public string Judul { get; set; }
        public string Penulis { get; set; }
        public int TahunTerbit { get; set; }
        public string Status { get; set; }

    }
}
