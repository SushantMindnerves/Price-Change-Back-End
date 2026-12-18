using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class ClsManageRequest
    {
        public string RequestId { get; set; }
        public string ProcessId { get; set; }
        public string StatusId { get; set; }
        public string CurrentUser { get; set; }
        public string NextUser { get; set; }
        public string PreviousUser { get; set; }
        public string ApproverLevel { get; set; }
        public string PostBy { get; set; }
    }
}