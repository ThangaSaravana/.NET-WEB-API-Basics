namespace JobApi.Controllers;

using JobApi.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class JobApiController : ControllerBase
{
    [HttpGet("GetJobs")]
    public IActionResult GetJobs()
    {
        List<JobDescription> jobdesc = new List<JobDescription>
         {
            new JobDescription {Id = 1,Description = "backend developer"},
            new JobDescription {Id = 2,Description = "frontend developer"},
            new JobDescription {Id = 3,Description = "fullstack developer"},
         };

        return Ok(jobdesc);
    }
}