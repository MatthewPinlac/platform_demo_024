namespace PlatformDemo.Web.Models
{
    /// <summary>
    /// View model for displaying service plan information in the UI
    /// Decision: Using a view model to separate concerns and add computed properties
    /// This keeps the domain model clean while providing UI-specific functionality
    /// </summary>
    public class ServicePlanViewModel
    {
        public Guid ServicePlanId { get; set; } 
        
        public string PlanName { get; set; } = string.Empty;
        public string PlanType { get; set; } = string.Empty;
        public DateTime DateOfPurchase { get; set; }
        public bool IsActive { get; set; }
        public int TimesheetCount { get; set; }
        public double TotalHoursWorked { get; set; }
        public DateTime? LastTimesheetDate { get; set; }
        
        public string PurchaseDateDisplay => DateOfPurchase.ToString("MMM dd, yyyy");

        /// <summary>
        /// Human-readable time since purchase
        /// Enhancement: Better UX with relative time display
        /// </summary>
        public string TimeSincePurchase
        {
            get
            {
                var timeSpan = DateTime.Now - DateOfPurchase;
                if (timeSpan.TotalDays < 1)
                    return "Today";
                if (timeSpan.TotalDays < 2)
                    return "Yesterday";
                if (timeSpan.TotalDays < 7)
                    return $"{(int)timeSpan.TotalDays} days ago";
                if (timeSpan.TotalDays < 30)
                    return $"{(int)(timeSpan.TotalDays / 7)} weeks ago";
                if (timeSpan.TotalDays < 365)
                    return $"{(int)(timeSpan.TotalDays / 30)} months ago";
                return $"{(int)(timeSpan.TotalDays / 365)} years ago";
            }
        }

        /// <summary>
        /// Activity status based on timesheet count and recency
        /// Enhancement: Visual indicator of plan engagement
        /// </summary>
        public string ActivityStatus
        {
            get
            {
                if (TimesheetCount == 0)
                    return "Inactive";
                if (LastTimesheetDate.HasValue && (DateTime.Now - LastTimesheetDate.Value).TotalDays <= 7)
                    return "Very Active";
                if (LastTimesheetDate.HasValue && (DateTime.Now - LastTimesheetDate.Value).TotalDays <= 30)
                    return "Active";
                return "Low Activity";
            }
        }

        /// <summary>
        /// CSS class for activity badge color
        /// Enhancement: Color-coded status for better visualization
        /// </summary>
        public string ActivityBadgeClass
        {
            get
            {
                return ActivityStatus switch
                {
                    "Very Active" => "bg-success",
                    "Active" => "bg-primary",
                    "Low Activity" => "bg-warning",
                    _ => "bg-secondary"
                };
            }
        }
    }
}
