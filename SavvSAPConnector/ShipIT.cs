using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NSAPConnector;
using System.Data;

namespace SavvSAPConnector
{
    public class ShipIT
    {
        private string dbConnString;
        private string sapSource;
        private string BAPI = string.Empty;
        private DataSet ds;
        SapParameterCollection sapInputPara;
        ERP objERP;
        DB objDb;
        public DataTable resultsTable { get; private set; }
        public ShipIT(string dbConnString, string sapSource)
        {
            this.dbConnString = dbConnString;
            this.sapSource = sapSource;

            
            this.objDb = new DB(this.dbConnString);
            this.sapInputPara = new SapParameterCollection();
        }

        public void FetchModeOfShipment()
        {
            this.BAPI = "YMMF_BPM_SHIPMENT_MODE";
            this.objERP = new ERP(this.sapSource, this.BAPI);
            this.FetchFromSAP();
        }
        private void FetchFromSAP()
        {
            ds = objERP.GetBAPIData(sapInputPara);
            DataTable dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                resultsTable = dt;
            }
        }
        private void FetchFromSAP_MaterialDetails()
        {
            ds = objERP.GetBAPIData(sapInputPara);
            DataTable dt = ds.Tables[5];
            if (dt.Rows.Count > 0)
            {
                resultsTable = dt;
            }
        }
        public void FetchShipmentTerm()
        {
            this.BAPI = "YMMF_BPM_SHIPMENT_TERM";
            this.objERP = new ERP(this.sapSource, this.BAPI);
            this.FetchFromSAP();
        }
        public void FetchGrossWeight()
        {
            this.BAPI = "YMMF_BPM_UOM";
            this.objERP = new ERP(this.sapSource, this.BAPI);
            // sapInputPara.Add("P_PERNR", EmpCode);
            this.FetchFromSAP();
        }

        // 
        public void FetchsearchVendorDetails(string suppilerCode, string supplierName)
        {
            this.BAPI = "YMMF_BPM_ONLY_VENDOR";
            this.objERP = new ERP(this.sapSource, this.BAPI);
            sapInputPara.Add("LIFNR", suppilerCode, string.Empty, string.Empty);
            sapInputPara.Add("NAME1", supplierName, string.Empty, string.Empty);
            this.FetchFromSAP();
        }
        public void FetchSupplierDetails(string suppilerCode)
        {
            this.BAPI = "YMMF_BPM_VENDOR_ADDRESS";
            this.objERP = new ERP(this.sapSource, this.BAPI);
            sapInputPara.Add("LIFNR", suppilerCode, string.Empty, string.Empty);
            this.FetchFromSAP();
        }
        public void FetchDileveryPlantDetails(string plantCode, string plantName)
        {
            this.BAPI = "YCOF_BPM_PLANT";
            this.objERP = new ERP(this.sapSource, this.BAPI);
            sapInputPara.Add("WERKS", plantCode, string.Empty, string.Empty);
            sapInputPara.Add("NAME", plantName, string.Empty, string.Empty);
            this.FetchFromSAP();
        }
        public void FetchMaterialDetails(string PONumber)
        {
            this.BAPI = "YMMF_BPM_PO_GETDETAIL1";
            this.objERP = new ERP(this.sapSource, this.BAPI);
            sapInputPara.Add("PURCHASEORDER", PONumber, string.Empty, string.Empty);
            this.FetchFromSAP_MaterialDetails();
        }
    }
}
