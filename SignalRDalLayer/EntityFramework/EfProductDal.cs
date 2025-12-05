using Microsoft.EntityFrameworkCore;
using SignalEntityLayer.DAL.Entities;
using SignalRDalLayer.Abstract;
using SignalRDalLayer.Concrete;
using SignalRDalLayer.Repositories;
using SignalRDtoLayer.ProductDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalRDalLayer.EntityFramework
{
    public class EfProductDal : GenericRepository<Product>, IProductDal
    {
        private readonly SignalRContext _context = new SignalRContext();
        public EfProductDal(SignalRContext context) : base(context)
        {
        }

        public List<GetCategoryWithProductDto> GetProductsWithCategory()
        {
            var values = _context.Products
                .Include(x => x.Category)
                .Select(x => new GetCategoryWithProductDto
                {
                    ProductName = x.ProductName,
                    CategoryName = x.Category.CategoryName,
                    Description = x.Description,
                    ImageUrl = x.ImageUrl,
                    Price = x.Price,
                    ProductStatus = x.ProductStatus,
                    CategoryId = x.CategoryId,
                    ProductId = x.ProductId,
                })
                .ToList();
            return values;
        }
    }
}
