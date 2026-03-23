public class LeaveBalance
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public int LeaveTypeId { get; set; }

    // 🔥 Add this
    public LeaveType? LeaveType { get; set; }

    public int Balance { get; set; }
}