using System.ComponentModel.DataAnnotations;

namespace EtteremBackend.Models
{
    public class Section
    {
        public int Id { get; set; }
        [Required, MaxLength(10)]
        public string Name { get; set; } = "";
        // NAVIGATION
        public List<RestaurantTable> Tables { get; set; } = new();
    }
}
