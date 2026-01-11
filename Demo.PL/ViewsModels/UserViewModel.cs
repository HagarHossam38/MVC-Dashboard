using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Demo.PL.ViewsModels
{
	public class UserViewModel
	{
        public string ID { get; set; }

        public string FirstName { get; set; }
		public string LastName { get; set; }
		public string Email { get; set; }
		public IEnumerable<string> Roles { get; set; }
		// User can have many roles => may be admin and manager and normal user
		// Role can be assigned to many users =>More than user is admin


		//-----------------------------------
	}
}
