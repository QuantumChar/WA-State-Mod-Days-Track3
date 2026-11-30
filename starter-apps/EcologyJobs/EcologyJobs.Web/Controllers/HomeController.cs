using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EcologyJobs.Web.Data;
using EcologyJobs.Web.Models;
using EcologyJobs.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace EcologyJobs.Web.Controllers;

public class HomeController : Controller
{
    private readonly SampleJobCatalog _catalog;
    private readonly AppDbContext _db;

    public HomeController(SampleJobCatalog catalog, AppDbContext db)
    {
        _catalog = catalog;
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var jobs = await _catalog.GetJobsAsync();
        var appliedIds = (await _db.AppliedJobs
            .Select(a => a.JobId)
            .ToListAsync())
            .ToHashSet();

        foreach (var job in jobs)
        {
            job.Applied = appliedIds.Contains(job.Id);
        }

        return View(jobs);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleApplied([FromBody] ToggleAppliedRequest request)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(request.JobId))
            return BadRequest("A sample job ID is required.");

        if (!(await _catalog.GetJobsAsync()).Any(job => job.Id == request.JobId))
            return BadRequest("The job ID is not in the sample catalog.");

        var existing = await _db.AppliedJobs.FindAsync(request.JobId);

        if (request.Applied)
        {
            if (existing == null)
            {
                _db.AppliedJobs.Add(new AppliedJob { JobId = request.JobId });
                await _db.SaveChangesAsync();
            }
        }
        else
        {
            if (existing != null)
            {
                _db.AppliedJobs.Remove(existing);
                await _db.SaveChangesAsync();
            }
        }

        return Ok();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

public class ToggleAppliedRequest
{
    public string JobId { get; set; } = string.Empty;
    public bool Applied { get; set; }
}
