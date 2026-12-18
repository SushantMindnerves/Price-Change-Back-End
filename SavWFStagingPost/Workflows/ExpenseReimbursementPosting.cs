using CommonLibrary;
using Newtonsoft.Json;
using SavWFStagingPost.Models;
using System.Collections.Generic;
using System.Linq;

namespace SavWFStagingPost.Workflows
{
    public class ExpenseReimbursementPosting //: IWFWrapper
    {
        private const string BAPI = "YFIF_BPM_ACC_DOC_POST";
        private const string BAPIReturnFieldList = "TYPE;ID;NUMBER;MESSAGE;LOG_NO;LOG_MSG_NO;MESSAGE_V1;MESSAGE_V2;MESSAGE_V3;MESSAGE_V4;PARAMETER;ROW;FIELD;SYSTEM";
        public string processTemplateId { get; set; }
        public string processInstanceId { get; set; }
        public string EmpID { get; set; }
        public string ComCode { get; set; }
        public string HeaderText { get; set; }
        public string RefDoctext { get; set; }
        public string empItemTxt { get; set; }
        public string RequestTotal { get; set; }
        public List<ConvDetails> convTotal { get; set; }
        public List<TelDetails> telTotal { get; set; }
        public List<GLDetails> glDetails { get; set; }


        public bool IsSuccess = false;
        public string MessageSummary = string.Empty;
        List<ERPPostResult> postResultsList = new List<ERPPostResult>();

        public string _ResultsJson = string.Empty;
        public string _ResultsSummaryJson = string.Empty;
        public ExpenseReimbursementPosting(string json)
        {
            //PopulateFromJson(json);
        }


        public int StartToPost()
        {
            ERPPostResult sERPPostResult = PostToErp();
            postResultsList.Add(sERPPostResult);

            UpdatePostStatus(sERPPostResult);

            SyncPostedResults();

            SavePostResults();

            if (sERPPostResult.IsSuccess) { }
            //result.IsSuccess = false;
            return 0;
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
                _ResultsJson = resultsJson;
                count = DB.SavePostResults(resultsJson);

            }
            return count;
        }

        public int SyncPostedResults()
        {
            var count = 0;
            if (postResultsList != null && postResultsList.Count > 0 )
            {
                var summary = postResultsList.Select(s => new { s.ProcessTemplateId, s.ProcessInstanceId, s.IsSuccess, s.MessageSummary, s.Type });
                var resultsSummaryJson = JsonConvert.SerializeObject(summary, Formatting.Indented);
                count = DB.SyncPostResults(resultsSummaryJson);
                _ResultsSummaryJson = resultsSummaryJson;
            }
            return count;
        }

        public bool UpdatePostStatus(ERPPostResult sERPPostResult)
        {
            bool iResult = false;
            //if (Type == '.') //An exception occurred
            //    return false;
            //var result = (Type == 'S' ? true : false);
            var message = string.Empty;
            foreach (var row in sERPPostResult.resultDetailCollection)
            {
                iResult = (row.TYPE == 'S' ? true : false);
                message = message + row.MESSAGE + ";";
            }
            message = message.TrimEnd(';');
            this.IsSuccess = iResult;
            this.MessageSummary = message;
            return iResult;
        }




        public ERPPostResult PostToErp()
        {
            ERPPostResult erpPostResultData = null;
            ERP erp = null;

            try
            {
                erp = new ERP();
                var function = erp.GetBAPIReference(BAPI);
                function.SetValue("VEND_INV", "X");

                var headerStructure = function.GetStructure("DOCUMENTHEADER");
                headerStructure.SetValue("HEADER_TXT", HeaderText);
                headerStructure.SetValue("COMP_CODE", ComCode);
                headerStructure.SetValue("REF_DOC_NO", RefDoctext);

                //Process A/C Payable
                var itemNo = 1;
                var accPayableTable = function.GetTable("ACCOUNTPAYABLE");
                accPayableTable.Append();
                accPayableTable.SetValue("ITEMNO_ACC", itemNo.ToString().PadLeft(10));
                accPayableTable.SetValue("VENDOR_NO", EmpID);
                accPayableTable.SetValue("ALLOC_NMBR", RequestTotal);
                accPayableTable.SetValue("ITEM_TEXT", empItemTxt);
                accPayableTable.SetValue("BUS_AREA", "1000");

                //Process GL accounts
                itemNo = 2;
                var accGlTable = function.GetTable("ACCOUNTGL");
                if (convTotal != null)
                    foreach (var conv in convTotal)
                    {
                        accGlTable.Append();
                        accGlTable.SetValue("ITEMNO_ACC", (itemNo++).ToString().PadLeft(10));
                        accGlTable.SetValue("GL_ACCOUNT", conv.Glcode);
                        accGlTable.SetValue("ALLOC_NMBR", conv.ConvTotal);
                        accGlTable.SetValue("ITEM_TEXT", conv.HeaderText);
                    }

                if (telTotal != null)
                    foreach (var tel in telTotal)
                    {
                        accGlTable.Append();
                        accGlTable.SetValue("ITEMNO_ACC", (itemNo++).ToString().PadLeft(10));
                        accGlTable.SetValue("GL_ACCOUNT", tel.Glcode);
                        accGlTable.SetValue("ALLOC_NMBR", tel.TeleTotal);
                        accGlTable.SetValue("ITEM_TEXT", tel.HeaderText);
                    }

                if (glDetails != null)
                    foreach (var gl in glDetails)
                    {
                        accGlTable.Append();
                        accGlTable.SetValue("ITEMNO_ACC", (itemNo++).ToString().PadLeft(10));
                        accGlTable.SetValue("GL_ACCOUNT", gl.Glcode);
                        accGlTable.SetValue("ALLOC_NMBR", gl.ConvTotal);
                        accGlTable.SetValue("ITEM_TEXT", gl.HeaderText);
                    }

                //Process Currency Amounts
                itemNo = 1;
                var currAmountTable = function.GetTable("CURRENCYAMOUNT");
                currAmountTable.Append();
                currAmountTable.SetValue("ITEMNO_ACC", (itemNo++).ToString().PadLeft(10));
                currAmountTable.SetValue("AMT_DOCCUR", "-" + RequestTotal);

                if (convTotal != null)
                    foreach (var conv in convTotal)
                    {
                        currAmountTable.Append();
                        currAmountTable.SetValue("ITEMNO_ACC", (itemNo++).ToString().PadLeft(10));
                        currAmountTable.SetValue("AMT_DOCCUR", conv.ConvTotal);
                    }

                if (telTotal != null)
                    foreach (var tel in telTotal)
                    {
                        currAmountTable.Append();
                        currAmountTable.SetValue("ITEMNO_ACC", (itemNo++).ToString().PadLeft(10));
                        currAmountTable.SetValue("AMT_DOCCUR", tel.TeleTotal);
                    }

                if (glDetails != null)
                    foreach (var gl in glDetails)
                    {
                        currAmountTable.Append();
                        currAmountTable.SetValue("ITEMNO_ACC", (itemNo++).ToString().PadLeft(10));
                        currAmountTable.SetValue("AMT_DOCCUR", gl.ConvTotal);
                    }

                var resultTable = erp.InvokeBAPIReturnTable(function, "RETURN");
                erpPostResultData = erp.GetErpPostResultData(resultTable, processTemplateId, processInstanceId, BAPIReturnFieldList);


            }
            catch (System.Exception ex)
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

        public bool PopulateFromJson(string json)
        {
            var result = false;
            var newObj = JsonConvert.DeserializeObject<ExpenseReimbursementWrapper>(json);

            if (newObj != null)
            {
                this.EmpID = newObj.EmpID;
                this.ComCode = newObj.ComCode;
                this.HeaderText = newObj.HeaderText;
                this.RefDoctext = newObj.RefDoctext;
                this.empItemTxt = newObj.empItemTxt;
                this.RequestTotal = newObj.RequestTotal;
                this.convTotal = newObj.convTotal;
                this.telTotal = newObj.telTotal;
                this.glDetails = newObj.glDetails;

                result = true;
            }

            return result;
        }


        public bool UpdatePostStatus(ERPResultDetail resultDetailCollection)
        {
            if (resultDetailCollection.TYPE == '.') //An exception occurred
                return false;

            var result = (resultDetailCollection.TYPE == 'S' ? true : false);
            var message = string.Empty;
            message = message + resultDetailCollection.MESSAGE + ";";
            message = message.TrimEnd(';');
            //this.IsSuccess = result;
            //this.MessageSummary = message;
            return result;
        }
    }

   
}
