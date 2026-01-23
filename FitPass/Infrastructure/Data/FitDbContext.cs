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

                entity.Property(x => x.Id)
                      .HasColumnName("id");

                entity.Property(x => x.Code)
                      .HasColumnName("code");

                entity.HasIndex(x => x.Code)
                      .IsUnique();

                entity.Property(x => x.Name)
                      .HasColumnName("name")
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(x => x.Document)
                      .HasColumnName("document")
                      .IsRequired()
                      .HasMaxLength(20);

                entity.Property(x => x.PhoneNumber)
                      .HasColumnName("phone_number")
                      .IsRequired()
                      .HasMaxLength(20);

                entity.Property(x => x.BirthDate)
                      .HasColumnName("birth_date")
                      .IsRequired();

                entity.Property(x => x.Status)
                      .HasColumnName("status")
                      .HasConversion<string>()
                      .IsRequired();

                entity.Property(x => x.Gender)
                      .HasColumnName("gender")
                      .HasConversion<string>()
                      .IsRequired();

                entity.Property(x => x.Email)
                      .HasColumnName("email")
                      .HasMaxLength(150);

                entity.Property(x => x.Address)
                      .HasColumnName("address")
                      .HasMaxLength(200);

                entity.Property(x => x.City)
                      .HasColumnName("city")
                      .HasMaxLength(100);

                entity.Property(x => x.State)
                      .HasColumnName("state")
                      .HasMaxLength(50);

                entity.Property(x => x.ZipCode)
                      .HasColumnName("zip_code")
                      .HasMaxLength(20);

                entity.Property(x => x.IsDeleted)
                      .HasColumnName("is_deleted");

                entity.Property(x => x.CreatedAt)
                      .HasColumnName("created_at");

                entity.Property(x => x.UpdatedAt)
                      .HasColumnName("updated_at");

                entity.Ignore(x => x.Age);

                entity.HasQueryFilter(x => !x.IsDeleted);
            });

            builder.Entity<User>(entity =>
            {
                entity.ToTable("users");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id)
                      .HasColumnName("id");

                entity.Property(x => x.Email)
                      .HasColumnName("email")
                      .IsRequired()
                      .HasMaxLength(150);

                entity.HasIndex(x => x.Email)
                      .IsUnique();

                entity.Property(x => x.PasswordHash)
                      .HasColumnName("password_hash")
                      .IsRequired()
                      .HasMaxLength(250);

                entity.Property(x => x.Role)
                      .HasColumnName("role")
                      .HasConversion<string>()
                      .IsRequired();


                entity.Property(x => x.IsActive)
                      .HasColumnName("is_active")
                      .IsRequired();

                entity.Property(x => x.CreatedAt)
                      .HasColumnName("created_at")
                      .IsRequired();

                entity.Property(x => x.UpdatedAt)
                      .HasColumnName("updated_at")
                      .IsRequired();

                entity.HasQueryFilter(x => x.IsActive);
            });
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
