using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lensvet.Worker.Data;
using Lensvet.Worker.Models;

namespace Lensvet.Worker.Controllers;

public class WorkerController : Controller
{
    private readonly AppDbContext _context;

    public WorkerController(AppDbContext context)
    {
        _context = context;
    }

    // ==================== LOGIN ====================
    [HttpGet]
    public IActionResult Login()
    {
        if (HttpContext.Session.GetInt32("WorkerId").HasValue)
            return RedirectToAction("Dashboard");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string username, string password)
    {
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.PersonnelNumber == username && e.IsActive);

        if (employee != null && password == "123456")
        {
            HttpContext.Session.SetInt32("WorkerId", employee.Id);
            HttpContext.Session.SetString("WorkerName", $"{employee.LastName} {employee.FirstName}");
            HttpContext.Session.SetString("WorkerPosition", employee.Position);
            return RedirectToAction("Dashboard");
        }

        ViewBag.Error = "Invalid username or password";
        return View();
    }

    // ==================== DASHBOARD ====================
    public async Task<IActionResult> Dashboard()
    {
        var workerId = HttpContext.Session.GetInt32("WorkerId");
        if (!workerId.HasValue) return RedirectToAction("Login");

        var worker = await _context.Employees.FindAsync(workerId.Value);
        if (worker == null) return RedirectToAction("Login");

        var completedStatus = await _context.RequestStatuses.FirstOrDefaultAsync(s => s.Code == "CMP");
        int completedStatusId = completedStatus?.Id ?? 4;

        // Активные заявки
        var myRequests = await _context.RepairRequests
            .Include(r => r.RequestType)
            .Include(r => r.District)
            .Include(r => r.Status)
            .Where(r => r.AssignedToEmployeeId == workerId && r.StatusId != completedStatusId)
            .OrderBy(r => r.PriorityLevel)
            .ThenBy(r => r.CreatedAt)
            .ToListAsync();

        // Статистика
        var completedCount = await _context.RepairRequests
            .CountAsync(r => r.AssignedToEmployeeId == workerId && r.StatusId == completedStatusId);

        var myComments = await _context.RequestComments
            .Where(c => c.EmployeeId == workerId)
            .ToListAsync();

        var avgRating = myComments.Count > 0 ? myComments.Average(c => c.Comment.Length % 5 + 1).ToString("F1") : "0";

        ViewBag.WorkerName = $"{worker.LastName} {worker.FirstName}";
        ViewBag.WorkerPosition = worker.Position;
        ViewBag.ActiveCount = myRequests.Count;
        ViewBag.CompletedCount = completedCount;
        ViewBag.AvgRating = avgRating;

        return View(myRequests);
    }

    // ==================== SUBMIT REPORT ====================
    [HttpPost]
    public async Task<IActionResult> SubmitReport(int requestId, string report)
    {
        var request = await _context.RepairRequests.FindAsync(requestId);
        if (request != null)
        {
            request.CompletionReport = report;
            request.CompletedAt = DateTime.Now;

            var completedStatus = await _context.RequestStatuses.FirstOrDefaultAsync(s => s.Code == "CMP");
            if (completedStatus != null)
                request.StatusId = completedStatus.Id;

            // Освобождаем работника
            var employee = await _context.Employees.FindAsync(request.AssignedToEmployeeId);
            if (employee != null)
                employee.IsAvailable = true;

            await _context.SaveChangesAsync();
            TempData["Success"] = "Report submitted successfully!";
        }
        return RedirectToAction("Dashboard");
    }

    // ==================== HISTORY ====================
    public async Task<IActionResult> History()
    {
        var workerId = HttpContext.Session.GetInt32("WorkerId");
        if (!workerId.HasValue) return RedirectToAction("Login");

        var completedStatus = await _context.RequestStatuses.FirstOrDefaultAsync(s => s.Code == "CMP");
        int completedStatusId = completedStatus?.Id ?? 4;

        var completed = await _context.RepairRequests
            .Include(r => r.RequestType)
            .Include(r => r.District)
            .Where(r => r.AssignedToEmployeeId == workerId && r.StatusId == completedStatusId)
            .OrderByDescending(r => r.CompletedAt)
            .ToListAsync();

        return View(completed);
    }

    // ==================== REVIEWS ====================
    public async Task<IActionResult> Reviews()
    {
        var workerId = HttpContext.Session.GetInt32("WorkerId");
        if (!workerId.HasValue) return RedirectToAction("Login");

        var myComments = await _context.RequestComments
            .Include(c => c.Request)
            .Where(c => c.EmployeeId == workerId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return View(myComments);
    }

    // ==================== PROFILE ====================
    public async Task<IActionResult> Profile()
    {
        var workerId = HttpContext.Session.GetInt32("WorkerId");
        if (!workerId.HasValue) return RedirectToAction("Login");

        var worker = await _context.Employees.FindAsync(workerId.Value);
        if (worker == null) return RedirectToAction("Login");

        var completedStatus = await _context.RequestStatuses.FirstOrDefaultAsync(s => s.Code == "CMP");
        int completedStatusId = completedStatus?.Id ?? 4;

        var completedCount = await _context.RepairRequests
            .CountAsync(r => r.AssignedToEmployeeId == workerId && r.StatusId == completedStatusId);

        var myComments = await _context.RequestComments
            .Where(c => c.EmployeeId == workerId)
            .ToListAsync();

        var avgRating = myComments.Count > 0 ? myComments.Average(c => c.Comment.Length % 5 + 1).ToString("F1") : "0";

        ViewBag.CompletedCount = completedCount;
        ViewBag.ReviewCount = myComments.Count;
        ViewBag.AvgRating = avgRating;

        return View(worker);
    }

    // ==================== LOGOUT ====================
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }

    // ==================== ERROR ====================
    public IActionResult Error()
    {
        return View();
    }
}