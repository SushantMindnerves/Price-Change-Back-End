using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SavvSAPConnector
{
    public class Currency
    {
        private string dbConnString;
        private string sapSource;
        private string BAPI = "YMMF_BPM_ORDER_CURRENCY";
        private DataSet ds;
        SapParameterCollection sapInputPara;
        DB objDb;
        ERP objERP;
        public DataTable resultsTable { get; private set; }
        public long affectedrecord;
        public Currency(string dbConnString, string sapSource)
        {
            this.dbConnString = dbConnString;
            this.sapSource = sapSource;

            this.objDb = new DB(this.dbConnString);
            this.objERP = new ERP(sapSource, BAPI);

            this.sapInputPara = new SapParameterCollection();
            sapInputPara.Add("WAERS", "*", string.Empty, string.Empty);
            sapInputPara.Add("LTEXT", "*", string.Empty, string.Empty);

            resultsTable = new DataTable();
            resultsTable.Columns.Add("CurrencyCode", typeof(string));
            resultsTable.Columns.Add("CurrencyName", typeof(string));
        }

        public void Run()
        {
            Console.WriteLine("Currency:Get data from SAP:");
            this.FetchFromSAP();
            Console.WriteLine("Done.\n");

            Console.WriteLine("Currency:Save Data On Statging:");
            this.SaveDataInDB();
            Console.WriteLine("Done.\n");
        }

        private void FetchFromSAP()
        {
            ds = objERP.GetBAPIData(sapInputPara);
            DataTable dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    DataRow newRow = resultsTable.NewRow();
                    newRow["CurrencyCode"] = dr["WAERS"].ToString();
                    newRow["CurrencyName"] = dr["LTEXT"].ToString();
                    resultsTable.Rows.Add(newRow);
                }
            }
        }

        private void SaveDataInDB()
        {
            if (resultsTable.Rows.Count > 0)
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@ICurrencyTable", SqlDbType =SqlDbType.Structured, Direction=ParameterDirection.Input, Value = resultsTable }
                };
                DB objDB = new DB(dbConnString);
                affectedrecord = objDB.ExecuteNonQuery("Usp_Ins_Currencies", param);
                Console.WriteLine("Record Affected count:" + affectedrecord);
            }
        }
    }
}
