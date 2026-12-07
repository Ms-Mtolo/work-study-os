using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using WorkStudyOS.Core.Entities;

namespace WorkStudyOS.Infrastructure.Data;

/// <summary>
/// EF Core context. MySQL via Pomelo provider.
/// Tables: AspNetUsers (Identity) + Subjects, Topics, Assessments,
/// AvailabilityBlocks, WorkSchedules, StudySessions, StudyProgress.
/// </summary>
public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<Assessment> Assessments => Set<Assessment>();
    public DbSet<AvailabilityBlock> AvailabilityBlocks => Set<AvailabilityBlock>();
    public DbSet<WorkSchedule> WorkSchedules => Set<WorkSchedule>();
    public DbSet<StudySession> StudySessions => Set<StudySession>();
    public DbSet<StudyProgress> StudyProgress => Set<StudyProgress>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Subject>(e =>
        {
            e.HasIndex(s => new { s.UserId, s.Name });
            e.HasMany(s => s.Topics).WithOne(t => t.Subject)
                .HasForeignKey(t => t.SubjectId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(s => s.Assessments).WithOne(a => a.Subject)
                .HasForeignKey(a => a.SubjectId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Assessment>(e =>
        {
            e.HasIndex(a => new { a.UserId, a.DueDate });
        });

        builder.Entity<AvailabilityBlock>(e =>
        {
            e.HasIndex(b => new { b.UserId, b.Start, b.End });
        });

        builder.Entity<StudySession>(e =>
        {
            e.HasIndex(s => new { s.UserId, s.Start, s.End });
            e.HasOne(s => s.Subject).WithMany()
                .HasForeignKey(s => s.SubjectId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(s => s.Topic).WithMany()
                .HasForeignKey(s => s.TopicId).OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<StudyProgress>(e =>
        {
            e.HasIndex(p => new { p.UserId, p.SubjectId }).IsUnique();
            e.HasOne(p => p.Subject).WithMany()
                .HasForeignKey(p => p.SubjectId).OnDelete(DeleteBehavior.Cascade);
        });

        var daysConverter = new ValueConverter<List<int>, string>(
            v => string.Join(',', v),
            v => string.IsNullOrWhiteSpace(v)
                ? new List<int>()
                : v.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList());

        var daysComparer = new ValueComparer<List<int>>(
            (a, b) => a != null && b != null && a.SequenceEqual(b),
            c => c.Aggregate(0, (acc, v) => HashCode.Combine(acc, v)),
            c => c.ToList());

        builder.Entity<WorkSchedule>(e =>
        {
            e.HasIndex(w => w.UserId);
            e.Property(w => w.DaysOfWeek)
                .HasConversion(daysConverter)
                .Metadata.SetValueComparer(daysComparer);
        });
    }
}
