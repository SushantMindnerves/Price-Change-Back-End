using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;


namespace SavvSAPConnector
{
   public class FSVVersion
    {
        private string dbConnString;
        private string sapDest;
        private string BAPI = "YFIF_BPM_FSV";
        private DataSet ds;
        SapParameterCollection sapInputPara = new SapParameterCollection();
        public DataTable resultsTable { get; private set; }

        //Get GL Account List
        public FSVVersion(string dbConnString, string sapDest, string FsvVersion, string FsvVersionName)
        {
            this.dbConnString = dbConnString;
            this.sapDest = sapDest;

            sapInputPara.Add("VERSN", FsvVersion, string.Empty, string.Empty);
            sapInputPara.Add("VSTXT", FsvVersionName, string.Empty, string.Empty);
            
        }

        public DataTable GetFSVVersion()
        {
            DataTable dt = null;
            try
            {
                Console.WriteLine("CompanyInfo:Get data from SAP:");
                ERP objERP = new ERP(sapDest, BAPI);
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
