namespace JiraClone.Application.DTOs
{
    public class CommentDto
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string UserEmail { get; set; } = string.Empty;
    }

    public class CreateCommentDto
    {
        public string Text { get; set; } = string.Empty;
    }
}
