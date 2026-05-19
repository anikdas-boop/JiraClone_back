namespace JiraClone.Domain.Entities
{
    public class Comment
    {
        public int Id { get; set; } // Or Guid, depending on your DB preference
        public string Text { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign Key to Ticket
        public int TicketId { get; set; }
        public Ticket? Ticket { get; set; }

        // Foreign Key to User who wrote it
        public string UserId { get; set; } = string.Empty;
        public AppUser? User { get; set; }
    }
}
