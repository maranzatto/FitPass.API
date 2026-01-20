using FitPass.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FitPass.Infrastructure.Data
{
    public class FitDbContext : DbContext
    {
        public FitDbContext(DbContextOptions<FitDbContext> options)
        : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Student>(entity =>
            {
                entity.ToTable("students");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id).HasColumnName("id");

                entity.Property(x => x.Name)
                      .HasColumnName("name")
                      .IsRequired()
                      .HasMaxLength(150);

                entity.HasIndex(x => x.Code)
                      .IsUnique();

                entity.Property(x => x.Document)
                      .HasColumnName("document")
                      .IsRequired()
                      .HasMaxLength(20);

                entity.Property(x => x.PhoneNumber)
                      .HasColumnName("phone_number")
                      .IsRequired()
                      .HasMaxLength(20);

                entity.Property(x => x.Status)
                      .HasColumnName("status")
                      .HasConversion<string>();

                entity.Property(x => x.Gender)
                      .HasColumnName("gender")
                      .HasConversion<string>();

                entity.HasQueryFilter(x => !x.IsDeleted);

                entity.Property(x => x.IsDeleted).HasColumnName("is_deleted");
                entity.Property(x => x.Code).HasColumnName("code");
                entity.Property(x => x.Age).HasColumnName("age");
                entity.Property(x => x.CreatedAt).HasColumnName("created_at");
                entity.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            });
        }

        public DbSet<Student> Students { get; set; }
    }
}
