using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SavvSAPConnector
{
    public class PaymentTerms
    {
        private string dbConnString;
        private string sapSource;
        private string BAPI = "YMMF_BPM_VEN_PAYMENT_TERMS";
        private DataSet ds;
        SapParameterCollection sapInputPara;
        ERP objERP;
        DB objDb;
        public DataTable resultsTable { get; private set; }
        public long affectedrecord;
        public PaymentTerms(string dbConnString, string sapSource)
        {
            this.dbConnString = dbConnString;
            this.sapSource = sapSource;

            this.objERP = new ERP(this.sapSource, this.BAPI);
            this.objDb = new DB(this.dbConnString);

            this.sapInputPara = new SapParameterCollection();
            sapInputPara.Add("ZTERM", string.Empty, string.Empty, string.Empty);
            sapInputPara.Add("TEXT1", string.Empty, string.Empty, string.Empty);

            resultsTable = new DataTable();
            resultsTable.Columns.Add("TermCode", typeof(string));
            resultsTable.Columns.Add("TermName", typeof(string));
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

        private void FetchFromSAP()
        {
            ds = objERP.GetBAPIData(sapInputPara);
            DataTable dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    DataRow newRow = resultsTable.NewRow();
                    newRow["TermCode"] = dr["ZTERM"].ToString();
                    newRow["TermName"] = dr["TEXT1"].ToString();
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
                    new SqlParameter() {ParameterName = "@IPaymentTermTable", SqlDbType =SqlDbType.Structured, Direction=ParameterDirection.Input, Value = resultsTable }
                };
                DB objDB = new DB(dbConnString);
                affectedrecord = objDB.ExecuteNonQuery("Usp_Ins_PaymentTerm", param);
                Console.WriteLine("Record Affected count:" + affectedrecord);
            }
        }
    }
}
