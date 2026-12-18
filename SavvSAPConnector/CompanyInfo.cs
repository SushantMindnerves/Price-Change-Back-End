using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SavvSAPConnector
{
    public class CompanyInfo
    {
        private string dbConnString;
        private string sapDest;
        private string BAPI = "YCOF_BPM_COMPANY_CODES";
        private DataSet ds;
        SapParameterCollection sapInputPara = new SapParameterCollection();
        public DataTable resultsTable { get; private set; }
        public long affectedrecord;
        public CompanyInfo(string dbConnString, string sapDest)
        {
            this.dbConnString = dbConnString;
            this.sapDest = sapDest;

            sapInputPara.Add("BUKRS", string.Empty, string.Empty, string.Empty);
            sapInputPara.Add("BUTXT", string.Empty, string.Empty, string.Empty);

            resultsTable = new DataTable();
            resultsTable.Columns.Add("CompCode", typeof(long));
            resultsTable.Columns.Add("CompName", typeof(string));
            resultsTable.Columns.Add("CountryName", typeof(string));
            resultsTable.Columns.Add("CurrencyCode", typeof(string));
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
                    newRow["CompCode"] = Convert.ToInt64(dr["BUKRS"].ToString());
                    newRow["CompName"] = dr["BUTXT"].ToString();
                    newRow["CountryName"] = dr["LANDX"].ToString();
                    newRow["CurrencyCode"] = dr["WAERS"].ToString();
                    resultsTable.Rows.Add(newRow);
                }
            }

            if (resultsTable.Rows.Count > 0)
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@ICompanyTable", SqlDbType =SqlDbType.Structured, Direction=ParameterDirection.Input, Value = resultsTable }
                };
                DB objDB = new DB(dbConnString);
                affectedrecord = objDB.ExecuteNonQuery("Usp_Ins_CompanyDetails", param);
                Console.WriteLine("Record Affected count:" + affectedrecord);
            }
        }


    }
}
