using Microsoft.EntityFrameworkCore;

namespace Loans_Api.Data;

public sealed class LoansDbContext(DbContextOptions<LoansDbContext> options)
    : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Loan> Loans => Set<Loan>();

    public DbSet<Template> Templates => Set<Template>();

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
            entity.Property(loan => loan.DueDate).IsRequired();

            entity.HasOne(loan => loan.Customer)
                .WithMany(customer => customer.Loans)
                .HasForeignKey(loan => loan.CreditNumber)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Template>(entity =>
        {
            entity.ToTable("Templates");
            entity.HasKey(template => template.TypeName);
            entity.Property(template => template.TypeName).IsRequired();
            entity.Property(template => template.TemplateText).IsRequired();
        });
    }
}
