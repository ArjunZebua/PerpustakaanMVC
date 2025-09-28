namespace Perpustakaan.Models.DB
{
    public class User
    {
        public int UserId { get; set; }     
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }

        // Relasi ke Peminjaman
        public ICollection<Peminjaman> Peminjaman { get; set; }
    }
}
