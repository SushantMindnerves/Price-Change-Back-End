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
    public class VendorBlockUnblock
    {
        private string dbConnString;
        private string sapSource;
        private string BAPI = "YFI_VEND_BLOCK";
        private DataSet ds;
        SapParameterCollection sapInputPara;
        ERP objERP;
        DB objDb;
        public DataSet resultsTable { get; private set; }
        public VendorBlockUnblock(string dbConnString, string sapSource)
        {
            this.dbConnString = dbConnString;
            this.sapSource = sapSource;

            this.objERP = new ERP(this.sapSource, this.BAPI);
            this.objDb = new DB(this.dbConnString);
            this.sapInputPara = new SapParameterCollection();
            resultsTable = new DataSet();

            //resultsTable.Tables[0].Columns.Add("VendorCode", typeof(string));
            //resultsTable.Tables[0].Columns.Add("CompanyCode", typeof(string));
            //resultsTable.Tables[0].Columns.Add("BlockForAll", typeof(string));
            //resultsTable.Tables[0].Columns.Add("VendorName", typeof(string));
            //resultsTable.Tables[0].Columns.Add("State", typeof(string));
            //resultsTable.Tables[0].Columns.Add("GSTN", typeof(string));
            //resultsTable.Tables[0].Columns.Add("PAN", typeof(string));
            //resultsTable.Tables[0].Columns.Add("BlockForPayment", typeof(string));           
        }
     
        public void FetchFromSAP(SearchWR objr)
        {
            resultsTable = objERP.GetBAPIDataVBU(objr);
            //DataTable dt = ds.Tables[0];
            //if (dt.Rows.Count > 0)
            //{
            //    foreach (DataRow dr in dt.Rows)
            //    {
            //        DataRow newRow = resultsTable.NewRow();
            //        newRow["VendorCode"] = dr["LIFNR"].ToString();
            //        newRow["CompanyCode"] = dr["BUKRS"].ToString();
            //        newRow["BlockForAll"] = dr["SPERR"].ToString();
            //        newRow["VendorName"] = dr["NAME1"].ToString();
            //        newRow["State"] = dr["REGIO"].ToString();
            //        newRow["GSTN"] = dr["STCD3"].ToString();
            //        newRow["PAN"] = dr["STENR"].ToString();
            //        newRow["BlockForPayment"] = dr["ZSPERR"].ToString();                   
            //        resultsTable.Rows.Add(newRow);
            //    }
            //}
        }

    }
}
