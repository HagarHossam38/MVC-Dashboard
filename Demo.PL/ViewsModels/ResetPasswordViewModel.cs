using System.ComponentModel.DataAnnotations;

namespace Demo.PL.ViewsModels
{
    public class ResetPasswordViewModel
    {
        [Required(ErrorMessage = "Password is Required")]
        [MinLength(5, ErrorMessage = "Minimum Password Length is 5")]
        [DataType(DataType.Password)] // 3shan el password ykon hidden ******
        public string NewPassword { get; set; }

        //-----------------------------------


        [Required(ErrorMessage = "Confirmed Password is Required")]
        [Compare(nameof(NewPassword), ErrorMessage = "Confrim Password doesn't match password")]
        [DataType(DataType.Password)]
        public string ConfirmedPassword { get; set; }
    }
}
