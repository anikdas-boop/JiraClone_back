using JiraClone.Application.DTOs;
using JiraClone.Application.Interfaces;
using JiraClone.Domain.Entities;
using JiraClone.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Net.Sockets;

namespace JiraClone.Application.Services
{
    public class TicketService : ITicketService
    {
        private readonly ApplicationDbContext _context;

        public TicketService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TicketResponseDto>> GetAllTicketsAsync()
        {
            return await _context.Tickets
                .Include(t => t.Type)
                .Include(t => t.Status)
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .Include(t => t.TodoItems)
                .Include(t => t.Comments)
                .ThenInclude(c => c.User)
                .Select(t => new TicketResponseDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Type = t.Type!.Name,
                    Status = t.Status!.Name,
                    CreatedByEmail = t.CreatedByUser!.Email!,
                    AssignedToEmail = t.AssignedToUser != null ? t.AssignedToUser.Email : "Unassigned",
                    CreatedAt = t.CreatedAt,
                    Todos = t.TodoItems.Select(todo => new TodoDto
                    {
                        Id = todo.Id,
                        Text = todo.Text,
                        IsCompleted = todo.IsCompleted
                    }).ToList(),
                    Comments = t.Comments.Select(comment => new CommentDto
                    {
                        Id = comment.Id,
                        Text = comment.Text,
                        CreatedAt = comment.CreatedAt,
                        UserEmail = comment.User!.Email!
                    }).ToList()
                })
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<TicketResponseDto> CreateTicketAsync(CreateTicketDto dto, string createdByUserId)
        {
            var ticket = new Ticket
            {
                Title = dto.Title,
                Description = dto.Description,
                TypeId = dto.TypeId,
                StatusId = dto.StatusId,
                CreatedByUserId = createdByUserId,
                AssignedToUserId = dto.AssignedToUserId
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            // We fetch it back to populate the lookup names (Type/Status) for the Response DTO
            return new TicketResponseDto
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                CreatedAt = ticket.CreatedAt
                // Note: In a real app, you might query the DB here to return the full DTO with emails/status strings
            };
        }

        public async Task<bool> UpdateAssigneeAsync(int ticketId, UpdateAssigneeDto dto)
        {
            var ticket = await _context.Tickets.FindAsync(ticketId);
            if (ticket == null) return false;

            // Business Rule: Ensure the new user exists if an ID is provided
            if (!string.IsNullOrEmpty(dto.NewAssignedToUserId))
            {
                var userExists = await _context.Users.AnyAsync(u => u.Id == dto.NewAssignedToUserId);
                if (!userExists) throw new Exception("The assigned user does not exist.");
            }

            ticket.AssignedToUserId = dto.NewAssignedToUserId;
            ticket.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<TicketResponseDto?> GetTicketByIdAsync(int id)
        {
            var ticket = await _context.Tickets
                .Include(t => t.Type)
                .Include(t => t.Status)
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .Include(t => t.TodoItems)
                .Include(t => t.Comments)
                .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null) return null;

            return new TicketResponseDto
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                Type = ticket.Type!.Name,
                Status = ticket.Status!.Name,
                CreatedByEmail = ticket.CreatedByUser!.Email!,

                // Add this mapping!
                AssignedToUserId = ticket.AssignedToUserId,

                AssignedToEmail = ticket.AssignedToUser != null ? ticket.AssignedToUser.Email : null,
                CreatedAt = ticket.CreatedAt,
                Todos = ticket.TodoItems.Select(todo => new TodoDto
                {
                    Id = todo.Id,
                    Text = todo.Text,
                    IsCompleted = todo.IsCompleted
                }).ToList(),
                Comments = ticket.Comments.Select(comment => new CommentDto
                {
                    Id = comment.Id,
                    Text = comment.Text,
                    CreatedAt = comment.CreatedAt,
                    UserEmail = comment.User!.Email!
                }).ToList() 
            };
        }

        public async Task<TodoDto?> AddTodoAsync(int ticketId, string text, string requestingUserId)
        {
            var ticket = await _context.Tickets.FindAsync(ticketId);
            if (ticket == null) return null;

            // Optional strict rule: Only the assigned user (or an Admin) can add todos.
            // if (ticket.AssignedToUserId != requestingUserId) throw new UnauthorizedAccessException();

            var todo = new TodoItem { TicketId = ticketId, Text = text, IsCompleted = false };
            _context.TodoItems.Add(todo);
            await _context.SaveChangesAsync();

            return new TodoDto { Id = todo.Id, Text = todo.Text, IsCompleted = todo.IsCompleted };
        }

        public async Task<bool> ToggleTodoAsync(int ticketId, int todoId, string requestingUserId)
        {
            var ticket = await _context.Tickets.FindAsync(ticketId);
            var todo = await _context.TodoItems.FindAsync(todoId);

            if (ticket == null || todo == null || todo.TicketId != ticketId) return false;

            // Strict Rule: Only the assigned user can check off their tasks!
            if (ticket.AssignedToUserId != requestingUserId)
                throw new UnauthorizedAccessException("Only the assignee can update todos.");

            todo.IsCompleted = !todo.IsCompleted;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateStatusAsync(int ticketId, int statusId)
        {
            var ticket = await _context.Tickets.FindAsync(ticketId);
            if (ticket == null) return false;

            ticket.StatusId = statusId;
            ticket.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<CommentDto?> AddCommentAsync(int ticketId, string text, string userId)
        {
            var ticket = await _context.Tickets.FindAsync(ticketId);
            if (ticket == null) return null;

            var user = await _context.Users.FindAsync(userId);

            var comment = new Comment
            {
                TicketId = ticketId,
                UserId = userId,
                Text = text
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return new CommentDto
            {
                Id = comment.Id,
                Text = comment.Text,
                CreatedAt = comment.CreatedAt,
                UserEmail = user!.Email!
            };
        }

        public async Task<IEnumerable<TicketResponseDto>> GetMyTicketsAsync(string userId)
        {
            return await _context.Tickets
                .Include(t => t.Type)
                .Include(t => t.Status)
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .Include(t => t.TodoItems)
                .Where(t => t.AssignedToUserId == userId) // <-- Filter for the logged-in user!
                .Select(t => new TicketResponseDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Type = t.Type!.Name,
                    Status = t.Status!.Name,
                    CreatedByEmail = t.CreatedByUser!.Email!,
                    AssignedToUserId = t.AssignedToUserId,
                    AssignedToEmail = t.AssignedToUser != null ? t.AssignedToUser.Email : null,
                    CreatedAt = t.CreatedAt,
                    Todos = t.TodoItems.Select(todo => new TodoDto
                    {
                        Id = todo.Id,
                        Text = todo.Text,
                        IsCompleted = todo.IsCompleted
                    }).ToList()
                })
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }
    }
}
