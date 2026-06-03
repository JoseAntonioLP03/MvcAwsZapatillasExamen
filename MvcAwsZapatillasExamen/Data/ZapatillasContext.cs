using Microsoft.EntityFrameworkCore;
using MvcAwsZapatillasExamen.Models;
using System.Collections.Generic;

namespace MvcAwsZapatillasExamen.Data
{
    public class ZapatillasContext : DbContext
    {
        public ZapatillasContext(DbContextOptions<ZapatillasContext> context) : base(context) { }

        public DbSet<Zapatilla> Zapatillas { get; set; }
    }
}
