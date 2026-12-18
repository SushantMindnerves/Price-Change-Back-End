using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SavvSAPConnector
{
   public class CostCenter
    {
        private string dbConnString;
        private string sapDest;
        private string BAPI = "YCOF_BPM_COSTCENTER_MDATA";
        private DataSet ds;
        SapParameterCollection sapInputPara = new SapParameterCollection();
        public DataTable resultsTable { get; private set; }
        public  CostCenter(string dbConnString, string sapDest, string CompanyCode, string PlantCode)
        {
            this.dbConnString = dbConnString;
            this.sapDest = sapDest;
            
            sapInputPara.Add("KOKRS", "1000", string.Empty, string.Empty);
            sapInputPara.Add("BUKRS", CompanyCode, string.Empty, string.Empty);
            sapInputPara.Add("ABTEI", PlantCode, string.Empty, string.Empty);

            resultsTable = new DataTable();
            resultsTable.Columns.Add("CostCenterCode", typeof(long));
            resultsTable.Columns.Add("CostCenterName", typeof(string));
            resultsTable.Columns.Add("PlantId", typeof(string));
        }

        public DataTable GetCostCenterList()
        {
            DataTable dt = null;
            try
            {
                Console.WriteLine("CompanyInfo:Get data from SAP:");
                ERP objERP = new ERP(sapDest, BAPI);
                ds = objERP.GetBAPIData(sapInputPara);
                dt = ds.Tables[0];
            }
            catch (Exception ex)
            {

            }
            return dt;
        }

        private void SaveDataInDB()
        {
            DataTable dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    DataRow newRow = resultsTable.NewRow();
                    newRow["CostCenterCode"] = Convert.ToInt64(dr["KOSTL"].ToString());
                    newRow["CostCenterName"] = dr["LTEXT"].ToString();
                    newRow["PlantId"] = dr["ABTEI"].ToString();
                    resultsTable.Rows.Add(newRow);
                }
            }

            if (resultsTable.Rows.Count > 0)
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@ICostCenterTable", SqlDbType =SqlDbType.Structured, Direction=ParameterDirection.Input, Value = resultsTable }
                };
                DB objDB = new DB(dbConnString);
                var res = objDB.ExecuteNonQuery("Usp_Ins_CostCenterDetails", param);
                Console.WriteLine("Record Affected count:" + res);
            }
        }
    }
}
