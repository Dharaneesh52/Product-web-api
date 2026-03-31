using ProductInventory.DAL.Interfaces;
using ProductInventory.Domain.Entities;
using ProductInventory.Services.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductInventory.Services.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;


        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }


        public IEnumerable<Product> GetProducts() => _repository.GetAll();


        public Product? GetById(int id) => _repository.GetById(id);


        public void Create(Product product) => _repository.Add(product);


        public void Update(Product product) => _repository.Update(product);


        public void Delete(int id) => _repository.Delete(id);
    }
}
