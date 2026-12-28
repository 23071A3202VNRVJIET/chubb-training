using Microsoft.EntityFrameworkCore;

public class project3Context(DbContextOptions<project3Context> options) : DbContext(options)
{
    public DbSet<project3.Models.Employee> Employee { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<project3.Models.Employee>()
            .Property(e => e.ID)
            .ValueGeneratedOnAdd();
    }
}
