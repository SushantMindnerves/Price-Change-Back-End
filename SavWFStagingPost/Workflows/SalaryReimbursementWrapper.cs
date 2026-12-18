using CommonLibrary;
using Newtonsoft.Json;
using SavWFStagingPost.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SavWFStagingPost.Workflows
{
    public class SalaryReimbursementWrapper //: IWFWrapper
    {
        private const string BAPI = "YHRF_BPM_REIMB_UPDATE_ITEM_DAT";
        private const string BAPIReturnFieldList = "TYPE;CODE;MESSAGE;LOG_NO;LOG_MSG_NO;MESSAGE_V1;MESSAGE_V2;MESSAGE_V3;MESSAGE_V4";
        
        public string processTemplateId { get; set; }
        public string processInstanceId { get; set; }

        //public List<ClsSalaryReimbursementWrapper> salaryReimbursementList { get; set; }
        private List<ERPPostResult> postResultsList;
        public ERPPostResult PostToErp(List<ClsSalaryReimbursementWrapper> lst_salaryReimbursementList, string _ProcessTemplateId, string _ProcessInstanceId)
        {
            processTemplateId = _ProcessTemplateId;
            processInstanceId = _ProcessInstanceId;
            ERP erp = null;
            ERPPostResult erpPostResultData = null;
            postResultsList = new List<ERPPostResult>();
            try
            {
                erp = new ERP();
                var function = erp.GetBAPIReference(BAPI);
                var inputTable = function.GetTable("INPUT");

                function.SetValue("UPDATE_DATA", "X");

                foreach (var item in lst_salaryReimbursementList)
                {
                    inputTable.Append();
                    inputTable.SetValue("EMPLOYEE", item.EmpID);
                    inputTable.SetValue("BILL_4MONTH", item.BILL_4MONTH);
                    inputTable.SetValue("VENDOR_NM", item.VENDOR_NM);
                    inputTable.SetValue("REIMBURSE_TYP", item.REIMBURSE_TYP);
                    inputTable.SetValue("REFERENCE_ID", item.REFERENCE_ID);
                    inputTable.SetValue("BILL_NO", item.BILL_NO);
                    inputTable.SetValue("BILL_DATE", item.BILL_DATE);
                    inputTable.SetValue("DEC_AMT", item.DEC_AMT);
                    inputTable.SetValue("REJEC_BILL_AMT", item.REJEC_BILL_AMT);
                    inputTable.SetValue("REJEC_DET", item.REJEC_DET);
                    inputTable.SetValue("SUB_DATE", item.SUB_DATE);
                    inputTable.SetValue("SYS_TM", item.SYS_TM);

                    if (item.IsLtaReimbursementType())
                    {
                        inputTable.SetValue("JOURNEY_START_DATE", item.JOURNEY_START_DATE);
                        inputTable.SetValue("JOURNEY_END_DATE", item.JOURNEY_END_DATE);
                        inputTable.SetValue("DESTINATION", item.DESTINATION);
                        inputTable.SetValue("AMOUNT", item.AMOUNT);
                        inputTable.SetValue("TRIP_EXEM_COUNT", item.TRIP_EXEM_COUNT);
                        inputTable.SetValue("SELF_TRAVELLED", item.SELF_TRAVELLED);
                        inputTable.SetValue("MODE_OF_TRAVEL", item.MODE_OF_TRAVEL);
                    }
                }

                var resultTable = erp.InvokeBAPIReturnTable(function, "BAPIRETURN");

                erpPostResultData = erp.GetErpPostResultData(resultTable, processTemplateId, processInstanceId, BAPIReturnFieldList);
                
                UpdatePostStatus(erpPostResultData);

                postResultsList.Add(erpPostResultData);
                int iCount = SyncPostedResults();
                if (iCount > 0)
                {
                    iCount = SavePostResults();
                }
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

        public bool UpdatePostStatus(ERPPostResult sERPPostResult)
        {
            bool iResult = false;
            //if (sERPPostResult.Type == '.') //An exception occurred
            //    return false;

            // var result = (sERPPostResult.Type == 'S' ? true : false);
            var message = string.Empty;
            if (sERPPostResult != null)
            {
                foreach (var row in sERPPostResult.resultDetailCollection)
                {
                    iResult = (row.TYPE == 'S' ? true : false);
                    message = message + row.MESSAGE + ";";

                }
            }
            message = message.TrimEnd(';');
            sERPPostResult.IsSuccess = iResult;
            sERPPostResult.MessageSummary = message;
            return iResult;
        }

        public int SyncPostedResults()
        {
            var count = 0;
            if (postResultsList != null && postResultsList.Count > 0)
            {
                var summary = postResultsList.Select(s => new { s.ProcessTemplateId, s.ProcessInstanceId, s.IsSuccess, s.MessageSummary, s.Type });
                var resultsSummaryJson = JsonConvert.SerializeObject(summary, Formatting.Indented);
                count = DB.SyncPostResults(resultsSummaryJson);
            }
            return count;
        }

        public int SavePostResults()
        {

            var count = 0;
            if (postResultsList != null && postResultsList.Count > 0)
            {

                var list = new List<ERPResultDetail>();
                foreach (var item in postResultsList)
                {
                    list.AddRange(item.resultDetailCollection);
                }

                var resultsJson = JsonConvert.SerializeObject(list, Formatting.Indented);
                // _ResultsJson = resultsJson;
                count = DB.SavePostResults(resultsJson);

            }
            return count;
        }


        //public bool PopulateFromJson(string json)
        //{
        //    var result = false;

        //    if (json.Substring(0, 11).Equals("{\"details\":"))
        //        json = json.Remove(0, 11).TrimEnd('}');

        //    var list = JsonConvert.DeserializeObject<List<SalaryReimbursement>>(json);

        //    if (list != null && list.Count > 0)
        //    {
        //        this.salaryReimbursementList = list;
        //        result = true;
        //    }

        //    return result;
        //}
    }

    //class SalaryReimbursement
    //{
    //    public string EmpID { get; set; }
    //    public string BILL_4MONTH { get; set; }
    //    public string VENDOR_NM { get; set; }
    //    public string REIMBURSE_TYP { get; set; }
    //    public string REFERENCE_ID { get; set; }
    //    public string BILL_NO { get; set; }
    //    public string BILL_DATE { get; set; }
    //    public string DEC_AMT { get; set; }
    //    public string REJEC_BILL_AMT { get; set; }
    //    public string REJEC_DET { get; set; }
    //    public string SUB_DATE { get; set; }
    //    public string SYS_TM { get; set; }

    //    public string FIELD1 { get; set; }
    //    public string FIELD2 { get; set; }
    //    public string JOURNEY_END_DATE { get; set; }
    //    public string JOURNEY_START_DATE { get; set; }
    //    public string AMOUNT { get; set; }
    //    public string DESTINATION { get; set; }
    //    public string TRIP_EXEM_COUNT { get; set; }
    //    public string SELF_TRAVELLED { get; set; }
    //    public string MODE_OF_TRAVEL { get; set; }

    //    internal bool IsLtaReimbursementType()
    //    {
    //        return REIMBURSE_TYP == "L";
    //    }

    //    //internal void ProcessReimburseTypValue()
    //    //{
    //    //    if (REIMBURSE_TYP.ToUpper().Equals("F"))
    //    //    {
    //    //        if (VENDOR_NM != null && VENDOR_NM.Contains("-"))
    //    //        {
    //    //            switch(VENDOR_NM.Split('-')[1].Trim().ToUpper())
    //    //            {
    //    //                case "DRIVER":
    //    //                    REIMBURSE_TYP = "D";
    //    //                    break;

    //    //                case "CAR_FUEL":
    //    //                case "CAR_MAINTENANCE":
    //    //                case "CAR_INSURANCE":
    //    //                    REIMBURSE_TYP = "A";
    //    //                    break;

    //    //                case "CAR_DRIVER":
    //    //                    REIMBURSE_TYP = "B";
    //    //                    break;

    //    //                default:
    //    //                    REIMBURSE_TYP = "F";
    //    //                    break;
    //    //            }
    //    //        }
    //    //    }
    //    //    //else
    //    //    //{
    //    //    //    REIMBURSE_TYP = "REIMBURSE_TYP";
    //    //    //}
    //    //}
    //}
}