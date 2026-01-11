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
    public class EmployeeRepository :GenericRepository<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(AppDBContext context) : base(context)
        {
            
        }
        #region Before Generic
        //private readonly AppDBContext _context;
        //public EmployeeRepository(AppDBContext context)
        //{
        //    _context = context;   
        //}
        //public int Add(Employee entity)
        //{
        //    if (entity is not null)
        //    {
        //        _context.Add(entity);
        //        return _context.SaveChanges();
        //    }

        //        return -1;



        //}

        //public int Delete(Employee entity)
        //{

        //    if (entity is not null)
        //    {
        //        _context.Remove(entity);
        //        return _context.SaveChanges();
        //    }

        //    return -1;

        //}

        //public IEnumerable<Employee> GetAll()
        //{
        //    var employees=_context.Employees.ToList();
        //    return employees;
        //}

        //public Employee GetByID(int ID)
        //{
        //    return _context.Employees.FirstOrDefault(e => e.ID == ID);
        //}

        //public int Update(Employee entity)
        //{
        //    if (entity is not null)
        //    {
        //        _context.Update(entity);
        //        return _context.SaveChanges();
        //    }
        //    return -1;
        //} 
        #endregion
        #region Synchronous
        //public IEnumerable<Employee> GetByDepartmentName(string Department)
        //{
        //    throw new NotImplementedException();
        //}

        //public IEnumerable<Employee> GetByName(string name)
        //{
        //    //Loading Department using include
        //    return _context.Employees.Where(E => E.Name.ToLower().Contains(name.ToLower())).Include(E => E.Department).ToList();
        //}
        #endregion



        #region Asynchronous

        public async Task<IEnumerable<Employee>> GetByDepartmentName(string Department)
        {
            return await _context.Employees.Where(E => E.Department.Name.ToLower().Contains(Department.ToLower())).Include(E => E.Department).ToListAsync();
        }

        public async Task<IEnumerable<Employee>> GetByName(string name)
        {
            //Loading Department using include
            return await _context.Employees.Where(E => E.Name.ToLower().Contains(name.ToLower())).Include(E => E.Department).ToListAsync();
        }
        #endregion
    }
}
