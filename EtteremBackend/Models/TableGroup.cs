using System.ComponentModel.DataAnnotations;

namespace EtteremBackend.Models
{
    public class TableGroup : IValidatableObject
    {
        public int Id { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public List<RestaurantTable> Tables { get; set; } = new();
        public List<Reservation> Reservations { get; set; } = new();
        public int TotalCapacity => Tables.Sum(t => t.Seats);
        public int EffectiveCapacity => TotalCapacity - 2 * Math.Max(0, Tables.Count - 1);

        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            if (ValidTo <= ValidFrom)
                yield return new ValidationResult(
                    "A záró időpontnak a kezdés után kell lennie!",
                    new[] { nameof(ValidTo) });
        }
    }
}
