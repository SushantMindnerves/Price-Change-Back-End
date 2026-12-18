using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class SRFilters
    {
        public long RequestId { get; set; }
        public DateTime? AppliedFrom { get; set; }
        public DateTime? AppliedTill { get; set; }
        public long EmpCode { get; set; }
        public DateTime? AcceptedTill { get; set; }
        public DateTime? AcceptedFrom { get; set; }
        public string CompanyCode { get; set; }
    }

    public class VMCFilter
    {
        public long RequestId { get; set; }
        public string VendorName { get; set; }
        public string InitiatedBy { get; set; }
        public long StatusId { get; set; }
        public string ActivityName { get; set; }
        public string CompanyCode { get; set; }
        public long VerticalId { get; set; }
        public DateTime? AppliedFrom { get; set; }
        public DateTime? AppliedTill { get; set; }
    }
}