using API_Produtos.Models;
using API_TodaLinda.Models;
using Microsoft.EntityFrameworkCore;

namespace API_Produtos.Data
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options) { }

        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<ItensPedido> ItensPedidos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
         
            //Categoria > Pedidios
           modelBuilder.Entity<Produto>()
                .HasOne(p => p.Categoria)
                .WithMany(c => c.Produtos)
                .HasForeignKey(p => p.CategoriaId);
            
            //Cliente > Pedidos
            modelBuilder.Entity<Pedido>()
                .HasOne(p => p.Cliente)
                .WithMany(c => c.Pedidos)
                .HasForeignKey(p => p.ClienteId);

            //oeiofwejiewjoifriof
            modelBuilder.Entity<ItensPedido>()
                .HasOne(ip => ip.Pedido)
                .WithMany(p => p.ItemPedidosPedid)
                .HasForeignKey(ip => ip.PedidoId);

            modelBuilder.Entity<ItensPedido>()
                .HasOne(ip => ip.Produto)
                .WithMany(p => p.ItensPedidosProd)
                .HasForeignKey(ip => ip.ProdutoId); 

            modelBuilder.Entity<Produto>().ToTable("tbProduto");
            modelBuilder.Entity<Categoria>().ToTable("tbCategoria");
            modelBuilder.Entity<Pedido>().ToTable("tbPedido");
            modelBuilder.Entity<Cliente>().ToTable("tbCliente");
            modelBuilder.Entity<ItensPedido>().ToTable("tbItensPedido");
        }
        
    }
}
