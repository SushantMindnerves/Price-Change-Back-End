using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class CompanyModal
    {
        public long CompCode { get; set; }
        public string CompName { get; set; }
        public string Currency { get; set; }
        public string CountryName { get; set; }
    }
}