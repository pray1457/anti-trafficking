using System.ComponentModel.DataAnnotations;

namespace HotspotAndTips.Models
{
    public class UserTips
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tip content is required.")] // Add a message
        public string TipContent { get; set; } = string.Empty;

        public int StateId { get; set; }  // Only need the ID for saving

        public State? State { get; set; } // Make State nullable for now
    }
}