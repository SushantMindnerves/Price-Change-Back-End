using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SavvSAPConnector
{
   public class HRList
    {
        private string dbConnString;
        private string sapDest;
        private string BAPI = "YHRF_BPM_CONF_PROCESS_HR";
        private DataSet ds;
        string GLCode = string.Empty;
        SapParameterCollection sapInputPara = new SapParameterCollection();
     
        

        public DataTable resultsTable { get; private set; }
        public HRList(string dbConnString, string sapDest, string COMPANYCODE, string PersArea, string PersubArea, string BU, string VERT, string SVRT)
        {
            this.dbConnString = dbConnString;
            this.sapDest = sapDest;
            //sapInputPara.Add("BUKRS", "1000");
            //sapInputPara.Add("PERSA", "1000");
            //sapInputPara.Add("BTRTL", "3053");
            //sapInputPara.Add("BU", "BU02");
            //sapInputPara.Add("VERT", "V058");
            //sapInputPara.Add("SVRT", "S027");
            //sapInputPara.Add("PROCESS", "A");

            sapInputPara.Add("BUKRS", COMPANYCODE, string.Empty, string.Empty);
            sapInputPara.Add("PERSA", PersArea, string.Empty, string.Empty);
            sapInputPara.Add("BTRTL", PersubArea, string.Empty, string.Empty);
            sapInputPara.Add("BU", BU, string.Empty, string.Empty);
            sapInputPara.Add("VERT", VERT, string.Empty, string.Empty);
            sapInputPara.Add("SVRT", SVRT, string.Empty, string.Empty);
            sapInputPara.Add("PROCESS", "A", string.Empty, string.Empty);
        }
        public DataTable GetHRList()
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
