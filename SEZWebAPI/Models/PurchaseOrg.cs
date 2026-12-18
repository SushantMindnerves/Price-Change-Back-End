using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class PurchaseOrg
    {
        public long CompCode { get; set; }
        public string OrgCode { get; set; }
        public string OrgName { get; set; }
    }
}