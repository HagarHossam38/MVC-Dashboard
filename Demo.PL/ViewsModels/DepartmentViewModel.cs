using Demo.DAL.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System;

namespace Demo.PL.ViewsModels
{
    public class DepartmentViewModel
    {
        //[Required(ErrorMessage ="Code is Required!")] di leha d3wA B el DB & Frontend
      
           public int ID { get; set; } // PK elly yhmny k Backend developer // Not Shown in Frontend

            //by default in .net 5 => Refernece Type Allow null
            [Required(ErrorMessage = "Code is Required!")] // Will show in Front end

            //---------------------------
            public string Code { get; set; }// Display to user 
            [Required(ErrorMessage = "Name is Required!")]
            public string Name { get; set; }

            [DisplayName("Date Of Creation")] //lw 3aizen n8yr display name fi el front end

            public DateTime DateOfCreation { get; set; }
            public ICollection<Employee> Employees { get; set; }
        }
}
