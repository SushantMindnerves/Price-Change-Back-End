using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;


namespace SavvSAPConnector
{
   public class FSVVersionNode
    {
        private string dbConnString;
        private string sapDest;
        private string BAPI = "YFIF_BPM_FSV_NODE";
        private DataSet ds;
        SapParameterCollection sapInputPara = new SapParameterCollection();
        public DataTable resultsTable { get; private set; }

        //Get GL Account List
        public FSVVersionNode(string dbConnString, string sapDest, string FsvVersionNode, string FsvVersion)
        {
            this.dbConnString = dbConnString;
            this.sapDest = sapDest;

            sapInputPara.Add("VERSN", FsvVersion, string.Empty, string.Empty);
            sapInputPara.Add("TXT45", FsvVersionNode, string.Empty, string.Empty);
            
        }

        public DataTable GetFSVVersionNode()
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
