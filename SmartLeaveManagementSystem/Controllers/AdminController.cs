using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLeaveManagementSystem.Data;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{

    public IActionResult Dashboard()
    {
        return View();
    }

    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult ManageLeaveBalance()
    {
        ViewBag.Users = _context.Users
            .Where(u => u.Role.RoleName == "Employee")
            .ToList();

        ViewBag.LeaveTypes = _context.LeaveTypes.ToList();

        return View();
    }

    [HttpPost]
    public IActionResult ManageLeaveBalance(int userId, int leaveTypeId, int balance)
    {
        var existing = _context.LeaveBalances
            .FirstOrDefault(lb => lb.UserId == userId && lb.LeaveTypeId == leaveTypeId);

        if (existing != null)
        {
            existing.Balance = balance;
        }
        else
        {
            LeaveBalance lb = new LeaveBalance
            {
                UserId = userId,
                LeaveTypeId = leaveTypeId,
                Balance = balance
            };

            _context.LeaveBalances.Add(lb);
        }

        _context.SaveChanges();

        return RedirectToAction("ManageLeaveBalance");
    }

}