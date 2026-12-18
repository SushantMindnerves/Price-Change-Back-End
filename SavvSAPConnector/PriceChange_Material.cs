using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SavvSAPConnector
{
    public class PriceChange_Material
    {
        private string dbConnString;
        private string sapDest;
        private string BAPI_PriceChange_MaterialDetails = "YMMF_BPM_VENDOR4_MATERIA_PLANT";
        private DataSet ds;

        SapParameterCollection sapInputPara = new SapParameterCollection();
        public DataTable resultsTable { get; private set; }

        //Get Price Change Vendor Details
        public PriceChange_Material(string dbConnString, string sapDest, string PurchaseOrgCode, string PlantCode, string VendorCode)
        {
            this.dbConnString = dbConnString;
            this.sapDest = sapDest;
            sapInputPara.Add("EKORG", PurchaseOrgCode, string.Empty, string.Empty);
            sapInputPara.Add("WERKS", PlantCode, string.Empty, string.Empty);
            sapInputPara.Add("LIFNR", VendorCode, string.Empty, string.Empty);
           // sapInputPara.Add("VEN_NM", "*");
        }

        public DataSet GetMaterialDetails()
        {
            //DataSet dt = null;
            try
            {
                Console.WriteLine("MaterialInfo:Get data from SAP:");
                ERP objERP = new ERP(sapDest, BAPI_PriceChange_MaterialDetails);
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
