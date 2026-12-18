using CommonLibrary;
using Newtonsoft.Json;
using SAP.Middleware.Connector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SavWFStagingPost.Workflows
{
   public class VendorBlockUnblockWrapper
    {
        private const string BAPI = "YBAPI_VEND_BLK_UNBLK";
        private const string BAPIReturnFieldList = "TYPE;MESSAGE;MESSAGE_V1;MESSAGE_V2;MESSAGE_V3;MESSAGE_V4;";
        public string processTemplateId { get; set; }
        public string processInstanceId { get; set; }


        private ERPPostResult postResultsList=null;


        public ERPPostResult PostToErp(DataTable vendorBUData,string folder,long RequestId)
        {
            ERP erp = null;
            ERPPostResult erpPostResultData = null;
            postResultsList = new ERPPostResult(processInstanceId, processTemplateId);
            try
            {
                erp = new ERP();
                var function = erp.GetBAPIReference(BAPI);

                IRfcTable Gt_ReportTable = function.GetTable("IT_POST");
                foreach (DataRow oRow in vendorBUData.Rows)
                {
                    Gt_ReportTable.Append();
                    Gt_ReportTable.SetValue("LIFNR", Convert.ToString(oRow["LIFNR"]));
                    Gt_ReportTable.SetValue("BUKRS", Convert.ToString(oRow["BUKRS"]));
                    Gt_ReportTable.SetValue("EKORG", Convert.ToString(oRow["EKORG"]));
                    Gt_ReportTable.SetValue("SPERR1", Convert.ToString(oRow["SPERR1"]));
                    Gt_ReportTable.SetValue("ZSPERR", Convert.ToString(oRow["ZSPERR"]));
                    Gt_ReportTable.SetValue("VENDOR_BLOCKED_DATE", Convert.ToString(oRow["VENDOR_BLOCKED_DATE"]));
                    Gt_ReportTable.SetValue("REASON_FOR_BLOCK", Convert.ToString(oRow["REASON_FOR_BLOCK"]));
                    Gt_ReportTable.SetValue("REQUEST_INITIATED_BY", Convert.ToString(oRow["REQUEST_INITIATED_BY"]));
                }
                function.SetValue("IT_POST", Gt_ReportTable);
                function.SetValue("REQUEST_NO", Convert.ToString(RequestId));
                function.SetValue("FOLDER_PATH", folder);

                var result = erp.InvokeBAPIReturnTable(function, "RETURN");

                erpPostResultData = erp.GetErpPostResultDataVBU(result, processTemplateId, processInstanceId, BAPIReturnFieldList);

                postResultsList = erpPostResultData;
                int iCount = SyncPostedResults();
                //if (iCount > 0)
                //{
                //    iCount = SavePostResults();
                //}
                if (iCount == 0)
                    erpPostResultData.IsSuccess = false;

            }
            catch (Exception ex)
            {
                erpPostResultData = ERPPostResult.CreateExceptionPostResult(
                    processInstanceId,
                    processTemplateId,
                    ex
                );
            }
            finally
            {
                if (erp != null)
                    erp.DisposeErpConnection();
            }

            return erpPostResultData;
        }
        public int SyncPostedResults()
        {
            var count = 0;
            if (postResultsList != null && postResultsList.resultDetailCollection.Count > 0)
            {                         
                var resultsSummaryJson = JsonConvert.SerializeObject(postResultsList.resultDetailCollection, Formatting.Indented);
                count = DB.SyncPostResultsVBU(resultsSummaryJson);
            }

            return count;
        }
        public int SavePostResults()
        {

            var count = 0;
            if (postResultsList != null && postResultsList.resultDetailCollection.Count > 0)
            {              

                var resultsJson = JsonConvert.SerializeObject(postResultsList.resultDetailCollection, Formatting.Indented);
                // _ResultsJson = resultsJson;
                count = DB.SavePostResultsVBU(resultsJson);

            }
            return count;
        }
    }
}
