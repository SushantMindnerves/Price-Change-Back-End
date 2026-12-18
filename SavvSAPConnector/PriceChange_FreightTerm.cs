using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using NSAPConnector;


namespace SavvSAPConnector
{
    public class PriceChange_FreightTerm
    {
        private string dbConnString;
        private string sapDest;
        private string BAPI_PriceChange_FreightTermDetails = "YMMF_BPM_INCOTERMS";
        private DataSet ds;

        SapParameterCollection sapInputPara = new SapParameterCollection();
        public DataTable resultsTable { get; private set; }

        //Get Price Change Vendor Details
        public PriceChange_FreightTerm(string dbConnString, string sapDest)
        {
            this.dbConnString = dbConnString;
            this.sapDest = sapDest;
            //sapInputPara.Add("EKORG", PurchaseOrgCode);
            //sapInputPara.Add("WERKS", PlantCode);
            //sapInputPara.Add("LIFNR", VendorCode);
            // sapInputPara.Add("VEN_NM", "*");
        }

        public DataSet GetFreightTermDetails()
        {
            //DataSet dt = null;
            try
            {
                Console.WriteLine("FreightTermInfo:Get data from SAP:");
                ERP objERP = new ERP(sapDest, BAPI_PriceChange_FreightTermDetails);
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
