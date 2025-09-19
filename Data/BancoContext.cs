using Microsoft.EntityFrameworkCore;
using CarStock.Models;

namespace CarStock.Data
{
    public class BancoContext : DbContext
    {
        public BancoContext(DbContextOptions<BancoContext> options) : base(options) { }

        // Mapeamento das tabelas 
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Concessionaria> Concessionarias { get; set; }
        public DbSet<Fabricante> Fabricantes { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Veiculo> Veiculos { get; set; }
        public DbSet<Venda> Vendas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuração dos relacionamentos para evitar CASCADE DELETE 
            // Veículo -> Venda (um para muitos) 
            modelBuilder.Entity<Venda>()
            .HasOne(v => v.Veiculo)
            .WithMany(v => v.Vendas)
            .HasForeignKey(v => v.VeiculoID)
            .OnDelete(DeleteBehavior.Restrict);

            // Concessionaria -> Venda (um para muitos) 
            modelBuilder.Entity<Venda>()
            .HasOne(v => v.Concessionaria)
            .WithMany(c => c.Vendas)
            .HasForeignKey(v => v.ConcessionariaID)
            .OnDelete(DeleteBehavior.Restrict);

            // Cliente -> Venda (um para muitos) 
            modelBuilder.Entity<Venda>()
            .HasOne(v => v.Cliente)
            .WithMany(c => c.Vendas)
            .HasForeignKey(v => v.ClienteID)
            .OnDelete(DeleteBehavior.Restrict);

            // Veículo -> Fabricante (um para muitos) 
            modelBuilder.Entity<Veiculo>()
            .HasOne(v => v.Fabricante)
            .WithMany(f => f.Veiculos)
            .HasForeignKey(v => v.FabricanteID)
            .OnDelete(DeleteBehavior.Restrict);

            // Usuário -> Venda (um para muitos) 
            modelBuilder.Entity<Venda>()
            .HasOne(v => v.Usuario)
            .WithMany()
            .HasForeignKey(v => v.UsuarioID)
            .OnDelete(DeleteBehavior.Restrict);
        }
    }
}