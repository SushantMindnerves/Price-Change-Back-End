using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class ClsAttachment : ClsResponse
    {
        public long AttchId { get; set; }
        public string AttchDocName { get; set; }
        public string AttchBy { get; set; }
        public DateTime AttchOn { get; set; }
        public string DocPath { get; set; }
    }
}