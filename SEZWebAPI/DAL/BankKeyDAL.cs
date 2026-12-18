using CommonLibrary;
using Newtonsoft.Json;
using SavvSAPConnector;
using SEZWebAPI.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;

namespace SEZWebAPI.DAL
{
    public class BankKeyDAL
    {
        DBConnection SezConn = null;
        ErrorLog _log = null;
        private string SAPConnStr;
       
        public BankKeyDAL()
        {
            SezConn = new DBConnection();
            _log = new Models.ErrorLog();
            _log.ProcessId = 2;
            SAPConnStr = ConfigurationManager.AppSettings["SAPServer"].ToString();
        }

        public BankKeyModel GetBankDetails(long RequestId)
        {
            BankKeyModel objBank = new BankKeyModel();
            List<SqlParameter> Iparam = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType=SqlDbType.BigInt, Value= RequestId },
            };
            DataTable dt = SezConn.ExecuteReader("Usp_Get_BK_BankDetails", Iparam);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                objBank.BankKeyId = Convert.ToInt64(dr["Id"]);
                objBank.BankKey = dr["BankKey"].ToString();
                objBank.BankName = dr["BankName"].ToString();
                objBank.Branch = dr["Branch"].ToString();
                objBank.LocalAddress = dr["LocalAddress"].ToString();
                objBank.City = dr["City"].ToString();
                objBank.State = dr["StateCode"].ToString();
                objBank.Country = dr["CountryCode"].ToString();
                objBank.PostalCode = dr["PostalCode"].ToString();
                objBank.SwiftCode = dr["SwiftCode"].ToString();
                objBank.IsSuccess = "success";
            }
            return objBank;
        }

        public List<ClsActivityLog> GetWorkflowHistory(long RequestId)
        {
            List<ClsActivityLog> objhistory = new List<ClsActivityLog>();
            List<SqlParameter> Iparam = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType=SqlDbType.BigInt, Value= RequestId },
            };
            DataTable dt = SezConn.ExecuteReader("Usp_Get_BK_RequestHistory", Iparam);
            if (dt.Rows.Count > 0)
            {
                foreach(DataRow dr in dt.Rows)
                {
                    ClsActivityLog objActivity = new ClsActivityLog();
                    objActivity.CurrentUser = dr["ChangeBy"].ToString();
                    objActivity.CreatedOn = Convert.ToDateTime(dr["ChangeOn"]);
                    objActivity.LogDescription = dr["StausDesc"].ToString();
                    objActivity.Remarks = dr["Remarks"].ToString();
                    objhistory.Add(objActivity);
                }
            }
            return objhistory;
        }

        public ClsResponse CreateBankKey(BankKeyModel _bankKey)
        {
            ClsResponse msg = new ClsResponse();
            try
            {
                this.addUpdateBankKey(_bankKey, Convert.ToInt32(ClsEnum.Status.Pending_for_approval));
                if (_bankKey.RequestId > 0)
                {
                    msg.RequestId = _bankKey.RequestId;
                    MailConfig objMail = new MailConfig();
                    objMail.SendMailForBankKey(_bankKey);
                    msg.IsSuccess = "success";
                    msg.sMessage = "Bank Key Create Successfully!!";
                }
            }
            catch (Exception ex) {
                msg.IsSuccess = "error";
                msg.sMessage = ex.Message;
            }
            return msg;
        }

        public ClsResponse ApprovedBankKey_Old(BankKeyModel _bankKey)
        {
            ClsResponse msg = new ClsResponse();
            try
            {
                this.addUpdateBankKey(_bankKey, Convert.ToInt32(ClsEnum.Status.Approved));
                if (_bankKey.RequestId > 0)
                {
                    msg.RequestId = _bankKey.RequestId;
                    MailConfig objMail = new MailConfig();
                    objMail.SendMailForBankKey(_bankKey);
                    this.PostJsonToStatging("", Convert.ToString(Convert.ToInt64(ClsEnum.Process_Workflows.Bank_Key)), Convert.ToString(_bankKey.RequestId));
                    msg.IsSuccess = "success";
                    msg.sMessage = "Bank Key Create Successfully!!";
                }
            }
            catch (Exception ex)
            {
                msg.IsSuccess = "error";
                msg.sMessage = ex.Message;
            }
            return msg;
        }

        public class BankKeyData {
            public ClsBankKeyCreationWrapper details { get; set; }
        }

        public ClsResponse ApprovedBankKey(BankKeyModel _bankKey)
        {
            
            ClsResponse sResponse = new ClsResponse();
            ClsBankKeyCreationWrapper lstData = new ClsBankKeyCreationWrapper();
            try
            {
                
                //long iResult = this.PostJsonToStatging(_bankKey.RequestId);
              
                lstData.bF_bankAddress = _bankKey.LocalAddress;
                lstData.nBF_PIID = Convert.ToString(_bankKey.RequestId);
                lstData.bF_postalCode = _bankKey.PostalCode;
                lstData.bF_bankCity = _bankKey.City;
                lstData.bF_bankKey = _bankKey.BankKey;
                lstData.bF_bankState = _bankKey.State;
                lstData.bF_swiftCode = _bankKey.SwiftCode;
                lstData.bF_bankBranch = _bankKey.Branch;
                lstData.bF_bankCountry = _bankKey.Country;
                lstData.bF_bankName = _bankKey.BankName;

                //posting data in to sap

                BankKeyData BankKeyData_OBJ = new BankKeyData();
                BankKeyData_OBJ.details = lstData;

                var Json_BankKeyData_OBJ = JsonConvert.SerializeObject(BankKeyData_OBJ);
                SavWFStagingPost.Workflows.BankKeyCreationWrapper Obj_Wrapper = new SavWFStagingPost.Workflows.BankKeyCreationWrapper();
                Obj_Wrapper.processTemplateId = Convert.ToString(Convert.ToInt64(ClsEnum.Process_Workflows.Bank_Key));
                Obj_Wrapper.processInstanceId = Convert.ToString(_bankKey.RequestId);

                ClsResponse _Rsp = PostJsonToStatging(Json_BankKeyData_OBJ, Obj_Wrapper.processTemplateId, Obj_Wrapper.processInstanceId);
                if (_Rsp != null && _Rsp.IsSuccess == "true")
                {
                    ERPPostResult erpPostResultData = Obj_Wrapper.PostToErp(lstData);
                    if (erpPostResultData != null && erpPostResultData.IsSuccess == true)
                    {
                        string _Msg_Sap = erpPostResultData.MessageSummary;
                        //update status in 
                        this.addUpdateBankKey(_bankKey, Convert.ToInt32(ClsEnum.Status.Approved));
                        if (_bankKey.RequestId > 0)
                        {
                            sResponse = new ClsResponse
                            {
                                RequestId = _bankKey.RequestId,
                                IsSuccess = "success",
                                sMessage = "Bank Key Create Successfully!!",
                                Is_DMS = true
                            };
                            MailConfig objMail = new MailConfig();
                            objMail.SendMailForBankKey(_bankKey);
                        }
                    }
                    else
                    {

                        string _Msg_Sap = (erpPostResultData != null && erpPostResultData.MessageSummary != null) ? erpPostResultData.MessageSummary : "";
                        sResponse = new ClsResponse
                        {
                            IsSuccess = "fail",
                            sMessage = "Bank Key creation fail! " + _Msg_Sap,
                            Is_DMS = true
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                sResponse = new ClsResponse
                {
                    IsSuccess = "error",
                    sMessage = ex.Message,
                    Is_DMS = false
                };
            }
            return sResponse;
        }


        public ClsResponse RejectBankKey(BankKeyModel _bankKey)
        {
            ClsResponse msg = new ClsResponse();
            try
            {
                this.addUpdateBankKey(_bankKey, Convert.ToInt32(ClsEnum.Status.Rejected));
                if (_bankKey.RequestId > 0)
                {
                    msg.RequestId = _bankKey.RequestId;
                    MailConfig objMail = new MailConfig();
                    objMail.SendMailForBankKey(_bankKey);
                    msg.IsSuccess = "success";
                    msg.sMessage = "Bank Key creation request rejected!!";
                }
            }
            catch (Exception ex)
            {
                msg.IsSuccess = "error";
                msg.sMessage = ex.Message;
            }
            return msg;
        }

        public ClsResponse CheckKeyAvailability(string bankkey)
        {
            ClsResponse objRes = new ClsResponse();
            BankKey objBank = new BankKey("", SAPConnStr);
            objBank.FetchBankDetails(bankkey);
            var data = objBank.resultsTable;
            if(data.Rows.Count > 0)
            {
                objRes.IsSuccess = "success";
                objRes.sMessage = "Bank Key already available.!!";
            }
            return objRes;
        }

        private void addUpdateBankKey(BankKeyModel _bankKey, int status)
        {

            SqlConnection conn = SezConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _bankKey.RequestId },
                    new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.Int, Value= _log.ProcessId },
                    new SqlParameter() {ParameterName = "@Status", SqlDbType=SqlDbType.BigInt, Value = status },
                    new SqlParameter() {ParameterName = "@CurrentUser", SqlDbType =SqlDbType.NVarChar, Value = _bankKey.CurrentUser },
                    new SqlParameter() {ParameterName = "@NextUser", SqlDbType = SqlDbType.NVarChar, Value = DBNull.Value },
                    new SqlParameter() {ParameterName = "@CurrUserName", SqlDbType =SqlDbType.NVarChar, Value = _bankKey.CurrEmpName },
                    new SqlParameter() {ParameterName = "@CurrUserEmail", SqlDbType =SqlDbType.NVarChar, Value = _bankKey.CurrEmpEmail },
                    new SqlParameter() {ParameterName = "@CurrUserEmpCode", SqlDbType =SqlDbType.NVarChar, Value = _bankKey.CurrEmpCode },
                    new SqlParameter() {ParameterName = "@Remarks", SqlDbType =SqlDbType.NVarChar, Value = _bankKey.Comments }
                };
                _bankKey.RequestId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_ManageRequest", param);

                List<SqlParameter> remparam = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@BankId", SqlDbType =SqlDbType.BigInt, Value= _bankKey.BankKeyId },
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= _bankKey.RequestId },
                    new SqlParameter() {ParameterName = "@BankKey", SqlDbType =SqlDbType.NVarChar, Value= _bankKey.BankKey },
                    new SqlParameter() {ParameterName = "@BankName", SqlDbType = SqlDbType.NVarChar, Value= _bankKey.BankName },
                    new SqlParameter() {ParameterName = "@LocalAddress", SqlDbType =SqlDbType.NVarChar, Value= _bankKey.LocalAddress },
                    new SqlParameter() {ParameterName = "@Branch", SqlDbType =SqlDbType.NVarChar, Value= _bankKey.Branch },
                    new SqlParameter() {ParameterName = "@City", SqlDbType =SqlDbType.NVarChar, Value= _bankKey.City },
                    new SqlParameter() {ParameterName = "@StateCode", SqlDbType =SqlDbType.NVarChar, Value= _bankKey.State },
                    new SqlParameter() {ParameterName = "@CountryCode", SqlDbType =SqlDbType.NVarChar, Value= _bankKey.Country },
                    new SqlParameter() {ParameterName = "@PostalCode", SqlDbType =SqlDbType.NVarChar, Value= _bankKey.PostalCode },
                    new SqlParameter() {ParameterName = "@SwiftCode", SqlDbType =SqlDbType.NVarChar, Value= _bankKey.SwiftCode },
                    new SqlParameter() {ParameterName = "@Comments", SqlDbType =SqlDbType.NVarChar, Value= _bankKey.Comments },
                    new SqlParameter() {ParameterName = "@Remarks", SqlDbType =SqlDbType.NVarChar, Value= _bankKey.Comments },
                    new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.NVarChar, Value= _bankKey.CurrentUser }
                };

                _bankKey.BankKeyId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_Bk_BankDetails", remparam);
                sqlTrans.Commit();
            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
            }
        }

        public async Task<ClsResponse> GetBankkeyVerificationApi(string BankKey)
        {
            ClsResponse lstVer = new ClsResponse();
            try
            {
                string AccessToken = await GetAccessTocken();
                if (AccessToken != "")
                {
                    var client = new HttpClient();
                    var request = new HttpRequestMessage
                    {
                        Method = HttpMethod.Get,
                        RequestUri = new Uri("https://api.sandbox.co.in/bank/" + BankKey + ""),
                        Headers =
                        {
                            { "accept", "application/json" },
                            { "Authorization",AccessToken},
                            { "x-api-key", "key_live_V7qRW2KX5q0G8fl8gmWwsXoEoAyvflBl" },
                            { "x-api-version", "1.0" },
                        },
                    };
                    ServicePointManager.Expect100Continue = true;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                    using (var response = await client.SendAsync(request))
                    {
                        lstVer.sData = await response.Content.ReadAsStringAsync();
                    }

                    dynamic res = JsonConvert.DeserializeObject(lstVer.sData);
                    lstVer.sData = res;
                }
                else
                {
                    lstVer.sData = null;
                }
            }
            catch (Exception ex)
            {
                _log.RequestId = 0;
                _log.FuntName = "Search Bank Key API";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                SezConn.AddErrorLog(_log);
                lstVer.sData = null;
            }
            return lstVer;
        }
        public async Task<string> GetAccessTocken()
        {
            string AccessToken = "";

            try
            {
                DataTable dt = SezConn.ExecuteReader("Usp_Get_VMC_AccessToken");
                if (dt.Rows.Count == 0)
                {
                    ClsAPIResponse lstAuthRs = new ClsAPIResponse();

                    try
                    {
                        var client = new HttpClient();
                        var request = new HttpRequestMessage
                        {
                            Method = HttpMethod.Post,
                            RequestUri = new Uri("https://api.sandbox.co.in/authenticate"),
                            Headers ={
                     { "accept", "application/json" },
                    { "x-api-key", "key_live_V7qRW2KX5q0G8fl8gmWwsXoEoAyvflBl" },
                    { "x-api-secret", "secret_live_v4Zu6qn1qK15dWzTrTmIgiR0xnoS4wPd" },
                    { "x-api-version", "1.0" },

                    },
                        };
                        ServicePointManager.Expect100Continue = true;
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                        var response = await client.SendAsync(request);
                        var sData = await response.Content.ReadAsStringAsync();
                        if (response.StatusCode.ToString() == "OK")
                        {
                            List<SqlParameter> remparam1 = new List<SqlParameter>()
                            {
                            new SqlParameter() {ParameterName = "@JsonAccessToken", SqlDbType =SqlDbType.NVarChar, Value= sData},
                            };
                            DataTable dt1 = SezConn.ExecuteReader("Usp_InsAccessToken", remparam1);
                            if (dt1.Rows.Count > 0)
                            {
                                AccessToken = Convert.ToString(dt1.Rows[0]["AccessToken"]);
                            }
                        }
                        else
                        {
                            AccessToken = "";
                        }

                    }
                    catch (HttpRequestException ex)
                    {
                        AccessToken = "";
                    }
                }
                else
                {
                    AccessToken = Convert.ToString(dt.Rows[0]["AccessToken"]);
                }
            }
            catch (Exception ex)
            {
                AccessToken = "";
            }

            return AccessToken;

        }

        //public long PostJsonToStatging(long RequestId)
        //{
        //    long iResult = 0;
        //    try
        //    {
        //        List<SqlParameter> param = new List<SqlParameter>()
        //        {
        //            new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= RequestId}
        //        };
        //        DataTable dt = SezConn.ExecuteReader("Usp_Get_BK_JSONFORPOSTING", param);
        //        if (dt.Rows.Count > 0)
        //        {
        //            DataRow dr = dt.Rows[0];
        //            var res = SAPHRConnection.PostOnStating(dr["JSONDetails"].ToString(), dr["ProcessTemplateId"].ToString(), dr["ProcessInstanceId"].ToString());
        //            iResult = res;
        //            if (res <= 0)
        //            {
        //                MailConfig objmail = new MailConfig();
        //                objmail.SendMail("Savvion Migration - SR posting", "<!Doctype><html><head></head><body><span style='font - family: calibri(Body); font - size: 11pt;'>Error during posting Json on statging server.</span></body></html>", ConfigurationManager.AppSettings["ErrorMailTo"].ToString(), null);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        iResult = 0;
        //        _log.RequestId = RequestId;
        //        _log.FuntName = "PostJsonToStatging";
        //        _log.Message = ex.Message;
        //        _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
        //        SezConn.AddErrorLog(_log);
        //    }

        //    return iResult;
        //}

        public ClsResponse PostJsonToStatging(string JSONDetails,string ProcessTemplateId, string ProcessInstanceId)
        {
            ClsResponse _Rsp = new ClsResponse();
           
            try
            {
                _Rsp = SezConn.PostOnStating(JSONDetails, ProcessTemplateId, ProcessInstanceId);
                if (_Rsp == null || _Rsp.IsSuccess == "false")
                {
                    _Rsp.sMessage = "fail to save BankKey deatils";
                    _Rsp.IsSuccess = "false";
                    MailConfig objmail = new MailConfig();
                    objmail.SendMail("Savvion Migration - SR posting", "<!Doctype><html><head></head><body><span style='font - family: calibri(Body); font - size: 11pt;'>Error during posting Json on statging server.</span></body></html>", ConfigurationManager.AppSettings["ErrorMailTo"].ToString(), null);
                }
                else
                {
                    _Rsp.sMessage = "success";
                    _Rsp.IsSuccess = "true";
                }
            }
            catch (Exception ex)
            {
                _log.RequestId =Convert.ToInt64(ProcessInstanceId);
                _log.FuntName = "PostJsonToStatging";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                 SezConn.AddErrorLog(_log);
                _Rsp.sMessage = ex.Message;
                _Rsp.IsSuccess = "false";
            }

            return _Rsp;
        }
    }
}