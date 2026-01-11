using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Demo.DAL.Models;

namespace Demo.BLL.Interfaces
{
    public interface IDepartmentRepository:IGenericRepository<Department>
    {
        #region Before Generic
        // IEnumerable<Department> GetAll();// How To access Department? it's in another project
        //Department GetByID(int ID);
        // int Add(Department entity); // Return number of effected rows
        // int Update(Department entity);
        // int Delete( Department entity); 
        #endregion

    }
}
