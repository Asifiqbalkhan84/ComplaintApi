using ComplaintApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ComplaintApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Complaint> Complaints => Set<Complaint>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.HasSequence<int>("TicketSeq").StartsAt(1001).IncrementsBy(1);

        b.Entity<AppUser>(e =>
        {
            e.ToTable("Users");
            e.HasIndex(u => u.Username).IsUnique();
            e.Property(u => u.Username).HasMaxLength(50).IsRequired();
            e.Property(u => u.PasswordHash).HasMaxLength(100).IsRequired();
            e.Property(u => u.FullName).HasMaxLength(100).IsRequired();
            e.Property(u => u.Role).HasMaxLength(20).IsRequired();
        });

        b.Entity<Complaint>(e =>
        {
            e.ToTable("Complaints");
            e.Property(c => c.TicketNumber).HasMaxLength(20)
                .HasDefaultValueSql("'CMP-' + CONVERT(varchar(10), NEXT VALUE FOR TicketSeq)")
                .ValueGeneratedOnAdd();
            e.HasIndex(c => c.TicketNumber).IsUnique();
            e.Property(c => c.Title).HasMaxLength(150).IsRequired();
            e.Property(c => c.Description).HasMaxLength(2000).IsRequired();
            e.Property(c => c.AdminRemark).HasMaxLength(1000);
            e.Property(c => c.Category).HasConversion<string>().HasMaxLength(20);
            e.Property(c => c.Priority).HasConversion<string>().HasMaxLength(20);
            e.Property(c => c.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne(c => c.User).WithMany(u => u.Complaints)
                .HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(c => c.UserId);
            e.HasIndex(c => c.Status);
        });
    }
}
