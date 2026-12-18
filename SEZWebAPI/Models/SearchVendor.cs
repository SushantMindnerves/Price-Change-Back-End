using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class SearchVendor
    {

        public string Category { get; set; }
        public string CompanyCode { get; set; }
        public string VendorCode { get; set; }
        public string PanNo { get; set; }
        public string GSTN { get; set; }
        public string lblVPG { get; set; }
        
        public List<NameObject> lstVendorBUVen { get; set; }
        public List<NameObject> lstVendorBUPan { get; set; }
        public List<NameObject> lstVendorBUGst { get; set; }

    }
    public class NameObject
    {
        public string Name { get; set; }
    }
}