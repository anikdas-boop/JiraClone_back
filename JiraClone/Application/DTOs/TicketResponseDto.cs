namespace JiraClone.Application.DTOs
{
    public class TicketResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string CreatedByEmail { get; set; } = string.Empty;

        public string? AssignedToUserId { get; set; }

        public string? AssignedToEmail { get; set; }
        public DateTime CreatedAt { get; set; }

        public List<TodoDto>? Todos { get; set; }
        public List<CommentDto>? Comments { get; set; }
    }
}
