using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class ClsActivityLog
    {
        public string ProcessName { get; set; }
        public string RequestId { get; set; }
        public string StatusId { get; set; }
        public string LogDescription { get; set; }
        public string Remarks { get; set; }
        public string CurrentUser { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}