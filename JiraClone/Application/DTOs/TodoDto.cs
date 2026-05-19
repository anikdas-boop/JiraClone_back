namespace JiraClone.Application.DTOs
{
    public class TodoDto
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
    }

    public class CreateTodoDto
    {
        public string Text { get; set; } = string.Empty;
    }
}
