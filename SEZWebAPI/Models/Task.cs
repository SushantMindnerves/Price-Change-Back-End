using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class Task
    {
        public string Application { get; set; }
        public long RequestId { get; set; }
        public string Status { get; set; }
        public DateTime RequestDate { get; set; }
        public string AssignDate { get; set; }
        public string Activity { get; set; }
        public string Performer { get; set; }
        public string CreatedBy { get; set; }
        public string Remarks { get; set; }
    }
}