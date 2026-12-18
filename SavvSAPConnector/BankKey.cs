using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SavvSAPConnector
{
    public class BankKey
    {
        private string dbConnString;
        private string sapSource;
        private string BAPI = "YMMF_BPM_BANK_KEY";
        private DataSet ds;
        SapParameterCollection sapInputPara;
        ERP objERP;
        DB objDb;
        public DataTable resultsTable { get; private set; }
        public BankKey(string dbConnString, string sapSource)
        {
            this.dbConnString = dbConnString;
            this.sapSource = sapSource;

            this.objERP = new ERP(this.sapSource, this.BAPI);
            this.objDb = new DB(this.dbConnString);

            this.sapInputPara = new SapParameterCollection();
            sapInputPara.Add("BUKRS", string.Empty, string.Empty, string.Empty);
            sapInputPara.Add("BANKS", string.Empty, string.Empty, string.Empty);
            sapInputPara.Add("BANKA", "*", string.Empty, string.Empty);
            sapInputPara.Add("STRAS", "*", string.Empty, string.Empty);
            sapInputPara.Add("ORT01", "*", string.Empty, string.Empty);
            sapInputPara.Add("BEZEI", "*", string.Empty, string.Empty);
            sapInputPara.Add("BNKLZ", "*", string.Empty, string.Empty);

            resultsTable = new DataTable();
            resultsTable.Columns.Add("BankKey", typeof(string));
            resultsTable.Columns.Add("BankNo", typeof(string));
            resultsTable.Columns.Add("BankName", typeof(string));
            resultsTable.Columns.Add("StreetNo", typeof(string));
            resultsTable.Columns.Add("City", typeof(string));
            resultsTable.Columns.Add("Branch", typeof(string));
            resultsTable.Columns.Add("RegionalCode", typeof(string));
            resultsTable.Columns.Add("BankCountryCode", typeof(string));
            resultsTable.Columns.Add("CompanyCode", typeof(string));
            resultsTable.Columns.Add("Description", typeof(string));
            resultsTable.Columns.Add("InternationalPayments", typeof(string));
        }

        public void Run()
        {
            Console.WriteLine("BankKey:Get data from SAP:");
            sapInputPara.Add("BANKL", string.Empty, string.Empty, string.Empty);
            this.FetchFromSAP();
            Console.WriteLine("Done.\n");

            Console.WriteLine("BankKey:Save Data On Statging:");
            this.SaveDataInDB();
            Console.WriteLine("Done.\n");
        }

        public void FetchBankDetails(string bankkey) {
            sapInputPara.Add("BANKL", bankkey, string.Empty, string.Empty);
            this.FetchFromSAP();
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
                    newRow["CompanyCode"] = dr["BUKRS"].ToString();
                    newRow["BankCountryCode"] = dr["BANKS"].ToString();
                    newRow["BankKey"] = dr["BANKL"].ToString();
                    newRow["BankName"] = dr["BANKA"].ToString();
                    newRow["StreetNo"] = dr["STRAS"].ToString();
                    newRow["City"] = dr["ORT01"].ToString();
                    newRow["Description"] = dr["BEZEI"].ToString();
                    newRow["BankNo"] = dr["BNKLZ"].ToString();
                    newRow["RegionalCode"] = dr["PROVZ"].ToString();
                    newRow["InternationalPayments"] = dr["SWIFT"].ToString();
                    newRow["Branch"] = dr["BRNCH"].ToString();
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
                    new SqlParameter() {ParameterName = "@IBankKeyTable", SqlDbType =SqlDbType.Structured, Direction=ParameterDirection.Input, Value = resultsTable }
                };
                DB objDB = new DB(dbConnString);
                var res = objDB.ExecuteNonQuery("Usp_Ins_BankKeyDetails", param);
                Console.WriteLine("Record Affected count:" + res);
            }
        }
    }
}
