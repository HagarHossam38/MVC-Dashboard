using Demo.BLL.Interfaces;
using Demo.BLL.Repositories;
using Demo.DAL.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDBContext _context;
        #region Before Lazy
        //private IDepartmentRepository departmentRepository;
        //private IEmployeeRepository employeeRepository;
        //public UnitOfWork(AppDBContext context)
        //{
        //    this._context = context;
        //    departmentRepository =new DepartmentRepository(context);
        //    employeeRepository = new EmployeeRepository(context);

        //} 
        #endregion


        private Lazy<IDepartmentRepository> departmentRepository;
        private Lazy<IEmployeeRepository> employeeRepository;
        public UnitOfWork(AppDBContext context)
        {
            this._context = context;
            departmentRepository = new Lazy<IDepartmentRepository>(new DepartmentRepository(_context));
            employeeRepository = new Lazy<IEmployeeRepository>(new EmployeeRepository(_context));

        }

        public IDepartmentRepository DepartmentRepository => departmentRepository.Value;
        public IEmployeeRepository EmployeeRepository => employeeRepository.Value;


        #region Synchronous
        //public int Complete()
        //{
        //    return _context.SaveChanges();
        //}
        //public void Dispose()
        //{//To force DBcontext To close connetion we must implement  IDisposable interface
        //    _context.Dispose();// To Close connection with db
        //    // we was used (using ) before
        //} 
        #endregion

        #region Asynchronous
        public  async Task<int> Complete()
        {
            return await _context.SaveChangesAsync();
        }
        public async void Dispose()
        {//To force DBcontext To close connetion we must implement  IDisposable interface
           await _context.DisposeAsync();// To Close connection with db
            // we was used (using ) before
        }
        #endregion
    }
}
