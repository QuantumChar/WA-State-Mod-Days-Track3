using System.ComponentModel.DataAnnotations;

namespace EcologyJobs.Web.Models;

public class AppliedJob
{
    [Key]
    public string JobId { get; set; } = string.Empty;
    public DateTime AppliedDate { get; set; } = DateTime.UtcNow;
}
