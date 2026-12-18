using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SavvSAPConnector
{
    public class Country
    {
        private string dbConnString;
        private string sapDest;
        private string BAPI = "YPSF_BPM_COUNTRY";
        private DataSet ds;
        SapParameterCollection sapInputPara = new SapParameterCollection();
        public long affectedrecord;
        public DataTable resultsTable { get; private set; }
        public Country(string dbConnString, string sapDest)
        {
            this.dbConnString = dbConnString;
            this.sapDest = sapDest;
            sapInputPara.Add("LAND1", string.Empty, string.Empty, string.Empty);
            sapInputPara.Add("LANDX", string.Empty, string.Empty, string.Empty);

            resultsTable = new DataTable();
            resultsTable.Columns.Add("CountryCode", typeof(string));
            resultsTable.Columns.Add("CountryName", typeof(string));
        }

        public void Run()
        {
            Console.WriteLine("Country:Get data from SAP:");
            ERP objERP = new ERP(sapDest, BAPI);
            ds = objERP.GetBAPIData(sapInputPara);
            Console.WriteLine("Done.\n");

            Console.WriteLine("Country:Save data on staging");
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
                    newRow["CountryCode"] = dr["LAND1"].ToString();
                    newRow["CountryName"] = dr["LANDX"].ToString();
                    resultsTable.Rows.Add(newRow);
                }
            }

            if (resultsTable.Rows.Count > 0)
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@ICountryTable", SqlDbType =SqlDbType.Structured, Direction=ParameterDirection.Input, Value = resultsTable }
                };
                DB objDB = new DB(dbConnString);
                affectedrecord = objDB.ExecuteNonQuery("Usp_Ins_Countries", param);
                Console.WriteLine("Record Affected count:" + affectedrecord);
            }
        }
    }
}
