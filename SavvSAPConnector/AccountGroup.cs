using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;


namespace SavvSAPConnector
{
   public class AccountGroup
    {
        private string dbConnString;
        private string sapDest;
        private string BAPI = "YFIF_BPM_GL_ACC_GRP";
        private DataSet ds;
        SapParameterCollection sapInputPara = new SapParameterCollection();
        public DataTable resultsTable { get; private set; }

        //Get GL Account List
        public AccountGroup(string dbConnString, string sapDest, string AccountGroup)
        {
            this.dbConnString = dbConnString;
            this.sapDest = sapDest;

            sapInputPara.Add("VONNR", AccountGroup, string.Empty, string.Empty);
        }

        public DataTable GetAccountGroup()
        {
            DataTable dt = null;
            try
            {
                //Console.WriteLine("CompanyInfo:Get data from SAP:");
                //ERP objERP = new ERP(sapDest, BAPI);
                //ds = objERP.GetBAPIData(sapInputPara);
                //dt = ds.Tables[0];

                Console.WriteLine("CompanyInfo:Get data from SAP:");
                ERP objERP = new ERP(sapDest, BAPI);
                ds = objERP.GetBAPIData_AccountGroup(sapInputPara);
            }
            catch (Exception ex)
            {
              
            }
            return dt;
        }

    }
}
