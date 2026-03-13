using Livraria.API.Domain;
using Microsoft.EntityFrameworkCore;

namespace Livraria.API.Infrastructure
{
    public class LibraryContext : DbContext
    {
        /// <summary>
        /// Construtor
        /// </summary>
        /// <param name="options"></param>
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

        /// <summary>
        /// Cria a tabela de gêneros no banco de dados
        /// </summary>
        public DbSet<Genero> Generos => Set<Genero>();

        /// <summary>
        /// Cria a tabela de autores no banco de dados
        /// </summary>
        public DbSet<Autor> Autores => Set<Autor>();

        /// <summary>
        /// Cria a tabela de livros no banco de dados
        /// </summary>
        public DbSet<Livro> Livros => Set<Livro>();

        /// <summary>
        /// Modelo de criação do banco de dados
        /// </summary>
        /// <param name="modelBuilder"></param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Genero>()
                .Property(g => g.Nome)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Autor>()
                .Property(a => a.Nome)
                .IsRequired()
                .HasMaxLength(150);

            modelBuilder.Entity<Livro>()
                .Property(b => b.Titulo)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<Livro>()
                .HasOne(b => b.Autor)
                .WithMany(a => a.Livros)
                .HasForeignKey(b => b.AutorId);

            modelBuilder.Entity<Livro>()
                .HasOne(b => b.Genero)
                .WithMany(g => g.Livros)
                .HasForeignKey(b => b.GeneroId);
        }
    }
}
