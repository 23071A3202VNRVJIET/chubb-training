using Microsoft.EntityFrameworkCore;

public class project2Context(DbContextOptions<project2Context> options) : DbContext(options)
{
    public DbSet<project2.Models.Employee> Employee { get; set; } = default!;
}
