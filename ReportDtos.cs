namespace MaintenanceTracker.WinForms;

public class TechSummary
{
    public string Name { get; set; }
    public int WorkOrderCount { get; set; }
}

public class StatusOverall
{
    public string Status { get; set; }
    public int Count { get; set; }
}

public class StatusPerTech
{
    public string Name { get; set; }
    public int Open { get; set; }
    public int Closed { get; set; }
}

public class WeeklyHours
{
    public int Week { get; set; }
    public double TotalHours { get; set; }
}

public class TopPerf
{
    public string Name { get; set; }
    public int CompletedJobs { get; set; }
    public double AvgDays { get; set; }
}

public class BonusResult
{
    public DateTime? BusiestWeek { get; set; }
    public int BusiestClosed { get; set; }
    public int OverdueCount { get; set; }
}