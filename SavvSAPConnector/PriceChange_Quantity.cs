using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SavvSAPConnector
{
    public class PriceChange_Quantity
    {
        private string dbConnString;
        private string sapDest;
        private string BAPI_PriceChange_QuantityDetails = "YMMF_BPM_GR_QTY_LAST_FIN_YR";
        private DataSet ds;

        SapParameterCollection sapInputPara = new SapParameterCollection();
        public DataTable resultsTable { get; private set; }

        //Get Price Change Vendor Details
        public PriceChange_Quantity(string dbConnString, string sapDest, string MaterialCode, string PlantCode, string VendorCode)
        {
            this.dbConnString = dbConnString;
            this.sapDest = sapDest;
            sapInputPara.Add("OS_MAT", MaterialCode, string.Empty, string.Empty);
            sapInputPara.Add("OS_PLANT", PlantCode, string.Empty, string.Empty);
            sapInputPara.Add("OS_VEND", VendorCode, string.Empty, string.Empty);
        }

        public DataSet GetQuantityDetails()
        {
            //DataSet dt = null;
            try
            {
                Console.WriteLine("PriceChange_Quantity:Get data from SAP:");
                ERP objERP = new ERP(sapDest, BAPI_PriceChange_QuantityDetails);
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
