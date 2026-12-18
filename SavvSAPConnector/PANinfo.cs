using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SavvSAPConnector
{
    public class PANinfo
    {
        private string dbConnString;
        private string sapSource;
        private string BAPI = "YMMF_BPM_TAX_NUMBER";
        private DataSet ds;
        SapParameterCollection sapInputPara;
        ERP objERP;
        DB objDb;
        public DataTable resultsTable { get; private set; }
        public PANinfo(string dbConnString, string sapSource)
        {
            this.dbConnString = dbConnString;
            this.sapSource = sapSource;

            this.objERP = new ERP(this.sapSource, this.BAPI);
            this.objDb = new DB(this.dbConnString);

            this.sapInputPara = new SapParameterCollection();

            resultsTable = new DataTable();
            resultsTable.Columns.Add("VenAccNo", typeof(string));
            resultsTable.Columns.Add("PanNo", typeof(string));
            resultsTable.Columns.Add("PanName", typeof(string));
            resultsTable.Columns.Add("PanType", typeof(string));
        }

        public void Run()
        {
            Console.WriteLine("PaymentTerms:Get data from SAP:");
            this.FetchFromSAP();
            Console.WriteLine("Done.\n");

            Console.WriteLine("PaymentTerms:Save Data On Statging:");
            this.SaveDataInDB();
            Console.WriteLine("Done.\n");
        }

        public void ValidatePan(string panno)
        {
            sapInputPara.Add("STENR", panno, string.Empty, string.Empty);
            ds = objERP.GetBAPIData(sapInputPara);
            DataTable dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    DataRow newRow = resultsTable.NewRow();
                    newRow["VenAccNo"] = dr["LIFNR"].ToString();
                    newRow["PanNo"] = dr["STENR"].ToString();
                    newRow["PanName"] = dr["NAME1"].ToString();
                    newRow["PanType"] = dr["EMP"].ToString();
                    resultsTable.Rows.Add(newRow);
                }
            }
        }

        private void FetchFromSAP()
        {
            sapInputPara.Add("STENR", string.Empty, string.Empty, string.Empty);
            ds = objERP.GetBAPIData(sapInputPara);
            DataTable dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    DataRow newRow = resultsTable.NewRow();
                    newRow["VenAccNo"] = dr["LIFNR"].ToString();
                    newRow["PanNo"] = dr["STENR"].ToString();
                    newRow["PanName"] = dr["NAME1"].ToString();
                    newRow["PanType"] = dr["EMP"].ToString();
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
                    new SqlParameter() {ParameterName = "@IPanTable", SqlDbType =SqlDbType.Structured, Direction=ParameterDirection.Input, Value = resultsTable }
                };
                DB objDB = new DB(dbConnString);
                var res = objDB.ExecuteNonQuery("Usp_Ins_PANDetails", param);
                Console.WriteLine("Record Affected count:" + res);
            }
        }
    }
}
