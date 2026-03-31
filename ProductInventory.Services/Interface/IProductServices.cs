using ProductInventory.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductInventory.Services.Interface
{
    public interface IProductService
    {
        IEnumerable<Product> GetProducts();
        Product? GetById(int id);
        void Create(Product product);
        void Update(Product product);
        void Delete(int id);
    }
}
