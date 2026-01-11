using Demo.BLL.Interfaces;
using Demo.DAL.Data;
using Demo.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Repositories
{
    public class GenericRepository<T>:IGenericRepository<T> where T : BaseEntity
    {

        private  protected readonly AppDBContext _context;
        public GenericRepository(AppDBContext context)
        {
            _context = context;
        }



        #region Synchronous 
        //public IEnumerable<T> GetAll()
        //{
        //    //var employees = _context.Employees.ToList();
        //    //var result = _context.Set<Employees>.ToList();
        //    if (typeof(T) == typeof(Employee))
        //    {
        //        return (IEnumerable<T>)_context.Employees.Include(E => E.Department).ToList(); //lazm 3shan department yzhr n3mlu loading
        //    }
        //    else
        //    {
        //        return _context.Set<T>().ToList();
        //    }
        //    //To resolve an error, I intend to add constraints to a type T.
        //    //] T could  either a department or an employee. there is no shared class between them.
        //    //I suggest creating a superclass (base) that both department and employee classes can inherit from.

        //}

        //public T GetByID(int ID)
        //{
        //    // return _context.Employees.FirstOrDefault(e => e.ID == ID);
        //    return _context.Set<T>().Find(ID);
        //}
        //public void Add(T entity)
        //{
        //    if (entity is not null)
        //    {
        //        _context.Add(entity);//hna msh lazm a7ot set<T> 3shan Add can detect type

        //    }

        //}

        //public void Delete(T entity)
        //{

        //    if (entity is not null)
        //    {
        //        _context.Remove(entity);
        //    }



        //}


        //public void Update(T entity)
        //{
        //    if (entity is not null)
        //    {
        //        _context.Update(entity);

        //    }

        //} 
        #endregion

        #region Before Unit of Work
        //public int Add(T entity)
        //{
        //    if (entity is not null)
        //    {
        //        _context.Add(entity);//hna msh lazm a7ot set<T> 3shan Add can detect type
        //        return _context.SaveChanges();
        //    }

        //    return -1;



        //}

        //public int Delete(T entity)
        //{

        //    if (entity is not null)
        //    {
        //        _context.Remove(entity);
        //        return _context.SaveChanges();
        //    }

        //    return -1;

        //}


        //public int Update(T entity)
        //{
        //    if (entity is not null)
        //    {
        //        _context.Update(entity);
        //        return _context.SaveChanges();
        //    }
        //    return -1;
        //} 
        #endregion

        #region Asynchronous 

        public async Task<IEnumerable<T>> GetAll()
        {
            //var employees = _context.Employees.ToList();
            //var result = _context.Set<Employees>.ToList();
            if (typeof(T) == typeof(Employee))
            {
                return (IEnumerable<T>) await _context.Employees.Include(E => E.Department).ToListAsync(); //lazm 3shan department yzhr n3mlu loading
            }
            else
            {
                return  await _context.Set<T>().ToListAsync();
            }
            //To resolve an error, I intend to add constraints to a type T.
            //] T could  either a department or an employee. there is no shared class between them.
            //I suggest creating a superclass (base) that both department and employee classes can inherit from.

        }

        public async Task<T> GetByID(int ID)
        {
            // return _context.Employees.FirstOrDefault(e => e.ID == ID);
            return await _context.Set<T>().FindAsync(ID);
        }
        public  async void Add(T entity)
        {
            if (entity is not null)
            {
               await _context.AddAsync(entity);//hna msh lazm a7ot set<T> 3shan Add can detect type

            }

        }

        public  void Delete(T entity)
        {

            if (entity is not null)
            {
                 _context.Remove(entity);
            }



        }


        public void Update(T entity) { 
       
            if (entity is not null)
            {
                _context.Update(entity);

            }

        }

        #endregion
    }
}