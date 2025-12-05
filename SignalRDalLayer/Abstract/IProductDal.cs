using SignalEntityLayer.DAL.Entities;
using SignalRDtoLayer.ProductDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalRDalLayer.Abstract
{
    public interface IProductDal : IGenericDal<Product>
    {
        List<GetCategoryWithProductDto> GetProductsWithCategory();
    }
}
