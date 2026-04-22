using System.ComponentModel.DataAnnotations;

namespace Zadanie5.Models;

public class Reservation
{
    public int Id { get; set; }

    [Required]
    public int RoomId { get; set; }

    [Required(ErrorMessage = "OrganizerName jest wymagany")]
    public string OrganizerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Topic jest wymagany")]
    public string Topic { get; set; } = string.Empty;

    [Required]
    public DateTime Date { get; set; }

    [Required]
    public TimeSpan StartTime { get; set; }

    [Required]
    [CustomValidation(typeof(Reservation), nameof(ValidateEndTimeAfterStartTime))]
    public TimeSpan EndTime { get; set; }

    public string Status { get; set; } = "planned"; // planned, confirmed, cancelled

    public static ValidationResult? ValidateEndTimeAfterStartTime(TimeSpan endTime, ValidationContext context)
    {
        var instance = (Reservation)context.ObjectInstance;
        if (instance.StartTime >= endTime)
            return new ValidationResult("EndTime must be later than StartTime");
        return ValidationResult.Success;
    }
}