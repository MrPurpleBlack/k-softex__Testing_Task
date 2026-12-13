using Microsoft.EntityFrameworkCore;

namespace Loans_Api.Data;

public sealed class LoansDbContext(DbContextOptions<LoansDbContext> options)
    : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Loan> Loans => Set<Loan>();

    public DbSet<Template> Templates => Set<Template>();

    public DbSet<Notification> Notifications => Set<Notification>();

    public DbSet<NotificationResponse> NotificationResponses => Set<NotificationResponse>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customers");
            entity.HasKey(customer => customer.CreditNumber);
            entity.Property(customer => customer.CreditNumber).IsRequired();
            entity.Property(customer => customer.Name).IsRequired();
            entity.Property(customer => customer.PhoneNumber).IsRequired();
        });

        modelBuilder.Entity<Loan>(entity =>
        {
            entity.ToTable("Loans");
            entity.HasKey(loan => loan.Id);
            entity.Property(loan => loan.Id).ValueGeneratedOnAdd();
            entity.Property(loan => loan.CreditNumber).IsRequired();
            entity.Property(loan => loan.Amount)
                .HasPrecision(18, 2)
                .IsRequired();
            entity.Property(loan => loan.Currency)
                .HasMaxLength(3)
                .IsRequired();
            entity.Property(loan => loan.DueDate).IsRequired();

            entity.HasOne(loan => loan.Customer)
                .WithMany(customer => customer.Loans)
                .HasForeignKey(loan => loan.CreditNumber)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Template>(entity =>
        {
            entity.ToTable("Templates");
            entity.HasKey(template => template.Type);
            entity.Property(template => template.Type).IsRequired();
            entity.Property(template => template.TemplateText).IsRequired();
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.ToTable("Notifications");
            entity.HasKey(notification => notification.Id);
            entity.Property(notification => notification.Id).ValueGeneratedOnAdd();
            entity.Property(notification => notification.CreditNumber).IsRequired();
            entity.Property(notification => notification.Type).IsRequired();
            entity.Property(notification => notification.SentDateUtc).IsRequired();

            entity.HasOne(notification => notification.Customer)
                .WithMany()
                .HasForeignKey(notification => notification.CreditNumber)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(notification => notification.Template)
                .WithMany()
                .HasForeignKey(notification => notification.Type)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<NotificationResponse>(entity =>
        {
            entity.ToTable("NotificationResponses");
            entity.HasKey(response => response.Id);
            entity.Property(response => response.Id).ValueGeneratedOnAdd();
            entity.Property(response => response.CreditNumber).IsRequired();
            entity.Property(response => response.Provider).IsRequired();
            entity.Property(response => response.ProviderMessageId).IsRequired();
            entity.Property(response => response.Status).IsRequired();
            entity.Property(response => response.StatusDatetimeUtc).IsRequired();
            entity.Property(response => response.CreatedAtUtc).IsRequired();

            entity.HasOne(response => response.Customer)
                .WithMany()
                .HasForeignKey(response => response.CreditNumber)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
