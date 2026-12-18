using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class ClsExpApproverDetails : ClsResponse
    {
        public string UserId { get; set; }
        public string EmpCode { get; set; }
        public string DomainId { get; set; }
        public string EmailId { get; set; }
        public string EmpName { get; set; }
        public string Role { get; set; }
        public string Description { get; set; }
        public string ProcessId { get; set; }
    }
}