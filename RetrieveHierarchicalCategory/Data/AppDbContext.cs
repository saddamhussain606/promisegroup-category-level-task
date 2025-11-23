using Microsoft.EntityFrameworkCore;
using RetrieveHierarchicalCategory.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetrieveHierarchicalCategory.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=.\\SQLEXPRESS;Database=CategoryDB;Trusted_Connection=True;Encrypt=False;MultipleActiveResultSets=True;");
        }

    }

}
