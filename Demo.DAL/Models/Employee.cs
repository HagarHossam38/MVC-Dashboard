using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Models
{
    //Lw 3aizen nzbt 7agat leha d3wa bl data validation fi el frontend=> n3mlu fi el view Model
    //Model Class that will represent in Database
    public class Employee : BaseEntity
    {
       // public int ID { get; set; }
        [Required ]
        public string Name { get; set; }
      
        public int? Age { get; set; }
        public decimal Salary  { get; set; }
      
        public string Address { get; set; }

        
        public string Phone { get; set; }
    
        public string Email { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    
        public DateTime HiringDate { get; set; }
       
        public DateTime DateOfCreation { get; set; }
        //Relationship 1-m by convention hai7ot FK hena
        public int? DepartmentID { get; set; }
        public Department Department { get; set; }
        public string ImageName { get; set; } // Upload Photo for each employee=> Store emplyoee path
    }
}
