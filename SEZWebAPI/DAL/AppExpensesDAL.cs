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
using System.Net.Mail;
using System.Web;

namespace SEZWebAPI.DAL
{
    public class AppExpensesDAL
    {
        DBConnection SezConn = null;
        ErrorLog _log = null;
        private string SAPConnStr;

        string SQLConString = Convert.ToString(ConfigurationManager.ConnectionStrings["SEZConn"]);
        //static string SAPHR_SQLConString = ConfigurationManager.ConnectionStrings["SAPHrConn"].ToString();

        SqlConnection SqlCon = null;
        SqlCommand SqlCmd = null;
        SqlDataReader dr;
        public AppExpensesDAL()
        {
            SezConn = new DBConnection();
            _log = new Models.ErrorLog();
            _log.ProcessId = 6;
            SAPConnStr = ConfigurationManager.AppSettings["SAPServer"].ToString();
        }

        public ClsResponse CreateAppExpenses(ApprovalExpModel _AppExp, string JsonConveyanceReimData, string JsonFileUploadList)
        {
            ClsResponse msg = new ClsResponse();
            try
            {
                this.addUpdateAppExpenses(_AppExp, JsonConveyanceReimData, JsonFileUploadList);
                if (_AppExp.AppNote_Id > 0)
                {
                    msg.RequestId = _AppExp.AppNote_Id;
                    msg.IsSuccess = "success";
                    msg.sMessage = "Approval Expenses  Create Successfully!!";

                    //Email Send
                    MailConfig objMail = new MailConfig();
                    objMail.SendMailForApprovalExpenses(_AppExp);
                }
            }
            catch (Exception ex)
            {
                msg.IsSuccess = "error";
                msg.sMessage = ex.Message;
            }
            return msg;
        }

        private void addUpdateAppExpenses(ApprovalExpModel _AppExp, string JsonConveyanceReimData, string JsonFileUploadList)
        {
            SqlConnection conn = SezConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();
            try
            {
                //Get Site Incharge MailId
                string[] SiteInchargeName = _AppExp.SiteIncharge.Split('(');
                string NextUserDomainId = SiteInchargeName[2].Replace(")", "");
                string CurrApproverEmail = SiteInchargeName[1].Replace(")", "");
                string CurrApproverName = SiteInchargeName[0].Replace(")", "");
                _AppExp.CurrApproverEmail = CurrApproverEmail;
                _AppExp.CurrApproverName = CurrApproverName;
                string CurrentApproverRole = "Requestor";
                //Insert ManageRequest
                List<SqlParameter> param_ManageRequest = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _AppExp.RequestId },
                    new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.Int, Value= _log.ProcessId },
                     new SqlParameter() {ParameterName = "@Status", SqlDbType =SqlDbType.Int, Value = _AppExp.Status="9"},
                    new SqlParameter() {ParameterName = "@CurrentUser", SqlDbType =SqlDbType.NVarChar, Value = _AppExp.CurrentUser },
                    new SqlParameter() {ParameterName = "@CurrUserName", SqlDbType =SqlDbType.NVarChar, Value = _AppExp.CurrEmpName },
                    new SqlParameter() {ParameterName = "@CurrUserEmail", SqlDbType =SqlDbType.NVarChar, Value = _AppExp.CurrEmpEmail },
                    new SqlParameter() {ParameterName = "@CurrUserEmpCode", SqlDbType =SqlDbType.BigInt, Value = _AppExp.CurrEmpCode },
                     new SqlParameter() {ParameterName = "@NextUserDomainId", SqlDbType =SqlDbType.NVarChar, Value = NextUserDomainId??(object)DBNull.Value },
                      new SqlParameter() { ParameterName = "@ApproverLevel", SqlDbType = SqlDbType.NVarChar, Value =  1 },
                    new SqlParameter() {ParameterName = "@Remarks", SqlDbType =SqlDbType.NVarChar, Value = _AppExp.RequestorRemark },
                    new SqlParameter() {ParameterName = "@ApproverRole", SqlDbType =SqlDbType.NVarChar, Value = CurrentApproverRole}
                };
                _AppExp.RequestId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_AE_ManageRequest", param_ManageRequest);

                //Insert Approval Note
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@AppNoteId", SqlDbType =SqlDbType.BigInt, Value= _AppExp.AppNote_Id },
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= _AppExp.RequestId },
                    new SqlParameter() {ParameterName = "@Company", SqlDbType =SqlDbType.NVarChar, Value = _AppExp.Company },
                    new SqlParameter() {ParameterName = "@Plant", SqlDbType =SqlDbType.NVarChar, Value = _AppExp.Plant },
                    new SqlParameter() {ParameterName = "@CostCenter", SqlDbType =SqlDbType.NVarChar, Value = _AppExp.CostCenter },
                    new SqlParameter() {ParameterName = "@PurchaseOrganisation", SqlDbType =SqlDbType.NVarChar, Value = _AppExp.PurchaseOrganisation ??(object)DBNull.Value},
                    new SqlParameter() {ParameterName = "@BusinessVertical", SqlDbType =SqlDbType.NVarChar, Value = _AppExp.BusinessVertical },
                    new SqlParameter() {ParameterName = "@WTGModel", SqlDbType =SqlDbType.NVarChar, Value = _AppExp.WTGModel ??(object)DBNull.Value},
                    new SqlParameter() {ParameterName = "@ReasonCode", SqlDbType =SqlDbType.NVarChar, Value = _AppExp.ReasonCode },
                    new SqlParameter() {ParameterName = "@MentionReasoncode", SqlDbType =SqlDbType.NVarChar, Value = _AppExp.MentionReasoncode??(object)DBNull.Value },
                    new SqlParameter() {ParameterName = "@Area", SqlDbType =SqlDbType.NVarChar, Value = _AppExp.Area },
                    new SqlParameter() {ParameterName = "@Type", SqlDbType =SqlDbType.NVarChar, Value = _AppExp.Type },
                    new SqlParameter() {ParameterName = "@Location", SqlDbType =SqlDbType.NVarChar, Value = _AppExp.Location ??(object)DBNull.Value},
                    new SqlParameter() {ParameterName = "@State", SqlDbType =SqlDbType.NVarChar, Value = _AppExp.State ??(object)DBNull.Value},
                    new SqlParameter() {ParameterName = "@Date1", SqlDbType =SqlDbType.DateTime, Value =DateTime.Now},
                    new SqlParameter() {ParameterName = "@ExpectedStartDate", SqlDbType =SqlDbType.DateTime, Value = _AppExp.ExpectedStartDate },
                    new SqlParameter() {ParameterName = "@ExpectedCompletionDate", SqlDbType =SqlDbType.DateTime, Value = _AppExp.ExpectedCompletionDate },
                   new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.NVarChar, Value = _AppExp.CurrEmpName +'('+ _AppExp.CurrentUser+')' }
                };
                _AppExp.AppNote_Id = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_AE_ApprovalNote", param);


                if (_AppExp.AppNote_Id > 0)
                {
                    //Insert Activity Details
                    if (JsonConveyanceReimData != "")
                    {
                        List<SqlParameter> remparam1 = new List<SqlParameter>()
                            {
                            new SqlParameter() {ParameterName = "@AppNote_Id", SqlDbType =SqlDbType.BigInt, Value= _AppExp.AppNote_Id },
                            new SqlParameter() {ParameterName = "@JsonConveyanceReimData", SqlDbType =SqlDbType.NVarChar, Value= JsonConveyanceReimData},
                                };
                        int icount = Convert.ToInt32(SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_AE_ActivityDetails", remparam1));

                    }

                    //Insert Approval Details
                    List<SqlParameter> remparam = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@AppDetail_Id", SqlDbType =SqlDbType.BigInt, Value= _AppExp.AppDetail_Id },
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= _AppExp.RequestId },
                     new SqlParameter() {ParameterName = "@AppNote_Id", SqlDbType =SqlDbType.BigInt, Value= _AppExp.AppNote_Id },
                    new SqlParameter() {ParameterName = "@PaymentMode", SqlDbType = SqlDbType.NVarChar, Value= _AppExp.PaymentMode },
                    new SqlParameter() {ParameterName = "@PaymentInterval", SqlDbType =SqlDbType.NVarChar, Value= _AppExp.PaymentInterval },
                    new SqlParameter() {ParameterName = "@SiteIncharge", SqlDbType = SqlDbType.NVarChar, Value= _AppExp.SiteIncharge },
                    new SqlParameter() {ParameterName = "@StateHead", SqlDbType =SqlDbType.NVarChar, Value= _AppExp.StateHead ??(object)DBNull.Value},
                    new SqlParameter() {ParameterName = "@IBFA", SqlDbType =SqlDbType.NVarChar, Value= _AppExp.IBFA ??(object)DBNull.Value},
                    new SqlParameter() {ParameterName = "@SiteFA", SqlDbType =SqlDbType.NVarChar, Value= _AppExp.SiteFA ??(object)DBNull.Value},
                    new SqlParameter() {ParameterName = "@StateFA", SqlDbType =SqlDbType.NVarChar, Value= _AppExp.StateFA ??(object)DBNull.Value},
                    new SqlParameter() {ParameterName = "@IBCFO", SqlDbType =SqlDbType.NVarChar, Value= _AppExp.IBCFO ??(object)DBNull.Value},
                    new SqlParameter() {ParameterName = "@VerticalHOD", SqlDbType =SqlDbType.NVarChar, Value= _AppExp.VerticalHOD ??(object)DBNull.Value},
                    new SqlParameter() {ParameterName = "@IBVericalHOD", SqlDbType =SqlDbType.NVarChar, Value= _AppExp.IBVericalHOD ??(object)DBNull.Value},
                     new SqlParameter() {ParameterName = "@RequestorRemark", SqlDbType =SqlDbType.NVarChar, Value= _AppExp.RequestorRemark },
                    new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.NVarChar, Value= _AppExp.CurrentUser }
                    };
                    _AppExp.AppDetail_Id = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_AE_ApprovalDetails", remparam);

                    //Insert File Attachment
                    if (JsonFileUploadList != "")
                    {
                        List<SqlParameter> remparam_File = new List<SqlParameter>()
                    {
                    new SqlParameter() {ParameterName = "@AppNote_Id", SqlDbType =SqlDbType.BigInt, Value= _AppExp.AppNote_Id },
                    new SqlParameter() {ParameterName = "@JsonFileUploadList", SqlDbType =SqlDbType.NVarChar, Value= JsonFileUploadList},
                    };
                        int icount = Convert.ToInt32(SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_AE_FileAttachment", remparam_File));
                    }
                }
                sqlTrans.Commit();
            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                // print error log
                _log.OccureBy = "";
                _log.RequestId = _AppExp.RequestId;
                _log.FuntName = "InsertApprovalExpenses";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                SezConn.AddErrorLog(_log);
            }
        }
        public ClsResponse ApprovedExpenses_NextUser(ApprovalExpModel _AppExp)
        {
            ClsResponse msg = new ClsResponse();
            try
            {
                this.UpdateApprovedExpenses(_AppExp);
                if (_AppExp.RequestId > 0)
                {
                    msg.RequestId = _AppExp.AppNote_Id;
                    msg.IsSuccess = "success";
                    msg.sMessage = "Approval Expenses  Updated Successfully!!";

                    //Email Send
                    MailConfig objMail = new MailConfig();
                    objMail.SendMailForApprovalExpenses(_AppExp);
                }
            }
            catch (Exception ex)
            {
                msg.IsSuccess = "error";
                msg.sMessage = ex.Message;
            }
            return msg;
        }
        private void UpdateApprovedExpenses(ApprovalExpModel _AppExp)
        {
            string CurrApproverEmail = string.Empty;
            string CurrApproverName = string.Empty;


            string[] UserInfo = null;
            int ApproverrLevel = 0;
            string NextUserDomainId = string.Empty;
            SqlConnection conn = SezConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();
            try
            {
                CurrentApproverRole_Upd = CheckCurrentRole(_AppExp.LastApproverLevel);
                _AppExp.CurrApproverRole = CurrentApproverRole_Upd;

                NextApproverRole_Upd = CheckNextRole(_AppExp.LastApproverLevel);
                _AppExp.NextApproverRole = NextApproverRole_Upd;

                if (_AppExp.Status == "5")
                {

                    //SiteFA
                    if (_AppExp.SiteFA != null && _AppExp.SiteFA != "" && 2 > _AppExp.LastApproverLevel)
                    {
                        UserInfo = _AppExp.SiteFA.Split('(');
                        ApproverrLevel = 2;
                        NextUserDomainId = UserInfo[2].Replace(")", "");


                        //Get current Approval selected
                        CurrApproverEmail = UserInfo[1].Replace(")", "");
                        CurrApproverName = UserInfo[0].Replace(")", "");
                        _AppExp.CurrApproverEmail = CurrApproverEmail;
                        _AppExp.CurrApproverName = CurrApproverName;

                        //_AppExp.CurrApproverRole = CurrentApproverRole_Upd;
                    }

                    //VerticalHOD

                    else if (_AppExp.VerticalHOD != null && _AppExp.VerticalHOD != "" && 3 > _AppExp.LastApproverLevel)
                    {
                        UserInfo = _AppExp.VerticalHOD.Split('(');
                        ApproverrLevel = 3;
                        NextUserDomainId = UserInfo[2].Replace(")", "");

                        //Get current Approval selected
                        CurrApproverEmail = UserInfo[1].Replace(")", "");
                        CurrApproverName = UserInfo[0].Replace(")", "");
                        _AppExp.CurrApproverEmail = CurrApproverEmail;
                        _AppExp.CurrApproverName = CurrApproverName;

                    }


                    //StateHead

                    else if (_AppExp.StateHead != null && _AppExp.StateHead != "" && 4 > _AppExp.LastApproverLevel)
                    {
                        UserInfo = _AppExp.StateHead.Split('(');
                        ApproverrLevel = 4;
                        NextUserDomainId = UserInfo[2].Replace(")", "");

                        //Get current Approval selected
                        CurrApproverEmail = UserInfo[1].Replace(")", "");
                        CurrApproverName = UserInfo[0].Replace(")", "");
                        _AppExp.CurrApproverEmail = CurrApproverEmail;
                        _AppExp.CurrApproverName = CurrApproverName;

                    }


                    //StateFA

                    else if (_AppExp.StateFA != null && _AppExp.StateFA != "" && 5 > _AppExp.LastApproverLevel)
                    {
                        UserInfo = _AppExp.StateFA.Split('(');
                        ApproverrLevel = 5;
                        NextUserDomainId = UserInfo[2].Replace(")", "");

                        //Get current Approval selected
                        CurrApproverEmail = UserInfo[1].Replace(")", "");
                        CurrApproverName = UserInfo[0].Replace(")", "");
                        _AppExp.CurrApproverEmail = CurrApproverEmail;
                        _AppExp.CurrApproverName = CurrApproverName;

                    }

                    //IBVericalHOD

                    else if (_AppExp.IBVericalHOD != null && _AppExp.IBVericalHOD != "" && 6 > _AppExp.LastApproverLevel)
                    {
                        UserInfo = _AppExp.IBVericalHOD.Split('(');
                        ApproverrLevel = 6;
                        NextUserDomainId = UserInfo[2].Replace(")", "");

                        //Get current Approval selected
                        CurrApproverEmail = UserInfo[1].Replace(")", "");
                        CurrApproverName = UserInfo[0].Replace(")", "");
                        _AppExp.CurrApproverEmail = CurrApproverEmail;
                        _AppExp.CurrApproverName = CurrApproverName;

                    }


                    //IBFA

                    else if (_AppExp.IBFA != null && _AppExp.IBFA != "" && 7 > _AppExp.LastApproverLevel)
                    {
                        UserInfo = _AppExp.IBFA.Split('(');
                        ApproverrLevel = 7;
                        NextUserDomainId = UserInfo[2].Replace(")", "");

                        //Get current Approval selected
                        CurrApproverEmail = UserInfo[1].Replace(")", "");
                        CurrApproverName = UserInfo[0].Replace(")", "");
                        _AppExp.CurrApproverEmail = CurrApproverEmail;
                        _AppExp.CurrApproverName = CurrApproverName;

                    }


                    //IBCFO

                    else if (_AppExp.IBCFO != null && _AppExp.IBCFO != "" && 8 > _AppExp.LastApproverLevel)
                    {
                        UserInfo = _AppExp.IBCFO.Split('(');
                        ApproverrLevel = 8;
                        NextUserDomainId = UserInfo[2].Replace(")", "");

                        //Get current Approval selected
                        CurrApproverEmail = UserInfo[1].Replace(")", "");
                        CurrApproverName = UserInfo[0].Replace(")", "");
                        _AppExp.CurrApproverEmail = CurrApproverEmail;
                        _AppExp.CurrApproverName = CurrApproverName;

                    }

                    //Closed Case
                    if (NextUserDomainId != "" && NextUserDomainId != null)
                    {

                    }
                    else
                    {
                        _AppExp.Status = "7";  //Closed Case
                    }
                }
                //else
                //{
                //    // NextUserDomainId = _AppExp.CurrentUser;
                //    _AppExp.Status = "4"; //Reject Case
                //}


                //Insert ManageRequest
                List<SqlParameter> param_ManageRequest = new List<SqlParameter>()
                        {
                            new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _AppExp.RequestId },
                            new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.BigInt, Value= _log.ProcessId },
                             new SqlParameter() {ParameterName = "@Status", SqlDbType =SqlDbType.BigInt, Value =Convert.ToInt64(_AppExp.Status) },
                            new SqlParameter() {ParameterName = "@CurrentUser", SqlDbType =SqlDbType.NVarChar, Value = _AppExp.CurrentUser },
                            new SqlParameter() {ParameterName = "@CurrUserName", SqlDbType =SqlDbType.NVarChar, Value = _AppExp.CurrEmpName },
                            new SqlParameter() {ParameterName = "@CurrUserEmail", SqlDbType =SqlDbType.NVarChar, Value = _AppExp.CurrEmpEmail },
                            new SqlParameter() { ParameterName = "@CurrUserEmpCode", SqlDbType = SqlDbType.BigInt, Value =  _AppExp.CurrEmpCode },
                             new SqlParameter() {ParameterName = "@NextUserDomainId", SqlDbType =SqlDbType.NVarChar, Value = NextUserDomainId },
                             new SqlParameter() { ParameterName = "@ApproverLevel", SqlDbType = SqlDbType.NVarChar, Value =  ApproverrLevel },
                            new SqlParameter() {ParameterName = "@Remarks", SqlDbType =SqlDbType.NVarChar, Value =  _AppExp.RequestorRemark },
                            new SqlParameter() { ParameterName = "@ApproverRole", SqlDbType = SqlDbType.NVarChar, Value = CurrentApproverRole_Upd }
                    };
                _AppExp.RequestId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_AE_ManageRequest", param_ManageRequest);

                //Insert Approval Details
                List<SqlParameter> remparam = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@AppDetail_Id", SqlDbType =SqlDbType.BigInt, Value= _AppExp.AppDetail_Id },
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _AppExp.RequestId },
                     new SqlParameter() {ParameterName = "@AppNote_Id", SqlDbType =SqlDbType.BigInt, Value= _AppExp.AppNote_Id },
                    new SqlParameter() {ParameterName = "@PaymentMode", SqlDbType = SqlDbType.NVarChar, Value= _AppExp.PaymentMode },
                    new SqlParameter() {ParameterName = "@PaymentInterval", SqlDbType =SqlDbType.NVarChar, Value= _AppExp.PaymentInterval },
                    new SqlParameter() {ParameterName = "@SiteIncharge", SqlDbType = SqlDbType.NVarChar, Value= _AppExp.SiteIncharge },
                    new SqlParameter() {ParameterName = "@StateHead", SqlDbType =SqlDbType.NVarChar, Value= _AppExp.StateHead ??(object)DBNull.Value},
                    new SqlParameter() {ParameterName = "@IBFA", SqlDbType =SqlDbType.NVarChar, Value= _AppExp.IBFA ??(object)DBNull.Value},
                    new SqlParameter() {ParameterName = "@SiteFA", SqlDbType =SqlDbType.NVarChar, Value= _AppExp.SiteFA ??(object)DBNull.Value},
                    new SqlParameter() {ParameterName = "@StateFA", SqlDbType =SqlDbType.NVarChar, Value= _AppExp.StateFA ??(object)DBNull.Value},
                    new SqlParameter() {ParameterName = "@IBCFO", SqlDbType =SqlDbType.NVarChar, Value= _AppExp.IBCFO ??(object)DBNull.Value},
                    new SqlParameter() {ParameterName = "@VerticalHOD", SqlDbType =SqlDbType.NVarChar, Value= _AppExp.VerticalHOD ??(object)DBNull.Value},
                    new SqlParameter() {ParameterName = "@IBVericalHOD", SqlDbType =SqlDbType.NVarChar, Value= _AppExp.IBVericalHOD ??(object)DBNull.Value},
                     new SqlParameter() {ParameterName = "@RequestorRemark", SqlDbType =SqlDbType.NVarChar, Value= _AppExp.RequestorRemark },
                    new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.NVarChar, Value= _AppExp.CurrentUser }
                    };
                _AppExp.AppDetail_Id = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_Update_AE_ApprovalDetails", remparam);
                sqlTrans.Commit();

            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
            }
        }
        string CurrentApproverRole_Upd = string.Empty;
        string NextApproverRole_Upd = string.Empty;
        public string CheckCurrentRole(long CurrentAppLevel)
        {
            try
            {

                if (CurrentAppLevel == 1)
                {
                    CurrentApproverRole_Upd = "Site Incharge";

                }
                else if (CurrentAppLevel == 2)
                {
                    CurrentApproverRole_Upd = "Site F&A ";

                }
                else if (CurrentAppLevel == 3)
                {
                    CurrentApproverRole_Upd = "Vertical HOD";

                }
                else if (CurrentAppLevel == 4)
                {
                    CurrentApproverRole_Upd = "State Head";

                }
                else if (CurrentAppLevel == 5)
                {
                    CurrentApproverRole_Upd = "State F&A";

                }
                else if (CurrentAppLevel == 6)
                {
                    CurrentApproverRole_Upd = "IB Veritcal HOD";

                }
                else if (CurrentAppLevel == 7)
                {
                    CurrentApproverRole_Upd = "IB F&A ";

                }
                else if (CurrentAppLevel == 8)
                {
                    CurrentApproverRole_Upd = "IB CFO";

                }

                return CurrentApproverRole_Upd;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public string CheckNextRole(long CurrentAppLevel)
        {
            try
            {

                if (CurrentAppLevel == 1)
                {
                    NextApproverRole_Upd = "Site F&A";
                }
                else if (CurrentAppLevel == 2)
                {

                    NextApproverRole_Upd = "Vertical HOD";
                }
                else if (CurrentAppLevel == 3)
                {

                    NextApproverRole_Upd = "State Head";
                }
                else if (CurrentAppLevel == 4)
                {

                    NextApproverRole_Upd = "State F&A";
                }
                else if (CurrentAppLevel == 5)
                {

                    NextApproverRole_Upd = "IB Veritcal HOD";
                }
                else if (CurrentAppLevel == 6)
                {

                    NextApproverRole_Upd = "IB F&A";
                }
                else if (CurrentAppLevel == 7)
                {

                    NextApproverRole_Upd = "IB CFO";
                }
                else if (CurrentAppLevel == 8)
                {
                    NextApproverRole_Upd = " ";

                }

                return NextApproverRole_Upd;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public ClsResponse PostAttachmentDocs_AppExp(string DomainId)
        {
            ClsResponse msg = new ClsResponse();
            string FileCount = string.Empty;
            try
            {
                string filepath = ConfigurationManager.AppSettings["UploadDocument_ApprovalExp"].ToString();
                var httpRequest = HttpContext.Current.Request;
                if (httpRequest.Files.Count < 1)
                {
                    msg.IsSuccess = "301";
                    msg.sMessage = "File Not Found";
                }
                HttpFileCollection Mfiles = httpRequest.Files;
                for (int i = 0; i < Mfiles.Count; i++)
                {
                    HttpPostedFile file = Mfiles[i];
                    if (file.ContentLength > 0)
                    {
                        var filename = Path.GetFileNameWithoutExtension(file.FileName);
                        //if (filename.Length > 110)
                        //{
                        //    filename = filename.Substring(0, 110);
                        //}
                        filename = filename + Path.GetExtension(file.FileName);
                        var Combinefilepath = Path.Combine(filepath, filename);
                        if (!File.Exists(Combinefilepath))
                        {
                            file.SaveAs(Combinefilepath);
                            msg.IsSuccess = filename;
                            msg.sMessage = "File upload successfully";
                        }
                        else
                        {
                            var filename1 = Path.GetFileNameWithoutExtension(file.FileName);
                            filename1 = filename1 + "_" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss").Replace(':', '-')+"_"+DomainId + Path.GetExtension(file.FileName);
                            var Combinefilepath1 = Path.Combine(filepath, filename1);
                            file.SaveAs(Combinefilepath1);
                            msg.IsSuccess = filename1;
                            msg.sMessage = "File upload successfully";

                        }
                    }
                }

            }
            catch (Exception ex)
            {
                msg.IsSuccess = "error";
                msg.sMessage = ex.Message;
            }
            return msg;
        }

        public ClsResponse RemoveUploadeFile(string FileName)
        {
            ClsResponse msg = new ClsResponse();
            try
            {
                string filepath = ConfigurationManager.AppSettings["UploadDocument_ApprovalExp"].ToString();
                var httpRequest = HttpContext.Current.Request;
                var Combinefilepath = Path.Combine(filepath, FileName);
                if (File.Exists(Combinefilepath))
                {
                    File.Delete(Path.Combine(Combinefilepath));
                }
                msg.IsSuccess = "success";
                msg.sMessage = "File Deleted Sucessfully";
            }
            catch (Exception ex)
            {
                msg.IsSuccess = "error";
                msg.sMessage = ex.Message;
            }
            return msg;
        }

        public ApprovalExpModel GetApprovalExpenseJson(string RequestId)
        {
            ApprovalExpModel lstData = new ApprovalExpModel();
            try
            {
                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[USP_Get_AE_ApprovalNote]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            lstData.Company = Convert.ToString(dr["CompanyName"]);
                            lstData.Plant = Convert.ToString(dr["PlantName"]);
                            lstData.CostCenter = Convert.ToString(dr["CostCenter"]);
                            lstData.PurchaseOrganisation = Convert.ToString(dr["PurchaseOrgnisationName"]);
                            lstData.BusinessVertical = Convert.ToString(dr["BusinessVertical"]);
                            lstData.WTGModel = "";
                            lstData.ReasonCode = Convert.ToString(dr["ReasonCode"]);
                            lstData.MentionReasoncode = Convert.ToString(dr["MentionReasoncode"]);
                            lstData.Area = Convert.ToString(dr["Area"]);
                            lstData.Type = Convert.ToString(dr["Type"]);
                            lstData.Location = Convert.ToString(dr["Location"]);
                            lstData.State = Convert.ToString(dr["State"]);
                            lstData.Date1 = Convert.ToDateTime(dr["Date"]);
                            lstData.ExpectedStartDate = Convert.ToDateTime(dr["ExpectedStartDate"]);
                            lstData.ExpectedCompletionDate = Convert.ToDateTime(dr["ExpectedCompletionDate"]);
                            lstData.PaymentMode = Convert.ToString(dr["PaymentMode"]);
                            lstData.PaymentInterval = Convert.ToString(dr["PaymentInterval"]);
                            lstData.SiteIncharge = Convert.ToString(dr["SiteIncharge"]);
                            lstData.StateHead = Convert.ToString(dr["StateHead"]);
                            lstData.IBFA = Convert.ToString(dr["IBFA"]);
                            lstData.SiteFA = Convert.ToString(dr["SiteFA"]);
                            lstData.StateFA = Convert.ToString(dr["StateFA"]);
                            lstData.IBCFO = Convert.ToString(dr["IBCFO"]);
                            lstData.VerticalHOD = Convert.ToString(dr["VerticalHOD"]);
                            lstData.IBVericalHOD = Convert.ToString(dr["IBVericalHOD"]);
                            lstData.RequestorRemark = Convert.ToString(dr["RequestorRemark"]);

                            lstData.CreatedBy = Convert.ToString(dr["CreatedBy"]);
                            lstData.RequestId = Convert.ToInt32(dr["RequestId"]);


                        }
                    }


                    SqlCon.Close(); SqlCon.Open();

                    SqlCmd = new SqlCommand("[dbo].[USP_Get_AE_ActivityDetail]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        lstData.lstActivityDetail = new List<ActivityDetailList>();
                        while (dr.Read())
                        {
                            lstData.lstActivityDetail.Add(new ActivityDetailList
                            {
                                Category = Convert.ToString(dr["Category"]),
                                MaterialCode = Convert.ToString(dr["MaterialCode"]),
                                MaterialDesc = Convert.ToString(dr["MaterialDesc"]),
                                GlCode = Convert.ToString(dr["GlCode"]),
                                UOM = Convert.ToString(dr["UOM"]),
                                MaterialPrice = Convert.ToString(dr["MaterialPrice"]),
                                RequestedQty = Convert.ToDecimal(dr["RequestedQty"]),
                                OtherLogistics = Convert.ToString(dr["OtherLogistics"]),
                                TotalBaseAmount = Convert.ToDecimal(dr["TotalBaseAmount"]),
                                TotalAmount = Convert.ToDecimal(dr["TotalAmount"]),
                                Remarks = Convert.ToString(dr["Remarks"]),
                            });

                        }
                    }


                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[USP_Get_AE_ApprovalHistory]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        lstData.lstApprovalHistory = new List<ApprovalHistory>();
                        while (dr.Read())
                        {
                            lstData.lstApprovalHistory.Add(new ApprovalHistory
                            {
                                Status = Convert.ToString(dr["Status"]),
                                EmpName = Convert.ToString(dr["EmpName"]),
                                Remarks = Convert.ToString(dr["Remarks"]),
                                ApprovalLevel = Convert.ToInt32(dr["ApproverLevel"]),
                                CreatedOn = Convert.ToString(dr["CreatedOn"])
                            });
                        }
                    }

                    //File Attachment
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[USP_Get_AE_FileAttachment]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        lstData.lstFileUploadDetails = new List<FileUploadList>();
                        while (dr.Read())
                        {
                            lstData.lstFileUploadDetails.Add(new FileUploadList
                            {
                                FileName = Convert.ToString(dr["FileName"]),
                                KeyWord = Convert.ToString(dr["KeyWord"]),
                                Description = Convert.ToString(dr["Description"]),
                                CreatedBy = Convert.ToString(dr["CreatedBy"]),
                            });
                        }
                    }


                }
            }
            catch (Exception exp)
            {
                //lstData.Add(new ApprovalExpModel
                //{
                //    IsSuccess = "fail",
                //    sMessage = "Exception Message :-" + Convert.ToString(exp.Message)
                //});
            }
            return lstData;
        }

        public List<ApprovalHistory> GetApprovalHistory(long RequestId)
        {
            List<ApprovalHistory> lstAppHistory = new List<ApprovalHistory>();
            try
            {

                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[USP_Get_AE_ApprovalHistory]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        lstAppHistory = new List<ApprovalHistory>();
                        while (dr.Read())
                        {
                            lstAppHistory.Add(new ApprovalHistory
                            {
                                Status = Convert.ToString(dr["Status"]),
                                EmpName = Convert.ToString(dr["EmpName"]),
                                Remarks = Convert.ToString(dr["Remarks"]),
                                ApprovalLevel = Convert.ToInt32(dr["ApproverLevel"]),
                                CreatedOn = Convert.ToString(dr["CreatedOn"]),
                                Email = Convert.ToString(dr["Email"]),
                                RequestType = Convert.ToString(dr["RequestType"]),
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lstAppHistory = null;
            }
            return lstAppHistory;
        }
        public List<ApprovalExpModel> GetRequestDetails(string RequestId)

        {
            List<ApprovalExpModel> lstEmployee = new List<ApprovalExpModel>();
            try
            {

                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[USP_Get_AE_Report_ReqList]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        lstEmployee = new List<ApprovalExpModel>();
                        while (dr.Read())
                        {
                            lstEmployee.Add(new ApprovalExpModel
                            {
                                RequestId = Convert.ToInt32(dr["RequestId"]),
                                //Status = Convert.ToString(dr["Status"]),
                                CreatedBy = Convert.ToString(dr["CreatedBy"]),
                                CreatedOn = Convert.ToString(dr["CreatedOn"]),
                                Company = Convert.ToString(dr["CompanyName"]),
                                Plant = Convert.ToString(dr["PlantName"]),
                                CostCenter = Convert.ToString(dr["CostCenter"]),
                                PurchaseOrganisation = Convert.ToString(dr["PurchaseOrgnisationName"]),

                                BusinessVertical = Convert.ToString(dr["BusinessVertical"]),
                                Area = Convert.ToString(dr["Area"]),
                                WTGModel = Convert.ToString(dr["WTGModel"]),
                                ReasonCode = Convert.ToString(dr["ReasonCode"]),
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lstEmployee = null;
            }
            return lstEmployee;
        }
    }
}