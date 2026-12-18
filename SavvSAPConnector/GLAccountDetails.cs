using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;


namespace SavvSAPConnector
{
   public class GLAccountDetails
    {
        private string dbConnString;
        private string sapDest;
        private string BAPI_GLAccountDetails = "YFIF_BPM_GL_ACC_DISPLAY";
        private DataSet ds;
        SapParameterCollection sapInputPara = new SapParameterCollection();
        public DataTable resultsTable { get; private set; }

        //Get  GL Account Details
        public GLAccountDetails(string dbConnString, string sapDest, string CompanyCode, string GLAccount)
        {
            this.dbConnString = dbConnString;
            this.sapDest = sapDest;

            //sapInputPara.Add("KTOPL", "1000");
            //sapInputPara.Add("SAKNR", "1000000");
            //sapInputPara.Add("BUKRS", "1000");

            sapInputPara.Add("BUKRS", CompanyCode, string.Empty, string.Empty);
            sapInputPara.Add("SAKNR", GLAccount, string.Empty, string.Empty);
            sapInputPara.Add("KTOPL", "1000", string.Empty, string.Empty);
        }

        public DataSet GetGLAccountDetails()
        {
            DataSet dt = null;
            try
            {
                Console.WriteLine("CompanyInfo:Get data from SAP:");
                ERP objERP = new ERP(sapDest, BAPI_GLAccountDetails);
                ds = objERP.GetBAPIData_GLDetails(sapInputPara);
               // dt = ds.Tables;
            }
            catch (Exception ex)
            {
              
            }
            return ds;
        }

    }
}
