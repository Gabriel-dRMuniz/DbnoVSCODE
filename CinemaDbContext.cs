    using Microsoft.EntityFrameworkCore;


namespace Contratacao
{
    public class CinemaDbContext : DbContext
    {
        public DbSet<Filmes> Filmes { get; set; }
        public DbSet<Atores> Atores { get; set; }
        public DbSet<FilmesGenero> FilmesGeneros { get; set; }
        public DbSet<Genero> Generos { get; set; }
        public DbSet<ElencoFilme> ElencoFilmes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=localhost\SQLEXPRESS.Treino;Database=TreinoDB;Trusted_Connection=True;");
        }
        
    }
}