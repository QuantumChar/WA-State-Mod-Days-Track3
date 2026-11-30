using System.Text.Json;
using EcologyJobs.Web.Models;

namespace EcologyJobs.Web.Services;

public class SampleJobCatalog
{
    private readonly string _dataPath;

    public SampleJobCatalog(IWebHostEnvironment environment)
    {
        _dataPath = Path.Combine(environment.ContentRootPath, "Data", "sample-jobs.json");
    }

    public async Task<List<JobPosting>> GetJobsAsync()
    {
        await using var stream = File.OpenRead(_dataPath);
        var jobs = await JsonSerializer.DeserializeAsync<List<JobPosting>>(stream)
            ?? throw new InvalidDataException("The workshop job catalog must contain an array.");

        if (jobs.Count == 0 ||
            jobs.Any(job => string.IsNullOrWhiteSpace(job.Id) || string.IsNullOrWhiteSpace(job.Title)) ||
            jobs.Select(job => job.Id).Distinct(StringComparer.Ordinal).Count() != jobs.Count)
        {
            throw new InvalidDataException("The workshop job catalog requires jobs with unique IDs and titles.");
        }

        return jobs;
    }
}
