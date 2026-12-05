namespace SmartNest.Entities.Dtos;

public class DailyCountDto
{
    public DateTime Date { get; set; }
    public int Count { get; set; }
}

public class AdminDashboardDto
{
    public int TotalUsers { get; set; }
    public int Agents { get; set; }
    public int TotalProperties { get; set; }
    public int Pending { get; set; }
    public int Approved { get; set; }
    public int Rejected { get; set; }
    public int Inquiries { get; set; }
    public int BlockedUsers { get; set; }
    public List<DailyCountDto> AddedLast7Days { get; set; } = new();
    public List<PendingPropertyDto> LatestPending { get; set; } = new();
}
