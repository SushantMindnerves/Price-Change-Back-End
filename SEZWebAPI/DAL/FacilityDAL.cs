using SEZWebAPI.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace SEZWebAPI.DAL
{
    public class FacilityDAL
    {
        DBConnection SezConn = null;
        ErrorLog _log = null;

        public FacilityDAL() {
            SezConn = new DBConnection();
            _log = new Models.ErrorLog();
            _log.ProcessId = 9;
        }

        public FacilityModal GetFacilityReq(long RequestId)
        {
            FacilityModal objFac = new FacilityModal();
            objFac.RequestId = RequestId;
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter { ParameterName="@RequestId", SqlDbType=SqlDbType.BigInt, Value= RequestId }
                };
                var dt = SezConn.ExecuteReader("Usp_Get_FIF_RequestInfo", param);
                if (dt.Rows.Count > 0) {
                    DataRow dr = dt.Rows[0];
                    objFac.IsSelf = Convert.ToBoolean(dr["IsSelf"]);
                    objFac.SelfContact = dr["SelfContact"].ToString();
                    objFac.FirstName = dr["FirstName"].ToString();
                    objFac.MiddleName = dr["MiddleName"].ToString();
                    objFac.LastName = dr["LastName"].ToString();
                    objFac.EmpCode = dr["EmpCode"].ToString();
                    objFac.EmailId = dr["EmailId"].ToString();
                    objFac.BehalfContact = dr["BehalfContact"].ToString();
                    objFac.Department = dr["Department"].ToString();
                    objFac.Designation = dr["Designation"].ToString();
                    objFac.Grade = dr["Grade"].ToString();
                    objFac.BehalfManger = dr["ReportingMgr"].ToString();
                    objFac.BehalfMangerEmail = dr["ReportingMgrEmail"].ToString();
                    objFac.Company = dr["Company"].ToString();
                    objFac.Location = dr["Location"].ToString();
                    objFac.BasicFacility = dr["BasicFacility"].ToString();
                    objFac.FtpInfo = dr["FtpInfo"].ToString();
                    objFac.OptionalFacility = dr["OptionalFacility"].ToString();
                    objFac.StdDialing = dr["StdDialing"].ToString();
                    objFac.IsdDialing = dr["IsdDialing"].ToString();
                    objFac.Lync = dr["Lync"].ToString();
                    objFac.PstnAudioConference = dr["PstnAudioConference"].ToString();
                    objFac.SharepointAccess = dr["SharepointAccess"].ToString();
                    objFac.Vpn = dr["vpn"].ToString();
                    objFac.InternetAccessChange = dr["InternetAccessChange"].ToString();
                    objFac.Comments = dr["Comment"].ToString();
                    objFac.IsPermanent = string.IsNullOrEmpty(dr["IsPermanent"].ToString()) ? (bool?)null : Convert.ToBoolean(dr["IsPermanent"].ToString());
                    objFac.EndDate = string.IsNullOrEmpty(dr["EndDate"].ToString()) ? (DateTime?)null : Convert.ToDateTime(dr["EndDate"].ToString());
                    objFac.ActionBy = dr["CreatedBy"].ToString();
                    objFac.IsSuccess = "success";
                }
            }
            catch (Exception ex) {
                objFac.IsSuccess = "error";
                objFac.sMessage = ex.Message.ToString();
            }
            return objFac;
        }

        public ClsResponse Create(FacilityModal _fac)
        {
            ClsResponse objRes = new ClsResponse();
            SqlConnection conn = SezConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();
            try
            {
                if (_fac.approvals.Count > 0)
                {
                    List<SqlParameter> lstparam1 = new List<SqlParameter>()
                    {
                        new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _fac.RequestId },
                        new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.Int, Value= ClsEnum.Process.FacilityIndentForm },
                        new SqlParameter() {ParameterName = "@Status", SqlDbType = SqlDbType.Int , Value= ClsEnum.Status.Pending_for_approval },
                        new SqlParameter() {ParameterName = "@CurrentUser", SqlDbType =SqlDbType.NVarChar, Value = _fac.ActionBy },
                        new SqlParameter() {ParameterName = "@NextUser", SqlDbType = SqlDbType.NVarChar, Value = _fac.approvals[0].ApproverId },
                        new SqlParameter() {ParameterName= "@CurrUserName", SqlDbType= SqlDbType.NVarChar, Value = _fac.CurrentUser },
                        new SqlParameter() {ParameterName= "@CurrUserEmail", SqlDbType= SqlDbType.NVarChar, Value = _fac.CurrentUserEmail },
                        new SqlParameter() {ParameterName= "@CurrUserEmpCode", SqlDbType= SqlDbType.NVarChar, Value = DBNull.Value },
                        new SqlParameter() {ParameterName= "@Remarks", SqlDbType= SqlDbType.NVarChar, Value = _fac.Comments },
                    };
                    _fac.RequestId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_ManageRequest", lstparam1);

                    this.addUpdateFacilityIndent(_fac, conn, sqlTrans);

                    foreach (var item in _fac.approvals)
                    {
                        List<SqlParameter> lstAppr = new List<SqlParameter>() {
                            new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _fac.RequestId },
                            new SqlParameter() {ParameterName = "@DomainId", SqlDbType = SqlDbType.NVarChar, Value= item.ApproverId },
                            new SqlParameter() {ParameterName = "@FName", SqlDbType =SqlDbType.NVarChar, Value= item.ApproverName },
                            new SqlParameter() {ParameterName = "@Email", SqlDbType =SqlDbType.NVarChar, Value= item.ApproverEmail },
                            new SqlParameter() {ParameterName = "@Grade", SqlDbType =SqlDbType.NVarChar, Value= item.Grade },
                            new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.NVarChar, Value= _fac.ActionBy }
                        };

                        var ApprId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_Ins_FIF_RequestApprovers", lstAppr);
                    }
                    objRes.IsSuccess = "success";
                    objRes.RequestId = _fac.RequestId;
                    objRes.sMessage = "Ficility indent create successfully.!!";
                    sqlTrans.Commit();

                    MailConfig objmail = new MailConfig();
                    objmail.SendMailForFacility(_fac);
                }
                else
                {
                    objRes.IsSuccess = "error";
                    objRes.sMessage = "Approval not found.!!";
                }
            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                objRes.IsSuccess = "error";
                objRes.sMessage = ex.Message;
            }
            return objRes;
        }

        public ClsResponse UpdateFacility(FacilityModal _fac,int status) {
            ClsResponse res = new ClsResponse();
            try
            {
                int result = 0;
                Boolean IsLastApprover = false;
                if (status == 2)
                {
                    List<SqlParameter> lstparam = new List<SqlParameter>()
                    {
                        new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _fac.RequestId },
                        new SqlParameter() {ParameterName= "@Remark", SqlDbType= SqlDbType.NVarChar, Value = _fac.Comments },
                        new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.NVarChar, Value = _fac.ActionBy }
                    };
                    result = SezConn.ExecuteNonQuery("Usp_Upd_FIF_RequestApprovers", lstparam);

                    List<SqlParameter> lstpara = new List<SqlParameter>()
                    {
                        new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _fac.RequestId }
                    };
                    IsLastApprover = Convert.ToBoolean(SezConn.ExecuteScalar("Usp_FIF_CheckIsLastApprover", lstpara));
                    if (IsLastApprover)
                        status = 5;
                }

                List<SqlParameter> lstparam1 = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _fac.RequestId },
                    new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.Int, Value= ClsEnum.Process.FacilityIndentForm },
                    new SqlParameter() {ParameterName = "@Status", SqlDbType = SqlDbType.Int , Value= status },
                    new SqlParameter() {ParameterName = "@CurrentUser", SqlDbType =SqlDbType.NVarChar, Value = _fac.ActionBy },
                    new SqlParameter() {ParameterName = "@NextUser", SqlDbType = SqlDbType.NVarChar, Value = DBNull.Value },
                    new SqlParameter() {ParameterName= "@CurrUserName", SqlDbType= SqlDbType.NVarChar, Value = _fac.CurrentUser },
                    new SqlParameter() {ParameterName= "@CurrUserEmail", SqlDbType= SqlDbType.NVarChar, Value = _fac.CurrentUserEmail },
                    new SqlParameter() {ParameterName= "@CurrUserEmpCode", SqlDbType= SqlDbType.NVarChar, Value = DBNull.Value },
                    new SqlParameter() {ParameterName= "@Remarks", SqlDbType= SqlDbType.NVarChar, Value = _fac.Comments },
                };
                result = SezConn.ExecuteNonQuery("Usp_InsUpd_ManageRequest", lstparam1);

                if (result > 0)
                {
                    res.IsSuccess = "success";
                    res.RequestId = _fac.RequestId;
                    res.sMessage = "Facility indent updated successfully.!!";

                    MailConfig objmail = new MailConfig();
                    objmail.SendMailForFacility(_fac);
                }
            }
            catch (Exception ex)
            {
                res.IsSuccess = "error";
                res.sMessage = ex.Message;
            }
            return res;
        }
        
        private void addUpdateFacilityIndent(FacilityModal _fac, SqlConnection conn, SqlTransaction sqlTrans)
        {
            List<SqlParameter> lstven = new List<SqlParameter>() {
                new SqlParameter() {ParameterName = "@Id", SqlDbType =SqlDbType.BigInt, Value= _fac.Id },
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= _fac.RequestId },
                new SqlParameter() {ParameterName = "@IsSelf", SqlDbType =SqlDbType.Bit, Value= _fac.IsSelf },
                new SqlParameter() {ParameterName = "@SelfContact", SqlDbType = SqlDbType.NVarChar, Value= _fac.SelfContact },
                new SqlParameter() {ParameterName = "@FirstName", SqlDbType =SqlDbType.NVarChar, Value= _fac.FirstName },
                new SqlParameter() {ParameterName = "@MiddleName", SqlDbType =SqlDbType.NVarChar, Value= _fac.MiddleName },
                new SqlParameter() {ParameterName = "@LastName", SqlDbType =SqlDbType.NVarChar, Value= _fac.LastName },
                new SqlParameter() {ParameterName = "@EmpCode", SqlDbType =SqlDbType.NVarChar, Value= _fac.EmpCode },
                new SqlParameter() {ParameterName = "@EmailId", SqlDbType =SqlDbType.NVarChar, Value= _fac.EmailId },
                new SqlParameter() {ParameterName = "@BehalfContact", SqlDbType =SqlDbType.NVarChar, Value= _fac.BehalfContact },
                new SqlParameter() {ParameterName = "@Department", SqlDbType =SqlDbType.NVarChar, Value= _fac.Department },
                new SqlParameter() {ParameterName = "@Designation", SqlDbType =SqlDbType.NVarChar, Value= _fac.Designation },
                new SqlParameter() {ParameterName = "@Grade", SqlDbType =SqlDbType.NVarChar, Value= _fac.Grade },
                new SqlParameter() {ParameterName = "@Company", SqlDbType =SqlDbType.NVarChar, Value= _fac.Company },
                new SqlParameter() {ParameterName = "@ReportingMgr", SqlDbType = SqlDbType.NVarChar, Value= _fac.BehalfManger },
                new SqlParameter() {ParameterName = "@ReportingMgrEmail", SqlDbType = SqlDbType.NVarChar, Value= _fac.BehalfMangerEmail },
                new SqlParameter() {ParameterName = "@Location", SqlDbType = SqlDbType.NVarChar, Value= _fac.Location },
                new SqlParameter() {ParameterName = "@BasicFacility", SqlDbType =SqlDbType.NVarChar, Value= _fac.BasicFacility },
                new SqlParameter() {ParameterName = "@FtpInfo", SqlDbType =SqlDbType.NVarChar, Value= _fac.FtpInfo },
                new SqlParameter() {ParameterName = "@OptionalFacility", SqlDbType =SqlDbType.NVarChar, Value= _fac.OptionalFacility },
                new SqlParameter() {ParameterName = "@StdDialing", SqlDbType =SqlDbType.NVarChar, Value= _fac.StdDialing },
                new SqlParameter() {ParameterName = "@IsdDialing", SqlDbType =SqlDbType.NVarChar, Value= _fac.IsdDialing },
                new SqlParameter() {ParameterName = "@Lync", SqlDbType =SqlDbType.NVarChar, Value= _fac.Lync },
                new SqlParameter() {ParameterName = "@PstnAudioConference", SqlDbType =SqlDbType.NVarChar, Value= _fac.PstnAudioConference },
                new SqlParameter() {ParameterName = "@SharepointAccess", SqlDbType =SqlDbType.NVarChar, Value= _fac.SharepointAccess },
                new SqlParameter() {ParameterName = "@Vpn", SqlDbType =SqlDbType.NVarChar, Value= _fac.Vpn },
                new SqlParameter() {ParameterName = "@InternetAccessChange", SqlDbType =SqlDbType.NVarChar, Value= _fac.InternetAccessChange },
                new SqlParameter() {ParameterName = "@Comment", SqlDbType =SqlDbType.NVarChar, Value= _fac.Comments },
                new SqlParameter() {ParameterName = "@IsPermanent", SqlDbType =SqlDbType.Bit, Value= _fac.IsPermanent },
                new SqlParameter() {ParameterName = "@EndDate", SqlDbType =SqlDbType.Date, Value= _fac.EndDate },
                new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.NVarChar, Value= _fac.ActionBy },
            };

            _fac.Id = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_FIF_RequestInfo", lstven);
        }

        public DataTable GetVPNReport(DateTime startDate, DateTime endDate)
        {
            DataTable dt = new DataTable();
            List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter { ParameterName="@FromDate", SqlDbType=SqlDbType.Date, Value= startDate },
                    new SqlParameter { ParameterName="@ToDate", SqlDbType=SqlDbType.Date, Value= endDate }
                };
            dt = SezConn.ExecuteReader("Usp_GetVPN_FIFReport", param);
            return dt;
        }
        public DataTable GetFIDetails_ExportToExcel(string EmailId, string RaisedType, string RequestId)
        {
            DataTable dt = new DataTable();
            List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter { ParameterName="@EmailId", SqlDbType=SqlDbType.VarChar, Value= EmailId },
                    new SqlParameter { ParameterName="@RaisedType", SqlDbType=SqlDbType.VarChar, Value= RaisedType },
                    new SqlParameter { ParameterName="@RequestId", SqlDbType=SqlDbType.VarChar, Value= RequestId },
                    
                };
            dt = SezConn.ExecuteReader("GETFIFIndenterDetails", param);
            return dt;
        }
    }
}