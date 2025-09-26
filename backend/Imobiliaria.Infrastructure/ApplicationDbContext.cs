using Imobiliaria.Domain.Entities.Apartamentos;
using Imobiliaria.Domain.Entities.Clientes;
using Imobiliaria.Domain.Entities.Reservas;
using Imobiliaria.Domain.Entities.Vendas;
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
            entity.ToTable("Clientes");

            entity.HasKey(c => c.Id);

            entity.Property(e => e.Id)
                .IsRequired()
                .ValueGeneratedNever();

            entity.Property(c => c.Nome)
                .IsRequired()
                .HasMaxLength(120);

            entity.Property(c => c.Email)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(c => c.Cpf)
                .IsRequired()
                .HasMaxLength(11);
        });

        // Apartamento
        modelBuilder.Entity<Apartamento>(entity =>
        {
            entity.ToTable("Apartamentos");

            entity.HasKey(a => a.Id);

            entity.Property(e => e.Id)
                .IsRequired()
                .ValueGeneratedNever();

            entity.Property(a => a.Numero)
                .IsRequired();

            entity.Property(a => a.Bloco)
                .IsRequired()
                .HasMaxLength(10);

            entity.Property(a => a.Status)
                .HasConversion(
                    v => v.ToString(),
                    v => (StatusApartamento)Enum.Parse(typeof(StatusApartamento), v));
        });

        // Seed inicial de Apartamentos
        modelBuilder.Entity<Apartamento>().HasData(
            new Apartamento
            {
                Id = new Guid("3d8a0b6b-2a6d-4d1e-8d8a-1f7c19e4e201"),
                Numero = 101,
                Bloco = "A",
                Status = StatusApartamento.Disponivel
            },
            new Apartamento
            {
                Id = new Guid("b47f0a34-0ef1-4a64-9b13-52a9f37e3a5c"),
                Numero = 202,
                Bloco = "A",
                Status = StatusApartamento.Reservado
            },
            new Apartamento
            {
                Id = new Guid("e6b39c5f-89d5-49c7-a021-43ff6d7f0f42"),
                Numero = 301,
                Bloco = "B",
                Status = StatusApartamento.Vendido

            }
        );

        // Reserva
        modelBuilder.Entity<Reserva>(entity =>
        {
            entity.ToTable("Reservas");

            entity.HasKey(r => r.Id);

            entity.Property(e => e.Id)
                .IsRequired()
                .ValueGeneratedNever();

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
            entity.ToTable("Vendas");

            entity.HasKey(v => v.Id);

            entity.Property(e => e.Id)
                .IsRequired()
                .ValueGeneratedNever();

            entity.Property(v => v.Valor)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            entity.HasOne(v => v.Cliente)
                .WithMany(c => c.Vendas)
                .HasForeignKey(v => v.ClienteId);

            entity.HasOne(v => v.Apartamento)
                .WithMany(a => a.Vendas)
                .HasForeignKey(v => v.ApartamentoId);
        });
    }
}