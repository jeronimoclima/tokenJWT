using Microsoft.EntityFrameworkCore;
using token.Model;


namespace token.Data
{
    public class BancoDados : DbContext
    {
        public BancoDados(DbContextOptions<BancoDados> options): base (options)
        {
                
        }

        public DbSet<UsuarioModel> Usuario { get; set; }
    }
}
