using Bulky.DataAccess.Data;
using Bulky.DataAccess.Repository.IRepository;
using Bulky.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Bulky.DataAccess.Repository
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        private readonly ApplicationDbContext _db;

        public ProductRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(Product obj)
        {
           
            var existingProduct = _db.Products.FirstOrDefault(p => p.Id == obj.Id);
            if (existingProduct != null)
            {
                existingProduct.Title = obj.Title;
                existingProduct.Description = obj.Description;
                existingProduct.ISBN = obj.ISBN;
                existingProduct.Author = obj.Author;
                existingProduct.ListPrice = obj.ListPrice;
                existingProduct.Price = obj.Price;
                existingProduct.Price50 = obj.Price50;
                existingProduct.Price100 = obj.Price100;
                existingProduct.CategoryId = obj.CategoryId;
                if (obj.ImageUrl != null)
                {
                    existingProduct.ImageUrl = obj.ImageUrl;
                }
            }

        }

       
    }
}
