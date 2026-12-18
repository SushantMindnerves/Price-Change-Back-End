using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class ClsVBUReports : ClsResponse
    {
        public string SrNo { get; set; }
        public string RequestId { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedDate { get; set; }
        public string RequestCatergory { get; set; }
        public string Vertical { get; set; }
        public string SubVertical { get; set; }
        public string VerticalName { get; set; }
        public string SubVerticalName { get; set; }
        public string Reason { get; set; }
        public string Comments { get; set; }
        public string CompanyCode { get; set; }
        public string Name { get; set; }
        public string State { get; set; }
        public string Gstn { get; set; }
        public string PAN { get; set; }
        public string BlockForAll { get; set; }
        public string BlockForPayment { get; set; }
        public string InstanceStatus { get; set; }
        public string NextUser { get; set; }
        public string ProcessId { get; set; }
        public string StatusId { get; set; }
        public string ProcessName { get; set; }       
    }
}