using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLeaveManagementSystem.Models;
using SmartLeaveManagementSystem.Data;

namespace SmartLeaveManagementSystem.Controllers
{
    [Authorize(Roles = "Employee")]
    public class LeaveController : Controller
    {

        private readonly ApplicationDbContext _context;

        public LeaveController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Apply Leave
        public IActionResult Apply()
        {
            ViewBag.LeaveTypes = _context.LeaveTypes.ToList();
            return View();
        }

        // POST: Apply Leave
        [HttpPost]
        public IActionResult Apply(LeaveRequest leave)
        {
            if (ModelState.IsValid)
            {
                leave.Status = "Pending";

                // 🔥 Get logged-in UserId correctly
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);

                leave.UserId = userId;

                _context.LeaveRequests.Add(leave);
                _context.SaveChanges();

                return RedirectToAction("MyLeaves");
            }

            ViewBag.LeaveTypes = _context.LeaveTypes.ToList();
            return View(leave);
        }
        public IActionResult MyLeaves()
        {
       
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);

            var leaves = _context.LeaveRequests
                .Include(l => l.LeaveType)
                .Where(l => l.UserId == userId)
                .ToList();

            return View(leaves);
        }

        public IActionResult Cancel(int id)
        {
            var leave = _context.LeaveRequests.Find(id);

            if (leave != null && leave.Status == "Pending")
            {
                leave.Status = "Cancelled";
                _context.SaveChanges();
            }

            return RedirectToAction("MyLeaves");
        }

        public IActionResult LeaveBalance()
        {
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);

            var balances = _context.LeaveBalances
                .Include(lb => lb.LeaveType)
                .Where(lb => lb.UserId == userId)
                .ToList();

            return View(balances);
        }
    }
}
