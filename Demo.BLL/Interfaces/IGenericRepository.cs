using Demo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        #region Generic Repository
        //IEnumerable<T> GetAll();// How To access Department? it's in another project
        //T GetByID(int ID);
        //int Add(T entity); // Return number of effected rows
        //int Update(T entity);
        //int Delete(T entity); 
        #endregion
        #region Unit Of Work
        //IEnumerable<T> GetAll();// How To access Department? it's in another project
        //T GetByID(int ID);
        //void Add(T entity); // Return number of effected rows
        //void Update(T entity);
        //void Delete(T entity);
        #endregion
        #region Asynchronous
        Task<IEnumerable<T> >GetAll();// How To access Department? it's in another project
        Task<T> GetByID(int ID);
        void Add(T entity); // Return number of effected rows
        void Update(T entity);
        void Delete(T entity);
        #endregion
    }
}
