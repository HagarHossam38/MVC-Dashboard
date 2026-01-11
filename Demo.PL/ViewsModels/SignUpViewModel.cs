using System.ComponentModel.DataAnnotations;

namespace Demo.PL.ViewsModels
{
	public class SignUpViewModel
	{
        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Inavlid Email")]
        public string Email { get; set; }

		//-----------------------------------


		[Required(ErrorMessage = "First Name is Required")]
		public string FirstName { get; set; }

		//-----------------------------------

		[Required(ErrorMessage = "Last Name is Required")]
		public string LastName { get; set; }

		//-----------------------------------

		[Required(ErrorMessage = "User Name is Required")]
		public string UserName { get; set; }

		//-----------------------------------

		[Required(ErrorMessage = "Password is Required")]
		[MinLength(5,ErrorMessage ="Minimum Password Length is 5")]
		[DataType(DataType.Password)] // 3shan el password ykon hidden ******
		public string Password { get; set; }

		//-----------------------------------


		[Required(ErrorMessage = "Confirmed Password is Required")]
		[Compare(nameof(Password),ErrorMessage ="Confrim Password doesn't match password")]
		[DataType(DataType.Password)]
		public string ConfirmedPassword { get; set; }

		//-----------------------------------
		public bool IsAgree { get; set; }
	}
}
