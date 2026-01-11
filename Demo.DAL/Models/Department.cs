using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Models
{
    //Model
    //POCO Class
    //[Required(ErrorMessage ="Code is Required!")] di leha d3wA B el DB & Frontend
    public class Department:BaseEntity
    {
     
       // public int ID { get; set; } // PK elly yhmny k Backend developer // Not Shown in Frontend

        //by default in .net 5 => Refernece Type Allow null
        [Required] 

        //---------------------------
        public string Code { get; set; }// Display to user 
        [Required]
        public string Name { get; set; }

     

        public DateTime DateOfCreation { get; set; }
        public ICollection<Employee> Employees { get; set; }
    }
}
