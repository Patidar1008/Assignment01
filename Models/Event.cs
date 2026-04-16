using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment01.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime Date { get; set; }

        [Required]
        [StringLength(100)]
        public string Location { get; set; } = string.Empty;

        [StringLength(500)]
        public string? BannerImageUrl { get; set; }

        [Required]
        public string OrganizerUserId { get; set; } = string.Empty;

        [ForeignKey("OrganizerUserId")]
        public ApplicationUser? Organizer { get; set; }

        public List<Attendee> Attendees { get; set; } = new();
    }
}