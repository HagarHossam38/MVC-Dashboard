using System.ComponentModel.DataAnnotations;

namespace Demo.PL.ViewsModels
{
	public class SignInViewModel
	{
		[Required(ErrorMessage = "Email is Required")]
		[EmailAddress(ErrorMessage = "Inavlid Email")]
		public string Email { get; set; }

		//-----------------------------------
		[Required(ErrorMessage = "Password is Required")]
		[MinLength(5, ErrorMessage = "Minimum Password Length is 5")]
		[DataType(DataType.Password)] // 3shan el password ykon hidden ******
		public string Password { get; set; }
		//-----------------------------------
		public bool RememberMe { get; set; }	

	}
}
