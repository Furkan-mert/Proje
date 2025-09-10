using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete.EntityFramework;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using EntityLayer.Concrete;

namespace DataAccessLayer.Repositories
{
    public class GenericRepository<T> : IGenericDal<T> where T : class
    {
        protected readonly ApplicationDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }
        public void Add(T entity)
        {
 
            _dbSet.Add(entity);
        }

        public void Delete(T entity)
        {


            _dbSet.Remove(entity);
        }

        public T? Get(Expression<Func<T, bool>> filter)
        {
             
            return _dbSet.FirstOrDefault(filter);
        }

        public List<T> GetAll(Expression<Func<T, bool>>? filter = null)
        {         

            return filter == null
                ? _dbSet.ToList()
                : _dbSet.Where(filter).ToList();
        }

        public void Update(T entity)
        {

            _dbSet.Update(entity);
        }

        public int SaveChanges()
        {
            return _context.SaveChanges();
        }

        
        

    }


        


    
}   
