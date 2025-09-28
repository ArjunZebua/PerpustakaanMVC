namespace Perpustakaan.Models.DTO
{
    public class UpdateBukuDTO
    {
        public int BukuId { get; set; }
        public string Judul { get; set; }
        public string Penulis { get; set; }
        public int TahunTerbit { get; set; }
    }
}
