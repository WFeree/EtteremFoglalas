namespace EtteremBackend.Models
{
    public class Guest
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? Phone { get; set; }
        // NAVIGATION
        public int? UserId { get; set; }
        public User? User { get; set; }
        public List<Reservation> Reservations { get; set; } = new();
    }
}
