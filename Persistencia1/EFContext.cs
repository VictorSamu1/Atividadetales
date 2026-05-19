using Microsoft.EntityFrameworkCore;
using ModeloBD;

namespace PersistenciaBD
{
    public class EFContext : DbContext
    {
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Disciplina> Disciplinas { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=EscolaDB;Trusted_Connection=True;");
        }
    }
}