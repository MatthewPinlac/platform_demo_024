using System.ComponentModel.DataAnnotations;

namespace PlatformDemo.Data.Models;

public sealed class ServicePlan
{
    [Key] public Guid ServicePlanId { get; private set; }

    public DateTime DateOfPurchase { get; private set; }
    public string PlanName { get; private set; } = string.Empty;
    public string? PlanType { get; private set; }
    public bool IsActive { get; private set; }

    // DDD: Encapsulate the collection
    private readonly List<Timesheet> _timesheets = new();
    public IReadOnlyCollection<Timesheet> Timesheets => _timesheets.AsReadOnly();

    // Required for EF Core seeding and materialization
    private ServicePlan()
    {
    }

    // Public constructor for creating new plans
    public ServicePlan(Guid id, string planName, string? planType, DateTime purchaseDate, bool isActive = true)
    {
        ServicePlanId = id;
        PlanName = planName;
        PlanType = planType;
        DateOfPurchase = purchaseDate;
        IsActive = isActive;
    }

    // DDD: Logic to add a timesheet
    public void AddTimesheet(Timesheet timesheet)
    {
        if (!IsActive) throw new InvalidOperationException("Cannot add timesheets to an inactive plan.");
        _timesheets.Add(timesheet);
    }
}