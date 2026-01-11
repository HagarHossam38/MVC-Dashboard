using Demo.DAL.Models;
using Demo.PL.ViewsModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Demo.PL.Controllers
{
    [Authorize(Roles="Admin")]
    public class RoleController : Controller
    {
        public RoleController(RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            _RoleManager = roleManager;
            _UserManager = userManager;
        }

        public RoleManager<ApplicationRole> _RoleManager { get; }
        public UserManager<ApplicationUser> _UserManager { get; }

        public async Task<IActionResult> Index(string SearchInput)
        {

            var Roles = Enumerable.Empty<RoleViewModel>();

            if (string.IsNullOrEmpty(SearchInput))
            {
                Roles = await _RoleManager.Roles.Select(R => new RoleViewModel()
                {
                    id = R.Id,
                    Name = R.Name,
                    CreateAt = R.CreateAt


                }).ToListAsync();
            }
            else
            {
                Roles = await _RoleManager.Roles.Where(R => R.Name.ToLower().Contains(SearchInput.ToLower())).Select(R => new RoleViewModel()
                {
                    id = R.Id,
                    Name = R.Name,
                    CreateAt = R.CreateAt

                }).ToListAsync();

            }
            return View(Roles);
        }

        #region Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(RoleViewModel model)
        {
            if (ModelState.IsValid)
            {
                var Role = await _RoleManager.FindByNameAsync(model.Name);
                if (Role is null)
                {
                    //Manual mapping from view model to model
                    Role = new ApplicationRole()
                    {
                        Name = model.Name,
                        CreateAt = model.CreateAt,

                    };

                    var result = await _RoleManager.CreateAsync(Role);
                    if (result.Succeeded)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }

                else
                {
                    ModelState.AddModelError(string.Empty, "Role Is Already Exist :(");
                }
            }
            return View(model);

        }

        #endregion
        public async Task<IActionResult> Details(string ID, string ViewName = "Details")
        {
            if (ID is null)
            {
                return BadRequest();
            }
            // var employee = _EmployeeRepository.GetByID(ID.Value);// Generic Repository
            var RolefromDB = await _RoleManager.FindByIdAsync(ID);
            if (RolefromDB is null)
            {
                return NotFound();
            }
            var role = new RoleViewModel()
            {
                id = RolefromDB.Id,
                Name = RolefromDB.Name,
                CreateAt = RolefromDB.CreateAt
            };
            return View(ViewName, role);

        }
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            //     ViewData["Department"] = _DepartmentRepository.GetAll();
            return await Details(id, "Edit");
        }
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] string id, RoleViewModel model)
        {

            if (id != model.id)
                return BadRequest();
            if (ModelState.IsValid)
            {

                var RoleFromDB = await _RoleManager.FindByIdAsync(id);

                if (RoleFromDB is null)
                    return NotFound();

                //Update
                RoleFromDB.Name = model.Name;
                RoleFromDB.CreateAt = model.CreateAt;

                await _RoleManager.UpdateAsync(RoleFromDB);
                return RedirectToAction(nameof(Index));
            }


            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Delete(string id)
        {
            return await Details(id, "Delete");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string id, RoleViewModel model)
        {
            if (id != model.id) return BadRequest();
            if (ModelState.IsValid)
            {
                var RoleFromDB = await _RoleManager.FindByIdAsync(id);
                if (RoleFromDB is null)
                {
                    return NotFound();
                }
                await _RoleManager.DeleteAsync(RoleFromDB);
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        #region AddOrRemoveUser
        [HttpGet]
        public async Task<IActionResult> AddOrRemoveUser(string roleid)
        {
            ViewData["RoleID"] = roleid;
            var Role = await _RoleManager.FindByIdAsync(roleid);
            if (Role is null)
                return NotFound();
            var users = await _UserManager.Users.ToListAsync();
            var userInRoleList = new List<UsersInRoleViewModel>();
            //Convert users to usersinrole view modedl
            foreach (var user in users)
            {
                var usersInRole = new UsersInRoleViewModel()
                {
                    UserID = user.Id,
                    UserName = user.UserName
                };
                if (await _UserManager.IsInRoleAsync(user, Role.Name))
                    usersInRole.IsSelected = true;
                else
                    usersInRole.IsSelected = false;
                userInRoleList.Add(usersInRole);
            }

            return View(userInRoleList);
        }

        [HttpPost]
        public async Task<IActionResult> AddOrRemoveUser(string roleid,List<UsersInRoleViewModel>usersInRoleViewModels)
        {
            var Role = await _RoleManager.FindByIdAsync(roleid); 
            if (Role is null) 
                return NotFound();
            if (ModelState.IsValid)
            {
                foreach (var user in usersInRoleViewModels)
                {
                    var DBuser = await _UserManager.FindByIdAsync(user.UserID);
                    if (DBuser is not null) {
                        //check if user has been selected now and it's not has this role before
                        // Then add this role to the user
                        if (user.IsSelected && !await (_UserManager.IsInRoleAsync(DBuser,Role.Name)))
                        {
                            //needs two parameter=> user in Database and role name
                           await _UserManager.AddToRoleAsync(DBuser, Role.Name);
                        }
                        //check if user has been unselected now and it's  has this role before
                        // Then remove this role to the user
                        else if (!user.IsSelected && await (_UserManager.IsInRoleAsync(DBuser, Role.Name)))
                        {
                            await _UserManager.RemoveFromRoleAsync(DBuser, Role.Name);
                        }
                    }
                }
                //pass id 3shan edit action has id parameter
               return RedirectToAction(nameof(Edit), new {id=roleid});

            }
         
            return View(Role);
        }
        #endregion

    }
}
