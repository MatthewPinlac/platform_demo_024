using System.ComponentModel.DataAnnotations;

namespace PlatformDemo.Data.Models;

public sealed class Timesheet
{
    [Key]
    public Guid TimesheetId { get; private set; }
    public Guid ServicePlanId { get; private set; }
    public DateTime DateTimeStart { get; private set; }
    public DateTime DateTimeEnd { get; private set; }
    public string Description { get; private set; } = string.Empty;

    public double HoursWorked => (DateTimeEnd - DateTimeStart).TotalHours;
    public ServicePlan? ServicePlan { get; private set; }

    private Timesheet() { }

    public Timesheet(Guid id, Guid servicePlanId, DateTime start, DateTime end, string description)
    {
        if (end <= start) throw new ArgumentException("End time must be after start time.");
        
        TimesheetId = id;
        ServicePlanId = servicePlanId;
        DateTimeStart = start;
        DateTimeEnd = end;
        Description = description;
    }
}