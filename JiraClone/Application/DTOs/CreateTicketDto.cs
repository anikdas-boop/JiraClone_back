using System.ComponentModel.DataAnnotations;

namespace JiraClone.Application.DTOs
{
    public class CreateTicketDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        [Required]
        public int TypeId { get; set; }

        [Required]
        public int StatusId { get; set; }

        // Admin can pick anyone, or leave it blank
        public string? AssignedToUserId { get; set; }
    }
}
