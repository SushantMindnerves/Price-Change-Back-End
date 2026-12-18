using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class ClsManageRequestDetails:ClsResponse
    {
        public string Name { get; set; }
        public Int64? EmpCode { get; set; }
        public string DomainId { get; set; }
        public string EmailId { get; set; }
        //public Int64 RequestId { get; set; }
        public string UserType { get; set; }
        public string SubmittedDate { get; set; }
        
    }
}