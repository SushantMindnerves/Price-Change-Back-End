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
    public class GLAccountDAL
    {
        DBConnection SezConn = null;
        ErrorLog _log = null;
        private string SAPConnStr;

        string SQLConString = Convert.ToString(ConfigurationManager.ConnectionStrings["SEZConn"]);
        //static string SAPHR_SQLConString = ConfigurationManager.ConnectionStrings["SAPHrConn"].ToString();

        SqlConnection SqlCon = null;
        SqlCommand SqlCmd = null;
        SqlDataReader dr;
        public GLAccountDAL()
        {
            SezConn = new DBConnection();
            _log = new Models.ErrorLog();
            _log.ProcessId = 7;
            SAPConnStr = ConfigurationManager.AppSettings["SAPServer"].ToString();
        }
        public ClsResponse CreateGLAccountRequest(GLAccRequestModel _GLAccRequest)
        {
            ClsResponse msg = new ClsResponse();
            try
            {
                this.InsertGLAccountRequest(_GLAccRequest);
                if (_GLAccRequest.GLAccount_Id > 0)
                {
                    msg.RequestId = _GLAccRequest.GLAccount_Id;
                    msg.IsSuccess = "success";
                    msg.sMessage = "GL Account Request Create Successfully!!";

                    //Email Send
                    MailConfig objMail = new MailConfig();
                    objMail.SendMailForGLAccount(_GLAccRequest);
                }
            }
            catch (Exception ex)
            {
                msg.IsSuccess = "error";
                msg.sMessage = ex.Message;
            }
            return msg;
        }

        private void InsertGLAccountRequest(GLAccRequestModel _GLAccRequest)
        {
            SqlConnection conn = SezConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();
            try
            {
                string CompanyCode = string.Empty;
                //Get Approver Name CompanyWise
                if (_GLAccRequest.RequestType == "CreateNew" || _GLAccRequest.RequestType == "ExtendExisting")
                {
                    string[] CompDetail = _GLAccRequest.CompanyInformation.Split('(');
                     CompanyCode = CompDetail[1].Replace(")", "");
                }
              else if (_GLAccRequest.RequestType == "UnblockExisting" || _GLAccRequest.RequestType == "blockExisting")
                {
                    CompanyCode = _GLAccRequest.CompanyInformation;
                }
                GLAccApproverUserModel ApproverCodeWise = new GLAccApproverUserModel();
                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlDataReader dr1;
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[USP_Get_GL_ApproverUser_ComCodeWise]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@CompanyCode", CompanyCode);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr1 = SqlCmd.ExecuteReader();
                    if (dr1.HasRows)
                    {
                        while (dr1.Read())
                        {
                            ApproverCodeWise.CompanyCode = (string)dr1["CompanyCode"];
                            ApproverCodeWise.DomainId = (string)dr1["DomainId"];
                            ApproverCodeWise.Email = (string)dr1["Email"];
                            ApproverCodeWise.ApproverName = (string)dr1["ApproverName"];

                        }
                    }
                }
                _GLAccRequest.NextApproverEmail = ApproverCodeWise.Email;
                _GLAccRequest.NextApproverName = ApproverCodeWise.ApproverName;
                _GLAccRequest.NextGroup = "Company Finance Controller";
                //Insert ManageRequest
                List<SqlParameter> param_ManageRequest = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _GLAccRequest.RequestId },
                    new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.Int, Value= _log.ProcessId },
                     new SqlParameter() {ParameterName = "@Status", SqlDbType =SqlDbType.Int, Value = "9"},
                    new SqlParameter() {ParameterName = "@CurrentUser", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.CurrentUser },
                    new SqlParameter() {ParameterName = "@CurrUserName", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.CurrEmpName },
                    new SqlParameter() {ParameterName = "@CurrUserEmail", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.CurrEmpEmail },
                    new SqlParameter() {ParameterName = "@CurrUserEmpCode", SqlDbType =SqlDbType.BigInt, Value = _GLAccRequest.CurrEmpCode },
                     new SqlParameter() {ParameterName = "@NextUserDomainId", SqlDbType =SqlDbType.NVarChar, Value = ApproverCodeWise.DomainId},
                      new SqlParameter() { ParameterName = "@ApproverLevel", SqlDbType = SqlDbType.NVarChar, Value =  1 },
                    new SqlParameter() {ParameterName = "@Remarks", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.RequestorRemark },
                    new SqlParameter() {ParameterName = "@ApproverRole", SqlDbType =SqlDbType.NVarChar, Value = "Creator"},
                     new SqlParameter() {ParameterName = "@RequestType", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.RequestType}
                };
                _GLAccRequest.RequestId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_GL_ManageRequest", param_ManageRequest);

                // Insert G/L Account Request
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@GLAccount_Id", SqlDbType =SqlDbType.BigInt, Value= _GLAccRequest.GLAccount_Id },
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= _GLAccRequest.RequestId },
                    new SqlParameter() {ParameterName = "@CompanyInformation", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.CompanyInformation },
                    new SqlParameter() {ParameterName = "@GLAccountDesc", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.GLAccountDesc },
                    new SqlParameter() {ParameterName ="@GLAccountDescShort", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.GLAccountDescShort ??  (object)DBNull.Value  },
                    new SqlParameter() {ParameterName = "@ReferenceGLAccount", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.ReferenceGLAccount },
                    new SqlParameter() {ParameterName = "@AccountGroup", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.AccountGroup ??(object)DBNull.Value},
                    new SqlParameter() {ParameterName = "@AccountType", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.AccountType ??(object)DBNull.Value },
                    new SqlParameter() {ParameterName = "@TaxCategory", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.TaxCategory ??(object)DBNull.Value},
                    new SqlParameter() {ParameterName = "@FinancialStatementVersion", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.FinancialStatementVersion },
                    new SqlParameter() {ParameterName = "@FinancialStatementVersionNode", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.FinancialStatementVersionNode},
                    new SqlParameter() {ParameterName = "@OnlyBalancesInLocalCurrency", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.OnlyBalancesInLocalCurrency },
                    new SqlParameter() {ParameterName = "@PostingWOTaxAllowed", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.PostingWOTaxAllowed },
                    new SqlParameter() {ParameterName = "@LineItemDisplay", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.LineItemDisplay},
                    new SqlParameter() {ParameterName = "@OpenItemManagement", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.OpenItemManagement},
                    new SqlParameter() {ParameterName = "@RequestorRemark", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.RequestorRemark ??(object)DBNull.Value},
                   new SqlParameter() {ParameterName = "@CreatedBy", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.CurrentUser }
                };
                _GLAccRequest.GLAccount_Id = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_GL_AccountRequest", param);
                sqlTrans.Commit();
            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
            }
        }

        public ClsResponse ApprovedGLAccountRequest(GLAccRequestModel _GLAccRequest)
        {
            ClsResponse msg = new ClsResponse();
            try
            {
                this.UpdateGLAccountRequest(_GLAccRequest);
                if (_GLAccRequest.RequestId > 0)
                {
                    msg.RequestId = _GLAccRequest.RequestId;
                    msg.IsSuccess = "success";
                    msg.sMessage = "GL Account Request Updated Successfully!!";

                    //Email Send
                    MailConfig objMail = new MailConfig();
                    objMail.SendMailForGLAccount(_GLAccRequest);
                }
            }
            catch (Exception ex)
            {
                msg.IsSuccess = "error";
                msg.sMessage = ex.Message;
            }
            return msg;
        }

        private void UpdateGLAccountRequest(GLAccRequestModel _GLAccRequest)
        {
            string NextDept = string.Empty;
            string Selected_ApproverLevel = string.Empty;
            string CurrnetApproverRole = string.Empty;
            SqlConnection conn = SezConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();
            try
            {
                if (_GLAccRequest.Status != "4")
                {
                    if (_GLAccRequest.lstGLAccountHistory[0].ApprovalLevel == 1)
                    {
                        NextDept = "FC Approver";
                        Selected_ApproverLevel = "2";
                        CurrnetApproverRole = "CFC Approver";

                    }
                    else if (_GLAccRequest.lstGLAccountHistory[0].ApprovalLevel == 2)
                    {
                        NextDept = "SAP FI";
                        Selected_ApproverLevel = "3";
                        CurrnetApproverRole = "FC Approver";
                    }
                    else if (_GLAccRequest.lstGLAccountHistory[0].ApprovalLevel == 3)
                    {
                        Selected_ApproverLevel = "4";
                        CurrnetApproverRole = "SAP FI";
                    }
                }
                //Get Next Approver 
                GLAccApproverUserModel lstApprover = new GLAccApproverUserModel();
                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlDataReader dr1;
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[USP_Get_GL_ApproverUser]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@Dept", NextDept);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr1 = SqlCmd.ExecuteReader();
                    if (dr1.HasRows)
                    {
                        while (dr1.Read())
                        {
                            lstApprover.Dept = (string)dr1["Department"];
                            lstApprover.DomainId = (string)dr1["DomainId"];
                            lstApprover.Email = (string)dr1["Email"];
                            lstApprover.ApproverName = (string)dr1["ApproverName"];

                        }
                    }
                }
                _GLAccRequest.NextApproverEmail = lstApprover.Email;
                _GLAccRequest.NextApproverName = lstApprover.ApproverName;
                _GLAccRequest.NextGroup = NextDept;

                //close case
                if(CurrnetApproverRole == "SAP FI" && lstApprover.DomainId==null)
                {
                    _GLAccRequest.Status = "7";
                }

                List<SqlParameter> param_ManageRequest = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _GLAccRequest.RequestId },
                    new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.Int, Value= _log.ProcessId },
                     new SqlParameter() {ParameterName = "@Status", SqlDbType =SqlDbType.Int, Value =_GLAccRequest.Status},
                    new SqlParameter() {ParameterName = "@CurrentUser", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.CurrentUser },
                    new SqlParameter() {ParameterName = "@CurrUserName", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.CurrEmpName },
                    new SqlParameter() {ParameterName = "@CurrUserEmail", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.CurrEmpEmail },
                    new SqlParameter() {ParameterName = "@CurrUserEmpCode", SqlDbType =SqlDbType.BigInt, Value = _GLAccRequest.CurrEmpCode },
                     new SqlParameter() {ParameterName = "@NextUserDomainId", SqlDbType =SqlDbType.NVarChar, Value = lstApprover.DomainId},
                      new SqlParameter() { ParameterName = "@ApproverLevel", SqlDbType = SqlDbType.NVarChar, Value =  Selected_ApproverLevel },
                    new SqlParameter() {ParameterName = "@Remarks", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.RequestorRemark },
                    new SqlParameter() {ParameterName = "@ApproverRole", SqlDbType =SqlDbType.NVarChar, Value = CurrnetApproverRole},
                    new SqlParameter() {ParameterName = "@RequestType", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.lstGLAccountHistory[0].RequestType }
                };
                _GLAccRequest.RequestId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_GL_ManageRequest", param_ManageRequest);

                // update G/L Account Request
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _GLAccRequest.RequestId },
                    new SqlParameter() {ParameterName = "@OnlyBalancesInLocalCurrency", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.OnlyBalancesInLocalCurrency },
                    new SqlParameter() {ParameterName = "@PostingWOTaxAllowed", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.PostingWOTaxAllowed },
                    new SqlParameter() {ParameterName = "@LineItemDisplay", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.LineItemDisplay},
                    new SqlParameter() {ParameterName = "@OpenItemManagement", SqlDbType =SqlDbType.NVarChar, Value = _GLAccRequest.OpenItemManagement},
                };
                _GLAccRequest.GLAccount_Id = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_Update_GL_AccountRequest", param);
                sqlTrans.Commit();
            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
            }
        }

        public GLAccRequestModel GetGLAccountDetails(string RequestId)
        {
            GLAccRequestModel lstData = new GLAccRequestModel();
            try
            {
                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[USP_Get_GL_AccountRequest]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            lstData.RequestedBy = Convert.ToString(dr["CreatedBy"]);
                            lstData.RequestedTime = Convert.ToDateTime(dr["CreatedOn"]);
                            lstData.CompanyInformation = Convert.ToString(dr["CompanyInformation"]);
                            lstData.GLAccountDesc = Convert.ToString(dr["GLAccountDesc"]);
                            lstData.GLAccountDescShort = Convert.ToString(dr["GLAccountDescShort"]);
                            lstData.ReferenceGLAccount = Convert.ToString(dr["ReferenceGLAccount"]);
                            lstData.AccountGroup = Convert.ToString(dr["AccountGroup"]);
                            lstData.AccountType = Convert.ToString(dr["AccountType"]);
                            lstData.TaxCategory = Convert.ToString(dr["TaxCategory"]);
                            lstData.FinancialStatementVersion = Convert.ToString(dr["FinancialStatementVersion"]);
                            lstData.FinancialStatementVersionNode = Convert.ToString(dr["FinancialStatementVersionNode"]);
                            lstData.OnlyBalancesInLocalCurrency =Convert.ToBoolean(dr["OnlyBalancesInLocalCurrency"]);
                            lstData.PostingWOTaxAllowed = Convert.ToBoolean(dr["PostingWOTaxAllowed"]);
                            lstData.LineItemDisplay = Convert.ToBoolean(dr["LineItemDisplay"]);
                            lstData.OpenItemManagement = Convert.ToBoolean(dr["OpenItemManagement"]);
                            lstData.RequestorRemark = Convert.ToString(dr["RequestorRemark"]);

                        }
                    }

                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[USP_Get_AE_ApprovalHistory]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        lstData.lstGLAccountHistory = new List<GL_ApprovalHistory>();
                        while (dr.Read())
                        {
                            lstData.lstGLAccountHistory.Add(new GL_ApprovalHistory
                            {
                                Status = Convert.ToString(dr["Status"]),
                                EmpName = Convert.ToString(dr["EmpName"]),
                                Remarks = Convert.ToString(dr["Remarks"]),
                                ApprovalLevel = Convert.ToInt32(dr["ApproverLevel"]),
                                CreatedOn = Convert.ToString(dr["CreatedOn"]),
                                RequestType = Convert.ToString(dr["RequestType"])
                            });
                        }
                    }

                }
            }
            catch (Exception exp)
            {
               
            }
            return lstData;
        }
    }
}