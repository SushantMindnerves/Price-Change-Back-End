using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class ClsMobileExpenseLimitMaster:ClsResponse
    {
        public Int64 SrNo { get; set; }
        public Int64 MobileExpLimitId { get; set; }
        public string EmpCode { get; set; }
        public string Grade { get; set; }
        public string EmpName { get; set; }
        public decimal Rent { get; set; }
        public decimal Usage { get; set; }
        public string MobileNo { get; set; }
        public string ServiceProvider { get; set; }
        public string Remarks { get; set; }
        public string ValidFrom { get; set; }
        public string ValidTo { get; set; }
        public string CurrentUser { get; set; }

        //public bool IsActive { get; set; }
        public string IsActive { get; set; }

    }
}