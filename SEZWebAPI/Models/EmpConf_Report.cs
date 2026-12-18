using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class EmpConf_Report
    {
        public long RequestId { get; set; }
        public String ReporMangerEmail { get; set; }
        public string BUHREmail { get; set; }
        public DateTime? DueDateOfConfirmation { get; set; }
        public String Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? ToDate { get; set; }
        public String EmployeeNumber { get; set; }

       
    }
}