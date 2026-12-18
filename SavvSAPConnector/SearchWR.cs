using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SavvSAPConnector
{
   public class SearchWR
    {
        public string CompanyCode { get; set; }
        public List<ConVendorBUVen> lstVendorBUVen { get; set; }
        public List<ConVendorBUPan> lstVendorBUPan { get; set; }
        public List<ConVendorBUGst> lstVendorBUGst { get; set; }
       
    }
    public class ConVendorBUVen
    {
        public string VenName { get; set; }
    }

    public class ConVendorBUPan
    {
        public string PanNo { get; set; }

    }

    public class ConVendorBUGst
    {
        public string GstNo { get; set; }

    }
}
