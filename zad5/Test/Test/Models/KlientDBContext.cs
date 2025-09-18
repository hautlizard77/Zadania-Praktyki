using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;


namespace Test.Models
{
    public class KlientDBContext : DbContext
    {
        public DbSet<Klient> Klienci { get; set; }
        public KlientDBContext(DbContextOptions<KlientDBContext> options)
            : base(options)
        {

        }
    }
}
