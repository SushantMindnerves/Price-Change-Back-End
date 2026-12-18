using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace SavvSAPConnector
{
  public  class PriceChange_POMaterialWise
    {
        private string dbConnString;
        private string sapDest;
         private string BAPI_PriceChange_ALLInfoDetails = "YMM_PENDING_PO_DETAILS";
         private DataSet ds;

        SapParameterCollection sapInputPara = new SapParameterCollection();
        public DataTable resultsTable { get; private set; }

        //Get Price Change All Info Details
        public PriceChange_POMaterialWise(string dbConnString, string sapDest, string MaterialCode, string PurchaseOrgCode, string PlantCode, string VendorCode)
        {
            this.dbConnString = dbConnString;
            this.sapDest = sapDest;
            sapInputPara.Add("MATERIAL", MaterialCode, string.Empty, string.Empty);
            sapInputPara.Add("PUR_ORG", PurchaseOrgCode, string.Empty, string.Empty);
            sapInputPara.Add("PLANT", PlantCode, string.Empty, string.Empty);
            sapInputPara.Add("VENDOR", VendorCode, string.Empty, string.Empty);

        }

        public DataSet GetPOList()
        {

            //DataSet dt = null;
            try
            {
                Console.WriteLine("AllInfo:Get data from SAP:");
                ERP objERP = new ERP(sapDest, BAPI_PriceChange_ALLInfoDetails);
                ds = objERP.GetBAPIData(sapInputPara);

            }
            catch (Exception ex)
            {
                ds = null;
            }
            return ds;
        }

        public DataSet GetPriceChangeALlInfoStructure()
        {
            DataSet dt = null;
            try
            {
                Console.WriteLine("CompanyInfo:Get data from SAP:");
                ERP objERP = new ERP(sapDest, BAPI_PriceChange_ALLInfoDetails);
                ds = objERP.GetBAPIData_PriceStructureDate(sapInputPara);
                // dt = ds.Tables;
            }
            catch (Exception ex)
            {

            }
            return ds;
        }
    }
}
