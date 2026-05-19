namespace JiraClone.Domain.Entities
{
    public class TodoItem
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }

        public int TicketId { get; set; }
        public Ticket? Ticket { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
