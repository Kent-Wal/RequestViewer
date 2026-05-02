using Microsoft.EntityFrameworkCore;

namespace RequestViewer.Models
{
    public class RequestContext : DbContext
    {
        public RequestContext(DbContextOptions<RequestContext> options) : base(options)
        {
        }

        public DbSet<Request> Requests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Request>(entity =>
            {
                entity.ToTable("Requests");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.FirstName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.LastName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Department)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.RequestDescription)
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasColumnName("Request");

                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasDefaultValue(false);

                entity.Property(e => e.TimeRequested)
                    .IsRequired();
            });
        }
    }
}
