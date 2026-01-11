using AutoMapper;
using Demo.BLL.Interfaces;
using Demo.BLL.Repositories;
using Demo.DAL.Models;
using Demo.PL.Helper;
using Demo.PL.ViewsModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;

namespace Demo.PL.Controllers
{
	[Authorize]
	public class EmployeeController : Controller
    {
        //public readonly IEmployeeRepository _EmployeeRepository;
        private readonly IUnitOfWork _unitOfWork;

        //private readonly IDepartmentRepository _DepartmentRepository;
        private readonly IMapper _mapper;


        #region Generic Repository
        //public EmployeeController(IEmployeeRepository EmployeeRepository, IMapper mapper/*, IDepartmentRepository DepartmentRepository*/)
        //{
        //    _EmployeeRepository = EmployeeRepository;
        //    // _DepartmentRepository = DepartmentRepository;
        //    _mapper = mapper; // We need to allow DI for it
        //} 
        #endregion

        #region synchronous

        //public EmployeeController(IUnitOfWork unitOfWork, IMapper mapper/*, IDepartmentRepository DepartmentRepository*/)
        //{
        //    this._unitOfWork = unitOfWork;
        //    // _DepartmentRepository = DepartmentRepository;
        //    _mapper = mapper; // We need to allow DI for it
        //}


        //public IActionResult Index(string Searchinput)
        //{
        //    var employees = Enumerable.Empty<Employee>();
        //    if (string.IsNullOrEmpty(Searchinput))
        //    {
        //        // employees = _EmployeeRepository.GetAll(); // Generic Repository
        //        employees = _unitOfWork.EmployeeRepository.GetAll();
        //    }
        //    else
        //    {
        //        employees = _unitOfWork.EmployeeRepository.GetByName(Searchinput);

        //    }

        //    var employeeViewModel = _mapper.Map<IEnumerable<EmployeeViewModel>>(employees);

        //    return View(employeeViewModel);
        //}
        //[HttpGet]
        //public IActionResult Create()
        //{
        //    //ViewData["Department"] =_DepartmentRepository.GetAll(); // hnb3t el data ll view 3shan n3ml department drop down list
        //    // ViewData["Department"] = _unitOfWork.DepartmentRepository.GetAll();
        //    return View();
        //}

        //[HttpPost]
        //public IActionResult Create(EmployeeViewModel model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        model.ImageName = DocumentSettings.UploadFile(model.Image, "images");
        //        //we change the view to recieve Empployee view model not employee
        //        //so we need to casting it here
        //        #region Manual mapping
        //        //Employee employee = new Employee() { 
        //        //Name=model.Name,
        //        //Age=model.Age,
        //        //Address=model.Address,
        //        //Phone=model.Phone,  
        //        //Email=model.Email,  
        //        //DateOfCreation=model.DateOfCreation,
        //        //HiringDate=model.HiringDate,
        //        //Salary=model.Salary,

        //        //IsActive=model.IsActive,
        //        //IsDeleted=model.IsDeleted,

        //        //};
        //        #endregion
        //        //  _mapper.Map<DataTypeDestination>(object that will be mapped);
        //        var employee = _mapper.Map<Employee>(model);
        //        //   int count = _EmployeeRepository.Add(employee); //Generic Repository
        //        _unitOfWork.EmployeeRepository.Add(employee);
        //        int count = _unitOfWork.Complete();
        //        if (count > 0)
        //            TempData["Create"] = "Employee Added";
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View();
        //}

        //public IActionResult Details(int? ID, string ViewName = "Details")
        //{
        //    if (ID is not null)
        //    {
        //        // var employee = _EmployeeRepository.GetByID(ID.Value);// Generic Repository
        //        var employee = _unitOfWork.EmployeeRepository.GetByID(ID.Value);
        //        if (employee is null)
        //            return NotFound();
        //        var employeeViewModel = _mapper.Map<EmployeeViewModel>(employee);
        //        return View(ViewName, employeeViewModel);
        //    }
        //    return BadRequest();
        //}
        //[HttpGet]
        //public IActionResult Edit(int? id)
        //{
        //    //     ViewData["Department"] = _DepartmentRepository.GetAll();
        //    return Details(id, "Edit");
        //}
        //[HttpPost]
        //public IActionResult Edit([FromRoute] int? id, EmployeeViewModel model)
        //{

        //    if (id != model.ID) return BadRequest();
        //    if (model.ImageName is not null)
        //    {
        //        DocumentSettings.DeleteFile(model.ImageName, "images");
        //    }

        //    model.ImageName = DocumentSettings.UploadFile(model.Image, "images");
        //    if (ModelState.IsValid)
        //    {
        //        // To update image remove the old one and add the new one


        //        var employee = _mapper.Map<Employee>(model);
        //        // var count= _EmployeeRepository.Update(employee); //Generic Repository

        //        _unitOfWork.EmployeeRepository.Update(employee);
        //        var count = _unitOfWork.Complete();
        //        if (count > 0)
        //        {
        //            return RedirectToAction(nameof(Index));
        //        }

        //    }
        //    return View(model);
        //}
        //[HttpGet]
        //public IActionResult Delete(int? id)
        //{
        //    return Details(id, "Delete");
        //}

        //[HttpPost]
        //public IActionResult Delete(int? id, EmployeeViewModel model)
        //{
        //    if (id != model.ID) return BadRequest();
        //    if (ModelState.IsValid)
        //    {
        //        var employee = _mapper.Map<Employee>(model);
        //        //  var count = _EmployeeRepository.Delete(employee); //Generic Repository
        //        _unitOfWork.EmployeeRepository.Delete(employee);
        //        var count = _unitOfWork.Complete();

        //        if (count > 0)
        //        {
        //            DocumentSettings.DeleteFile(model.ImageName, "images");
        //            return RedirectToAction(nameof(Index));
        //        }
        //    }
        //    return View(model);
        //} 
        #endregion

        #region Asynchronous
        public EmployeeController(IUnitOfWork unitOfWork, IMapper mapper/*, IDepartmentRepository DepartmentRepository*/)
        {
            this._unitOfWork = unitOfWork;
            // _DepartmentRepository = DepartmentRepository;
            _mapper = mapper; // We need to allow DI for it
        }


        public async Task<IActionResult> Index(string Searchinput)
        {
            var employees = Enumerable.Empty<Employee>();
            if (string.IsNullOrEmpty(Searchinput))
            {
                // employees = _EmployeeRepository.GetAll(); // Generic Repository
                employees = await _unitOfWork.EmployeeRepository.GetAll();
            }
            else
            {
                employees = await _unitOfWork.EmployeeRepository.GetByName(Searchinput);

            }

            var employeeViewModel = _mapper.Map<IEnumerable<EmployeeViewModel>>(employees);

            return View(employeeViewModel);
        }
        [HttpGet]
        public IActionResult Create()
        {
            //ViewData["Department"] =_DepartmentRepository.GetAll(); // hnb3t el data ll view 3shan n3ml department drop down list
            // ViewData["Department"] = _unitOfWork.DepartmentRepository.GetAll();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(EmployeeViewModel model)
        {
            if (ModelState.IsValid)
            {
                model.ImageName = DocumentSettings.UploadFile(model.Image, "images");
                //we change the view to recieve Empployee view model not employee
                //so we need to casting it here
                #region Manual mapping
                //Employee employee = new Employee() { 
                //Name=model.Name,
                //Age=model.Age,
                //Address=model.Address,
                //Phone=model.Phone,  
                //Email=model.Email,  
                //DateOfCreation=model.DateOfCreation,
                //HiringDate=model.HiringDate,
                //Salary=model.Salary,

                //IsActive=model.IsActive,
                //IsDeleted=model.IsDeleted,

                //};
                #endregion
                //  _mapper.Map<DataTypeDestination>(object that will be mapped);
                var employee = _mapper.Map<Employee>(model);
                //   int count = _EmployeeRepository.Add(employee); //Generic Repository
                _unitOfWork.EmployeeRepository.Add(employee);
                int count = await _unitOfWork.Complete();
                if (count > 0)
                    TempData["Create"] = "Employee Added";
                return RedirectToAction(nameof(Index));
            }
            return View();
        }

        public async Task<IActionResult> Details(int? ID, string ViewName = "Details")
        {
            if (ID is not null)
            {
                // var employee = _EmployeeRepository.GetByID(ID.Value);// Generic Repository
                var employee =await _unitOfWork.EmployeeRepository.GetByID(ID.Value);
                if (employee is null)
                    return NotFound();
                var employeeViewModel = _mapper.Map<EmployeeViewModel>(employee);
                return View(ViewName, employeeViewModel);
            }
            return BadRequest();
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            //     ViewData["Department"] = _DepartmentRepository.GetAll();
            return await Details(id, "Edit");
        }
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int? id, EmployeeViewModel model)
        {

            if (id != model.ID) return BadRequest();
            if (model.ImageName is not null)
            {
                DocumentSettings.DeleteFile(model.ImageName, "images");
            }

            model.ImageName = DocumentSettings.UploadFile(model.Image, "images");
            if (ModelState.IsValid)
            {
                // To update image remove the old one and add the new one


                var employee = _mapper.Map<Employee>(model);
                // var count= _EmployeeRepository.Update(employee); //Generic Repository

                _unitOfWork.EmployeeRepository.Update(employee);
                var count = await _unitOfWork.Complete();
                if (count > 0)
                {
                    return RedirectToAction(nameof(Index));
                }

            }
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            return await Details(id, "Delete");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int? id, EmployeeViewModel model)
        {
            if (id != model.ID) return BadRequest();
            if (ModelState.IsValid)
            {
                var employee = _mapper.Map<Employee>(model);
                //  var count = _EmployeeRepository.Delete(employee); //Generic Repository
                _unitOfWork.EmployeeRepository.Delete(employee);
                var count = await _unitOfWork.Complete();

                if (count > 0)
                {
                    DocumentSettings.DeleteFile(model.ImageName, "images");
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(model);
        }
        #endregion
    }
}
