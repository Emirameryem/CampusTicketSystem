using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using CampusTicketSystem.DTOs;
using CampusTicketSystem.Models;
using CampusTicketSystem.Services;
using System.Linq;
using System.Threading.Tasks;

namespace CampusTicketSystem.Controllers
{
    [Authorize]
    public class TicketsController : Controller
    {
        private readonly ITicketService _ticketService;
        private readonly IDepartmentService _departmentService;
        private readonly ICommentService _commentService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IReportService _reportService;

        public TicketsController(
            ITicketService ticketService,
            IDepartmentService departmentService,
            ICommentService commentService,
            UserManager<ApplicationUser> userManager,
            IReportService reportService)
        {
            _ticketService = ticketService;
            _departmentService = departmentService;
            _commentService = commentService;
            _userManager = userManager;
            _reportService = reportService;
        }

        /// <summary>
        /// ViewBag.Departments için ortak helper
        /// </summary>
        private async Task SetDepartmentsViewBagAsync()
        {
            var departments = await _departmentService.GetAllDepartmentsAsync();

            ViewBag.Departments = departments
                .Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = d.Name
                })
                .ToList();
        }

        // GET: Tickets
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            List<TicketDto> tickets = new();

            if (user.Role == UserRole.Admin)
            {
                tickets = await _ticketService.GetAllTicketsAsync();
            }
            else if (user.Role == UserRole.Department)
            {
                tickets = await _ticketService.GetTicketsByDepartmentAsync(user.DepartmentId ?? 0);
            }
            else if (user.Role == UserRole.Support)
            {
                tickets = await _ticketService.GetTicketsAssignedToUserAsync(user.Id);
            }
            else
            {
                tickets = await _ticketService.GetTicketsByUserAsync(user.Id);
            }

            return View(tickets);
        }

        // GET: Tickets/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var ticket = await _ticketService.GetTicketByIdAsync(id.Value);
            if (ticket == null)
                return NotFound();

            var comments = await _commentService.GetCommentsByTicketAsync(id.Value);
            ViewBag.Comments = comments;

            await SetDepartmentsViewBagAsync();

            return View(ticket);
        }

        // GET: Tickets/Create
        public async Task<IActionResult> Create()
        {
            await SetDepartmentsViewBagAsync();
            return View();
        }

        // POST: Tickets/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTicketDto createTicketDto)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                    return Unauthorized();

                var ticket = await _ticketService.CreateTicketAsync(createTicketDto, user.Id);
                if (ticket != null)
                    return RedirectToAction(nameof(Details), new { id = ticket.Id });
            }

            // ModelState geçersizse dropdown tekrar dolmalý
            await SetDepartmentsViewBagAsync();
            return View(createTicketDto);
        }

        // GET: Tickets/Edit/5
        [Authorize(Roles = "Admin,Department,Support")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var ticket = await _ticketService.GetTicketByIdAsync(id.Value);
            if (ticket == null)
                return NotFound();

            var updateDto = new UpdateTicketDto
            {
                Title = ticket.Title,
                Description = ticket.Description,
                Priority = ticket.Priority
            };

            return View(updateDto);
        }

        // POST: Tickets/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Department,Support")]
        public async Task<IActionResult> Edit(int id, UpdateTicketDto updateTicketDto)
        {
            if (ModelState.IsValid)
            {
                var ticket = await _ticketService.UpdateTicketAsync(id, updateTicketDto);
                if (ticket != null)
                    return RedirectToAction(nameof(Details), new { id = ticket.Id });
            }

            return View(updateTicketDto);
        }

        // POST: Tickets/UpdateStatus
        [HttpPost]
        [Authorize(Roles = "Admin,Department,Support")]
        public async Task<IActionResult> UpdateStatus(int id, TicketStatus status)
        {
            var ticket = await _ticketService.UpdateTicketStatusAsync(id, status);
            if (ticket != null)
                return RedirectToAction(nameof(Details), new { id = id });

            return NotFound();
        }

        // POST: Tickets/Assign
        [HttpPost]
        [Authorize(Roles = "Admin,Department")]
        public async Task<IActionResult> Assign(int id, string assignedToUserId)
        {
            var ticket = await _ticketService.AssignTicketAsync(id, assignedToUserId);
            if (ticket != null)
                return RedirectToAction(nameof(Details), new { id = id });

            return NotFound();
        }

        // GET: Tickets/Filter
        public async Task<IActionResult> Filter(int? departmentId, TicketStatus? status, TicketPriority? priority)
        {
            var tickets = await _ticketService.FilterTicketsAsync(departmentId, status, priority);

            await SetDepartmentsViewBagAsync();
            ViewBag.SelectedDepartment = departmentId;
            ViewBag.SelectedStatus = status;
            ViewBag.SelectedPriority = priority;

            return View(nameof(Index), tickets);
        }

        // GET: Tickets/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var ticket = await _ticketService.GetTicketByIdAsync(id.Value);
            if (ticket == null)
                return NotFound();

            return View(ticket);
        }

        // POST: Tickets/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _ticketService.DeleteTicketAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

