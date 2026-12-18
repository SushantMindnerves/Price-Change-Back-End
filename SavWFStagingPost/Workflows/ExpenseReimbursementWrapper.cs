using CommonLibrary;
using Newtonsoft.Json;
using SavWFStagingPost.Models;
using System.Collections.Generic;
using System.Linq;

namespace SavWFStagingPost.Workflows
{
    public class ExpenseReimbursementWrapper //: IWFWrapper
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
        
        public char Type { get; set; }
        public bool IsSuccess = false;
        public string MessageSummary = string.Empty;
        //List<ERPPostResult> postResultsList = new List<ERPPostResult>();
        private List<ERPPostResult> postResultsList;
        public string _ResultsJson = string.Empty;
        public string _ResultsSummaryJson = string.Empty;
        public ExpenseReimbursementWrapper()
        {
            //PopulateFromJson(json);
        }
        
        public ERPPostResult PostToErp(ClsExpenseReimbursementWrapper lstData)
        {
            postResultsList = new List<ERPPostResult>();
            ERPPostResult erpPostResultData = null;
            ERP erp = null;

            try
            {
                erp = new ERP();
                var function = erp.GetBAPIReference(BAPI);
                function.SetValue("VEND_INV", "X");

                var headerStructure = function.GetStructure("DOCUMENTHEADER");
                headerStructure.SetValue("HEADER_TXT", lstData.HeaderText);
                headerStructure.SetValue("COMP_CODE", lstData.ComCode);
                headerStructure.SetValue("REF_DOC_NO", lstData.RefDoctext);

                //Process A/C Payable
                var itemNo = 1;
                var accPayableTable = function.GetTable("ACCOUNTPAYABLE");
                accPayableTable.Append();
                accPayableTable.SetValue("ITEMNO_ACC", itemNo.ToString().PadLeft(10));
                accPayableTable.SetValue("VENDOR_NO", lstData.EmpID);
                accPayableTable.SetValue("ALLOC_NMBR", lstData.RequestTotal);
                accPayableTable.SetValue("ITEM_TEXT", lstData.empItemTxt);
                accPayableTable.SetValue("BUS_AREA", "1000");

                //Process GL accounts
                itemNo = 2;
                var accGlTable = function.GetTable("ACCOUNTGL");
                if (lstData.convTotal != null)
                    foreach (var conv in lstData.convTotal)
                    {
                        accGlTable.Append();
                        accGlTable.SetValue("ITEMNO_ACC", (itemNo++).ToString().PadLeft(10));
                        accGlTable.SetValue("GL_ACCOUNT", conv.Glcode);
                        accGlTable.SetValue("ALLOC_NMBR", conv.ConvTotal);
                        accGlTable.SetValue("ITEM_TEXT", conv.HeaderText);
                    }

                if (lstData.telTotal != null)
                    foreach (var tel in lstData.telTotal)
                    {
                        accGlTable.Append();
                        accGlTable.SetValue("ITEMNO_ACC", (itemNo++).ToString().PadLeft(10));
                        accGlTable.SetValue("GL_ACCOUNT", tel.Glcode);
                        accGlTable.SetValue("ALLOC_NMBR", tel.TeleTotal);
                        accGlTable.SetValue("ITEM_TEXT", tel.HeaderText);
                    }

                if (lstData.glDetails != null)
                    foreach (var gl in lstData.glDetails)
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
                currAmountTable.SetValue("AMT_DOCCUR", "-" + lstData.RequestTotal);

                if (lstData.convTotal != null)
                    foreach (var conv in lstData.convTotal)
                    {
                        currAmountTable.Append();
                        currAmountTable.SetValue("ITEMNO_ACC", (itemNo++).ToString().PadLeft(10));
                        currAmountTable.SetValue("AMT_DOCCUR", conv.ConvTotal);
                    }

                if (lstData.telTotal != null)
                    foreach (var tel in lstData.telTotal)
                    {
                        currAmountTable.Append();
                        currAmountTable.SetValue("ITEMNO_ACC", (itemNo++).ToString().PadLeft(10));
                        currAmountTable.SetValue("AMT_DOCCUR", tel.TeleTotal);
                    }

                if (lstData.glDetails != null)
                    foreach (var gl in lstData.glDetails)
                    {
                        currAmountTable.Append();
                        currAmountTable.SetValue("ITEMNO_ACC", (itemNo++).ToString().PadLeft(10));
                        currAmountTable.SetValue("AMT_DOCCUR", gl.ConvTotal);
                    }

                var resultTable = erp.InvokeBAPIReturnTable(function, "RETURN");
                erpPostResultData = erp.GetErpPostResultData(resultTable, lstData.processTemplateId, lstData.processInstanceId, BAPIReturnFieldList);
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



            if (erpPostResultData != null && erpPostResultData.resultDetailCollection != null)
            {
                for (int i = 0; i < postResultsList.Count; i++)
                {
                    //var currentEntry = postResultsList[i];
                    //currentEntry.UpdatePostStatus();
                    //postResultsList[i] = currentEntry;

                    if (erpPostResultData.Type != '.') //An exception occurred
                    {
                        var result = (Type == 'S' ? true : false);
                        var message = string.Empty;
                        foreach (var row in erpPostResultData.resultDetailCollection)
                        {
                            message = message + row.MESSAGE + ";";
                        }
                        message = message.TrimEnd(';');
                        this.IsSuccess = result;
                        this.MessageSummary = message;
                    }
                    else
                    {

                    }
                }
            }


            return erpPostResultData;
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
            if (postResultsList != null && postResultsList.Count > 0)
            {
                var summary = postResultsList.Select(s => new { s.ProcessTemplateId, s.ProcessInstanceId, s.IsSuccess, s.MessageSummary, s.Type });
                var resultsSummaryJson = JsonConvert.SerializeObject(summary, Formatting.Indented);
                count = DB.SyncPostResults(resultsSummaryJson);
            }

            return count;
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

    public class ConvDetails
    {
        public string Glcode { get; set; }
        public string EmpID { get; set; }
        public string HeaderText { get; set; }
        public string ConvDesc { get; set; }
        public string ComCode { get; set; }
        public string ConvTotal { get; set; }
    }

    public class TelDetails
    {
        public string Glcode { get; set; }
        public string EmpID { get; set; }
        public string HeaderText { get; set; }
        public string TeleDesc { get; set; }
        public string ComCode { get; set; }
        public string TeleTotal { get; set; }
    }

    public class GLDetails
    {
        public string Glcode { get; set; }
        public string EmpID { get; set; }
        public string HeaderText { get; set; }
        public string ConvDesc { get; set; }
        public string ComCode { get; set; }
        public string ConvTotal { get; set; }
    }
}
