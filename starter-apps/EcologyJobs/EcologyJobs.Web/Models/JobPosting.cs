namespace EcologyJobs.Web.Models;

public class JobPosting
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Salary { get; set; } = string.Empty;
    public string PostingDate { get; set; } = string.Empty;
    public string ClosingDate { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public bool Applied { get; set; }
}
