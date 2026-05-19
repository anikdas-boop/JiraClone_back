namespace JiraClone.Domain.Entities
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Foreign Keys for Lookups
        public int TypeId { get; set; }
        public TicketType? Type { get; set; }

        public int StatusId { get; set; }
        public TicketStatus? Status { get; set; }

        // Foreign Key for the Admin who created it
        public string CreatedByUserId { get; set; } = string.Empty;
        public AppUser? CreatedByUser { get; set; }

        // Foreign Key for the Assignee (Nullable, because it might be unassigned)
        public string? AssignedToUserId { get; set; }
        public AppUser? AssignedToUser { get; set; }
        public ICollection<TodoItem> TodoItems { get; set; } = new List<TodoItem>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
