using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class GLAccountModel
    {
        public String GLAccount { get; set; }
        public String GLAccountDesc { get; set; }
        public string CompanyCode { get; set; }
        public String ChartsOfAccount { get; set; }
        public String Status { get; set; }

    }
}