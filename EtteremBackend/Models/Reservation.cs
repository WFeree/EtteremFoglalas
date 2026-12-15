using System.ComponentModel.DataAnnotations;

namespace EtteremBackend.Models
{
    public enum Status
    {
        Pending,
        Confirmed,
        Ongoing,
        Cancelled
    }
    public class Reservation : IValidatableObject
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Foglalási név megadása kötelező!")]
        [MaxLength(100)]
        public string Name { get; set; } = "";
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        [Range(1, 20, ErrorMessage = "A vendégek számának 1 és 20 között kell lennie.")]
        public int NumberOfGuests { get; set; } = 1;
        [MaxLength(255, ErrorMessage = "A speciális kérés üzenet hossza maximum 255 karakter lehet!")]
        public string? SpecialRequest { get; set; }
        public Status Status { get; set; } = Status.Pending;
        // NAVIGATION
        public int GuestId { get; set; }
        public Guest? Guest { get; set; }
        public int? TableId { get; set; }
        public RestaurantTable? Table { get; set; }

        public int? TableGroupId { get; set; }
        public TableGroup? TableGroup { get; set; }
        // VALIDATION
        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            if (To <= From)
                yield return new ValidationResult(
                    "A záró időpontnak a kezdés után kell lennie!",
                    new[] { nameof(To) });

            if ((TableId == null) == (TableGroupId == null))
                yield return new ValidationResult(
                    "Pontosan egy asztalt vagy asztalcsoportot kell megadni!",
                    new[] { nameof(TableId) });
        }
    }
}