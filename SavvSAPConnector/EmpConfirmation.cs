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
   public class EmpConfirmation
    {
        private string dbConnString;
        private string sapSource;
        private string BAPI = "YHRF_ALL_EMP_DETAILS";
        private DataSet ds;
        SapParameterCollection sapInputPara;
        ERP objERP;
        DB objDb;
        public DataTable resultsTable { get; private set; }
        public EmpConfirmation(string dbConnString, string sapSource)
        {
            this.dbConnString = dbConnString;
            this.sapSource = sapSource;

            this.objERP = new ERP(this.sapSource, this.BAPI);
            this.objDb = new DB(this.dbConnString);
            this.sapInputPara = new SapParameterCollection();
        }
        public void FetchEmployeeDetails(string EmpCode)
        {
            sapInputPara.Add("P_PERNR", EmpCode, string.Empty, string.Empty);
            this.FetchFromSAP();
        }
        private void FetchFromSAP()
        {
            ds = objERP.GetBAPIData(sapInputPara);
            DataTable dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                resultsTable = dt;
                //foreach (DataRow dr in dt.Rows)
                //{
                //    //DataRow newRow = resultsTable.NewRow();
                //    //newRow["CompanyCode"] = dr["BUKRS"].ToString();
                //    //newRow["BankCountryCode"] = dr["BANKS"].ToString();
                //    //newRow["BankKey"] = dr["BANKL"].ToString();
                //    //newRow["BankName"] = dr["BANKA"].ToString();
                //    //newRow["StreetNo"] = dr["STRAS"].ToString();
                //    //newRow["City"] = dr["ORT01"].ToString();
                //    //newRow["Description"] = dr["BEZEI"].ToString();
                //    //newRow["BankNo"] = dr["BNKLZ"].ToString();
                //    //newRow["RegionalCode"] = dr["PROVZ"].ToString();
                //    //newRow["InternationalPayments"] = dr["SWIFT"].ToString();
                //    //newRow["Branch"] = dr["BRNCH"].ToString();
                //    //resultsTable.Rows.Add(newRow);
                //}
            }
        }
    }
}
