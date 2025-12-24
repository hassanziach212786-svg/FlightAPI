using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlightAPI.Models
{
    public class Flight : IValidatableObject
    {
        [Key]
        public int FlightId { get; set; }

        [Required, StringLength(10)]
        public string FlightNumber { get; set; }

        [Required, StringLength(50)]
        public string Airline { get; set; }

        [Required, StringLength(50)]
        public string FromCity { get; set; }

        [Required, StringLength(50)]
        public string ToCity { get; set; }

        [Required]
        public DateTime DepartureTime { get; set; }

        [Required]
        public DateTime ArrivalTime { get; set; }

        [Required, Range(0.01, double.MaxValue)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TicketPrice { get; set; }

        [Required, Range(0, int.MaxValue)]
        public int AvailableSeats { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            if (DepartureTime >= ArrivalTime)
                yield return new ValidationResult("Departure must be before arrival", new[] { "DepartureTime", "ArrivalTime" });

            if (!string.IsNullOrEmpty(FromCity) && FromCity.Equals(ToCity, StringComparison.OrdinalIgnoreCase))
                yield return new ValidationResult("FromCity and ToCity cannot be the same", new[] { "FromCity", "ToCity" });

        }
    }
}
