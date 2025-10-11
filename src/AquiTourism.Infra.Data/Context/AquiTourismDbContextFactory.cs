using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AquiTourism.Infra.Data.Context
{
    public class AquiTourismDbContextFactory : IDesignTimeDbContextFactory<AquiTourismDbContext>
    {
        public AquiTourismDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AquiTourismDbContext>();
            optionsBuilder.UseSqlServer("Server=localhost, 1433;Database=AquiTourismDB;Integrated Security=True;TrustServerCertificate=True;"); 
            return new AquiTourismDbContext(optionsBuilder.Options);
        }
    }
}
