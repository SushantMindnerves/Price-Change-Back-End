using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;


namespace SavvSAPConnector
{
   public class GLAccount
    {
        private string dbConnString;
        private string sapDest;
        private string BAPI_GLAccountList = "YFIF_BPM_GL_ACCT_CA_TEXT";
        private DataSet ds;
        SapParameterCollection sapInputPara = new SapParameterCollection();
        public DataTable resultsTable { get; private set; }

        //Get GL Account List
        public GLAccount(string dbConnString, string sapDest, string ComapnyCode,string GLAccountNo, string GLAccountDesc, string ChartsOfAcc)
        {
            this.dbConnString = dbConnString;
            this.sapDest = sapDest;

            sapInputPara.Add("CCODE",ComapnyCode, string.Empty, string.Empty);
            sapInputPara.Add("GLACC", GLAccountNo, string.Empty, string.Empty);
            sapInputPara.Add("GLACCTEXT", GLAccountDesc, string.Empty, string.Empty);
            sapInputPara.Add("ONLY_COA", ChartsOfAcc, string.Empty, string.Empty);
        }

        public DataTable GetGLAccount()
        {
            DataTable dt = null;
            try
            {
                Console.WriteLine("CompanyInfo:Get data from SAP:");
                ERP objERP = new ERP(sapDest, BAPI_GLAccountList);
                ds = objERP.GetBAPIData(sapInputPara);
                dt = ds.Tables[0];
            }
            catch (Exception ex)
            {
              
            }
            return dt;
        }

    }
}
