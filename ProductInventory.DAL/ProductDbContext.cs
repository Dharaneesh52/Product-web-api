using Microsoft.EntityFrameworkCore;
using ProductInventory.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductInventory.DAL
{
    public class ProductDbContext : DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
    }
}
