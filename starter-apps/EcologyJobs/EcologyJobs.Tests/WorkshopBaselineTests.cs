using EcologyJobs.Web.Controllers;
using EcologyJobs.Web.Data;
using EcologyJobs.Web.Models;
using EcologyJobs.Web.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Xunit;

namespace EcologyJobs.Tests;

public class WorkshopBaselineTests
{
    [Fact]
    public async Task AppliedStateSurvivesReloadWithoutDuplicateRows()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection).Options);
        await db.Database.EnsureCreatedAsync();
        var catalog = new SampleJobCatalog(new TestEnvironment(AppContext.BaseDirectory));
        var id = (await catalog.GetJobsAsync())[0].Id;
        var controller = new HomeController(catalog, db);

        Assert.IsType<OkResult>(await controller.ToggleApplied(new() { JobId = id, Applied = true }));
        Assert.IsType<OkResult>(await controller.ToggleApplied(new() { JobId = id, Applied = true }));
        db.ChangeTracker.Clear();

        var reloaded = new HomeController(catalog, db);
        var view = Assert.IsType<ViewResult>(await reloaded.Index());
        var jobs = Assert.IsType<List<JobPosting>>(view.Model);
        Assert.True(Assert.Single(jobs, job => job.Id == id).Applied);
        Assert.Single(await db.AppliedJobs.ToListAsync());

        Assert.IsType<OkResult>(await reloaded.ToggleApplied(new() { JobId = id, Applied = false }));
        Assert.Empty(await db.AppliedJobs.ToListAsync());
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("NOT-A-SAMPLE-JOB")]
    public async Task InvalidJobDoesNotCreateAppliedState(string id)
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection).Options);
        await db.Database.EnsureCreatedAsync();
        var controller = new HomeController(
            new SampleJobCatalog(new TestEnvironment(AppContext.BaseDirectory)), db);

        Assert.IsType<BadRequestObjectResult>(
            await controller.ToggleApplied(new() { JobId = id, Applied = true }));
        Assert.Empty(await db.AppliedJobs.ToListAsync());
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("[{\"Id\":\"DUP\",\"Title\":\"A\"},{\"Id\":\"DUP\",\"Title\":\"B\"}]")]
    [InlineData("[{\"Id\":\"\",\"Title\":\"A\"}]")]
    public async Task InvalidCatalogFailsExplicitly(string json)
    {
        var root = Path.Combine(Path.GetTempPath(), $"moddays-catalog-{Guid.NewGuid():N}");
        Directory.CreateDirectory(Path.Combine(root, "Data"));
        try
        {
            await File.WriteAllTextAsync(Path.Combine(root, "Data", "sample-jobs.json"), json);
            var catalog = new SampleJobCatalog(new TestEnvironment(root));
            await Assert.ThrowsAsync<InvalidDataException>(() => catalog.GetJobsAsync());
        }
        finally
        {
            File.Delete(Path.Combine(root, "Data", "sample-jobs.json"));
            Directory.Delete(Path.Combine(root, "Data"));
            Directory.Delete(root);
        }
    }

    private sealed class TestEnvironment(string root) : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = "EcologyJobs.Tests";
        public string EnvironmentName { get; set; } = "Development";
        public string ContentRootPath { get; set; } = root;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public string WebRootPath { get; set; } = root;
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
    }
}
