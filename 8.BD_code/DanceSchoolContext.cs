using Microsoft.EntityFrameworkCore;

namespace DanceSchoolCrud;

/// <summary>Контекст существующей базы танцевальной школы.</summary>
public sealed class DanceSchoolContext : DbContext
{
    public DanceSchoolContext(string connectionString)
        : base(new DbContextOptionsBuilder<DanceSchoolContext>()
            .UseNpgsql(connectionString).Options)
    {
    }

    public DbSet<DanceStyle> Styles => Set<DanceStyle>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<DanceStyle>();
        entity.ToTable("dance_styles", "public");
        entity.HasKey(style => style.Id);
        entity.Property(style => style.Id)
            .HasColumnName("style_id").UseIdentityAlwaysColumn();
        entity.Property(style => style.Name)
            .HasColumnName("style_name").HasMaxLength(100)
            .IsRequired();
        entity.Property(style => style.Price)
            .HasColumnName("price").HasPrecision(10, 2);
        entity.Property(style => style.IsActive)
            .HasColumnName("is_active");
    }
}
