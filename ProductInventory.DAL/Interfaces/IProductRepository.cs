using ProductInventory.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductInventory.DAL.Interfaces
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
        Product? GetById(int id);
        void Add(Product product);
        void Update(Product product);
        void Delete(int id);
    }
}
