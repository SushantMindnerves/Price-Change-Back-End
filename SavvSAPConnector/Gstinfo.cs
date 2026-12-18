using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SavvSAPConnector
{
    public class Gstinfo
    {
        private string dbConnString;
        private string sapSource;
        private string BAPI = "YMMF_BPM_GST_NUMBER";
        private DataSet ds;
        SapParameterCollection sapInputPara;
        ERP objERP;
        DB objDb;
        public DataTable resultsTable { get; private set; }
        public Gstinfo(string dbConnString, string sapSource)
        {
            this.dbConnString = dbConnString;
            this.sapSource = sapSource;

            this.objERP = new ERP(this.sapSource, this.BAPI);
            this.objDb = new DB(this.dbConnString);

            this.sapInputPara = new SapParameterCollection();

            resultsTable = new DataTable();
            resultsTable.Columns.Add("VenAccNo", typeof(string));
            resultsTable.Columns.Add("GstNo", typeof(string));
            resultsTable.Columns.Add("GstName", typeof(string));
            resultsTable.Columns.Add("GstType", typeof(string));
        }

       

        public void ValidateGst(string gstno)
        {
            sapInputPara.Add("STCD3", gstno, string.Empty, string.Empty);
            ds = objERP.GetBAPIData(sapInputPara);
            DataTable dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    DataRow newRow = resultsTable.NewRow();
                    newRow["VenAccNo"] = dr["LIFNR"].ToString();
                    newRow["GstNo"] = dr["STCD3"].ToString();
                    newRow["GstName"] = dr["NAME1"].ToString();
                    newRow["GstType"] = dr["EMP"].ToString();
                    resultsTable.Rows.Add(newRow);
                }
            }
        }
             
    }
}
