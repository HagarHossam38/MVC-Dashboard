using AutoMapper;
using Demo.BLL;
using Demo.BLL.Interfaces;
using Demo.BLL.Repositories;
using Demo.DAL.Models;
using Demo.PL.ViewsModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Demo.PL.Controllers
{
    [Authorize]
    public class DepartmentController : Controller
    {
        //Actions : public non static Methods
        //private IDepartmentRepository _departmentRepository ;
        private readonly IMapper _mapper;

        public IUnitOfWork _UnitOfWork { get; }

        #region Before unit of work
        //public DepartmentController(IDepartmentRepository departmentRepository, IMapper mapper) // Ask CLR to create object from Class implement IDepartmentRepository Interface (DI:Dependency Injection)
        //{
        //    _departmentRepository = departmentRepository;
        //    this._mapper = mapper;
        //}
        #endregion

        #region Unit of work
        public DepartmentController(IUnitOfWork unitOfWork, IMapper mapper) // Ask CLR to create object from Class implement IDepartmentRepository Interface (DI:Dependency Injection)
        {
            _UnitOfWork = unitOfWork;
            this._mapper = mapper;
        }

        #region synchronous
        //public IActionResult Index()
        //{
        //    var departments = _UnitOfWork.DepartmentRepository.GetAll();
        //    ViewBag.Message = "Hello from View Bag";//More slower , MVC 1 => .net 3.5
        //    ViewData["MessageData"] = "Hello from View Data";//More slower , MVC 3 => .net 4.0
        //    ViewData["Message"] = "Hello from View Data";//More slower , MVC 3 => .net 4.0
        //                                                 // TempData.Keep("MessageTemp"); To keep data
        //    var DepartmentViewModel = _mapper.Map<IEnumerable<DepartmentViewModel>>(departments);
        //    return View(DepartmentViewModel);
        //}

        //// To open create page
        //[HttpGet]
        //public IActionResult Create()
        //{

        //    return View();
        //}

        ////overload to submit department
        //[HttpPost]
        //public IActionResult Create(DepartmentViewModel model)

        //{
        //    if (ModelState.IsValid)
        //    { //Server Side Validation
        //        var Department = _mapper.Map<Department>(model);
        //        _UnitOfWork.DepartmentRepository.Add(Department);
        //        int count = _UnitOfWork.Complete();
        //        if (count > 0)
        //        {
        //            TempData["MessageTemp"] = "Department Added";
        //            return RedirectToAction(nameof(Index));

        //            //lw f3ln 3aml add one department yro7 tani ll index page
        //        }
        //    }

        //    return View();
        //}

        //public IActionResult Details(int? id, string ViewName = "Details")
        //{
        //    if (id is null) //enu maib3tsh id
        //    {
        //        return BadRequest();//return error 400
        //    }

        //    var department = _UnitOfWork.DepartmentRepository.GetByID(id.Value);
        //    if (department is null) //en id da malosh department in DB
        //    {
        //        return NotFound();//return  error 404 Not found
        //    }
        //    var departmentViewmodel = _mapper.Map<DepartmentViewModel>(department);
        //    return View(ViewName, departmentViewmodel);
        //}


        //[HttpGet]
        //public IActionResult Edit(int? id)
        //{
        //    return Details(id, "Edit");
        //}



        //[HttpPost] //leh post msh put (Put used for Update) Html Forms doesn't support put
        //[ValidateAntiForgeryToken]//To perent ANY Request from any applications except Your Web App 
        //public IActionResult Edit([FromRoute] int id, DepartmentViewModel model)
        //{
        //    if (id != model.ID) { return BadRequest(); }// mohmmmmmmmm 
        //    if (ModelState.IsValid)
        //    { //Server Side Validation
        //        var Department = _mapper.Map<Department>(model);
        //        _UnitOfWork.DepartmentRepository.Update(Department); ;
        //        var count = _UnitOfWork.Complete();
        //        if (count > 0) //en id da malosh department in DB
        //        {
        //            return RedirectToAction(nameof(Index));//return  error 404 Not found
        //        }
        //    }

        //    return View(model);
        //}

        //[HttpGet]
        //public IActionResult Delete(int? id)
        //{
        //    return Details(id, "Delete");
        //}


        //[HttpPost] //leh post msh put (Put used for Update) Html Forms doesn't support put
        //[ValidateAntiForgeryToken]//To perent ANY Request from any applications except Your Web App 
        //public IActionResult Delete([FromRoute] int id, DepartmentViewModel model)
        //{
        //    if (id != model.ID) { return BadRequest(); }// mohmmmmmmmm 
        //    if (ModelState.IsValid)
        //    { //Server Side Validation
        //        var Department = _mapper.Map<Department>(model);
        //        _UnitOfWork.DepartmentRepository.Delete(Department);
        //        var count = _UnitOfWork.Complete();
        //        if (count > 0) //en id da malosh department in DB
        //        {
        //            return RedirectToAction(nameof(Index));//return  error 404 Not found
        //        }
        //    }
        //    return View(model);
        //}

        #endregion

        #endregion

        #region Asynchronous
        public async Task<IActionResult> Index()
        {
            var departments =await _UnitOfWork.DepartmentRepository.GetAll();
            ViewBag.Message = "Hello from View Bag";//More slower , MVC 1 => .net 3.5
            ViewData["MessageData"] = "Hello from View Data";//More slower , MVC 3 => .net 4.0
            ViewData["Message"] = "Hello from View Data";//More slower , MVC 3 => .net 4.0
                                                         // TempData.Keep("MessageTemp"); To keep data
            var DepartmentViewModel = _mapper.Map<IEnumerable<DepartmentViewModel>>(departments);
            return View(DepartmentViewModel);
        }

        // To open create page
        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }

        //overload to submit department
        [HttpPost]
        public async Task<IActionResult> Create(DepartmentViewModel model)

        {
            if (ModelState.IsValid)
            { //Server Side Validation
                var Department = _mapper.Map<Department>(model);
               _UnitOfWork.DepartmentRepository.Add(Department);
                int count = await _UnitOfWork.Complete();
                if (count > 0)
                {
                    TempData["MessageTemp"] = "Department Added";
                    return RedirectToAction(nameof(Index));

                    //lw f3ln 3aml add one department yro7 tani ll index page
                }
            }

            return View();
        }

        public async Task<IActionResult> Details(int? id, string ViewName = "Details")
        {
            if (id is null) //enu maib3tsh id
            {
                return BadRequest();//return error 400
            }

            var department = await _UnitOfWork.DepartmentRepository.GetByID(id.Value);
            if (department is null) //en id da malosh department in DB
            {
                return NotFound();//return  error 404 Not found
            }
            var departmentViewmodel = _mapper.Map<DepartmentViewModel>(department);
            return View(ViewName, departmentViewmodel);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            return await Details(id, "Edit");
        }



        [HttpPost] //leh post msh put (Put used for Update) Html Forms doesn't support put
        [ValidateAntiForgeryToken]//To perent ANY Request from any applications except Your Web App 
        public async Task<IActionResult> Edit([FromRoute] int id, DepartmentViewModel model)
        {
            if (id != model.ID) { return BadRequest(); }// mohmmmmmmmm 
            if (ModelState.IsValid)
            { //Server Side Validation
                var Department = _mapper.Map<Department>(model);
                var count = await _UnitOfWork.Complete();
                if (count > 0) //en id da malosh department in DB
                {
                    return RedirectToAction(nameof(Index));//return  error 404 Not found
                }
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            return await Details(id, "Delete");
        }


        [HttpPost] //leh post msh put (Put used for Update) Html Forms doesn't support put
        [ValidateAntiForgeryToken]//To perent ANY Request from any applications except Your Web App 
        public async Task<IActionResult> Delete([FromRoute] int id, DepartmentViewModel model)
        {
            if (id != model.ID) { return BadRequest(); }// mohmmmmmmmm 
            if (ModelState.IsValid)
            { //Server Side Validation
                var Department = _mapper.Map<Department>(model);
                _UnitOfWork.DepartmentRepository.Delete(Department);
                var count = await _UnitOfWork.Complete();
                if (count > 0) //en id da malosh department in DB
                {
                    return RedirectToAction(nameof(Index));//return  error 404 Not found
                }
            }
            return View(model);
        }
        #endregion
    }

}
