using System.ComponentModel.DataAnnotations;

namespace EtteremBackend.Models
{
    public class RestaurantTable
    {
        public int Id { get; set; }
        [Range(1, 200)]
        public int TableNumber { get; set; }
        [Range(1, 20)]
        public int Seats { get; set; }
        public bool IsActive { get; set; } = true;
        // NAVIGATION
        public int SectionId { get; set; }
        public Section? Section { get; set; }
        public List<Reservation> Reservations { get; set; } = new();
        public List<TableGroup> Groups { get; set; } = new();

    }
}
