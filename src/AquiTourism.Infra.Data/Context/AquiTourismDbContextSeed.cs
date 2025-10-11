using AquiTourism.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AquiTourism.Core.DomainObjects;

namespace AquiTourism.Infra.Data.Context
{
    public static class AquiTourismDbContextSeed
    {
        public static void SeedMasterUser(AquiTourismDbContext context)
        {
            if (!context.User.Any(u => u.Name == "master"))
            {
                var password = new Password("Master@123", "Master@123");
                var email = new Email("nikolasgomes925@gmail.com");
                var cpf = new Cpf("10406011117");
                var masterUser = new Operator("master", email, password, cpf);
                context.User.Add(masterUser);
                context.SaveChanges();
            }
        }
    }
}
