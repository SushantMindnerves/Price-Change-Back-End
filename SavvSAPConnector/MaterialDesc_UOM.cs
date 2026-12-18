using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SavvSAPConnector
{
   public class MaterialDesc_UOM
    {
        private string dbConnString;
        private string sapDest;
        private string BAPI = "YMMF_BPM_MATERIAL_BI_PLANT";
        private DataSet ds;
        SapParameterCollection sapInputPara = new SapParameterCollection();
      
        public MaterialDesc_UOM(string dbConnString, string sapDest, string MaterialCode,string PlantCode)
        {
            this.dbConnString = dbConnString;
            this.sapDest = sapDest;

            //sapInputPara.Add("WERKS", "2703");
            //sapInputPara.Add("MATNR", "5200246");

            sapInputPara.Add("WERKS", PlantCode, string.Empty, string.Empty);
            sapInputPara.Add("MATNR", MaterialCode, string.Empty, string.Empty);
        }


        public DataTable GetUOMAndPrice()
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
    }
}
