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
    public class VendorSchema
    {
        private string dbConnString;
        private string sapSource;
        private string BAPI = "YMMF_BPM_VEN_SCHEMA";
        private DataSet ds;
        SapParameterCollection sapInputPara;
        DB objDb;
        ERP objERP;
        public DataTable resultsTable { get; private set; }
        public long affectedrecord;
        public VendorSchema(string dbConnString, string sapSource)
        {
            this.dbConnString = dbConnString;
            this.sapSource = sapSource;

            this.objDb = new DB(this.dbConnString);
            this.objERP = new ERP(sapSource, BAPI);

            this.sapInputPara = new SapParameterCollection();
            sapInputPara.Add("KALSK", "*", string.Empty, string.Empty);
            sapInputPara.Add("KALSB", "*", string.Empty, string.Empty);
            sapInputPara.Add("EKORG", "*", string.Empty, string.Empty);

            resultsTable = new DataTable();
            resultsTable.Columns.Add("OrgCode", typeof(string));
            resultsTable.Columns.Add("GrpCode", typeof(string));
            resultsTable.Columns.Add("GrpName", typeof(string));
        }

        public void Run()
        {
            Console.WriteLine("Vendor Schema:Get data from SAP:");
            this.FetchFromSAP();
            Console.WriteLine("Done.\n");

            Console.WriteLine("Vendor Schema:Save Data On Statging:");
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
                    newRow["OrgCode"] = dr["EKORG"].ToString();
                    newRow["GrpCode"] = dr["KALSK"].ToString();
                    newRow["GrpName"] = dr["KALSB"].ToString();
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
                    new SqlParameter() {ParameterName = "@IVendorSchemaType", SqlDbType =SqlDbType.Structured, Direction=ParameterDirection.Input, Value = resultsTable }
                };
                DB objDB = new DB(dbConnString);
                affectedrecord = objDB.ExecuteNonQuery("Usp_Ins_VendorSchema", param);
                Console.WriteLine("Record Affected count:" + affectedrecord);
            }
        }
    }
}
