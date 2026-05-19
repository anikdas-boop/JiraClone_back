using JiraClone.Application.DTOs;

namespace JiraClone.Application.Interfaces
{
    public interface ITicketService
    {
        Task<IEnumerable<TicketResponseDto>> GetAllTicketsAsync();
        Task<TicketResponseDto> CreateTicketAsync(CreateTicketDto dto, string createdByUserId);
        Task<bool> UpdateAssigneeAsync(int ticketId, UpdateAssigneeDto dto);
        Task<TicketResponseDto?> GetTicketByIdAsync(int id);
        Task<TodoDto?> AddTodoAsync(int ticketId, string text, string requestingUserId);
        Task<bool> ToggleTodoAsync(int ticketId, int todoId, string requestingUserId);
        Task<bool> UpdateStatusAsync(int ticketId, int statusId);
        Task<CommentDto?> AddCommentAsync(int ticketId, string text, string userId);

        Task<IEnumerable<TicketResponseDto>> GetMyTicketsAsync(string userId);
    }
}
