using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLeaveManagementSystem.Data;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "Manager")]
public class ManagerController : Controller
{
    private readonly ApplicationDbContext _context;

    public ManagerController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Dashboard()
    {
        return View();
    }

    public IActionResult PendingLeaves()
    {
        var leaves = _context.LeaveRequests
            .Include(l => l.User)
            .Include(l => l.LeaveType)
            .Where(l => l.Status == "Pending")
            .ToList();

        return View(leaves);
    }

    // GET
    public IActionResult Review(int id)
    {
        var leave = _context.LeaveRequests
            .Include(l => l.User)
            .Include(l => l.LeaveType)
            .FirstOrDefault(l => l.Id == id);

        return View(leave);
    }

    // POST
    [HttpPost]
    public IActionResult Review(int id, string status, string remarks)
    {
        var leave = _context.LeaveRequests
            .FirstOrDefault(l => l.Id == id);

        if (leave == null)
            return RedirectToAction("PendingLeaves");

        leave.Status = status;
        leave.ManagerRemarks = remarks;

        // 🔥 Deduct balance ONLY if approved
        if (status == "Approved")
        {
            int totalDays = (leave.EndDate - leave.StartDate).Days + 1;

            var balance = _context.LeaveBalances
                .FirstOrDefault(lb =>
                    lb.UserId == leave.UserId &&
                    lb.LeaveTypeId == leave.LeaveTypeId);

            if (balance != null && balance.Balance >= totalDays)
            {
                balance.Balance -= totalDays;
            }
        }

        _context.SaveChanges();

        return RedirectToAction("PendingLeaves");
    }
}