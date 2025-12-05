using SignalEntityLayer.DAL.Entities;
using SignalRDalLayer.Abstract;
using SignalRDalLayer.Concrete;
using SignalRDalLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalRDalLayer.EntityFramework
{
    public class EfCategoryDal : GenericRepository<Category>, ICategoryDal
    {
        public EfCategoryDal(SignalRContext context) : base(context)
        {
        }
    }
}
