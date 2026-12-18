using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class ClsEmployeeReportingLine:ClsResponse
    {
        public Int64 Id { get; set; } 
		public Int64 EmpCode { get; set; }
		public int Level { get; set; }
		public string Grade { get; set; }
		public Int64 EmployeeNumber { get; set; }
		public string Firstname { get; set; }
		public string LastName { get; set; }
		public Int32 Position { get; set; }
		public string NameOfPosition { get; set; }
		public string Orgunit { get; set; }
		public string NameOfOrgUnit { get; set; }
		public Int32 CompanyCode { get; set; }
		public string NameOfCompanyCode { get; set; }
        public string Location { get; set; }
		public string NameOfLocation { get; set; }
		public Int32 CostCenter { get; set; }
		public string NameOfCostcenter { get; set; }
		public string Contact { get; set; }
		public string EmailId { get; set; }
		public string Dar01 { get; set; }
		public string ReportingUsrid { get; set; }
		public string Td { get; set; }
         
    }
}