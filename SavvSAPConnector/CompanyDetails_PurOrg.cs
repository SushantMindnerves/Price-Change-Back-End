using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SavvSAPConnector
{
    public class CompanyDetails_PurOrg
    {
        private string dbConnString;
        private string sapDest;
        private string BAPI_CompanyDetails_PurOrg = "YMMF_BPM_CC_4_PURORG";
        private DataSet ds;
        SapParameterCollection sapInputPara = new SapParameterCollection();
        public DataTable resultsTable { get; private set; }

        //Get  GL Account Details
        public CompanyDetails_PurOrg(string dbConnString, string sapDest, string PurchaseGroup)
        {
            this.dbConnString = dbConnString;
            this.sapDest = sapDest;
            sapInputPara.Add("EKORG", PurchaseGroup, string.Empty, string.Empty);
        }

        public DataSet GetComanyName()
        {
            //DataSet dt = null;
            try
            {
                Console.WriteLine("CompanyInfo:Get data from SAP:");
                ERP objERP = new ERP(sapDest, BAPI_CompanyDetails_PurOrg);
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
