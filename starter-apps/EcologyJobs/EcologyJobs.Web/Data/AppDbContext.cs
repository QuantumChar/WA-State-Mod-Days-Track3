using Microsoft.EntityFrameworkCore;
using EcologyJobs.Web.Models;

namespace EcologyJobs.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<AppliedJob> AppliedJobs => Set<AppliedJob>();
}
