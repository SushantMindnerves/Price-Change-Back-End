using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SavvSAPConnector
{
    public class VendorAccountGroup
    {
        private string dbConnString;
        private string sapSource;
        private string BAPI = "YMMF_BPM_VEN_ACCOUNT_GRP";
        private DataSet ds;
        ERP objERP;
        DB objDB;
        SapParameterCollection sapInputPara = new SapParameterCollection();
        public long affectedrecord;
        public DataTable resultsTable { get; private set; }
        public VendorAccountGroup(string dbConnString, string sapSource)
        {
            this.dbConnString = dbConnString;
            this.sapSource = sapSource;

            objERP = new ERP(sapSource, BAPI);
            objDB = new DB(dbConnString);

            sapInputPara.Add("NUMKR", string.Empty, string.Empty, string.Empty);
            sapInputPara.Add("XCPDS", string.Empty, string.Empty, string.Empty);
            sapInputPara.Add("TXT30", string.Empty, string.Empty, string.Empty);
            sapInputPara.Add("KTOKK", string.Empty, string.Empty, string.Empty);

            resultsTable = new DataTable();
            resultsTable.Columns.Add("GroupCode", typeof(string));
            resultsTable.Columns.Add("GroupName", typeof(string));
            resultsTable.Columns.Add("Range", typeof(string));
            resultsTable.Columns.Add("Indicator", typeof(string));
        }
        public void Run()
        {
            Console.WriteLine("VendorAccountGroup:Get data from SAP:");
            this.FectFromSAP();
            Console.WriteLine("Done.\n");

            Console.WriteLine("VendorAccountGroup:Save Data On Statging:");
            this.SaveDataInDB();
            Console.WriteLine("Done.\n");
        }
        private void FectFromSAP()
        {
            ds = objERP.GetBAPIData(sapInputPara);
            DataTable dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    DataRow newRow = resultsTable.NewRow();
                    newRow["GroupCode"] = dr["KTOKK"].ToString();
                    newRow["GroupName"] = dr["TXT30"].ToString();
                    newRow["Range"] = dr["NUMKR"].ToString();
                    newRow["Indicator"] = dr["XCPDS"].ToString();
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
                    new SqlParameter() {ParameterName = "@iVendorAccountGroupTable", SqlDbType =SqlDbType.Structured, Direction=ParameterDirection.Input, Value = resultsTable }
                };
                affectedrecord = objDB.ExecuteNonQuery("Usp_Ins_VendorAccountGroup", param);
                Console.WriteLine("Record Affected count:" + affectedrecord);
            }
        }
    }
}
