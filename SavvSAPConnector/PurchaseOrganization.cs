using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SavvSAPConnector
{
    public class PurchaseOrganization
    {
        private string dbConnString;
        private string sapDest;
        private string BAPI = "YMMF_BPM_PUR_ORG";
        private DataSet ds;
        ERP objERP;
        DB objDB;
        private DataTable tblCompany;
        public DataTable resultsTable { get; private set; }
        public long affectedrecord;
        public PurchaseOrganization(string dbConnString, string sapDest)
        {
            this.dbConnString = dbConnString;
            this.sapDest = sapDest;

            objDB = new DB(dbConnString);
            objERP = new ERP(sapDest, BAPI);

            resultsTable = new DataTable();
            resultsTable.Columns.Add("CompCode", typeof(long));
            resultsTable.Columns.Add("OrgCode", typeof(string));
            resultsTable.Columns.Add("OrgName", typeof(string));
        }

        public void Run()
        {
            this.GetAllCompanies();
            Console.WriteLine("PurchaseOrganization:Get data from SAP:");
            this.fetchFromSAP();
            Console.WriteLine("Done.\n");

            Console.WriteLine("PurchaseOrganization:Save Data On Statging:");
            this.SaveDataInDB();
            Console.WriteLine("Done.\n");
        }
        private void GetAllCompanies()
        {
            tblCompany = objDB.ExecuteReader("Usp_Get_Companies");
        }

        private void fetchFromSAP() {
            if (tblCompany.Rows.Count > 0)
            {
                foreach (DataRow dr in tblCompany.Rows)
                {
                    SapParameterCollection sapInputPara = new SapParameterCollection();
                    sapInputPara.Add("BUKRS", dr["CompCode"].ToString(), string.Empty, string.Empty);
                    sapInputPara.Add("EKORG", string.Empty, string.Empty, string.Empty);
                    sapInputPara.Add("EKOTX", string.Empty, string.Empty, string.Empty);

                    ds = objERP.GetBAPIData(sapInputPara);
                    sapInputPara = null;
                    DataTable dt = ds.Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow sdr in dt.Rows)
                        {
                            DataRow newRow = resultsTable.NewRow();
                            newRow["CompCode"] = Convert.ToInt64(dr["CompCode"]);
                            newRow["OrgCode"] = sdr["EKORG"].ToString();
                            newRow["OrgName"] = sdr["EKOTX"].ToString();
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
                    new SqlParameter() {ParameterName = "@IOrganisationTable", SqlDbType =SqlDbType.Structured, Direction=ParameterDirection.Input, Value = resultsTable }
                };
                affectedrecord = objDB.ExecuteNonQuery("Usp_Ins_PurchaseOrganisation", param);
                Console.WriteLine("Record Affected count:" + affectedrecord);
            }
        }
    }
}
