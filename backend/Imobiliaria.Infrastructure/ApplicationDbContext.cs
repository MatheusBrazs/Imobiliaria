using Imobiliaria.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Imobiliaria.Infrastructure;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Apartamento> Apartamentos => Set<Apartamento>();
    public DbSet<Reserva> Reservas => Set<Reserva>();
    public DbSet<Venda> Vendas => Set<Venda>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Cliente
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Nome).IsRequired().HasMaxLength(150);
            entity.Property(c => c.Email).IsRequired().HasMaxLength(150);
        });

        // Apartamento
        modelBuilder.Entity<Apartamento>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Numero).IsRequired().HasMaxLength(20);
            entity.Property(a => a.Bloco).IsRequired().HasMaxLength(20);
            entity.Property(a => a.Status).IsRequired().HasMaxLength(20);
        });

        // Reserva
        modelBuilder.Entity<Reserva>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Status).IsRequired().HasMaxLength(20);

            entity.HasOne(r => r.Cliente)
                .WithMany(c => c.Reservas)
                .HasForeignKey(r => r.ClienteId);

            entity.HasOne(r => r.Apartamento)
                .WithMany(a => a.Reservas)
                .HasForeignKey(r => r.ApartamentoId);
        });

        // Venda
        modelBuilder.Entity<Venda>(entity =>
        {
            entity.HasKey(v => v.Id);
            entity.Property(v => v.Valor).IsRequired().HasColumnType("decimal(18,2)");

            entity.HasOne(v => v.Cliente)
                .WithMany(c => c.Vendas)
                .HasForeignKey(v => v.ClienteId);

            entity.HasOne(v => v.Apartamento)
                .WithMany(a => a.Vendas)
                .HasForeignKey(v => v.ApartamentoId);
        });
    }
}