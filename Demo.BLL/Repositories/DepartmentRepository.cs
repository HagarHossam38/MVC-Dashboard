using Demo.BLL.Interfaces;
using Demo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Demo.DAL.Data;
namespace Demo.BLL.Repositories
{
    public class DepartmentRepository : GenericRepository<Department>, IDepartmentRepository
    {
        // 3ndi error bsbb en parameterless constructor chain on parent parameterless constructor by default (Elly hwa msh mwgod)

        public DepartmentRepository(AppDBContext context):base(context)
        {
            
        }

        //----------------------------------------------------------------
        #region Before Generic
        //// To Add Department we need object from DB context
        //    private readonly AppDBContext _context; // Readonly => Couldn't edit it even clr

        //    public DepartmentRepository(AppDBContext context) // Ask ClR to create/Inject object from AppDBContext
        //    {
        //        /*  _context = new AppDBContext();
        //        // lw 3amlt kda t da m3nah en kol mara ha create DepartmentRepository object
        //        // 3shan a3ml operations mo3ina
        //        // eni ha create m3ah  AppDBContext object(load on memory)
        //        */
        //        // so we  will use dependency injection=>(We need to allow DI Service in Stratup.cs first)
        //        // hna el clr kol mara ha create DepartmentRepository object
        //        // 3shan a3ml operations mo3ina haishof lw mfesh AppDBContext object ha y-Create wa7d
        //        // Tb Lw feh? 5las haist5dm el 2adeem
        //        _context = context;
        //    }
        //    public int Add(Department entity)
        //    {
        //        if (entity is not null) { 
        //        _context.Deprartments.Add(entity);
        //        return _context.SaveChanges();
        //    }
        //        return -1;
        //    }

        //    public int Delete(Department entity)
        //    {
        //        if (entity is not null)
        //        {
        //            _context.Deprartments.Remove(entity);
        //        return _context.SaveChanges();
        //        }
        //        return -1;
        //    }

        //    public IEnumerable<Department> GetAll()
        //    {

        //        var departments=_context.Deprartments.ToList();
        //        return departments;
        //    }

        //    public Department GetByID(int ID)
        //    {

        //        return _context.Deprartments.FirstOrDefault(D => D.ID == ID);
        //    }

        //    public int Update(Department entity)
        //    {
        //        if (entity is not null)
        //        {

        //            _context.Deprartments.Update(entity);
        //        return _context.SaveChanges();
        //    }
        //return -1;
        //    } 
        #endregion
    }
}
