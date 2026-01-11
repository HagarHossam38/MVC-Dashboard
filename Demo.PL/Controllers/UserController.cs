using Demo.DAL.Models;
using Demo.PL.Helper;
using Demo.PL.ViewsModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Demo.PL.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
	{
		public UserManager<ApplicationUser> _UserManager { get; }
		public SignInManager<ApplicationUser> _SignInManager { get; }

		public UserController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
		{
			_UserManager = userManager;
			_SignInManager = signInManager;
		}



		public async Task<IActionResult> Index(string Searchinput)
		{
			var Users = Enumerable.Empty<UserViewModel>();

			if (string.IsNullOrEmpty(Searchinput))
			{
				Users = await _UserManager.Users.Select(u => new UserViewModel()
				{
					ID = u.Id,
					FirstName = u.FirstName,
					LastName = u.LastName,
					Email = u.Email,
					Roles = _UserManager.GetRolesAsync(u).Result

				}).ToListAsync();
			}
			else
			{
				Users = await _UserManager.Users.Where(u => u.Email.ToLower().Contains(Searchinput.ToLower())).Select(u => new UserViewModel()
				{
					ID = u.Id,
					FirstName = u.FirstName,
					LastName = u.LastName,
					Email = u.Email,
					Roles = _UserManager.GetRolesAsync(u).Result

				}).ToListAsync();
				
			}
            return View(Users);
        }

        public async Task<IActionResult> Details(string? ID, string ViewName = "Details")
        {
			if (ID is null)
            {
                return BadRequest();
            }
                // var employee = _EmployeeRepository.GetByID(ID.Value);// Generic Repository
                var userfromDB = await _UserManager.FindByIdAsync(ID);
				if (userfromDB is  null) {
					return NotFound();
				}
			var user = new UserViewModel()
			{
				ID = userfromDB.Id,
				FirstName = userfromDB.FirstName,
				LastName = userfromDB.LastName,
				Email = userfromDB.Email,
				Roles = _UserManager.GetRolesAsync(userfromDB).Result
			};
            return View(ViewName, user);

        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            //     ViewData["Department"] = _DepartmentRepository.GetAll();
            return await Details(id, "Edit");
        }
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] string id, UserViewModel model)
        {

            if (id != model.ID)
                return BadRequest();
            if (ModelState.IsValid)
            {

                var userFromDB=await _UserManager.FindByIdAsync(id);

                if (userFromDB is null)
                    return NotFound();

           
                userFromDB.FirstName = model.FirstName;
                userFromDB.LastName = model.LastName;
                userFromDB.Email = model.Email;
                await _UserManager.UpdateAsync(userFromDB);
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
        public async Task<IActionResult> Delete(string id, UserViewModel model)
        {
            if (id != model.ID) return BadRequest();
            if (ModelState.IsValid)
            {
                var userFromDB = await _UserManager.FindByIdAsync(id);
                if (userFromDB is null)
                {
                    return NotFound();
                }
                await _UserManager.DeleteAsync(userFromDB);
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
    }
}
