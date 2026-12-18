using CommonLibrary;
using Newtonsoft.Json;
using SavWFStagingPost.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SavWFStagingPost.Workflows
{
    public class VendorCreationWrapper //: IWFWrapper
    {
        private const string BAPI = "YMMF_BPM_VENDOR_XK01";
        private const string BAPIReturnFieldList = "TYPE;CODE;MESSAGE;LOG_NO;LOG_MSG_NO;MESSAGE_V1;MESSAGE_V2;MESSAGE_V3;MESSAGE_V4";
        public string processTemplateId { get; set; }
        public string processInstanceId { get; set; }
        //public VendorCreation vendorCreation { get; set; }
        private List<ERPPostResult> postResultsList;

        public ERPPostResult PostToErp(ClsVendorCreationWrapper vendorCreation)
        {
            ERP erp = null;
            ERPPostResult erpPostResultData = null;
            postResultsList = new List<ERPPostResult>();
            try
            {
                erp = new ERP();
                var function = erp.GetBAPIReference(BAPI);

                function.SetValue("SAVVION_ID", vendorCreation.PIID);
                function.SetValue("BUKRS", vendorCreation.companyCode);
                function.SetValue("EKORG", vendorCreation.purchaseORG);
                function.SetValue("KTOKK", vendorCreation.vendorAccGroup);
                function.SetValue("GSTNO", vendorCreation.GSTNo);
                function.SetValue("NAME1", vendorCreation.name1);
                function.SetValue("NAME2", vendorCreation.name2);
                function.SetValue("SORT1", vendorCreation.searchTerm);
                function.SetValue("STRAS", vendorCreation.address1);
                function.SetValue("CITY1", vendorCreation.city);
                function.SetValue("CITY2", vendorCreation.district);
                function.SetValue("POST_CODE1", vendorCreation.postalCode);
                function.SetValue("COUNTRY", vendorCreation.countryKey);
                function.SetValue("REGION", vendorCreation.region);
                function.SetValue("TEL_NUMBER", vendorCreation.telephoneNo);
                function.SetValue("MOB_NUMBER", vendorCreation.mobileNo);
                function.SetValue("FAX_NUMBER", vendorCreation.faxNo);
                function.SetValue("SMTP_ADDR", vendorCreation.emailId);
                function.SetValue("SMTP_ADDR1", vendorCreation.bankEmailId);
                function.SetValue("STENR", vendorCreation.PANNo);
                function.SetValue("AKONT", vendorCreation.reconAccount);
                function.SetValue("WAERS", vendorCreation.currency);
                function.SetValue("ZTERM", vendorCreation.paymentKey);
                function.SetValue("KALSK", vendorCreation.vendorSchema);
                function.SetValue("TITLE_MEDI", vendorCreation.title);
                function.SetValue("LANGU", vendorCreation.language);
                //function.SetValue("HBKID", vendorCreation.shortBankKey);
                //function.SetValue("LNRZA", vendorCreation.accountNo);
                function.SetValue("BAHNS", vendorCreation.trainStation);
                function.SetValue("FILE_PATH", vendorCreation.processname);
                function.SetValue("MINORITY_INDIC", vendorCreation.MINORITY_INDIC);
                function.SetValue("J_1KFTIND", vendorCreation.J_1KFTIND);
                function.SetValue("LTEXT", vendorCreation.LTEXT);

                var waCinDetail = function.GetStructure("WA_CIN_DETAIL");
                //waCinDetail.SetValue("ECCN", vendorCreation.eccNo);
                //start : added by MrRtn
                waCinDetail.SetValue("ECCN", vendorCreation.ECCN);              

                //end: added by MrRtn
                waCinDetail.SetValue("EXRN", vendorCreation.exciseRegNo);
                waCinDetail.SetValue("EXRG", vendorCreation.rangeNo);
                waCinDetail.SetValue("EXDI", vendorCreation.divisionNo);
                waCinDetail.SetValue("CSTNO", vendorCreation.cstNo);
                waCinDetail.SetValue("SERN", vendorCreation.serviceTaxNo);//new request
                waCinDetail.SetValue("PANNO", vendorCreation.PANNo);
                waCinDetail.SetValue("EXCO", "");
                waCinDetail.SetValue("VTYP", "");
                waCinDetail.SetValue("EXCIVE", "");
                waCinDetail.SetValue("SSIST", "");
                waCinDetail.SetValue("VENCRE", "");
                waCinDetail.SetValue("LSTNO", "");
                waCinDetail.SetValue("VEN_CLASS", vendorCreation.GSTVenClasi);
                
               

                if (vendorCreation.isBankKeyRequired())
                {
                    var itBankDetail = function.GetTable("IT_BANK_DETAIL");
                    itBankDetail.Append();
                    itBankDetail.SetValue("BANKS", vendorCreation.bankCountryKey);
                    itBankDetail.SetValue("BANKL", vendorCreation.bankKey);
                    itBankDetail.SetValue("BANKN", vendorCreation.bankAccNumber);
                    itBankDetail.SetValue("KOINH", vendorCreation.accHolderName);
                    itBankDetail.SetValue("SWIFT", vendorCreation.swiftCode);
                    itBankDetail.SetValue("BNKLZ", vendorCreation.bankNo);
                }

                var result = erp.InvokeBAPIReturnTable(function, "RETURN");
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

        //    var item = JsonConvert.DeserializeObject<VendorCreation>(json);
        //    if (item != null)
        //    {
        //        //**Check and correct for wrong data input
        //        //item.CheckNAValues();
        //        //item.checkBankKeyRequired();
        //        //**

        //        this.vendorCreation = item;
        //        result = true;
        //    }

        //    return result;
        //}
    }

    //class VendorCreation
    //{
    //    public string reconAccount { get; set; }
    //    public string minorityIndicatorsID { get; set; }
    //    public string bankEmailId { get; set; }
    //    public string serviceTaxNo { get; set; }
    //    public string address1 { get; set; }
    //    public string address2 { get; set; }
    //    public string city { get; set; }
    //    public string bankNo { get; set; }
    //    public string emailId { get; set; }
    //    public string postalCode { get; set; }
    //    public string bankKeyReq { get; set; }
    //    public string swiftCode { get; set; }
    //    public string MSMEDRegNo { get; set; }
    //    public string purchaseORG { get; set; }
    //    public string telephoneNo { get; set; }
    //    public string vendorAccGroup { get; set; }
    //    public string bankAccNumber { get; set; }
    //    public string requestorEmailId { get; set; }
    //    public string accountNo { get; set; }
    //    public string paymentKey { get; set; }
    //    public string cstNo { get; set; }
    //    public string divisionNo { get; set; }
    //    public string vendorSchema { get; set; }
    //    public string accHolderName { get; set; }
    //    public string paymentTermsNo { get; set; }
    //    public string PANNo { get; set; }
    //    public string faxNo { get; set; }
    //    public string language { get; set; }
    //    public string GSTNo { get; set; }
    //    public string region { get; set; }
    //    public string minorityIndicators { get; set; }
    //    public string countryKey { get; set; }
    //    public string GSTVenClasi { get; set; }
    //    public string currency { get; set; }
    //    public string exciseRegNo { get; set; }
    //    public string title { get; set; }
    //    public string rangeNo { get; set; }
    //    public string district { get; set; }
    //    public string eccNo { get; set; }
    //    public string shortBankKey { get; set; }
    //    public string PIID { get; set; }
    //    public string vatNo { get; set; }
    //    public string companyCode { get; set; }
    //    public string bankCountryKey { get; set; }
    //    public string bankKey { get; set; }
    //    public string processname { get; set; }
    //    public string trainStation { get; set; }
    //    public string address4 { get; set; }
    //    public string searchTerm { get; set; }
    //    public string name1 { get; set; }
    //    public string name2 { get; set; }
    //    public string mobileNo { get; set; }

    //    internal void CheckNAValues()
    //    {
    //        var props = this.GetType().GetProperties();
    //        foreach (var property in props)
    //        {
    //            if (property.PropertyType == typeof(string))
    //            {
    //                var value = property.GetValue(this) != null ? property.GetValue(this).ToString() : string.Empty;
    //                if (value.Equals("NA", StringComparison.InvariantCultureIgnoreCase))
    //                    property.SetValue(this, string.Empty);
    //            }
    //        }
    //    }

    //    internal void checkBankKeyRequired()
    //    {
    //        if (bankKeyReq.Equals("NO", StringComparison.InvariantCultureIgnoreCase))
    //        {
    //            if (string.IsNullOrEmpty(bankCountryKey))
    //                bankCountryKey = "IN";

    //            if (string.IsNullOrEmpty(bankKey))
    //                bankKey = "0000000";
    //        }
    //    }

    //    internal bool isBankKeyRequired()
    //    {
    //        return !bankKeyReq.Equals("NO", StringComparison.InvariantCultureIgnoreCase);
    //    }
    //}
}