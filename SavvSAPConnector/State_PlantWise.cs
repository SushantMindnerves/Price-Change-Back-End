using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SavvSAPConnector
{
   public class State_PlantWise
    {
        private string dbConnString;
        private string sapDest;
        private string BAPI = "YMMF_BPM_STATE_4_PLANT";
        private DataSet ds;
        SapParameterCollection sapInputPara = new SapParameterCollection();
        public DataTable resultsTable { get; private set; }
        public State_PlantWise(string dbConnString, string sapDest)
        {
            this.dbConnString = dbConnString;
            this.sapDest = sapDest;

            sapInputPara.Add("WERKS", "*", string.Empty, string.Empty);
           // sapInputPara.Add("BUKRS", "2100");


            resultsTable = new DataTable();
            resultsTable.Columns.Add("StateCode", typeof(string));
            resultsTable.Columns.Add("PlantCode", typeof(string));
            resultsTable.Columns.Add("State", typeof(string));
        }

        public void Run()
        {
            Console.WriteLine("CompanyInfo:Get data from SAP:");
            ERP objERP = new ERP(sapDest, BAPI);
            ds = objERP.GetBAPIData(sapInputPara);
            Console.WriteLine("Done.\n");
            Console.WriteLine("CompanyInfo:Save Data On Statging:");
           this.SaveDataInDB();
            Console.WriteLine("Done.\n");
        }

        private void SaveDataInDB()
        {
            DataTable dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    DataRow newRow = resultsTable.NewRow();
                    newRow["StateCode"] = dr["BLAND"].ToString();
                    newRow["PlantCode"] = dr["WERKS"].ToString();
                    newRow["State"] = dr["BEZEI"].ToString();
                    resultsTable.Rows.Add(newRow);
                }
            }

            if (resultsTable.Rows.Count > 0)
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@IStatePlantWiseTable", SqlDbType =SqlDbType.Structured, Direction=ParameterDirection.Input, Value = resultsTable }
                };
                DB objDB = new DB(dbConnString);
                var res = objDB.ExecuteNonQuery("Usp_Ins_StatePlantWise", param);
                Console.WriteLine("Record Affected count:" + res);
            }
        }
    }
}
