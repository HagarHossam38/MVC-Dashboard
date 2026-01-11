using Demo.DAL.Models;
using Demo.PL.Helper;
using Demo.PL.ViewsModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.CodeAnalysis;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Demo.PL.Controllers
{
    public class AccountController : Controller
    {
        //public IActionResult Index()
        //{
        //    return View();
        //}

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            //Allow Di
            _UserManager = userManager;
            _SignInManager = signInManager;
        }

        public UserManager<ApplicationUser> _UserManager { get; }
        public SignInManager<ApplicationUser> _SignInManager { get; }
        #region Sign Up
        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }
        [HttpPost]

        public async Task<IActionResult> SignUp(SignUpViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _UserManager.FindByNameAsync(model.UserName);
                if (user is null) {
                    user = await _UserManager.FindByEmailAsync(model.Email);
                    if (user is null)
                    {
                        //Manual mapping from view model to model
                        user = new ApplicationUser()
                        {
                            UserName = model.UserName,
                            Email = model.Email,
                            FirstName = model.FirstName,
                            LastName = model.LastName,
                            //  PasswordHash=model.Password, //mynf3sh n3ml kda 3shan m7tagen n3ml encrypt ll password el awl
                            // create fn => Encrypt password
                            IsAgree = model.IsAgree

                        };

                        var result = await _UserManager.CreateAsync(user, model.Password);
                        if (result.Succeeded)
                        {
                            return RedirectToAction(nameof(SignIn));
                        }
                        foreach (var error in result.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "User Is Already Exist :(");
                }
            }
            return View(model);
        }
        #endregion


        #region SignIn
        [HttpGet]
        public IActionResult SignIn() { return View(); }

        [HttpPost]
        public async Task<IActionResult> SignIn(SignInViewModel model) {

            if (ModelState.IsValid)
            {
                var user = await _UserManager.FindByEmailAsync(model.Email);//await  => return user
                if (user is not null)
                {
                    bool flag = await _UserManager.CheckPasswordAsync(user, model.Password);
                    if (flag) {
                        //_SignInManager.PasswordSignInAsync(user,
                        //model.Password,
                        ///*Token*/ True=> yfsl 3aml login-False=> signout when browser closed
                        ///,*Login on Failure*False=> di lw 3aml signin aktr with invalid credeintials n2fl el account bta3u);
                        var result = await _SignInManager.PasswordSignInAsync(user, model.Password,/*Token*/ model.RememberMe, false);
                        // Why we don't use User.Password=> 3shan hena el password haib2a encrypted
                        if (result.Succeeded)
                        {
                            return RedirectToAction(nameof(HomeController.Index), "Home");
                        }
                    }
                }
                ModelState.AddModelError(string.Empty, "Invalid User Name or Password");

            }
            return View(model); } 

        #endregion

        #region SignOut
        public new async Task<IActionResult> SignOut()
        {//new=> 3shan n hide el implementation bta3 el parent
            await _SignInManager.SignOutAsync();
            return RedirectToAction(nameof(SignIn));
        }
        #endregion

        #region Forget Password
        public IActionResult ForgetPassword()
        {
            return View();
        }

        public async Task<IActionResult> SendResetPasswordURL(ForgetPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _UserManager.FindByEmailAsync(model.Email);
                if (user is not null)

                {
                    //          (1) Generate Token
                    // We need to register Token service
                    var token = await _UserManager.GeneratePasswordResetTokenAsync(user);
                    //           (2) Generate Email
                    //https://localhost:44387/Account/ResetPassword?hagarhossam@gmail.com
                    //There is built in fuction that can generate URL
                    //var url=Url.Action(Action,Controller,Values,Request=>HTTP/HHTPs)
                    //Request.schema=Http;
                    var url = Url.Action("ResetPassword", "Account", new { email = model.Email, token = token }, Request.Scheme);
                    //bs m7tagen n7ot expire date ll email da 3shan msh ay 7ad m3ah el link y2dr yi8r el password(Token)
                    //Token da byt8ir
                    //          (1) Generate Token

                    //https://localhost:44387/Account/ResetPassword?hagarhossam@gmail.com&token=
                    //(3)Create Email
                    //we Must Create Email Class in DAL
                    Email email = new Email()
                    {
                        Subject = "Reset Your Password",
                        Recipients = model.Email,
                        Body = url
                    };
                    //(4)Send Email
                    //Create class in helper folder (EmailSetteings)
                    EmailSettings.SendEmail(email);
                    return RedirectToAction(nameof(CheckYourInbox));
                    //Link=> View with 2 inputs=> new password&Confirm new password

                }
                ModelState.AddModelError(string.Empty, "Invalid Email");
            }
            return RedirectToAction(nameof(ForgetPassword));
        }

        public IActionResult CheckYourInbox()
        {
            return View();
        }
    
        #endregion

        #region ResetPassword
        [HttpGet]
        public IActionResult ResetPassword(string email, string token)
        {
            //3aizen na5ud el email w el token mn el link
            //=>3shan nt2kd en m7slsh fehom ay ta8ieer


            TempData["email"] = email;
            TempData["token"] = token;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var email = TempData["email"] as string;
                var token = TempData["token"] as string;
                var user = await _UserManager.FindByEmailAsync(email);
                if (user is not null)
                {
                   var result= await _UserManager.ResetPasswordAsync(user, token, model.NewPassword);
                    if (result.Succeeded)
                    {
                        return RedirectToAction(nameof(SignIn));
                    }
                    foreach(var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
                ModelState.AddModelError(string.Empty, "Invalid Reset Password link");

			}
            return View();
        }
        #endregion

        #region access denied
        public IActionResult AccessDenied()
        {
            return View();
        }

        #endregion
    }
}
