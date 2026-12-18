using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SavvSAPConnector
{
    public class PriceChange_Vendor
    {
        private string dbConnString;
        private string sapDest;
        private string BAPI_PriceChange_VendorDetails = "YMMF_BPM_VENDOR4_MATERIA_PLANT";
        private DataSet ds;
        
        SapParameterCollection sapInputPara = new SapParameterCollection();
        public DataTable resultsTable { get; private set; }

        //Get Price Change Vendor Details
        public PriceChange_Vendor(string dbConnString, string sapDest, string PurchaseOrgCode, string PlantCode, string VendorCode, string VendorName)
        {
            this.dbConnString = dbConnString;
            this.sapDest = sapDest;
            sapInputPara.Add("EKORG", PurchaseOrgCode, string.Empty, string.Empty);
            sapInputPara.Add("WERKS", PlantCode, string.Empty, string.Empty);
            sapInputPara.Add("VENDOR", VendorCode, string.Empty, string.Empty);
            sapInputPara.Add("VEN_NM", VendorName, string.Empty, string.Empty);
        }

        public DataSet GetVendorDetails()
        {
            //DataSet dt = null;
            try
            {
                Console.WriteLine("VendorInfo:Get data from SAP:");
                ERP objERP = new ERP(sapDest, BAPI_PriceChange_VendorDetails);
                ds = objERP.GetBAPIData(sapInputPara);
            }
            catch (Exception ex)
            {
                ds = null;
            }
            return ds;
        }
    }
}
