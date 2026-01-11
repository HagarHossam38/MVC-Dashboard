using Demo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Interfaces
{
    public interface IEmployeeRepository:IGenericRepository<Employee>
    {
        Task<IEnumerable<Employee>> GetByName(string name);
       Task< IEnumerable<Employee>> GetByDepartmentName(string Department);
        #region Before Generic
        //IEnumerable<Employee> GetAll();// How To access Department? it's in another project
        //Employee GetByID(int ID);
        //int Add(Employee entity); // Return number of effected rows
        //int Update(Employee entity);
        //int Delete(Employee entity); 
        #endregion

    }
}
