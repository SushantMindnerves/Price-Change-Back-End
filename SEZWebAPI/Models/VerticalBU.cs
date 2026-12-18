using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class VerticalBU
    {
        public long VerticalId { get; set; }
        public string VerticalName { get; set; }
    }
    public class ReasonsBU
    {
        public long ReasonId { get; set; }
        public string Reason { get; set; }
    }
    public class SubVerticalBU
    {
        public long VerticalId { get; set; }
        public string SubVerticalName { get; set; }
    }

    public class Approvars
    {        
        public string Name { get; set; }
        public string Domain { get; set; }
        public string Email { get; set; }
    }
    public class VPGList
    {
        public string Name { get; set; }        
    }

    public class VendorBUWorkflow : ClsResponse
    {
        public string Status { get; set; }
        public string EmpName { get; set; }
        public string Remarks { get; set; }
        public long ApprovalLevel { get; set; }
        public string CreatedOn { get; set; }
        public string RequestType { get; set; }
        public string Email { get; set; }
    }
    public class TransferBU
    {
        public long RequestId { get; set; }
        public string TranferFrom { get; set; }
        public string TranferTo { get; set; }
    }

}