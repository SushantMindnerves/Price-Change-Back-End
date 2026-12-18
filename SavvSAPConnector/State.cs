using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SavvSAPConnector
{
    public class State
    {
        private string dbConnString;
        private string sapSource;
        private string BAPI = "YMMF_BPM_STATE";
        private DataSet ds;
        private DataTable tblcountry;
        DB objDb;
        ERP objERP;
        public long affectedrecord;
        public DataTable resultsTable { get; private set; }

        public State(string dbConnString, string sapSource)
        {
            this.dbConnString = dbConnString;
            this.sapSource = sapSource;

            this.objDb = new DB(this.dbConnString);
            this.objERP = new ERP(sapSource, BAPI);

            resultsTable = new DataTable();
            resultsTable.Columns.Add("CountryCode", typeof(string));
            resultsTable.Columns.Add("StateCode", typeof(string));
            resultsTable.Columns.Add("StateName", typeof(string));
        }

        public void Run()
        {
            this.GetAllCountries();
            Console.WriteLine("Country:Get data from SAP:");
            this.GetAllStateFromSAP();
            Console.WriteLine("Done.\n");

            Console.WriteLine("Country:Save data to staging:");
            this.SaveDataInDB();
            Console.WriteLine("Done.\n");
        }

        private void GetAllCountries()
        {
            tblcountry = objDb.ExecuteReader("Usp_Get_Countries");
        }

        private void GetAllStateFromSAP()
        {
            if (tblcountry.Rows.Count > 0)
            {
                foreach (DataRow dr in tblcountry.Rows)
                {
                    SapParameterCollection sapInputPara = new SapParameterCollection();
                    sapInputPara.Add("LAND1", dr["CountryCode"].ToString(), string.Empty, string.Empty);
                    sapInputPara.Add("BLAND", string.Empty, string.Empty, string.Empty);
                    sapInputPara.Add("BEZEI", string.Empty, string.Empty, string.Empty);

                    ds = objERP.GetBAPIData(sapInputPara);
                    sapInputPara = null;
                    DataTable dt = ds.Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow sdr in dt.Rows)
                        {
                            DataRow newRow = resultsTable.NewRow();
                            newRow["CountryCode"] = dr["CountryCode"].ToString();
                            newRow["StateCode"] = sdr["BLAND"].ToString();
                            newRow["StateName"] = sdr["BEZEI"].ToString();
                            resultsTable.Rows.Add(newRow);
                        }
                    }
                }
            }
        }

        private void SaveDataInDB()
        {
            if (resultsTable.Rows.Count > 0)
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@IStateTable", SqlDbType =SqlDbType.Structured, Direction=ParameterDirection.Input, Value = resultsTable }
                };
                DB objDB = new DB(dbConnString);
                affectedrecord = objDB.ExecuteNonQuery("Usp_Ins_States", param);
                Console.WriteLine("Record Affected count:" + affectedrecord);
            }
        }
    }
}
