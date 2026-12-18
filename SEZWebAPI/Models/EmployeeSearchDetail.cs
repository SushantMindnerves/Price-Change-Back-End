using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class EmployeeSearchDetail
    {
          public string DomainId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string EmpGrade { get; set; }
        //public string Role { get; set; }
        //public string RoleID { get; set; }
        //public string MultipleRole { get; set; }
        //public string LoggedFlag { get; set; }

    }
}