using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SavvSAPConnector
{
    public class Plants
    {
        private string dbConnString;
        private string sapSource;
        private string BAPI = "YMMF_BPM_CC_PLANT_LIST";
        private DataSet ds;
        private DataTable tblCompany;
        DB objDb;
        ERP objERP;
        SapParameterCollection sapInputPara = new SapParameterCollection();
        public DataTable resultsTable { get; private set; }
        public long affectedrecord;
        public Plants(string dbConnString, string sapSource)
        {
            this.dbConnString = dbConnString;
            this.sapSource = sapSource;

            this.objDb = new DB(this.dbConnString);
            this.objERP = new ERP(sapSource, BAPI);

            resultsTable = new DataTable();
            resultsTable.Columns.Add("CompCode", typeof(long));
            resultsTable.Columns.Add("PlantCode", typeof(string));
            resultsTable.Columns.Add("PlantName", typeof(string));
        }

        public void Run()
        {
            this.GetAllCompanies();
            Console.WriteLine("Plant:Get data from SAP:");
            this.FetchFromSAP();
            Console.WriteLine("Done.\n");

            Console.WriteLine("Plant:Save Data On Statging:");
            this.SaveDataInDB();
            Console.WriteLine("Done.\n");
        }

        private void GetAllCompanies()
        {
            tblCompany = objDb.ExecuteReader("Usp_Get_Companies");
        }

        private void FetchFromSAP()
        {
            if (tblCompany.Rows.Count > 0)
            {
                foreach (DataRow dr in tblCompany.Rows)
                {
                    SapParameterCollection sapInputPara = new SapParameterCollection();
                    sapInputPara.Add("BUKRS", dr["CompCode"].ToString(), string.Empty, string.Empty);

                    ds = objERP.GetBAPIData(sapInputPara);
                    sapInputPara = null;
                    DataTable dt = ds.Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow sdr in dt.Rows)
                        {
                            DataRow newRow = resultsTable.NewRow();
                            newRow["CompCode"] = Convert.ToInt64(dr["CompCode"]);
                            newRow["PlantCode"] = sdr["WERKS"].ToString();
                            newRow["PlantName"] = sdr["NAME1"].ToString();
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
                    new SqlParameter() {ParameterName = "@IPlantTable", SqlDbType =SqlDbType.Structured, Direction=ParameterDirection.Input, Value = resultsTable }
                };
                DB objDB = new DB(dbConnString);
                affectedrecord = objDB.ExecuteNonQuery("Usp_Ins_PlantDetails", param);
                Console.WriteLine("Record Affected count:" + affectedrecord);
            }
        }
    }
}
