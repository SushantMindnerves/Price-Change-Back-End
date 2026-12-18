using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using SavvSAPConnector;
using SEZWebAPI.Models;
using System.IO;
using CommonLibrary;
using Newtonsoft.Json;
using SavWFStagingPost.Workflows;

namespace SEZWebAPI.DAL
{
    public class EmpConfirmationDAL
    {
        DBConnection SezConn = null;
        ErrorLog _log = null;
        private string SAPConnStr;
        string SQLConString = Convert.ToString(ConfigurationManager.ConnectionStrings["SEZConn"]);
        SqlConnection SqlCon = null;
        SqlCommand SqlCmd = null;
        SqlDataReader dr;

        byte[] attachbytes = null;
        byte[] attachbytes_Common = null;
        public EmpConfirmationDAL()
        {
            SezConn = new DBConnection();
            _log = new Models.ErrorLog();
            _log.ProcessId = 5;
            SAPConnStr = ConfigurationManager.AppSettings["SAPServer"].ToString();
        }

        public EmployeeInfo GetEmployeeDetailsByReqestId(long RequestId)
        {
            EmployeeInfo objEmployeeInfo = new EmployeeInfo();
            string EmpCode = string.Empty;
            try
            {
                List<SqlParameter> Iparam = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType=SqlDbType.BigInt, Value= RequestId },
            };
                DataTable dt = SezConn.ExecuteReader("EC_GetEmployeeDetailsByReqestId", Iparam);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    EmpCode = dr["EmpCode"].ToString();
                    var EmpDetails = FatchEmployeeDetailsFromSAP(EmpCode);
                    if (EmpDetails.Rows.Count > 0)
                    {
                        objEmployeeInfo.EMPLOYEENUMBER = Convert.ToInt64(EmpDetails.Rows[0]["EMPLOYEENUMBER"]);
                        objEmployeeInfo.EMPNAME = EmpDetails.Rows[0]["FIRSTNAME"].ToString() + " " + EmpDetails.Rows[0]["LASTNAME"].ToString();
                        objEmployeeInfo.EMAILID = EmpDetails.Rows[0]["EMAIL"].ToString();
                        objEmployeeInfo.DESIGNATION = EmpDetails.Rows[0]["DESIGNATION"].ToString();
                        objEmployeeInfo.EMPLOCATION = EmpDetails.Rows[0]["NAMEOFLOCATION"].ToString();
                        objEmployeeInfo.GRADE = EmpDetails.Rows[0]["GRADE"].ToString();
                        objEmployeeInfo.DEPARTMENT = EmpDetails.Rows[0]["FUNCTION"].ToString();
                        objEmployeeInfo.COMPANYNAME = EmpDetails.Rows[0]["NAMEOFCOMPANYCODE"].ToString() == "" ? "" : EmpDetails.Rows[0]["NAMEOFCOMPANYCODE"].ToString();
                        objEmployeeInfo.COMPANYCODE = EmpDetails.Rows[0]["COMPANYCODE"] == "" ? 0 : Convert.ToInt64(EmpDetails.Rows[0]["COMPANYCODE"]);
                        if (EmpDetails.Rows[0]["PRB_BEGDA"] != "0000-00-00" && EmpDetails.Rows[0]["PRB_BEGDA"] != " ")
                        {
                            objEmployeeInfo.DATEOFJOINING = string.IsNullOrEmpty(EmpDetails.Rows[0]["PRB_BEGDA"].ToString()) ? (DateTime?)null : DateTime.Parse(EmpDetails.Rows[0]["PRB_BEGDA"].ToString());
                            objEmployeeInfo.DATEOFJOINING1 = string.IsNullOrEmpty(EmpDetails.Rows[0]["PRB_BEGDA"].ToString()) ? (DateTime?)null : DateTime.Parse(EmpDetails.Rows[0]["PRB_BEGDA"].ToString());
                        }
                        if (EmpDetails.Rows[0]["WA_CTEDT"] != "0000-00-00" && EmpDetails.Rows[0]["WA_CTEDT"] != " ")
                        {
                            objEmployeeInfo.DueDate = string.IsNullOrEmpty(EmpDetails.Rows[0]["WA_CTEDT"].ToString()) ? (DateTime?)null : DateTime.Parse(EmpDetails.Rows[0]["WA_CTEDT"].ToString());
                            objEmployeeInfo.DueDate1 = string.IsNullOrEmpty(EmpDetails.Rows[0]["WA_CTEDT"].ToString()) ? (DateTime?)null : DateTime.Parse(EmpDetails.Rows[0]["WA_CTEDT"].ToString());
                        }
                        objEmployeeInfo.EMPSTATUS = EmpDetails.Rows[0]["PRB_CTTXT"].ToString();
                        objEmployeeInfo.REPORTINGMANAGERDOMAINID = dr["ReportingManagerDomainId"].ToString();
                        objEmployeeInfo.REPORTINGMANAGER = Convert.ToInt64(EmpDetails.Rows[0]["WA_EMPNUM2"]);
                        objEmployeeInfo.REPORTINGMANAGERNAME = EmpDetails.Rows[0]["SUPERVISORFIRSTNAME"].ToString() + " " + EmpDetails.Rows[0]["SUPERVISORLASTTNAME"].ToString();
                        objEmployeeInfo.REPORTINGMANAGEREMAILID = EmpDetails.Rows[0]["SUPERVISOREMAILID"].ToString();
                        objEmployeeInfo.GrossSal = Convert.ToDecimal(EmpDetails.Rows[0]["PRB_BET01"]);
                        //objEmployeeInfo.BUHRNAME = EmpDetails.Rows[0]["WA_SACHN"].ToString();
                        //objEmployeeInfo.BUHREMAILID = EmpDetails.Rows[0]["WA_USRID_LONG"].ToString();
                        objEmployeeInfo.PersArea = EmpDetails.Rows[0]["PERS_AREA"].ToString();
                        objEmployeeInfo.PersubArea = EmpDetails.Rows[0]["LOCATION"].ToString();
                        objEmployeeInfo.BU = EmpDetails.Rows[0]["ZBU_KEY"].ToString();
                        objEmployeeInfo.VERT = EmpDetails.Rows[0]["ZVERT_KEY"].ToString();
                        objEmployeeInfo.SVRT = EmpDetails.Rows[0]["ZSVRT_KEY"].ToString();

                        // get BUHR Details From SAPHR Database by EmailID

                        //List<SqlParameter> param = new List<SqlParameter>()
                        //{
                        //    new SqlParameter() {ParameterName = "@empCode", SqlDbType =SqlDbType.NVarChar, Value= null },
                        //    new SqlParameter() {ParameterName = "@emailId", SqlDbType = SqlDbType.NVarChar, Value= objEmployeeInfo.BUHREMAILID },
                        //    new SqlParameter() {ParameterName = "@domainId", SqlDbType =SqlDbType.NVarChar, Value= null }
                        //};
                        //DataTable HRDetails = SAPHRConnection.ExecuteReader("GetEmployeeBasic", param);
                        //if (HRDetails.Rows.Count > 0)
                        //{
                        //    //DataRow _row = HRDetails.Rows[0];
                        //    //objEmployeeInfo.BUHR = _row["DomainId"].ToString();
                        //}
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return objEmployeeInfo;
        }
        public DataTable FatchEmployeeDetailsFromSAP(string Empcode)
        {
            // ClsResponse objRes = new ClsResponse();
            DataTable tblEmployeeData = new DataTable();
            EmpConfirmation objEmpConfirmation = new EmpConfirmation("", SAPConnStr);
            objEmpConfirmation.FetchEmployeeDetails(Empcode);
            var data = objEmpConfirmation.resultsTable;
            if (data.Rows.Count > 0)
            {
                tblEmployeeData = data;
                //objRes.IsSuccess = "success";
                //objRes.sMessage = "Bank Key already available.!!";
            }
            return tblEmployeeData;
        }

        //Submit Emp Confirmation 
        public ClsResponse CreateEmpConfirmation_Old(EmpConfirmationModel _EmpConfiModel, string JsonEvaluationCriData)
        {
            ClsResponse msg = new ClsResponse();
            string Result = string.Empty;
            EmpCon_GeneratePDF objpdf = new EmpCon_GeneratePDF();

            try
            {
                if (_EmpConfiModel.EmpConfId > 0)
                {
                    Result = this.UpdateEmpConfDetails(_EmpConfiModel);
                    if (Result == "Success")
                    {

                        #region post data staging server
                        this.PostJsonToStatging_EmployeeConf(_EmpConfiModel, _EmpConfiModel.EMPSTATUS, _EmpConfiModel.RecoType);
                        #endregion

                        #region PDFGeneration
                        attachbytes_Common = objpdf.EmpConfirmation_CommonPDF(_EmpConfiModel);
                        if (_EmpConfiModel.RecoType == "1")
                        {

                            attachbytes = objpdf.EmpConfirmation_ConfirmationPDF(_EmpConfiModel);
                        }
                        else if (_EmpConfiModel.RecoType == "2")
                        {
                            attachbytes = objpdf.EmpConfirmation_ExtensionPDF(_EmpConfiModel);
                        }
                        else if (_EmpConfiModel.RecoType == "3")
                        {
                        }
                        #endregion

                        #region Store PDF in Folder
                        string LetterPath = ConfigurationManager.AppSettings["EmpCon_Letter"].ToString();
                        if (attachbytes_Common != null)
                        {

                            var FileNameCommon = _EmpConfiModel.EMPLOYEENUMBER + "_EvaluationForm" + ".pdf";
                            var Combinefilepath1 = Path.Combine(LetterPath, FileNameCommon);
                            if (File.Exists(Combinefilepath1))
                            {
                                File.Delete(Combinefilepath1);
                            }
                            File.WriteAllBytes(Combinefilepath1, attachbytes_Common);

                            PDFLetterInsertTBL(FileNameCommon, _EmpConfiModel.RequestId, _EmpConfiModel.CurrentUser, "Common");

                        }

                        if (attachbytes != null)
                        {
                            string FileName = string.Empty; ;
                            if (_EmpConfiModel.RecoType == "1")
                            {
                                FileName = _EmpConfiModel.EMPLOYEENUMBER + "_ConfirmationLetter" + ".pdf";
                            }
                            else if (_EmpConfiModel.RecoType == "2")
                            {
                                FileName = _EmpConfiModel.EMPLOYEENUMBER + "_ExtensionOfProbationOrTraining" + ".pdf";
                            }

                            var Combinefilepath = Path.Combine(LetterPath, FileName);
                            if (File.Exists(Combinefilepath))
                            {
                                File.Delete(Combinefilepath);
                            }
                            File.WriteAllBytes(Combinefilepath, attachbytes);
                            PDFLetterInsertTBL(FileName, _EmpConfiModel.RequestId, _EmpConfiModel.CurrentUser, "Other");
                        }

                        #endregion

                        #region  Email Send
                        MailConfig objMail = new MailConfig();
                        objMail.SendMailForEmpConfirmation(_EmpConfiModel, attachbytes, attachbytes_Common);
                        #endregion


                        msg.RequestId = _EmpConfiModel.EmpConfId;
                        msg.IsSuccess = "success";
                        msg.sMessage = "Employee Details Save Successfully!!";
                    }
                    else
                    {
                        msg.IsSuccess = "Fail";
                        msg.sMessage = "Fail";
                    }
                }
                else
                {
                    Result = this.InsertEmpConfDetails(_EmpConfiModel, JsonEvaluationCriData);
                    if (Result == "Success")
                    {
                        msg.RequestId = _EmpConfiModel.EmpConfId;
                        msg.IsSuccess = "success";
                        msg.sMessage = "Employee Details Save Successfully!!";

                        //Email Send
                        MailConfig objMail = new MailConfig();
                        objMail.SendMailForEmpConfirmation(_EmpConfiModel, attachbytes, attachbytes_Common);
                    }
                    else if (Result == "BUHR Not Maintain")
                    {
                        msg.RequestId = _EmpConfiModel.EmpConfId;
                        msg.IsSuccess = "BUHR Not Maintain";
                        msg.sMessage = "BUHR Not Maintain Please Contact To HR Team!!";
                    }
                    else
                    {
                        msg.IsSuccess = "Fail";
                        msg.sMessage = "Fail";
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
        public ClsResponse CreateEmpConfirmation(EmpConfirmationModel _EmpConfiModel, string JsonEvaluationCriData)
        {
            ClsResponse msg = new ClsResponse();
            string Result = string.Empty;
            EmpCon_GeneratePDF objpdf = new EmpCon_GeneratePDF();

            try
            {
                if (_EmpConfiModel.EmpConfId > 0)
                {

                    ClsEmployeeConfirmationWrapper _ObjEmpConfirmation = new ClsEmployeeConfirmationWrapper();

                    Result = this.UpdateEmpConfDetails(_EmpConfiModel);
                    if (Result == "Success")
                    {
                        #region PDFGeneration
                        attachbytes_Common = objpdf.EmpConfirmation_CommonPDF(_EmpConfiModel);

                        if (_EmpConfiModel.RecoType == "1")
                        {
                            attachbytes = objpdf.EmpConfirmation_ConfirmationPDF(_EmpConfiModel);
                        }
                        else if (_EmpConfiModel.RecoType == "2")
                        {
                            attachbytes = objpdf.EmpConfirmation_ExtensionPDF(_EmpConfiModel);
                        }
                        else if (_EmpConfiModel.RecoType == "3")
                        {

                        }
                        #endregion

                        #region Store PDF in Folder
                        string LetterPath = ConfigurationManager.AppSettings["EmpCon_Letter"].ToString();
                        if (attachbytes_Common != null)
                        {

                            var FileNameCommon = _EmpConfiModel.EMPLOYEENUMBER + "_EvaluationForm" + ".pdf";
                            var Combinefilepath1 = Path.Combine(LetterPath, FileNameCommon);
                            if (File.Exists(Combinefilepath1))
                            {
                                File.Delete(Combinefilepath1);
                            }
                            File.WriteAllBytes(Combinefilepath1, attachbytes_Common);

                            PDFLetterInsertTBL(FileNameCommon, _EmpConfiModel.RequestId, _EmpConfiModel.CurrentUser, "Common");

                        }

                        if (attachbytes != null)
                        {
                            string FileName = string.Empty; ;
                            if (_EmpConfiModel.RecoType == "1")
                            {
                                FileName = _EmpConfiModel.EMPLOYEENUMBER + "_ConfirmationLetter" + ".pdf";
                            }
                            else if (_EmpConfiModel.RecoType == "2")
                            {
                                FileName = _EmpConfiModel.EMPLOYEENUMBER + "_ExtensionOfProbationOrTraining" + ".pdf";
                            }

                            var Combinefilepath = Path.Combine(LetterPath, FileName);
                            if (File.Exists(Combinefilepath))
                            {
                                File.Delete(Combinefilepath);
                            }
                            File.WriteAllBytes(Combinefilepath, attachbytes);
                            PDFLetterInsertTBL(FileName, _EmpConfiModel.RequestId, _EmpConfiModel.CurrentUser, "Other");
                        }

                        #endregion

                        #region  Email Send
                        MailConfig objMail = new MailConfig();
                        objMail.SendMailForEmpConfirmation(_EmpConfiModel, attachbytes, attachbytes_Common);
                        #endregion

                        #region SAPPosting
                        string JsonData = this.PostJsonToStatging_EmployeeConf(_EmpConfiModel, _EmpConfiModel.EMPSTATUS, _EmpConfiModel.RecoType); // Return Json Data
                        if (!string.IsNullOrEmpty(JsonData))
                        {
                            ClsResponse _Rsp = PostJsonToStatging(JsonData, "1097", Convert.ToString(_EmpConfiModel.RequestId)); // Save Json Data on DB
                            if (_Rsp != null && _Rsp.IsSuccess == "true")
                            {
                                bool iResult = PopulateFromJson(JsonData, _ObjEmpConfirmation);             //Data Set Json to Object
                                if (iResult == true)
                                {
                                    EmployeeConfirmationWrapper ObjErp = new EmployeeConfirmationWrapper();
                                    ERPPostResult erpPostResultData = ObjErp.PostToErp(_ObjEmpConfirmation, "1097", Convert.ToString(_EmpConfiModel.RequestId));  // Direct SAP Posting

                                }

                            }

                        }
                        #endregion

                        msg.RequestId = _EmpConfiModel.EmpConfId;
                        msg.IsSuccess = "success";
                        msg.sMessage = "Employee details save and posted successfully!!";
                    }

                }
                else
                {
                    Result = this.InsertEmpConfDetails(_EmpConfiModel, JsonEvaluationCriData);
                    if (Result == "Success")
                    {
                        msg.RequestId = _EmpConfiModel.EmpConfId;
                        msg.IsSuccess = "success";
                        msg.sMessage = "Employee Details Save Successfully!!";

                        //Email Send
                        MailConfig objMail = new MailConfig();
                        objMail.SendMailForEmpConfirmation(_EmpConfiModel, attachbytes, attachbytes_Common);
                    }
                    else if (Result == "BUHR Not Maintain")
                    {
                        msg.RequestId = _EmpConfiModel.EmpConfId;
                        msg.IsSuccess = "BUHR Not Maintain";
                        msg.sMessage = "BUHR Not Maintain Please Contact To HR Team!!";
                    }
                    else
                    {
                        msg.IsSuccess = "Fail";
                        msg.sMessage = "Fail";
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
        private string InsertEmpConfDetails(EmpConfirmationModel _EmpConfModel, string JsonEvaluationCriData)
        {
            string Msg = string.Empty;
            DateTime DuedateOfConfirmation;
            SqlConnection conn = SezConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();
            try
            {

                #region  getBUHRDetailsFromSAPHR
                List<SqlParameter> param1 = new List<SqlParameter>()
                        {
                            new SqlParameter() {ParameterName = "@empCode", SqlDbType =SqlDbType.NVarChar, Value= _EmpConfModel.BUHRCode },
                            new SqlParameter() {ParameterName = "@emailId", SqlDbType = SqlDbType.NVarChar, Value=null },
                            new SqlParameter() {ParameterName = "@domainId", SqlDbType =SqlDbType.NVarChar, Value= null }
                        };
                DataTable HRDetails = SAPHRConnection.ExecuteReader("GetEmployeeBasic", param1);
                if (HRDetails.Rows.Count > 0)
                {
                    DataRow _row = HRDetails.Rows[0];
                    _EmpConfModel.BUHR = _row["DomainId"].ToString();
                    _EmpConfModel.BUHRNAME = _row["EmpName"].ToString();
                    _EmpConfModel.BUHREMAILID = _row["EmailId"].ToString();
                }

                #endregion
                if (_EmpConfModel.BUHR != "" && _EmpConfModel.BUHR != null)
                {
                    //extend logic update due date
                    if (_EmpConfModel.RecoType == "2")
                    {
                        DateTime Extend_DueDate = Convert.ToDateTime(_EmpConfModel.DueDate);
                        DuedateOfConfirmation = Extend_DueDate.AddMonths(3);
                    }
                    else
                    {
                        DuedateOfConfirmation = Convert.ToDateTime(_EmpConfModel.DueDate);
                    }


                    #region  InsertEmpDetails

                    List<SqlParameter> param_ManageRequest = new List<SqlParameter>()
                        {
                            new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _EmpConfModel.RequestId },
                            new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.Int, Value= _log.ProcessId },
                            new SqlParameter() {ParameterName = "@Status", SqlDbType =SqlDbType.Int, Value = _EmpConfModel.Status="11"},
                            new SqlParameter() {ParameterName = "@CurrentUser", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.CurrentUser },
                            new SqlParameter() {ParameterName = "@CurrUserName", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.CurrEmpName },
                            new SqlParameter() {ParameterName = "@CurrUserEmail", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.CurrEmpEmail },
                            new SqlParameter() {ParameterName = "@CurrUserEmpCode", SqlDbType =SqlDbType.BigInt, Value =_EmpConfModel.CurrEmpCode},
                             new SqlParameter() {ParameterName = "@NextUserDomainId", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.BUHR??(object)DBNull.Value },
                             new SqlParameter() {ParameterName = "@ApproverLevel", SqlDbType =SqlDbType.NVarChar, Value = "1" },
                              new SqlParameter() {ParameterName = "@ApproverRole", SqlDbType =SqlDbType.NVarChar, Value = "RM" },
                             new SqlParameter() {ParameterName = "@Remarks", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.AdditionalComments },
                        };
                    _EmpConfModel.RequestId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_EC_ManageRequest", param_ManageRequest);


                    List<SqlParameter> param = new List<SqlParameter>()
                        {

                             new SqlParameter() {ParameterName = "@EmpConfId", SqlDbType =SqlDbType.BigInt, Value= _EmpConfModel.EmpConfId },
                            new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= _EmpConfModel.RequestId },
                            new SqlParameter() {ParameterName = "@EMPNAME", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.EMPNAME ??(object)DBNull.Value},
                            new SqlParameter() {ParameterName = "@DESIGNATION", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.DESIGNATION ??(object)DBNull.Value},
                            new SqlParameter() {ParameterName = "@EMPLOYEENUMBER", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.EMPLOYEENUMBER ??(object)DBNull.Value},
                            new SqlParameter() {ParameterName = "@EMPLOCATION", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.EMPLOCATION ??(object)DBNull.Value},
                            new SqlParameter() {ParameterName = "@DEPARTMENT", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.DEPARTMENT ??(object)DBNull.Value},
                            new SqlParameter() {ParameterName = "@GRADE", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.GRADE ??(object)DBNull.Value},
                            new SqlParameter() {ParameterName = "@COMPANYNAME", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.COMPANYNAME ??(object)DBNull.Value},
                             new SqlParameter() {ParameterName = "@DATEOFJOINING", SqlDbType =SqlDbType.DateTime, Value = _EmpConfModel.DATEOFJOINING ??(object)DBNull.Value},
                            new SqlParameter() {ParameterName = "@EMPSTATUS", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.EMPSTATUS??(object)DBNull.Value },
                            new SqlParameter() {ParameterName = "@REPORTINGMANAGER", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.REPORTINGMANAGER ??(object)DBNull.Value},
                            new SqlParameter() {ParameterName = "@REPORTINGMANAGERNAME", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.REPORTINGMANAGERNAME ??(object)DBNull.Value},
                            new SqlParameter() {ParameterName = "@REPORTINGMANAGEREMAILID", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.REPORTINGMANAGEREMAILID ??(object)DBNull.Value},
                            new SqlParameter() {ParameterName = "@DueDate", SqlDbType =SqlDbType.DateTime, Value = DuedateOfConfirmation },
                            new SqlParameter() {ParameterName = "@GrossSal", SqlDbType =SqlDbType.Decimal, Value = _EmpConfModel.GrossSal},
                            new SqlParameter() {ParameterName = "@BUHRNAME", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.BUHRNAME ??(object)DBNull.Value},
                             new SqlParameter() {ParameterName = "@BUHREMAILID", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.BUHREMAILID ??(object)DBNull.Value},
                            new SqlParameter() {ParameterName = "@AdditionalComments", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.AdditionalComments ??(object)DBNull.Value},
                            new SqlParameter() {ParameterName = "@TotalAverageMarks", SqlDbType =SqlDbType.NVarChar, Value =_EmpConfModel.TotalAverageMarks ??(object)DBNull.Value},
                            new SqlParameter() {ParameterName = "@MarksInGrade", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.MarksInGrade ??(object)DBNull.Value},
                             new SqlParameter() {ParameterName = "@RecoType", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.RecoType ??(object)DBNull.Value},
                             new SqlParameter() {ParameterName = "@RecoExtension", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.RecoExtension ??(object)DBNull.Value},
                             new SqlParameter() {ParameterName = "@IsAccept", SqlDbType =SqlDbType.Bit, Value = _EmpConfModel.IsAccept },
                            new SqlParameter() {ParameterName = "@CreatedDate", SqlDbType =SqlDbType.DateTime, Value =DateTime.Now },
                           new SqlParameter() {ParameterName = "@CreatedBy", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.CurrentUser }
                    };
                    _EmpConfModel.EmpConfId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_EC_EmpConfDetails", param);

                    if (_EmpConfModel.EmpConfId > 0)
                    {
                        //Insert Evaluation Criteria
                        if (JsonEvaluationCriData != "")
                        {
                            List<SqlParameter> remparam_Criteria = new List<SqlParameter>()
                                {
                                new SqlParameter() {ParameterName = "@EmpConfId", SqlDbType =SqlDbType.BigInt, Value= _EmpConfModel.EmpConfId },
                                new SqlParameter() {ParameterName = "@JsonEvaluationCriData", SqlDbType =SqlDbType.NVarChar, Value= JsonEvaluationCriData},
                            };
                            int icount = Convert.ToInt32(SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_EC_EvaluationCriteria", remparam_Criteria));
                        }
                    }
                    sqlTrans.Commit();
                    Msg = "Success";

                    #endregion
                }
                else
                {
                    Msg = "BUHR Not Maintain";
                }
            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                Msg = "Fail";
                // print error log
                _log.OccureBy = "";
                _log.RequestId = _EmpConfModel.RequestId;
                _log.FuntName = "InsertEmpConfirmation";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                SezConn.AddErrorLog(_log);
            }
            return Msg;
        }
        private string UpdateEmpConfDetails(EmpConfirmationModel _EmpConfModel)
        {
            string Msg = string.Empty;

            SqlConnection conn = SezConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();
            try
            {
                List<SqlParameter> param_ManageRequest = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _EmpConfModel.RequestId },
                    new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.Int, Value= _log.ProcessId },
                    new SqlParameter() {ParameterName = "@Status", SqlDbType =SqlDbType.Int, Value = _EmpConfModel.Status="12"},
                    new SqlParameter() {ParameterName = "@CurrentUser", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.CurrentUser },
                    new SqlParameter() {ParameterName = "@CurrUserName", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.CurrEmpName },
                    new SqlParameter() {ParameterName = "@CurrUserEmail", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.CurrEmpEmail },
                    new SqlParameter() {ParameterName = "@CurrUserEmpCode", SqlDbType =SqlDbType.BigInt, Value = _EmpConfModel.CurrEmpCode },
                    new SqlParameter() {ParameterName = "@NextUserDomainId", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.BUHR },
                    new SqlParameter() {ParameterName = "@ApproverLevel", SqlDbType =SqlDbType.NVarChar, Value = "2" },
                    new SqlParameter() {ParameterName = "@ApproverRole", SqlDbType =SqlDbType.NVarChar, Value = "HR" },
                    new SqlParameter() {ParameterName = "@Remarks", SqlDbType =SqlDbType.NVarChar, Value = _EmpConfModel.Remarks },

                };
                _EmpConfModel.RequestId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_EC_ManageRequest", param_ManageRequest);

                sqlTrans.Commit();
                Msg = "Success";
            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                Msg = "Fail";
                // print error log
                _log.OccureBy = "";
                _log.RequestId = _EmpConfModel.RequestId;
                _log.FuntName = "InsertEmpConfirmation";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                SezConn.AddErrorLog(_log);
            }
            return Msg;
        }

        //Bind HR List
        //public List<EmpConfirmationModel> GetHRList(string EmpCode)
        //{
        //    List<EmpConfirmationModel> lstHr = new List<EmpConfirmationModel>();
        //    try
        //    {
        //        List<SqlParameter> Iparam = new List<SqlParameter>()
        //        {

        //            new SqlParameter() {ParameterName = "@EmpCode", SqlDbType = SqlDbType.NVarChar, Value = EmpCode }
        //        };
        //        DataTable dt = SAPHRConnection.ExecuteReader("Usp_Get_HRList", Iparam);

        //        if (dt.Rows.Count > 0)
        //        {
        //            foreach (DataRow dr in dt.Rows)
        //            {
        //                EmpConfirmationModel objHRList = new EmpConfirmationModel();
        //                objHRList.EMPNAME = dr["EMPNAME"].ToString();
        //                objHRList.EMPLOYEENUMBER = dr["EMPLOYEENUMBER"].ToString();
        //                lstHr.Add(objHRList);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        lstHr = null;
        //    }
        //    return lstHr;
        //}

        //get emp all details
        public EmpConfirmationModel GetApprovalExpenseJson(string RequestId)
        {
            EmpConfirmationModel lstData = new EmpConfirmationModel();
            try
            {
                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[USP_Get_EC_EmpAllDetails]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            lstData.EmpConfId = Convert.ToInt32(dr["EmpConfId"]);
                            lstData.TotalAverageMarks = Convert.ToString(dr["AverageScore"]);
                            lstData.MarksInGrade = Convert.ToString(dr["Grade"]);
                            lstData.AdditionalComments = Convert.ToString(dr["AdditionalComments"]);
                            lstData.IsAccept = Convert.ToBoolean(dr["IsAccept"]);
                            lstData.RecoType = Convert.ToString(dr["RecoType"]);
                            lstData.RecoExtension = Convert.ToString(dr["RecoExtension"]);
                            lstData.BUHRNAME = Convert.ToString(dr["BUHRCoOrdinator"]);
                            lstData.BUHREMAILID = Convert.ToString(dr["BUHREmail"]);
                            lstData.COMPANYNAME = Convert.ToString(dr["Company"]);
                            lstData.EMPSTATUS = Convert.ToString(dr["EmployeeStatus"]);
                            lstData.EMPGRADE = Convert.ToString(dr["EmpGrade"]);
                        }
                    }

                    SqlCon.Close(); SqlCon.Open();

                    SqlCmd = new SqlCommand("[dbo].[USP_Get_EC_EmpCriteriaDetails]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        lstData.lstEvaluationCriteria = new List<EvaluationCriteria>();
                        while (dr.Read())
                        {
                            lstData.lstEvaluationCriteria.Add(new EvaluationCriteria
                            {
                                Marks = Convert.ToInt32(dr["Marks"]),
                                Criterion = Convert.ToString(dr["Criterion"]),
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
                        lstData.lstApprovalHistory = new List<ApprovalHistory_Ec>();
                        while (dr.Read())
                        {
                            lstData.lstApprovalHistory.Add(new ApprovalHistory_Ec
                            {
                                Status = Convert.ToString(dr["Status"]),
                                EmpName = Convert.ToString(dr["EmpName"]),
                                Remarks = Convert.ToString(dr["Remarks"]),
                                ApprovalLevel = Convert.ToInt32(dr["ApproverLevel"]),
                                CreatedOn = Convert.ToString(dr["CreatedOn"])
                            });
                        }
                    }
                    //Add Evalution Marks_desc
                    if (lstData.lstEvaluationCriteria != null && lstData.lstEvaluationCriteria.Count > 0)
                    {
                        for (int i = 0; i < lstData.lstEvaluationCriteria.Count; i++)
                        {
                            if (lstData.lstEvaluationCriteria[i].Marks == 1)
                            {
                                lstData.lstEvaluationCriteria[i].Marks_Desc = "Performance not met as per expectations and standards set";
                            }
                            else if (lstData.lstEvaluationCriteria[i].Marks == 2)
                            {
                                lstData.lstEvaluationCriteria[i].Marks_Desc = "Performance partially met as per expectations and standards set";
                            }
                            else if (lstData.lstEvaluationCriteria[i].Marks == 3)
                            {
                                lstData.lstEvaluationCriteria[i].Marks_Desc = "Performance fully met as per expectations and standards set";
                            }
                            else if (lstData.lstEvaluationCriteria[i].Marks == 4)
                            {
                                lstData.lstEvaluationCriteria[i].Marks_Desc = " Exceeded Performance as per expectations and standards set";
                            }
                            else if (lstData.lstEvaluationCriteria[i].Marks == 5)
                            {
                                lstData.lstEvaluationCriteria[i].Marks_Desc = "Significantly Exceeded Performance as per expectations and standards set";
                            }

                        }
                    }

                }
            }
            catch (Exception exp)
            {
                //lstData.Add(new EmpConfirmationModel
                //{
                //    IsSuccess = "fail",
                //    sMessage = "Exception Message :-" + Convert.ToString(exp.Message)
                //});
            }
            return lstData;
        }

        //satging server
        private string PostJsonToStatging_EmployeeConf(EmpConfirmationModel _EmpConfModel, string empStatusOld, string RecoType)
        {
            string JsonDetail = string.Empty;
            try
            {
                string empStatus = string.Empty;
                string perMessage = string.Empty;
                string empGroup = string.Empty;
                string empSubGrp = string.Empty;

                DateTime Extend_DuedateOfConfirmation;
                string duedateformat_format = string.Empty;



                if (_EmpConfModel.RecoType == "2")
                {
                    DateTime Extend_DueDate = Convert.ToDateTime(_EmpConfModel.DueDate);
                    Extend_DuedateOfConfirmation = Extend_DueDate.AddMonths(3);


                    DateTime duedateformat = Convert.ToDateTime(_EmpConfModel.DueDate);
                    duedateformat = duedateformat.AddDays(1); //Add 1 day in extension cas
                    duedateformat_format = duedateformat.ToString("yyyyMMdd");
                }
                else
                {
                    DateTime duedateformat = Convert.ToDateTime(_EmpConfModel.DueDate);
                    duedateformat = duedateformat.AddDays(1); //Add 1 day in extension cas
                    Extend_DuedateOfConfirmation = duedateformat;

                    //Extend_DuedateOfConfirmation = Convert.ToDateTime(_EmpConfModel.DueDate);
                }

                string Extend_DuedateOfConfirmation1 = Extend_DuedateOfConfirmation.ToString("yyyyMMdd");

                //start
                if (empStatusOld == "Probation" && RecoType == "1")
                {
                    empStatus = "PER";
                    perMessage = "01";//"End of Probation";
                    empGroup = "";
                    empSubGrp = "";

                    JsonDetail = "{\"details\":[\"" + empStatus + "\",\"" + _EmpConfModel.EMPLOYEENUMBER + "\",\"" + perMessage + "\",\"\",\"\",\"\",\"\",\"" + Extend_DuedateOfConfirmation1 + "\"]}";

                    //alert(empStatus+"- - - - - - -"+empNum+"- - - - -"+perMessage+"- - - - - - -"+probMessage+"- - - -"+probDate+"- - - -"+empGroup[0]+"- - - - -"+empSubGrp[0]+"- - - - -"+confirmDate);
                    //setConfirmationDataInSAP(empStatus, empNum, perMessage, probMessage, probDate, empGroup[0], empSubGrp[0], confirmDate, piidValue, callback_setConfirmationDataInSAP);
                }
                //else if((empStatusOld=="Trainee"&&empStatusNew=="Confirmation"&&contractTypeValue[1]=="Permanent")||(empStatusOld=="Trainee"&&empStatusNew=="Confirmation"&&contractTypeValue[1]=="Probation"))
                else if ((empStatusOld == "Trainee" && RecoType == "1") || (empStatusOld == "Trainee-DET/GET" && RecoType == "1"))
                {
                    empStatus = "PER";
                    perMessage = "02";

                    JsonDetail = "{\"details\":[\"" + empStatus + "\",\"" + _EmpConfModel.EMPLOYEENUMBER + "\",\"" + perMessage + "\",\"\",\"\",\"" + _EmpConfModel.EmpGroup + "\",\"" + _EmpConfModel.EmpSubGroup + "\",\"" + Extend_DuedateOfConfirmation1 + "\"]}";
                    //alert(empStatus+"- - - - - - -"+empNum+"- - - - -"+perMessage+"- - - - - - -"+probMessage+"- - - -"+probDate+"- - - -"+empGroup[0]+"- - - - -"+empSubGrp[0]+"- - - - -"+confirmDate);
                    //setConfirmationDataInSAP(empStatus, empNum, perMessage, probMessage, probDate, empGroup[0], empSubGrp[0], confirmDate, piidValue, callback_setConfirmationDataInSAP);
                }
                else if ((empStatusOld == "Probation" && RecoType == "2") || (empStatusOld == "Trainee" && RecoType == "2") || (empStatusOld == "Trainee-DET/GET" && RecoType == "2"))
                {

                    if (_EmpConfModel.RecoExtension == "Discipline")
                    {
                        perMessage = "01";
                    }
                    else if (_EmpConfModel.RecoExtension == "Performance")
                    {
                        perMessage = "02";
                    }
                    else if (_EmpConfModel.RecoExtension == "Sickness")
                    {
                        perMessage = "03";
                    }
                    else if (_EmpConfModel.RecoExtension == "Long Absence")
                    {
                        perMessage = "04";
                    }
                    //alert("IN EXTENSION");


                    empStatus = "";
                    empGroup = "";
                    empSubGrp = "";

                    JsonDetail = "{\"details\":[\"" + empStatus + "\",\"" + _EmpConfModel.EMPLOYEENUMBER + "\",\"\",\"" + perMessage + "\",\"" + Extend_DuedateOfConfirmation1 + "\",\"\",\"\",\"" + duedateformat_format + "\"]}";
                    // setConfirmationDataInSAP(empStatus, empNum, perMessage, probMessage[0], probDate, empGroup[0], empSubGrp[0], confirmDate, piidValue, callback_setConfirmationDataInSAP);

                    //{ "details":["","00036452","","01","20190818","","","20190520"] }--kiran site
                    // { "details":["","00036685","","04","20201218","","","20200920"]}--nanasaheb site 
                }



                /////close 

                //if (JsonDetail != "")
                //{
                //    List<SqlParameter> param = new List<SqlParameter>()
                //    {
                //    new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= _EmpConfModel.RequestId}
                //    };
                //    DataTable dt = SezConn.ExecuteReader("Usp_Get_EC_JSONFORPOSTING", param);
                //    if (dt.Rows.Count > 0)
                //    {
                //        DataRow dr = dt.Rows[0];
                //        var res = SAPHRConnection.PostOnStating(JsonDetail, dr["ProcessTemplateId"].ToString(), dr["ProcessInstanceId"].ToString());

                //    }
                //}

            }
            catch (Exception ex)
            {
                _log.RequestId = _EmpConfModel.RequestId;
                _log.FuntName = "PostJsonToStatging";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                SezConn.AddErrorLog(_log);
            }

            return JsonDetail;
        }



        //EmpConf_Report
        public List<EmpConfirmationModel> Get_EmpConfReportDetails(EmpConf_Report _EmpDetails)

        {
            List<EmpConfirmationModel> lstEmployeeDetails = new List<EmpConfirmationModel>();
            try
            {

                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[USP_Get_EmpCon_Report]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", _EmpDetails.RequestId);
                    SqlCmd.Parameters.AddWithValue("@ReporMangerEmail", _EmpDetails.ReporMangerEmail);
                    SqlCmd.Parameters.AddWithValue("@BUHREmail", _EmpDetails.BUHREmail);
                    SqlCmd.Parameters.AddWithValue("@DueDateOfConfirmation", _EmpDetails.DueDateOfConfirmation);
                    SqlCmd.Parameters.AddWithValue("@Status", _EmpDetails.Status);
                    SqlCmd.Parameters.AddWithValue("@StartDate", _EmpDetails.StartDate);
                    SqlCmd.Parameters.AddWithValue("@ToDate", _EmpDetails.ToDate);
                    SqlCmd.Parameters.AddWithValue("@EmployeeNumber", _EmpDetails.EmployeeNumber);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        lstEmployeeDetails = new List<EmpConfirmationModel>();
                        while (dr.Read())
                        {
                            lstEmployeeDetails.Add(new EmpConfirmationModel
                            {
                                RequestId = Convert.ToInt32(dr["RequestId"]),
                                CurrEmpCode = Convert.ToString(dr["EmpCode"]),
                                CurrEmpName = Convert.ToString(dr["EmpName"]),
                                GRADE = Convert.ToString(dr["EmpGrade"]) == "" ? "-" : Convert.ToString(dr["EmpGrade"]),
                                REPORTINGMANAGERNAME = Convert.ToString(dr["ReportingManagerName"]),
                                DueDateRpt = Convert.ToString(dr["DueDateOfConfirmation"]) == "" ? "-" : Convert.ToString(dr["DueDateOfConfirmation"]),
                                DATEOFJOININGRpt = Convert.ToString(dr["DateOfJoining"]) == "" ? "-" : Convert.ToString(dr["DateOfJoining"]),
                                TotalAverageMarks = Convert.ToString(dr["AverageScore"]) == "" ? "-" : Convert.ToString(dr["AverageScore"]),
                                BUHRNAME = Convert.ToString(dr["BUHRCoOrdinator"]) == "" ? "-" : Convert.ToString(dr["BUHRCoOrdinator"]),
                                Status = Convert.ToString(dr["Status"]),
                                EmpStatus = Convert.ToString(dr["EmployeeStatus"]),
                                ExtendDate = Convert.ToDateTime(dr["AsigneeDate"]),
                                CommonPDF = Convert.ToString(dr["CommonPDF"]) == "" ? "No Available" : Convert.ToString(dr["CommonPDF"]),
                                OtherPDF = Convert.ToString(dr["OtherPDF"]) == "" ? "No Available" : Convert.ToString(dr["OtherPDF"]),
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lstEmployeeDetails = null;
            }
            return lstEmployeeDetails;
        }

        public string PDFLetterInsertTBL(string FileName, long RequestId, string CreatedBy, string FileType)
        {
            SqlConnection connPDF = SezConn.GetConnection();
            connPDF.Open();
            SqlTransaction sqlTransPDF = connPDF.BeginTransaction();

            string MsgPDF = string.Empty;
            try
            {
                List<SqlParameter> param_PDF = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= RequestId },
                    new SqlParameter() {ParameterName = "@FileName", SqlDbType = SqlDbType.NVarChar, Value= FileName},
                    new SqlParameter() {ParameterName = "@FileType", SqlDbType = SqlDbType.NVarChar, Value= FileType},
                    new SqlParameter() {ParameterName = "@CreatedBy", SqlDbType = SqlDbType.NVarChar, Value= CreatedBy},
                };
                long Result = SezConn.ExecuteScalar(connPDF, sqlTransPDF, "Usp_InsUpd_EC_PDFLetter", param_PDF);

                sqlTransPDF.Commit();
                MsgPDF = "Success";
            }
            catch (Exception ex)
            {
                sqlTransPDF.Rollback();
                MsgPDF = "Fail";
                // print error log
                _log.OccureBy = "";
                _log.RequestId = RequestId;
                _log.FuntName = "InsertPDFLetterInsertTBL";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                SezConn.AddErrorLog(_log);
            }

            finally
            {
                connPDF.Close();
            }
            return MsgPDF;
        }



        public bool PopulateFromJson(string json, ClsEmployeeConfirmationWrapper _ObjEmpConfirmation)
        {
            var result = false;

            if (json.Substring(0, 11).Equals("{\"details\":"))
                json = json.Remove(0, 11).TrimEnd('}');

            var valueList = JsonConvert.DeserializeObject<string[]>(json);

            if (valueList != null && valueList.Length == 8)
            {
                _ObjEmpConfirmation.EMP_STS = valueList[0];
                _ObjEmpConfirmation.NUMBER = valueList[1];
                _ObjEmpConfirmation.WA_MASSG_PER = valueList[2];
                _ObjEmpConfirmation.WA_MASSG_PROB = valueList[3];
                _ObjEmpConfirmation.WA_PROB_DT = valueList[4];
                _ObjEmpConfirmation.WA_PERSG = valueList[5];
                _ObjEmpConfirmation.WA_PERSK = valueList[6];
                _ObjEmpConfirmation.WA_PER_BEGDA = valueList[7];
                result = true;
            }
            return result;
        }
        public ClsResponse PostJsonToStatging(string JSONDetails, string ProcessTemplateId, string ProcessInstanceId)
        {
            ClsResponse _Rsp = new ClsResponse();

            try
            {
                _Rsp = SezConn.PostOnStating(JSONDetails, ProcessTemplateId, ProcessInstanceId);
                if (_Rsp == null || _Rsp.IsSuccess == "false")
                {
                    _Rsp.sMessage = "fail to save Employee Confirmation deatils";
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
                _log.RequestId = Convert.ToInt64(ProcessInstanceId);
                _log.FuntName = "PostJsonToStatging";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                SezConn.AddErrorLog(_log);
                _Rsp.sMessage = ex.Message;
                _Rsp.IsSuccess = "false";
            }

            return _Rsp;
        }

        public ClsResponse PostAttachmentDocs_BUHRSign(string RequestId)
        {
            ClsResponse msg = new ClsResponse();
            string FileCount = string.Empty;
            try
            {
                string filepath = ConfigurationManager.AppSettings["EmpCon_BUHRSign"].ToString();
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

                        filename = "RequestId" + "_" + RequestId + Path.GetExtension(file.FileName);
                        var Combinefilepath = Path.Combine(filepath, filename);
                        var url = HttpContext.Current.Request.Url;
                        if (!File.Exists(Combinefilepath))
                        {
                            file.SaveAs(Combinefilepath);
                            msg.IsSuccess = filename;
                            msg.sMessage = "File upload successfully";
                        }
                        else
                        {
                            File.Delete(Combinefilepath);
                            file.SaveAs(Combinefilepath);
                            msg.IsSuccess = filename;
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
        public ClsResponse RemoveUploadeFile_BUHRSign(string FileName)
        {
            ClsResponse msg = new ClsResponse();
            try
            {
                string filepath = ConfigurationManager.AppSettings["EmpCon_BUHRSign"].ToString();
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
    }
}