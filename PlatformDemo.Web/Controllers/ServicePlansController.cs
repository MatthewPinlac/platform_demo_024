using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlatformDemo.Data.Data;
using PlatformDemo.Web.Models;
using System.Text;

namespace PlatformDemo.Web.Controllers
{
    /// <summary>
    /// Controller for managing and displaying Service Plans
    /// </summary>
    public class ServicePlansController(
        ApplicationDbContext context,
        ILogger<ServicePlansController> logger)
        : Controller
    {
        /// <summary>
        /// Display list of all service plans with their timesheet counts
        /// Requirement: Each service plan must show on a single line, even if it does not have related timesheets
        /// </summary>
        public async Task<IActionResult> Index(string searchTerm = "", string sortBy = "DateOfPurchase",
            string sortOrder = "desc")
        {
            try
            {
                // 1. Explicitly start with IQueryable
                var baseQuery = context.ServicePlans.AsNoTracking();

                // 2. Project directly into the ViewModel
                // We do this first so we can filter/sort on the ViewModel properties
                var query = baseQuery.Select(sp => new ServicePlanViewModel
                {
                    ServicePlanId = sp.ServicePlanId,
                    PlanName = sp.PlanName,
                    PlanType = sp.PlanType ?? "N/A",
                    DateOfPurchase = sp.DateOfPurchase,
                    IsActive = sp.IsActive,
                    TimesheetCount = sp.Timesheets.Count(),
                    TotalHoursWorked = sp.Timesheets.Sum(t =>
                        EF.Functions.DateDiffMinute(t.DateTimeStart, t.DateTimeEnd) / 60.0),
                    LastTimesheetDate = sp.Timesheets.Max(t => (DateTime?)t.DateTimeEnd)
                });

                // 3. Apply filters (MUST re-assign back to 'query')
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    // Use .ToLower() to ensure search is case-insensitive on all DB providers
                    var term = searchTerm.ToLower();
                    query = query.Where(vm => vm.PlanName.ToLower().Contains(term) ||
                                              vm.PlanType.ToLower().Contains(term));
                }

                // 4. Sorting (MUST re-assign back to 'query')
                query = sortBy switch
                {
                    "PlanName" => sortOrder == "asc"
                        ? query.OrderBy(vm => vm.PlanName)
                        : query.OrderByDescending(vm => vm.PlanName),
                    "TimesheetCount" => sortOrder == "asc"
                        ? query.OrderBy(vm => vm.TimesheetCount)
                        : query.OrderByDescending(vm => vm.TimesheetCount),
                    "PlanType" => sortOrder == "asc"
                        ? query.OrderBy(vm => vm.PlanType)
                        : query.OrderByDescending(vm => vm.PlanType),
                    "ServicePlanId" => sortOrder == "asc"
                        ? query.OrderBy(vm => vm.ServicePlanId)
                        : query.OrderByDescending(vm => vm.ServicePlanId),
                    _ => sortOrder == "asc"
                        ? query.OrderBy(vm => vm.DateOfPurchase)
                        : query.OrderByDescending(vm => vm.DateOfPurchase)
                };

                // 5. Materialize
                var viewModels = await query.ToListAsync();

                // 6. MetaData for the Dashboard
                ViewData["TotalPlans"] = viewModels.Count;
                ViewData["ActivePlans"] = viewModels.Count(vm => vm.IsActive);
                ViewData["TotalTimesheets"] = viewModels.Sum(vm => vm.TimesheetCount);
                ViewData["AvgTimesheetsPerPlan"] = viewModels.Count > 0
                    ? Math.Round(viewModels.Average(vm => vm.TimesheetCount), 1)
                    : 0;

                ViewData["CurrentSort"] = sortBy;
                ViewData["CurrentOrder"] = sortOrder;
                ViewData["SearchTerm"] = searchTerm;

                return View(viewModels);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while retrieving service plans");
                return View(new List<ServicePlanViewModel>());
            }
        }

        /// <summary>
        /// Display details of a specific service plan including all timesheets
        /// Enhancement: Drill-down view for detailed timesheet information
        /// </summary>
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();

            var servicePlan = await context.ServicePlans
                .Include(sp => sp.Timesheets)
                .AsNoTracking()
                .FirstOrDefaultAsync(sp => sp.ServicePlanId == id);

            if (servicePlan == null) return NotFound();

            return View(servicePlan);
        }

        /// <summary>
        /// Export service plans data to CSV
        /// Enhancement: Data export functionality for reporting
        /// </summary>
        public async Task<IActionResult> ExportToCsv()
        {
            try
            {
                var servicePlans = await context.ServicePlans
                    .Include(sp => sp.Timesheets)
                    .AsNoTracking()
                    .OrderByDescending(sp => sp.DateOfPurchase)
                    .ToListAsync();

                var csv = new StringBuilder();
                csv.AppendLine("Service Plan ID,Plan Name,Plan Type,Purchase Date,Active,Timesheet Count,Total Hours");

                foreach (var sp in servicePlans)
                {
                    var totalHours = sp.Timesheets.Sum(t => (t.DateTimeEnd - t.DateTimeStart).TotalHours);
                    csv.AppendLine($"{sp.ServicePlanId}," +
                                   $"\"{sp.PlanName}\"," +
                                   $"\"{sp.PlanType ?? "N/A"}\"," +
                                   $"{sp.DateOfPurchase:yyyy-MM-dd}," +
                                   $"{sp.IsActive}," +
                                   $"{sp.Timesheets.Count}," +
                                   $"{totalHours:F2}");
                }

                var bytes = Encoding.UTF8.GetBytes(csv.ToString());
                return File(bytes, "text/csv", $"ServicePlans_{DateTime.Now:yyyyMMdd}.csv");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while exporting service plans to CSV");
                TempData["ErrorMessage"] = "An error occurred while exporting data.";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Get statistics data for charts (JSON endpoint)
        /// Enhancement: API endpoint for dynamic chart rendering
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetStatistics()
        {
            try
            {
                var servicePlans = await context.ServicePlans
                    .Include(sp => sp.Timesheets)
                    .AsNoTracking()
                    .ToListAsync();

                var statistics = new
                {
                    plansByType = servicePlans
                        .GroupBy(sp => sp.PlanType ?? "N/A")
                        .Select(g => new { Type = g.Key, Count = g.Count() })
                        .OrderBy(x => x.Type),
                    timesheetDistribution = servicePlans
                        .Select(sp => new
                        {
                            PlanName = sp.PlanName.Length > 20
                                ? sp.PlanName.Substring(0, 20) + "..."
                                : sp.PlanName,
                            TimesheetCount = sp.Timesheets.Count
                        })
                        .OrderByDescending(x => x.TimesheetCount)
                        .Take(10),
                    totalTimesheets = servicePlans.Sum(sp => sp.Timesheets.Count),
                    totalPlans = servicePlans.Count,
                    activePlans = servicePlans.Count(sp => sp.IsActive)
                };

                return Json(statistics);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while retrieving statistics");
                return StatusCode(500, new { error = "An error occurred while loading statistics" });
            }
        }
    }
}