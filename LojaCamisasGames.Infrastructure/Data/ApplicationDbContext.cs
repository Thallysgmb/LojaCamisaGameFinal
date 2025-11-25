using LojaCamisasGames.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;

namespace LojaCamisasGames.Infrastructure.Data
{
    /// <summary>
    /// Contexto do banco de dados da aplicação.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Conjunto de camisas.
        /// </summary>
        public DbSet<CamisaGame> CamisasGames => Set<CamisaGame>();

        /// <summary>
        /// Conjunto de categorias.
        /// </summary>
        public DbSet<Categoria> Categorias => Set<Categoria>();

        /// <summary>
        /// Configurações de mapeamento das entidades.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuração da entidade Categoria
            modelBuilder.Entity<Categoria>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Nome)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.HasMany(c => c.Camisas)
                      .WithOne(cg => cg.Categoria)
                      .HasForeignKey(cg => cg.CategoriaId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuração da entidade CamisaGame
            modelBuilder.Entity<CamisaGame>(entity =>
            {
                entity.HasKey(c => c.Id);

                entity.Property(c => c.Nome)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(c => c.NomeTime)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(c => c.Jogo)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.Property(c => c.Tamanho)
                      .IsRequired()
                      .HasMaxLength(5);

                entity.Property(c => c.Cor)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.Property(c => c.Preco)
                      .HasColumnType("decimal(18,2)");
            });

            // Seed de categorias
            modelBuilder.Entity<Categoria>().HasData(
                new Categoria { Id = 1, Nome = "League of Legends" },
                new Categoria { Id = 2, Nome = "Counter-Strike 2" },
                new Categoria { Id = 3, Nome = "Valorant" }
            );

            // Seed de camisas (relacionadas às categorias)
            modelBuilder.Entity<CamisaGame>().HasData(
                new CamisaGame
                {
                    Id = 1,
                    Nome = "Camisa LOUD Worlds",
                    NomeTime = "LOUD",
                    Jogo = "League of Legends",
                    Tamanho = "M",
                    Cor = "Verde e Preto",
                    Preco = 199.90m,
                    QuantidadeEstoque = 50,
                    Disponivel = true,
                    DataCadastro = DateTime.Now,
                    CategoriaId = 1
                },
                new CamisaGame
                {
                    Id = 2,
                    Nome = "Camisa FURIA CS2",
                    NomeTime = "FURIA",
                    Jogo = "Counter-Strike 2",
                    Tamanho = "G",
                    Cor = "Preto",
                    Preco = 189.90m,
                    QuantidadeEstoque = 35,
                    Disponivel = true,
                    DataCadastro = DateTime.Now,
                    CategoriaId = 2
                },
                new CamisaGame
                {
                    Id = 3,
                    Nome = "Camisa LOUD Champions",
                    NomeTime = "LOUD",
                    Jogo = "Valorant",
                    Tamanho = "M",
                    Cor = "Verde e Branco",
                    Preco = 169.90m,
                    QuantidadeEstoque = 40,
                    Disponivel = true,
                    DataCadastro = DateTime.Now,
                    CategoriaId = 3
                }
            );
        }
    }
}