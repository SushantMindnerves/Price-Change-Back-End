using CommonLibrary;
using Newtonsoft.Json;
using SavWFStagingPost.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SavWFStagingPost.Workflows
{
    public class BankKeyCreationWrapper //: IWFWrapper
    {
        private const string BAPI = "YFIF_BPM_BANK_1";
        private const string BAPIReturnFieldList = "TYPE;ID;NUMBER;MESSAGE;LOG_NO;LOG_MSG_NO;MESSAGE_V1;MESSAGE_V2;MESSAGE_V3;MESSAGE_V4;PARAMETER;ROW;FIELD;SYSTEM";
        public string processTemplateId { get; set; }
        public string processInstanceId { get; set; }
        //public ClsBankKeyCreationWrapper bankKeyCreation { get; set; }
        private List<ERPPostResult> postResultsList;

        public ERPPostResult PostToErp(ClsBankKeyCreationWrapper bankKeyCreation)
        {
            ERP erp = null;
            ERPPostResult erpPostResultData = null;
            postResultsList = new List<ERPPostResult>();
            try
            {
                erp = new ERP();
                var function = erp.GetBAPIReference(BAPI);

                function.SetValue("BANK_CTRY", bankKeyCreation.bF_bankCountry);
                function.SetValue("BANK_KEY", bankKeyCreation.bF_bankKey);

                var bankAddressStruct = function.GetStructure("BANK_ADDRESS");
                bankAddressStruct.SetValue("BANK_NAME", bankKeyCreation.bF_bankName);
                bankAddressStruct.SetValue("REGION", bankKeyCreation.bF_bankState);
                bankAddressStruct.SetValue("STREET", bankKeyCreation.bF_bankAddress);
                bankAddressStruct.SetValue("CITY", bankKeyCreation.bF_bankCity);
                bankAddressStruct.SetValue("BANK_BRANCH", bankKeyCreation.bF_bankBranch);
                bankAddressStruct.SetValue("SWIFT_CODE", bankKeyCreation.bF_swiftCode);

                var bankAddress1Struct = function.GetStructure("BANK_ADDRESS1");
                bankAddress1Struct.SetValue("POSTL_COD1", bankKeyCreation.bF_postalCode);
                bankAddress1Struct.SetValue("COUNTRY", bankKeyCreation.bF_bankCountry);
                bankAddress1Struct.SetValue("NAME_4", bankKeyCreation.nBF_PIID);

                var result = erp.InvokeBAPIReturnStructure(function, "RETURN");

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
        //    {
        //        json = json.Remove(0, 11);
        //        json = json.Remove(json.Length - 1, 1);
        //    }

        //    var item = JsonConvert.DeserializeObject<ClsBankKeyCreationWrapper>(json);

        //    if (item != null)
        //    {
        //        //this.ClsBankKeyCreationWrapper = item;
        //        result = true;
        //    }

        //    return result;
        //}
    }

    //class BankKeyCreation
    //{
    //    public string nBF_PIID { get; set; }
    //    public string bF_swiftCode { get; set; }
    //    public string bF_postalCode { get; set; }
    //    public string bF_bankState { get; set; }
    //    public string bF_bankName { get; set; }
    //    public string bF_bankKey { get; set; }
    //    public string bF_bankCountry { get; set; }
    //    public string bF_bankCity { get; set; }
    //    public string bF_bankBranch { get; set; }
    //    public string bF_bankAddress { get; set; }
    //}
}