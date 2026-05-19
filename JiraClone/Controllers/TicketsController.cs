using JiraClone.Application.DTOs;
using JiraClone.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JiraClone.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TicketsController : Controller
    {

        private readonly ITicketService _ticketService;

        // Inject the Interface, not the DbContext
        public TicketsController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TicketResponseDto>>> GetTickets()
        {
            var tickets = await _ticketService.GetAllTicketsAsync();
            return Ok(tickets);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<TicketResponseDto>> CreateTicket([FromBody] CreateTicketDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var newTicket = await _ticketService.CreateTicketAsync(dto, userId);

            return Ok(new { message = "Ticket created successfully", ticket = newTicket });
        }

        [HttpPatch("{id}/assignee")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateAssignee(int id, [FromBody] UpdateAssigneeDto dto)
        {
            try
            {
                var success = await _ticketService.UpdateAssigneeAsync(id, dto);
                if (!success) return NotFound("Ticket not found.");

                return Ok(new { message = "Assignee updated successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message); // Catches the "user does not exist" exception from the service
            }
        }

        [HttpPost("{id}/todos")]
        public async Task<IActionResult> AddTodo(int id, [FromBody] CreateTodoDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var todo = await _ticketService.AddTodoAsync(id, dto.Text, userId!);
            if (todo == null) return NotFound("Ticket not found.");
            return Ok(todo);
        }

        [HttpPatch("{id}/todos/{todoId}")]
        public async Task<IActionResult> ToggleTodo(int id, int todoId)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var success = await _ticketService.ToggleTodoAsync(id, todoId, userId!);
                if (!success) return NotFound();
                return Ok();
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message); // Returns 403 Forbidden if wrong user
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TicketResponseDto>> GetTicket(int id)
        {
            var ticket = await _ticketService.GetTicketByIdAsync(id);
            if (ticket == null) return NotFound("Ticket not found.");
            return Ok(ticket);
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDto dto)
        {
            var success = await _ticketService.UpdateStatusAsync(id, dto.StatusId);
            if (!success) return NotFound("Ticket not found.");
            return Ok(new { message = "Status updated successfully." });
        }

        [HttpPost("{id}/comments")]
        public async Task<IActionResult> AddComment(int id, [FromBody] CreateCommentDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var comment = await _ticketService.AddCommentAsync(id, dto.Text, userId!);

            if (comment == null) return NotFound("Ticket not found.");
            return Ok(comment);
        }

        [HttpGet("my")]
        public async Task<ActionResult<IEnumerable<TicketResponseDto>>> GetMyTickets()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var tickets = await _ticketService.GetMyTicketsAsync(userId);
            return Ok(tickets);
        }
    }
}
