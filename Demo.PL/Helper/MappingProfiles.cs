using AutoMapper;
using Demo.DAL.Models;
using Demo.PL.ViewsModels;

namespace Demo.PL.Helper
{
    public class MappingProfiles:Profile
    {
        public MappingProfiles()
        {
            // CreateMap inherited from Profile Class

            //CreateMap<EmployeeViewModel, Employee>();//<Src,Dest>
            //CreateMap<Employee, EmployeeViewModel>();//<Src,Dest>
            //OR
            // convert from EmployeeViewModel to Employee and vice versa
            CreateMap<EmployeeViewModel, Employee>().ReverseMap();
            CreateMap<DepartmentViewModel, Department>().ReverseMap();
        }
    }
}
