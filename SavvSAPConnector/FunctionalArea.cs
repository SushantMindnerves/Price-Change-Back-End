using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;


namespace SavvSAPConnector
{
   public class FunctionalArea
    {
        private string dbConnString;
        private string sapDest;
        private string BAPI = "YCOF_BPM_FUNCTIONAL_AREA";
        private DataSet ds;
        SapParameterCollection sapInputPara = new SapParameterCollection();
        public DataTable resultsTable { get; private set; }

        //Get GL Account List
        public FunctionalArea(string dbConnString, string sapDest, string FunctionalArea, string FunctionalAreaDesc)
        {
            this.dbConnString = dbConnString;
            this.sapDest = sapDest;

            sapInputPara.Add("FKBER", FunctionalArea,  string.Empty, string.Empty);
            sapInputPara.Add("FKBTX", FunctionalAreaDesc, string.Empty, string.Empty);
            
        }

        public DataTable GetFunctionalArea()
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
