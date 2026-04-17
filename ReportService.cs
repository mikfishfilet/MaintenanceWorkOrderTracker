using System;
using System.Linq;
using System.Collections.Generic;

namespace MaintenanceTracker.WinForms;

public class ReportService {
    //Technician Summary 
    public async Task<List<TechSummary>> TechnicianSummaryAsync(MaintenanceContext db)
    {
        return await Task.Run(() =>
        {
            return db.Technicians
                .Select(t => new TechSummary
                {
                    Name = t.Name,
                    WorkOrderCount = t.WorkOrders.Count
                })
                .ToList();
        });
    }

    //Status Summary 
    public async Task<(List<StatusOverall> overall, List<StatusPerTech>)> StatusSummaryAsync(MaintenanceContext db)
    {
        var overall = db.WorkOrders
            .GroupBy(w => w.Status)
            .Select(g => new StatusOverall
            {
                Status = g.Key,
                Count = g.Count()
            })
            .ToList();

        var perTech = db.Technicians
            .Select(t => new StatusPerTech
            {
                Name = t.Name,
                Open = t.WorkOrders.Count(w => w.Status == "Open"),
                Closed = t.WorkOrders.Count(w => w.Status == "Closed")
            })
            .ToList();

        return await Task.FromResult((overall, perTech));
    }
    //Weekly Labor 
    public async Task<List<WeeklyHours>> WeeklyLaborAsync(MaintenanceContext db)
    {
        var result = db.WorkOrders
            .GroupBy(w => System.Globalization.CultureInfo
                .CurrentCulture.Calendar.GetWeekOfYear(
                    w.RequestDate,
                    System.Globalization.CalendarWeekRule.FirstDay,
                    DayOfWeek.Monday))
            .Select(g => new WeeklyHours
            {
                Week = g.Key,
                TotalHours = g.Sum(x => x.HoursWorked)
            })
            .ToList();

        return await Task.FromResult(result);
    }

    //Top Performer 
    public async Task<TopPerf?> TopPerformerAsync(MaintenanceContext db, int minClosed)
    {
        var result = db.Technicians
            .Select(t => new TopPerf
            {
                Name = t.Name,
                CompletedJobs = t.WorkOrders.Count(w => w.Status == "Closed"),
                AvgDays =
                    t.WorkOrders
                    .Where(w => w.CompletionDate != null)
                    .Select(w => (w.CompletionDate!.Value - w.RequestDate).TotalDays)
                    .DefaultIfEmpty(0)
                    .Average()
            })
            .Where(x => x.CompletedJobs >= minClosed)
            .OrderByDescending(x => x.CompletedJobs)
            .ThenBy(x => x.AvgDays)
            .FirstOrDefault();

        return await Task.FromResult(result);
    }
    
    // Bonus 
    public async Task<BonusResult> BonusAsync(MaintenanceContext db)
    {
        var busiest = db.WorkOrders
            .Where(w => w.Status == "Closed")
            .GroupBy(w => w.CompletionDate!.Value.Date)
            .OrderByDescending(g => g.Count())
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .FirstOrDefault();

        var overdue = db.WorkOrders
            .Count(w => w.Status == "Open" &&
                        w.RequestDate < DateTime.UtcNow.AddDays(-7));

        return await Task.FromResult(new BonusResult
        {
            BusiestWeek = busiest?.Date,
            BusiestClosed = busiest?.Count ?? 0,
            OverdueCount = overdue
        });
    }
}
