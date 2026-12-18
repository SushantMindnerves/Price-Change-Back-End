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
    public class SalaryReimbursementDAL_Staging
    {
        DBConnection SezConn = null;
        ErrorLog _log = null;

        public SalaryReimbursementDAL_Staging()
        {
            SezConn = new DBConnection();
            _log = new Models.ErrorLog();
            _log.ProcessId = Convert.ToInt32(ClsEnum.Process.Salary_Reimbursement);
        }

        public ReimbursementClaim GetRequestInfo(long RequestId)
        {
            ReimbursementClaim _reimburseClaim = new ReimbursementClaim();
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= RequestId}
                };
                DataSet ds = SezConn.ExecuteReaderds("Usp_Get_SalaryReimbursement", param);

                _reimburseClaim.CommonBills = (from c in ds.Tables[0].AsEnumerable()
                                               select new OtherReimburse()
                                               {
                                                   ReimbuseId = c.Field<long>("ReimbuseId"),
                                                   EmpNo = c.Field<long>("EmpNo"),
                                                   ReimburseType = c.Field<string>("ReimburseType"),
                                                   BillNumber = c.Field<string>("BillNo"),
                                                   BillDate = c.Field<DateTime>("BillDate"),
                                                   BillAmount = c.Field<decimal>("BillAmount"),
                                                   VendorName = c.Field<string>("VendorName"),
                                                   SubType = c.Field<string>("SubType"),
                                                   TelephoneNo = c.Field<string>("TelephoneNo"),
                                                   VehicleNo = c.Field<string>("VehicleNo"),
                                                   ApprovedAmount = c.Field<decimal?>("ApprovedAmount"),
                                                   Remarks = c.Field<string>("Remarks"),
                                                   CreatedBy = c.Field<string>("CreatedBy"),
                                                   ModifiedBy = c.Field<string>("ModifiedBy")
                                               }).ToList<OtherReimburse>();
                _reimburseClaim.TravelReimburse = (from c in ds.Tables[1].AsEnumerable()
                                                   select new TravelBill()
                                                   {
                                                       ReimbuseId = c.Field<long>("Id"),
                                                       EmpNo = c.Field<long>("EmpNo"),
                                                       PlaceFrom = c.Field<string>("PlaceFrom"),
                                                       PlaceTo = c.Field<string>("PlaceTo"),
                                                       FromDate = c.Field<DateTime>("StartDate"),
                                                       ToDate = c.Field<DateTime>("EndDate"),
                                                       TravelClass = c.Field<string>("TravelMode"),
                                                       TravelMode = c.Field<string>("TravelClass"),
                                                       BillAmount = c.Field<decimal>("BillAmount"),
                                                       DocDetails = c.Field<string>("DocDetails"),
                                                       ApprovedAmount = c.Field<decimal?>("ApprovedAmount"),
                                                       Remarks = c.Field<string>("Remarks")
                                                   }).ToList<TravelBill>();
                _reimburseClaim.TravelMemberDetails = (from c in ds.Tables[2].AsEnumerable()
                                                       select new FamilyInfo()
                                                       {
                                                           MemberId = c.Field<long>("MemberId"),
                                                           MemberName = c.Field<string>("Name"),
                                                           Relation = c.Field<string>("Relation"),
                                                           Gender = c.Field<string>("Gender"),
                                                           Age = c.Field<int?>("Age"),
                                                           isSelected = true,
                                                           IsApproved = c.Field<bool>("IsApproved"),
                                                           Remark = c.Field<string>("Remark")
                                                       }).ToList<FamilyInfo>();
                _reimburseClaim.OtherLTA = (from c in ds.Tables[3].AsEnumerable()
                                                   select new OthThanTravelBill()
                                                   {
                                                       ReimbuseId = c.Field<long>("Id"),
                                                       EmpNo = c.Field<long>("EmpNo"),
                                                       InvoiceNo = c.Field<string>("InvoiceNo"),
                                                       InvoiceDate = c.Field<DateTime>("InvoiceDate"),
                                                       VendorName = c.Field<string>("VendorName"),
                                                       BaseAmount = c.Field<decimal>("BaseAmount"),
                                                       GstAmount = c.Field<decimal>("GstAmount"),
                                                       GstPercentage = c.Field<decimal>("GstPercentage"),
                                                       PaymentMode = c.Field<string>("PaymentMode"),
                                                       BillAmount = c.Field<decimal>("BillAmount"),
                                                       IsApproved = c.Field<bool>("IsApproved"),
                                                       Remark = c.Field<string>("Remark")
                                                   }).ToList<OthThanTravelBill>();
                var Rdt = GetRequestedInfo(RequestId);
                if (Rdt.Rows.Count > 0)
                {
                    _reimburseClaim.CurrentUser = Rdt.Rows[0]["Currentuser"].ToString();
                    _reimburseClaim.NextApproval = Rdt.Rows[0]["NextUser"].ToString();
                    _reimburseClaim.PrevApproval = Rdt.Rows[0]["PreviousUser"].ToString();
                    _reimburseClaim.InitiatorUser = Rdt.Rows[0]["CreatedBy"].ToString();
                    _reimburseClaim.CreatedOn = string.IsNullOrEmpty(Rdt.Rows[0]["CreatedOn"].ToString()) ? (DateTime?)null : Convert.ToDateTime(Rdt.Rows[0]["CreatedOn"].ToString());
                    _reimburseClaim.ModifiedOn = string.IsNullOrEmpty(Rdt.Rows[0]["ModifiedOn"].ToString()) ? (DateTime?)null : Convert.ToDateTime(Rdt.Rows[0]["ModifiedOn"].ToString());
                }
            }
            catch (Exception ex)
            {
                _log.RequestId = _reimburseClaim.RequestId;
                _log.FuntName = "GetRequestInfo";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                _log.OccureBy = _reimburseClaim.CurrentUser;
                SezConn.AddErrorLog(_log);
                throw;
            }
            return _reimburseClaim;
        }

        public ClsResponse CreateClaim(ReimbursementClaim _reimbursement)
        {
            ClsResponse objRes = new ClsResponse();
            SqlConnection conn = SezConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _reimbursement.RequestId },
                    new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.Int, Value= ClsEnum.Process.Salary_Reimbursement },
                    new SqlParameter() {ParameterName = "@Status", SqlDbType = SqlDbType.Int , Value= ClsEnum.Status.Pending_for_approval },
                    new SqlParameter() {ParameterName = "@CurrentUser", SqlDbType =SqlDbType.NVarChar, Value = _reimbursement.CurrentUser },
                    new SqlParameter() {ParameterName = "@NextUser", SqlDbType = SqlDbType.NVarChar, Value = DBNull.Value },
                    new SqlParameter() {ParameterName= "@CurrUserName", SqlDbType= SqlDbType.NVarChar, Value = _reimbursement.UserInfo.EMPNAME },
                    new SqlParameter() {ParameterName= "@CurrUserEmail", SqlDbType= SqlDbType.NVarChar, Value = _reimbursement.UserInfo.EMAILID },
                    new SqlParameter() {ParameterName= "@CurrUserEmpCode", SqlDbType= SqlDbType.NVarChar, Value = _reimbursement.UserInfo.EMPLOYEENUMBER },
                    new SqlParameter() {ParameterName= "@Remarks", SqlDbType= SqlDbType.NVarChar, Value = DBNull.Value },
                };
                _reimbursement.RequestId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_ManageRequest", param);

                if (_reimbursement.CommonBills.Count > 0)
                {
                    foreach (var rem in _reimbursement.CommonBills)
                    {
                        List<SqlParameter> remparam = new List<SqlParameter>() {
                            new SqlParameter() {ParameterName = "@ReimbuseId", SqlDbType =SqlDbType.BigInt, Value= rem.ReimbuseId },
                            new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= _reimbursement.RequestId },
                            new SqlParameter() {ParameterName = "@EmpNo", SqlDbType =SqlDbType.BigInt, Value= rem.EmpNo },
                            new SqlParameter() {ParameterName = "@CompanyCode", SqlDbType = SqlDbType.NVarChar, Value= rem.CompanyCode },
                            new SqlParameter() {ParameterName = "@ReimburseType", SqlDbType =SqlDbType.NVarChar, Value= rem.ReimburseType },
                            new SqlParameter() {ParameterName = "@BillNo", SqlDbType =SqlDbType.NVarChar, Value= rem.BillNumber },
                            new SqlParameter() {ParameterName = "@BillDate", SqlDbType =SqlDbType.DateTime, Value= rem.BillDate },
                            new SqlParameter() {ParameterName = "@BillAmount", SqlDbType =SqlDbType.Decimal, Value= rem.BillAmount },
                            new SqlParameter() {ParameterName = "@ApprovedAmount", SqlDbType =SqlDbType.Decimal, Value= rem.ApprovedAmount },
                            new SqlParameter() {ParameterName = "@VendorName", SqlDbType =SqlDbType.NVarChar, Value= rem.VendorName },
                            new SqlParameter() {ParameterName = "@SubType", SqlDbType =SqlDbType.NVarChar, Value= rem.SubType },
                            new SqlParameter() {ParameterName = "@TelephoneNo", SqlDbType =SqlDbType.NVarChar, Value= rem.TelephoneNo },
                            new SqlParameter() {ParameterName = "@VehicleNo", SqlDbType =SqlDbType.NVarChar, Value= rem.VehicleNo },
                            new SqlParameter() {ParameterName = "@DecAmount", SqlDbType = SqlDbType.Decimal, Value= rem.DecAmount },
                            new SqlParameter() {ParameterName = "@Remarks", SqlDbType = SqlDbType.NVarChar, Value= rem.Remarks },
                            new SqlParameter() {ParameterName = "@CreatedBy", SqlDbType =SqlDbType.NVarChar, Value= _reimbursement.CurrentUser },
                            new SqlParameter() {ParameterName = "@ModifiedBy", SqlDbType =SqlDbType.NVarChar, Value= _reimbursement.CurrentUser }
                        };

                        rem.ReimbuseId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_SR_OtherReimbursement", remparam);
                    }
                }

                if (_reimbursement.TravelReimburse.Count > 0 || _reimbursement.OtherLTA.Count>0)
                {
                    if (_reimbursement.TravelReimburse.Count > 0)
                    {
                        foreach (var rem in _reimbursement.TravelReimburse)
                        {
                             List<SqlParameter> remparam = new List<SqlParameter>() {
                                new SqlParameter() {ParameterName = "@ReimbuseId", SqlDbType =SqlDbType.BigInt, Value= rem.ReimbuseId },
                                new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= _reimbursement.RequestId },
                                new SqlParameter() {ParameterName = "@EmpNo", SqlDbType =SqlDbType.BigInt, Value= rem.EmpNo },
                                new SqlParameter() {ParameterName = "@CompanyCode", SqlDbType = SqlDbType.NVarChar, Value= rem.CompanyCode },
                                new SqlParameter() {ParameterName = "@PlaceFrom", SqlDbType =SqlDbType.NVarChar, Value= rem.PlaceFrom },
                                new SqlParameter() {ParameterName = "@PlaceTo", SqlDbType =SqlDbType.NVarChar, Value= rem.PlaceTo },
                                new SqlParameter() {ParameterName = "@StartDate", SqlDbType =SqlDbType.Date, Value= rem.FromDate },
                                new SqlParameter() {ParameterName = "@EndDate", SqlDbType =SqlDbType.Date, Value= rem.ToDate },
                                new SqlParameter() {ParameterName = "@TravelMode", SqlDbType =SqlDbType.NVarChar, Value= rem.TravelMode },
                                new SqlParameter() {ParameterName = "@TravelClass", SqlDbType =SqlDbType.NVarChar, Value= rem.TravelClass },
                                new SqlParameter() {ParameterName = "@DocDetails", SqlDbType =SqlDbType.NVarChar, Value= rem.DocDetails },
                                new SqlParameter() {ParameterName = "@BillAmount", SqlDbType =SqlDbType.Decimal, Value= rem.BillAmount },
                                new SqlParameter() {ParameterName = "@ApprovedAmount", SqlDbType = SqlDbType.Decimal, Value= DBNull.Value },
                                new SqlParameter() {ParameterName = "@DecAmount", SqlDbType =SqlDbType.Decimal, Value= rem.DecAmount },
                                new SqlParameter() {ParameterName = "@Remarks", SqlDbType = SqlDbType.NVarChar, Value= rem.Remarks },
                                new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.NVarChar, Value= _reimbursement.CurrentUser }
                            };

                            rem.ReimbuseId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_SR_LTAReimbursement", remparam);
                        }
                    }else
                    {
                        foreach (var rem in _reimbursement.OtherLTA)
                        {
                            List<SqlParameter> remparam = new List<SqlParameter>() {
                                new SqlParameter() {ParameterName = "@ReimbuseId", SqlDbType =SqlDbType.BigInt, Value= rem.ReimbuseId },
                                new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= _reimbursement.RequestId },
                                new SqlParameter() {ParameterName = "@EmpCode", SqlDbType =SqlDbType.BigInt, Value= rem.EmpNo },
                                new SqlParameter() {ParameterName = "@InvoiceNo", SqlDbType =SqlDbType.NVarChar, Value= rem.InvoiceNo},
                                new SqlParameter() {ParameterName = "@InvoiceDate", SqlDbType =SqlDbType.Date, Value= rem.InvoiceDate },
                                new SqlParameter() {ParameterName = "@VendorName", SqlDbType =SqlDbType.NVarChar, Value= rem.VendorName },
                                new SqlParameter() {ParameterName = "@BaseAmount", SqlDbType =SqlDbType.Decimal, Value= rem.BaseAmount },
                                new SqlParameter() {ParameterName = "@GstAmount", SqlDbType =SqlDbType.Decimal, Value= rem.GstAmount },
                                new SqlParameter() {ParameterName = "@GstPercentage", SqlDbType =SqlDbType.Decimal, Value= rem.GstPercentage },
                                new SqlParameter() {ParameterName = "@PaymentMode", SqlDbType =SqlDbType.NVarChar, Value= rem.PaymentMode },
                                new SqlParameter() {ParameterName = "@BillAmount", SqlDbType =SqlDbType.Decimal, Value= rem.BillAmount },
                                new SqlParameter() {ParameterName = "@IsApproved", SqlDbType =SqlDbType.Bit, Value= rem.IsApproved },
                                new SqlParameter() {ParameterName = "@Remark", SqlDbType = SqlDbType.NVarChar, Value= rem.Remark },
                                new SqlParameter() {ParameterName = "@DecAmount", SqlDbType = SqlDbType.Decimal, Value= rem.DecAmount },
                                new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.NVarChar, Value= _reimbursement.CurrentUser }
                            };

                            rem.ReimbuseId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_SR_OtherLTAReimburse", remparam);
                        }
                    }


                    if (_reimbursement.TravelMemberDetails.Count > 0)
                    {
                        foreach (var rem in _reimbursement.TravelMemberDetails)
                        {
                            List<SqlParameter> remparam = new List<SqlParameter>() {
                                new SqlParameter() {ParameterName = "@MemberId", SqlDbType =SqlDbType.BigInt, Value= rem.MemberId },
                                new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= _reimbursement.RequestId },
                                new SqlParameter() {ParameterName = "@MemberName", SqlDbType =SqlDbType.NVarChar, Value= rem.MemberName },
                                new SqlParameter() {ParameterName = "@Age", SqlDbType =SqlDbType.Int, Value= rem.Age },
                                new SqlParameter() {ParameterName = "@Relation", SqlDbType =SqlDbType.NVarChar, Value= rem.Relation },
                                new SqlParameter() {ParameterName = "@Gender", SqlDbType =SqlDbType.NVarChar, Value= rem.Gender },
                                new SqlParameter() {ParameterName = "@IsApprove", SqlDbType =SqlDbType.Bit, Value= rem.IsApproved },
                                new SqlParameter() {ParameterName = "@Remark", SqlDbType =SqlDbType.NVarChar, Value= rem.Remark },
                                new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.NVarChar, Value= _reimbursement.CurrentUser }
                            };

                            rem.MemberId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_SR_TravelMembers", remparam);
                        }
                    }
                }
                sqlTrans.Commit();
                if (_reimbursement.RequestId > 0)
                {
                    MailConfig objMail = new MailConfig();
                    objMail.SendMailForSalaryRemInit(_reimbursement);
                }
                objRes.RequestId = _reimbursement.RequestId;
                objRes.IsSuccess = "success";
            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                _log.RequestId = _reimbursement.RequestId;
                _log.FuntName = "CreateClaim";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                _log.OccureBy = _reimbursement.CurrentUser;
                SezConn.AddErrorLog(_log);
                objRes.IsSuccess = "Error";
                objRes.sMessage = ex.Message.ToString();
            }
            finally
            {
                conn.Close();
            }
            return objRes;
        }

        public long ApprovedClaim(ReimbursementClaim _reimbursement)
        {
            SqlConnection conn = SezConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();
            try
            {
                int Status = 5;
                if(_reimbursement.CommonBills.Count > 0)
                {
                    if (_reimbursement.CommonBills.Where(x => x.ApprovedAmount == 0).Count() == _reimbursement.CommonBills.Count)
                        Status = 4;
                }
                else if(_reimbursement.TravelReimburse.Count > 0)
                {
                    if (_reimbursement.TravelReimburse.Count == _reimbursement.TravelReimburse.Where(x => x.ApprovedAmount == 0).Count())
                        Status = 4;
                }
                else if (_reimbursement.OtherLTA.Count > 0)
                {
                    if (_reimbursement.OtherLTA.Count == _reimbursement.OtherLTA.Where(x => x.IsApproved == false).Count())
                        Status = 4;
                }
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _reimbursement.RequestId },
                    new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.Int, Value = ClsEnum.Process.Salary_Reimbursement },
                    new SqlParameter() {ParameterName = "@Status", SqlDbType = SqlDbType.Int , Value= Status },
                    new SqlParameter() {ParameterName = "@CurrentUser", SqlDbType =SqlDbType.NVarChar, Value = _reimbursement.CurrentUser },
                    new SqlParameter() {ParameterName = "@NextUser", SqlDbType = SqlDbType.NVarChar, Value = DBNull.Value },
                    new SqlParameter() {ParameterName= "@CurrUserName", SqlDbType= SqlDbType.NVarChar, Value = _reimbursement.UserInfo.EMPNAME },
                    new SqlParameter() {ParameterName= "@CurrUserEmail", SqlDbType= SqlDbType.NVarChar, Value = _reimbursement.UserInfo.EMAILID },
                    new SqlParameter() {ParameterName= "@CurrUserEmpCode", SqlDbType= SqlDbType.NVarChar, Value = _reimbursement.UserInfo.EMPLOYEENUMBER },
                    new SqlParameter() {ParameterName= "@Remarks", SqlDbType= SqlDbType.NVarChar, Value = DBNull.Value },
                };
                _reimbursement.RequestId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_ManageRequest", param);

                if (_reimbursement.CommonBills.Count > 0)
                {
                    foreach (var rem in _reimbursement.CommonBills)
                    {
                        List<SqlParameter> remparam = new List<SqlParameter>() {
                            new SqlParameter() {ParameterName = "@ReimbuseId", SqlDbType =SqlDbType.BigInt, Value= rem.ReimbuseId },
                            new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= _reimbursement.RequestId },
                            new SqlParameter() {ParameterName = "@EmpNo", SqlDbType = SqlDbType.BigInt, Value= rem.EmpNo },
                            new SqlParameter() {ParameterName = "@CompanyCode", SqlDbType = SqlDbType.NVarChar, Value= rem.CompanyCode },
                            new SqlParameter() {ParameterName = "@ReimburseType", SqlDbType =SqlDbType.NVarChar, Value= rem.ReimburseType },
                            new SqlParameter() {ParameterName = "@BillNo", SqlDbType =SqlDbType.NVarChar, Value= rem.BillNumber },
                            new SqlParameter() {ParameterName = "@BillDate", SqlDbType =SqlDbType.DateTime, Value= rem.BillDate },
                            new SqlParameter() {ParameterName = "@BillAmount", SqlDbType =SqlDbType.Decimal, Value= rem.BillAmount },
                            new SqlParameter() {ParameterName = "@ApprovedAmount", SqlDbType =SqlDbType.Decimal, Value= rem.ApprovedAmount },
                            new SqlParameter() {ParameterName = "@VendorName", SqlDbType =SqlDbType.NVarChar, Value= rem.VendorName },
                            new SqlParameter() {ParameterName = "@SubType", SqlDbType =SqlDbType.NVarChar, Value= rem.SubType },
                            new SqlParameter() {ParameterName = "@TelephoneNo", SqlDbType =SqlDbType.NVarChar, Value= rem.TelephoneNo },
                            new SqlParameter() {ParameterName = "@VehicleNo", SqlDbType =SqlDbType.NVarChar, Value= rem.VehicleNo },
                            new SqlParameter() {ParameterName = "@Remarks", SqlDbType = SqlDbType.NVarChar, Value= rem.Remarks },
                            new SqlParameter() {ParameterName = "@CreatedBy", SqlDbType =SqlDbType.NVarChar, Value= _reimbursement.CurrentUser },
                            new SqlParameter() {ParameterName = "@ModifiedBy", SqlDbType =SqlDbType.NVarChar, Value= _reimbursement.CurrentUser }
                        };

                        rem.ReimbuseId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_SR_OtherReimbursement", remparam);
                    }
                }

                if (_reimbursement.TravelReimburse.Count > 0)
                {
                    foreach (var rem in _reimbursement.TravelReimburse)
                    {
                        List<SqlParameter> remparam = new List<SqlParameter>() {
                            new SqlParameter() {ParameterName = "@ReimbuseId", SqlDbType =SqlDbType.BigInt, Value= rem.ReimbuseId },
                            new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= _reimbursement.RequestId },
                            new SqlParameter() {ParameterName = "@EmpNo", SqlDbType =SqlDbType.BigInt, Value= rem.EmpNo },
                            new SqlParameter() {ParameterName = "@CompanyCode", SqlDbType = SqlDbType.NVarChar, Value= rem.CompanyCode },
                            new SqlParameter() {ParameterName = "@PlaceFrom", SqlDbType =SqlDbType.NVarChar, Value= rem.PlaceFrom },
                            new SqlParameter() {ParameterName = "@PlaceTo", SqlDbType =SqlDbType.NVarChar, Value= rem.PlaceTo },
                            new SqlParameter() {ParameterName = "@StartDate", SqlDbType =SqlDbType.Date, Value= rem.FromDate },
                            new SqlParameter() {ParameterName = "@EndDate", SqlDbType =SqlDbType.Date, Value= rem.ToDate },
                            new SqlParameter() {ParameterName = "@TravelMode", SqlDbType =SqlDbType.NVarChar, Value= rem.TravelMode },
                            new SqlParameter() {ParameterName = "@TravelClass", SqlDbType =SqlDbType.NVarChar, Value= rem.TravelClass },
                            new SqlParameter() {ParameterName = "@DocDetails", SqlDbType =SqlDbType.NVarChar, Value= rem.DocDetails },
                            new SqlParameter() {ParameterName = "@BillAmount", SqlDbType =SqlDbType.Decimal, Value= rem.BillAmount },
                            new SqlParameter() {ParameterName = "@ApprovedAmount", SqlDbType = SqlDbType.Decimal, Value= rem.ApprovedAmount },
                            new SqlParameter() {ParameterName = "@DecAmount", SqlDbType =SqlDbType.Decimal, Value= rem.DecAmount },
                            new SqlParameter() {ParameterName = "@Remarks", SqlDbType = SqlDbType.NVarChar, Value= rem.Remarks },
                            new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.NVarChar, Value= _reimbursement.CurrentUser }
                        };

                        rem.ReimbuseId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_SR_LTAReimbursement", remparam);
                    }
                }

                if (_reimbursement.OtherLTA.Count > 0)
                {
                    foreach (var rem in _reimbursement.OtherLTA)
                    {
                        List<SqlParameter> remparam = new List<SqlParameter>() {
                                new SqlParameter() {ParameterName = "@ReimbuseId", SqlDbType =SqlDbType.BigInt, Value= rem.ReimbuseId },
                                new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= _reimbursement.RequestId },
                                new SqlParameter() {ParameterName = "@EmpCode", SqlDbType =SqlDbType.BigInt, Value= rem.EmpNo },
                                new SqlParameter() {ParameterName = "@InvoiceNo", SqlDbType =SqlDbType.NVarChar, Value= rem.InvoiceNo},
                                new SqlParameter() {ParameterName = "@InvoiceDate", SqlDbType =SqlDbType.Date, Value= rem.InvoiceDate },
                                new SqlParameter() {ParameterName = "@VendorName", SqlDbType =SqlDbType.NVarChar, Value= rem.VendorName },
                                new SqlParameter() {ParameterName = "@BaseAmount", SqlDbType =SqlDbType.Decimal, Value= rem.BaseAmount },
                                new SqlParameter() {ParameterName = "@GstAmount", SqlDbType =SqlDbType.Decimal, Value= rem.GstAmount },
                                new SqlParameter() {ParameterName = "@GstPercentage", SqlDbType =SqlDbType.Decimal, Value= rem.GstPercentage },
                                new SqlParameter() {ParameterName = "@PaymentMode", SqlDbType =SqlDbType.NVarChar, Value= rem.PaymentMode },
                                new SqlParameter() {ParameterName = "@BillAmount", SqlDbType =SqlDbType.Decimal, Value= rem.BillAmount },
                                new SqlParameter() {ParameterName = "@IsApproved", SqlDbType =SqlDbType.Bit, Value= rem.IsApproved },
                                new SqlParameter() {ParameterName = "@DecAmount", SqlDbType = SqlDbType.Decimal, Value= rem.DecAmount },
                                new SqlParameter() {ParameterName = "@Remark", SqlDbType = SqlDbType.NVarChar, Value= rem.Remark },
                                new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.NVarChar, Value= _reimbursement.CurrentUser }
                            };

                        rem.ReimbuseId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_SR_OtherLTAReimburse", remparam);
                    }

                    if (_reimbursement.TravelMemberDetails.Count > 0)
                    {
                        foreach (var rem in _reimbursement.TravelMemberDetails)
                        {
                            List<SqlParameter> remparam = new List<SqlParameter>() {
                                new SqlParameter() {ParameterName = "@MemberId", SqlDbType =SqlDbType.BigInt, Value= rem.MemberId },
                                new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= _reimbursement.RequestId },
                                new SqlParameter() {ParameterName = "@MemberName", SqlDbType =SqlDbType.NVarChar, Value= rem.MemberName },
                                new SqlParameter() {ParameterName = "@Age", SqlDbType =SqlDbType.Int, Value= rem.Age },
                                new SqlParameter() {ParameterName = "@Relation", SqlDbType =SqlDbType.NVarChar, Value= rem.Relation },
                                new SqlParameter() {ParameterName = "@Gender", SqlDbType =SqlDbType.NVarChar, Value= rem.Gender },
                                new SqlParameter() {ParameterName = "@IsApprove", SqlDbType =SqlDbType.Bit, Value= rem.IsApproved },
                                new SqlParameter() {ParameterName = "@Remark", SqlDbType =SqlDbType.NVarChar, Value= rem.Remark },
                                new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.NVarChar, Value= _reimbursement.CurrentUser }
                            };

                            rem.MemberId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_SR_TravelMembers", remparam);
                        }
                    }
                }
                sqlTrans.Commit();
                MailConfig objMail = new MailConfig();
                objMail.SendMailForSalaryRemInit(_reimbursement, true);
                if(Status==5)
                    PostJsonToStatging(_reimbursement.RequestId);
            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                _log.RequestId = _reimbursement.RequestId;
                _log.FuntName = "ApprovedClaim";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                _log.OccureBy = _reimbursement.CurrentUser;
                SezConn.AddErrorLog(_log);
            }
            finally
            {
                conn.Close();
            }
            return _reimbursement.RequestId;
        }

        public bool IsTelBillPresentForMonth(DateTime BillDate, long Empcode, string SubType)
        {
            int res = 0;
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@BillDate", SqlDbType = SqlDbType.Date, Value= BillDate},
                    new SqlParameter() {ParameterName = "@EmpNo", SqlDbType = SqlDbType.BigInt, Value= Empcode},
                    new SqlParameter() {ParameterName = "@SubType", SqlDbType = SqlDbType.NVarChar, Value= SubType}
                };
                DataTable dt = SezConn.ExecuteReader("Usp_check_IsTelphoneEntryPresent", param);
                if (dt.Rows.Count > 0)
                {
                    res = Convert.ToInt32(dt.Rows[0][0]);
                }
            }catch(Exception ex)
            {
                _log.FuntName = "GetRequestInfo";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                _log.OccureBy =  Empcode.ToString();
                SezConn.AddErrorLog(_log);
            }
            if (res > 0)
                return true;
            else
                return false;
        }

        public DataTable GetReport(SRFilters filter)
        {
            DataTable dt = new DataTable();
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= filter.RequestId },
                    new SqlParameter() {ParameterName = "@AppliedFrom", SqlDbType = SqlDbType.Date, Value= filter.AppliedFrom },
                    new SqlParameter() {ParameterName = "@AppliedTill", SqlDbType = SqlDbType.Date, Value= filter.AppliedTill },
                    new SqlParameter() {ParameterName = "@Empcode", SqlDbType = SqlDbType.BigInt, Value= filter.EmpCode },
                    new SqlParameter() {ParameterName = "@AcceptedFrom", SqlDbType = SqlDbType.Date, Value= filter.AcceptedFrom },
                    new SqlParameter() {ParameterName = "@AcceptedTill", SqlDbType = SqlDbType.Date, Value= filter.AcceptedTill },
                    new SqlParameter() {ParameterName = "@CompanyCode", SqlDbType = SqlDbType.NVarChar, Value= filter.CompanyCode }
                };
                dt = SezConn.ExecuteReader("Usp_Get_SR_Report", param);
            }catch(Exception ex)
            {
                _log.FuntName = "GetReport";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0,250): ex.StackTrace);
                _log.OccureBy = filter.EmpCode.ToString();
                SezConn.AddErrorLog(_log);
            }
            return dt;
        }

        public bool IsPortalActive()
        {
            SqlConnection conn = SezConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = null;
            List<SqlParameter> param = null;
            var res = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_Get_SR_PortalStatus", param);
            conn.Close();
            return Convert.ToBoolean(res);
        }

        public bool ChangePortalStatus(bool IsActive)
        {
            SqlConnection conn = SezConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = null;
            List<SqlParameter> param = new List<SqlParameter>() {
                new SqlParameter() { ParameterName = "@isActive", SqlDbType =SqlDbType.Bit, Value= IsActive }
            };
            var res = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_Upd_SR_PortalStatus", param);
            conn.Close();
            return Convert.ToBoolean(res);
        }

        #region Private Functions
        private DataTable GetRequestedInfo(long RequestId)
        {
            List<SqlParameter> param = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= RequestId}
            };
            return SezConn.ExecuteReader("Usp_Get_RequestInfo", param);
        }

        private void PostJsonToStatging(long RequestId)
        {
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= RequestId}
                };
                DataTable dt = SezConn.ExecuteReader("Usp_Get_SR_JSONFORPOSTING", param);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    var res = SAPHRConnection.PostOnStating(dr["JSONDetails"].ToString(), dr["ProcessTemplateId"].ToString(), dr["ProcessInstanceId"].ToString());
                    if (res <= 0)
                    {
                        MailConfig objmail = new MailConfig();
                        objmail.SendMail("Savvion Migration - SR posting", "<!Doctype><html><head></head><body><span style='font - family: calibri(Body); font - size: 11pt;'>Error during posting Json on statging server.</span></body></html>", ConfigurationManager.AppSettings["ErrorMailTo"].ToString(), null);
                    }
                }
            }catch(Exception ex)
            {
                _log.RequestId = RequestId;
                _log.FuntName = "PostJsonToStatging";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                SezConn.AddErrorLog(_log);
            }
        }
        #endregion

    }
}