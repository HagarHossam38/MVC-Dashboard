using Demo.DAL.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System;
using Microsoft.AspNetCore.Http;

namespace Demo.PL.ViewsModels
{
    //ViewModel that will rendring in View
    public class EmployeeViewModel
    {
        public int ID { get; set; }
        [Required(ErrorMessage = "Name Is Required")]
        public string Name { get; set; }
        [Range(22, 45)]
        public int? Age { get; set; }
        public decimal Salary { get; set; }
        //mfesh data annotation t-restrict Address input aw t5leh fi shakl mo3yn
        //Use Regulary expression (bs da frontend aktr)
        [RegularExpression(@"[0-9]{1,3}-[a-zA-Z]{5,10}-[a-zA-Z]{4,10}-[a-zA-Z]{5,10}",
            ErrorMessage = "Address Should be like 123-Street-City-Country ")]
        //[0,9] values could be from 0 to 9, {1,3}length could be from 1 to 3

        public string Address { get; set; }//123-Street-City-Country

        [Phone]
        public string Phone { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        [DisplayName("Hiring Date")]
        public DateTime HiringDate { get; set; }
        [DisplayName("Date Of Creation")]
        public DateTime DateOfCreation { get; set; }
        //Relationship 1-m by convention hai7ot FK hena
        public int? DepartmentID { get; set; }
        public Department Department { get; set; }
        public string ImageName { get; set; }

        public IFormFile Image { get; set; }//Hold any types of files
       // we need IFormFile=>3shan da el model elly byt3aml m3 el view w ha save el file nafsu
    }
}
