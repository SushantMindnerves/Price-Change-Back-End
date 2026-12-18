using CommonLibrary;
using Newtonsoft.Json;
using SavWFStagingPost.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SavWFStagingPost.Workflows
{

    public class EmployeeConfirmationWrapper //: IWFWrapper
    {
        private const string BAPI = "YHRF_BPM_PROB_CONF_PROCESS";
        private const string BAPIReturnFieldList = "TYPE;CODE;MESSAGE;LOG_NO;LOG_MSG_NO;MESSAGE_V1;MESSAGE_V2;MESSAGE_V3;MESSAGE_V4";

        public string processTemplateId { get; set; }
        public string processInstanceId { get; set; }

        private List<ERPPostResult> postResultsList;

        public ERPPostResult PostToErp(ClsEmployeeConfirmationWrapper _ObjEmpConfirmation, string _processTemplateId, string _processInstanceId)
        {
            processTemplateId = _processTemplateId;
            processInstanceId = _processInstanceId;
            ERP erp = null;
            ERPPostResult erpPostResultData = null;
            postResultsList = new List<ERPPostResult>();
            try
            {
                erp = new ERP();
                var function = erp.GetBAPIReference(BAPI);
                function.SetValue("EMP_STS", _ObjEmpConfirmation.EMP_STS);
                function.SetValue("NUMBER", _ObjEmpConfirmation.NUMBER);
                function.SetValue("WA_MASSG_PER", _ObjEmpConfirmation.WA_MASSG_PER);
                function.SetValue("WA_MASSG_PROB", _ObjEmpConfirmation.WA_MASSG_PROB);
                function.SetValue("WA_PROB_DT", _ObjEmpConfirmation.WA_PROB_DT);
                function.SetValue("WA_PERSG", _ObjEmpConfirmation.WA_PERSG);
                function.SetValue("WA_PERSK", _ObjEmpConfirmation.WA_PERSK);
                function.SetValue("WA_PER_BEGDA", _ObjEmpConfirmation.WA_PER_BEGDA);

                var result = erp.InvokeBAPIReturnTable(function, "RETURN2");

                erpPostResultData = erp.GetErpPostResultData(result, processTemplateId, processInstanceId, BAPIReturnFieldList);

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

        //    var valueList = JsonConvert.DeserializeObject<string[]>(json);

        //    if (valueList != null && valueList.Length == 8)
        //    {
        //        this.EMP_STS = valueList[0];
        //        this.NUMBER = valueList[1];
        //        this.WA_MASSG_PER = valueList[2];
        //        this.WA_MASSG_PROB = valueList[3];
        //        this.WA_PROB_DT = valueList[4];
        //        this.WA_PERSG = valueList[5];
        //        this.WA_PERSK = valueList[6];
        //        this.WA_PER_BEGDA = valueList[7];
        //        result = true;
        //    }

        //    return result;
        //}
    }
}