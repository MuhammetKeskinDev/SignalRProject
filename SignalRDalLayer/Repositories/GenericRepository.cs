using SignalRDalLayer.Abstract;
using SignalRDalLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalRDalLayer.Repositories
{
    public class GenericRepository<T> : IGenericDal<T> where T : class
    {
        private readonly SignalRContext _context;

        public GenericRepository(SignalRContext context)
        {
            _context=context;
        }

        public void Add(T entity)
        {
            _context.Add(entity);
            _context.SaveChanges();
        }

        public void Delete(T entity)
        {
           _context.Remove(entity);
            _context.SaveChanges();
        }

        public T GetById(int id)
        {
            var entity = _context.Set<T>().Find(id);

            if (entity == null)
            {
                throw new Exception("Entity not found");
            }
            else
            {
                return entity;
            }
        }

        public List<T> GetListAll()
        {
            var entities = _context.Set<T>().ToList();
            return entities;
        }

        public void Update(T entity)
        {
           _context.Update(entity);
            _context.SaveChanges();
        }
    }
}
