using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SavvSAPConnector
{
    public class EmpProbation
    {
        private string dbConnString;
        private string sapSource;
        private string BAPI = "YHRF_BPM_PROB_EMPLOYEE";
        private DataSet ds;
        SapParameterCollection sapInputPara;
        ERP objERP;
        DB objDb;
        public DataTable resultsTable { get; private set; }
        public EmpProbation(string dbConnString, string sapSource) {
            this.dbConnString = dbConnString;
            this.sapSource = sapSource;

            this.objERP = new ERP(this.sapSource, this.BAPI);
            this.objDb = new DB(this.dbConnString);

            this.sapInputPara = new SapParameterCollection();

            resultsTable = new DataTable();
            resultsTable.Columns.Add("PersonNum", typeof(string));
            resultsTable.Columns.Add("EndDate", typeof(DateTime));
            resultsTable.Columns.Add("BegDate", typeof(DateTime));
            resultsTable.Columns.Add("EmpName", typeof(string));
            resultsTable.Columns.Add("Grade", typeof(string));
            resultsTable.Columns.Add("SupFirstName", typeof(string));
            resultsTable.Columns.Add("SupLastName", typeof(string));
            resultsTable.Columns.Add("SupEmail", typeof(string));
            resultsTable.Columns.Add("BUHR", typeof(string));
        }

        public void Run()
        {
            sapInputPara.Add("WA_DATE", DateTime.Now.ToString("yyyyMMdd"), string.Empty, string.Empty);
            Console.WriteLine("Employee Confirmation:Get data from SAP:");
            this.FetchDataFromSAP();
            Console.WriteLine("Done");
        }

        private void FetchDataFromSAP() {
            ds = objERP.GetBAPIData(sapInputPara);
            DataTable dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    DataRow newRow = resultsTable.NewRow();
                    newRow["PersonNum"] = dr["PERNR"].ToString();
                    newRow["EndDate"] = Convert.ToDateTime(dr["ENDDA"]);
                    newRow["BegDate"] = Convert.ToDateTime(dr["BEGDA"]);
                    newRow["EmpName"] = dr["ENAME"].ToString();
                    newRow["Grade"] = dr["PLANS"].ToString();
                    newRow["SupFirstName"] = dr["SUPERVISORFIRSTNAME"].ToString();
                    newRow["SupLastName"] = dr["SUPERVISORLASTNAME"].ToString();
                    newRow["SupEmail"] = dr["SUPERVISOREMAILID"].ToString();
                    newRow["BUHR"] = dr["BUHR"].ToString();
                    resultsTable.Rows.Add(newRow);
                }
            }
        }
    }
}
