namespace JobApi.Data;

using Microsoft.EntityFrameworkCore;
using JobApi.Models;


public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }

    public DbSet<JobDescription> job_descriptions => Set<JobDescription>();
}
