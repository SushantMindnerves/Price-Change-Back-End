using Org.BouncyCastle.Asn1.Ocsp;
using SEZWebAPI.DAL;
using SEZWebAPI.Models.MBDModels;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Web;

namespace SEZWebAPI.Models
{
    public class MailConfig
    {
        DBConnection dbConn;

        public MailConfig()
        {
            dbConn = new DBConnection();
        }

        #region Salary Reimbursement mails
        public void SendMailForSalaryRemInit(ReimbursementClaim RemClaim, bool IsApprover = false)
        {
            string MailTo = string.Empty;
            string MailCC = string.Empty;
            string EmpName = RemClaim.UserInfo.EMPNAME + '(' + RemClaim.UserInfo.EMPLOYEENUMBER + ')';
            byte[] attachbytes = null;
            string ReqAmt = string.Empty;
            var tel = RemClaim.CommonBills.Where(x => x.ReimburseType == "T").ToList();
            var fuel = RemClaim.CommonBills.Where(x => x.ReimburseType == "A").ToList();
            var dvr = RemClaim.CommonBills.Where(x => x.ReimburseType == "B").ToList();
            var RejectedTFDBills = RemClaim.CommonBills.Where(x => x.BillAmount != x.ApprovedAmount).ToList();
            var RejectedLTABills = RemClaim.TravelReimburse.Where(x => x.BillAmount != x.ApprovedAmount).ToList();
            var RejectedOtherLTABills = RemClaim.OtherLTA.Where(x => x.IsApproved == false).ToList();
            var RejectedFamilyMembers = RemClaim.TravelMemberDetails.Where(x => x.IsApproved == false).ToList();
            if (!IsApprover)
            {
                GeneratePDF objpdf = new GeneratePDF();
                attachbytes = objpdf.SalaryReimbursement(RemClaim);
                if (RemClaim.OtherLTA.Count > 0)
                {
                    decimal lessAmt;
                    if ((RemClaim.TravelMemberDetails.Count * 36000) > RemClaim.OtherLTA.Sum(x => x.BillAmount))
                    {
                        lessAmt = RemClaim.OtherLTA.Sum(x => x.BillAmount);
                    }
                    else
                    {
                        lessAmt = (RemClaim.TravelMemberDetails.Count * 36000);
                    }
                    ReqAmt += "<table width='100%' border='1' cellspacing='0' cellpadding='0'><tbody><tr align='center' style='background-color:#EEEEEE;'><td><b>Reimbursement Type</b></td><td><b>Requested Amount Rs. (As per Family Members)</b></td><td><b>Requested Amount Rs. (As Per Bills Submitted)</b></td><td><b>Eligible Amount Rs. (Whichever is Lower)</b></td></tr>";
                    ReqAmt += "<tr><td> LTA - Other than travelling </td><td> " + (RemClaim.TravelMemberDetails.Count * 36000) + "</td><td> " + RemClaim.OtherLTA.Sum(x => x.BillAmount).ToString() + "</td><td> " + lessAmt.ToString() + "</td></tr>";
                    ReqAmt += "<tr><td><b>Total</b></td><td><b>" + (RemClaim.TravelMemberDetails.Count * 36000).ToString() + "</b></td><td> " + RemClaim.OtherLTA.Sum(x => x.BillAmount).ToString() + "</td><td> " + lessAmt.ToString() + "</td></tr></tbody></table>";
                }
                else
                {
                    ReqAmt += "<table width='60%' border='1' cellspacing='0' cellpadding='0'><tbody><tr align='center' style='background-color:#EEEEEE;'><td><b>Reimbursement Type</b></td><td><b>Requested Amount Rs.</b></td></tr>";
                    if (tel.Count > 0)
                        ReqAmt += "<tr><td> Telephone </td><td>" + tel.Sum(x => x.BillAmount).ToString() + "</td></tr>";
                    if (fuel.Count > 0)
                        ReqAmt += "<tr><td> Fuel </td><td> " + fuel.Sum(x => x.BillAmount).ToString() + "</td></tr>";
                    if (dvr.Count > 0)
                        ReqAmt += "<tr><td> Driver </td><td> " + dvr.Sum(x => x.BillAmount).ToString() + "</td></tr>";
                    if (RemClaim.TravelReimburse.Count > 0)
                        ReqAmt += "<tr><td> LTA </td><td> " + RemClaim.TravelReimburse.Sum(x => x.BillAmount).ToString() + "</td></tr>";
                    ReqAmt += "<tr><td><b>Total</b></td><td><b>" + (RemClaim.CommonBills.Sum(x => Convert.ToDecimal(x.BillAmount)) + RemClaim.TravelReimburse.Sum(x => Convert.ToDecimal(x.BillAmount))).ToString() + "</b></td></tr></tbody></table>";
                }
            }
            else
            {
                if (RemClaim.OtherLTA.Count > 0)
                {
                    decimal lessAmt;
                    if ((RemClaim.TravelMemberDetails.Where(s => s.IsApproved == true).ToList().Count * 36000) > RemClaim.OtherLTA.Where(x => x.IsApproved == true).Sum(x => x.BillAmount))
                    {
                        lessAmt = RemClaim.OtherLTA.Where(x => x.IsApproved == true).Sum(x => x.BillAmount);
                    }
                    else
                    {
                        lessAmt = (RemClaim.TravelMemberDetails.Where(s => s.IsApproved == true).ToList().Count * 36000);
                    }
                    ReqAmt += "<table width='100%' border='1' cellspacing='0' cellpadding='0'><tbody><tr align='center' style='background-color:#EEEEEE;'><td><b>Reimbursement Type</b></td><td><b>Requested Amount Rs. (As per Family Members)</b></td><td><b>Requested Amount Rs. (As Per Bills Submitted)</b></td><td><b>Approved Amount in Rs.(As per Family Members)</b></td><td><b>Approved Amount in Rs.(As Per Bills Submitted)</b></td><td><b>Eligible Amount Rs. (Whichever is Lower)</b></td></tr>";
                    ReqAmt += "<tr><td> LTA - Other than travelling </td><td>" + (RemClaim.TravelMemberDetails.Count * 36000).ToString() + "</td><td> " + RemClaim.OtherLTA.Sum(x => x.BillAmount).ToString() + "</td><td> " + (RemClaim.TravelMemberDetails.Where(s => s.IsApproved == true).ToList().Count * 36000).ToString() + "</td><td> " + (RemClaim.OtherLTA.Where(x => x.IsApproved == true).Sum(x => x.BillAmount)).ToString() + "</td><td> " + lessAmt.ToString() + "</td></tr>";
                    ReqAmt += "<tr><td><b>Total</b></td><td><b>" + (RemClaim.TravelMemberDetails.Count * 36000).ToString() + "</b></td><td> " + RemClaim.OtherLTA.Sum(x => x.BillAmount).ToString() + "</td><td> " + (RemClaim.TravelMemberDetails.Where(s => s.IsApproved == true).ToList().Count * 36000).ToString() + "</td><td> " + (RemClaim.OtherLTA.Where(x => x.IsApproved == true).Sum(x => x.BillAmount)).ToString() + "</td><td> " + lessAmt.ToString() + "</td></tr></tbody></table>";
                }
                else
                {
                    ReqAmt += "<table width='60%' border='1' cellspacing='0' cellpadding='0'><tbody><tr align='center' style='background-color:#EEEEEE;'><td><b>Reimbursement Type</b></td><td><b>Requested Amount Rs.</b></td><td><b>Approved Amount in Rs.</b></td></tr>";
                    if (tel.Count > 0)
                        ReqAmt += "<tr><td> Telephone </td><td>" + tel.Sum(x => x.BillAmount).ToString() + "</td><td>" + tel.Sum(x => x.ApprovedAmount).ToString() + "</td></tr>";
                    if (fuel.Count > 0)
                        ReqAmt += "<tr><td> Fuel </td><td>" + fuel.Sum(x => x.BillAmount).ToString() + "</td><td>" + fuel.Sum(x => x.ApprovedAmount).ToString() + "</td></tr>";
                    if (dvr.Count > 0)
                        ReqAmt += "<tr><td> Driver </td><td>" + dvr.Sum(x => x.BillAmount).ToString() + "</td><td>" + dvr.Sum(x => x.ApprovedAmount).ToString() + "</td></tr>";
                    if (RemClaim.TravelReimburse.Count > 0)
                        ReqAmt += "<tr><td> LTA </td><td>" + RemClaim.TravelReimburse.Sum(x => x.BillAmount).ToString() + "</td><td>" + RemClaim.TravelReimburse.Sum(x => x.ApprovedAmount).ToString() + "</td></tr>";
                    ReqAmt += "<tr><td><b>Total</b></td><td><b>" + (RemClaim.CommonBills.Sum(x => Convert.ToDecimal(x.BillAmount)) + RemClaim.TravelReimburse.Sum(x => Convert.ToDecimal(x.BillAmount)) + RemClaim.OtherLTA.Sum(x => x.BillAmount)).ToString() + "</b></td><td><b>" + (RemClaim.CommonBills.Sum(x => Convert.ToDecimal(x.ApprovedAmount)) + RemClaim.TravelReimburse.Sum(x => Convert.ToDecimal(x.ApprovedAmount))).ToString() + "</b></td></tr></tbody></table>";
                }

                if (RejectedLTABills.Count > 0 || RejectedTFDBills.Count > 0 || RejectedOtherLTABills.Count > 0)
                {
                    ReqAmt += "<br><br>The bills which are rejected are given here below with the reason of rejection in the remarks column <br><br> <table width='100%' border='1' cellspacing='0' cellpadding='0'><tr align='center' style='background-color:#EEEEEE;'><td><b>Reimbursement Type</b></td><td><b>Bill No</b></td><td><b>Bill Amount</b></td><td><b>Approved Amount</b></td><td><b>Rejected Amount</b></td><td><b>Remarks</b></td></tr>";
                    foreach (var dr in RejectedTFDBills)
                    {
                        ReqAmt += "<tr> <td>";
                        if (dr.ReimburseType == "T")
                            ReqAmt += "Telephone";
                        else if (dr.ReimburseType == "A")
                            ReqAmt += "Fuel";
                        else if (dr.ReimburseType == "B")
                            ReqAmt += "Driver";
                        ReqAmt += "</td><td>" + dr.BillNumber + "</td><td>" + dr.BillAmount + "</td><td>" + dr.ApprovedAmount + "</td><td>" + (dr.BillAmount - dr.ApprovedAmount).ToString() + "</td><td>" + dr.Remarks + "</td></tr>";
                    }
                    foreach (var dr in RejectedLTABills)
                    {
                        ReqAmt += "<tr> <td> LTA </td> <td>" + dr.TravelClass + "</td><td>" + dr.BillAmount + "</td><td>" + dr.ApprovedAmount + "</td><td>" + (dr.BillAmount - dr.ApprovedAmount).ToString() + "</td><td>" + dr.Remarks + "</td></tr>";
                    }
                    foreach (var dr in RejectedOtherLTABills)
                    {
                        ReqAmt += "<tr> <td> LTA Other than travelling </td> <td>" + dr.InvoiceNo + "</td><td>" + dr.BillAmount + "</td><td>0</td><td>" + dr.BillAmount.ToString() + "</td><td>" + dr.Remark + "</td></tr>";
                    }
                    if (RemClaim.OtherLTA.Count == 0)
                        ReqAmt += "</table> <br><br>Reimbursement for which Bills have not been received,Kindly Submit in new request.";
                    else
                        ReqAmt += "</table>";
                }
                if (RejectedFamilyMembers.Count > 0)
                {
                    ReqAmt += "<br><br>The members which are rejected are given here below with the reason of rejection in the remarks column <br><br><table width='70%' border='1' cellspacing='0' cellpadding='0'><tr align='center' style='background-color:#EEEEEE;'><td><b>Memeber Name</b></td><td><b>Relation</b></td><td><b>Age</b></td><td><b>Remarks</b></td></tr>";
                    foreach (var item in RejectedFamilyMembers)
                    {
                        ReqAmt += "<tr><td>" + item.MemberName + "</td><td>" + item.Relation + "</td><td>" + item.Age + "</td><td>" + item.Remark + "</td></tr>";
                    }
                    ReqAmt += "</table>";
                }
            }
            List<SqlParameter> param = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType=SqlDbType.BigInt, Value= RemClaim.RequestId },
            };
            DataTable dt = dbConn.ExecuteReader("Usp_get_SR_MailTemplate", param);
            MailConfig objMail = new MailConfig();
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    string htmlbody = "";
                    string attachName = string.Empty;
                    byte[] attachstream = null;
                    if (!Convert.ToBoolean(dr["IsApprover"]))
                    {
                        if (attachbytes != null)
                        {
                            attachstream = attachbytes;
                            attachName = "ReimbursementForm-" + RemClaim.RequestId.ToString() + ".pdf";
                        }
                        htmlbody = dr["Body"].ToString();
                        htmlbody = htmlbody.Replace("#EmpName#", EmpName);
                        htmlbody = htmlbody.Replace("#RequestId#", RemClaim.RequestId.ToString());
                        htmlbody = htmlbody.Replace("#period#", DateTime.Now.ToString("MMM-yyyy"));
                        //htmlbody = htmlbody.Replace("#period#", (DateTime.Now.Day > 15 ? DateTime.Now.AddMonths(1).ToString("MMM-yyyy") : DateTime.Now.ToString("MMM-yyyy")));
                        htmlbody = htmlbody.Replace("#RequestedAmt#", ReqAmt);
                        MailTo = RemClaim.UserInfo.EMAILID.Trim();
                        if (IsApprover)
                            MailCC = dr["EMail"].ToString();
                        if (Convert.ToBoolean(ConfigurationManager.AppSettings["IsSRUatEnable"]))
                        {
                            MailTo = ConfigurationManager.AppSettings["UATTestMailTo"].ToString();
                            MailCC = ConfigurationManager.AppSettings["UATTestMailCC"].ToString();
                        }
                        objMail.SendMail(dr["MSubject"].ToString(), htmlbody, MailTo, MailCC, null, attachName, attachstream);
                    }
                    else
                    {
                        htmlbody = dr["Body"].ToString();
                        htmlbody = htmlbody.Replace("#EmpName#", EmpName);
                        MailTo = dr["EMail"].ToString();
                        if (Convert.ToBoolean(ConfigurationManager.AppSettings["IsSRUatEnable"]))
                        {
                            MailTo = ConfigurationManager.AppSettings["UATTestMailTo"].ToString();
                            MailCC = ConfigurationManager.AppSettings["UATTestMailCC"].ToString();
                        }
                        objMail.SendMail(dr["MSubject"].ToString(), htmlbody, MailTo, MailCC, null, attachName, attachstream);
                    }
                }
            }
        }

        public bool SendMailMBD(MBDMailNotificationModels objmail)
        {
            MailMessage msg = new MailMessage();
            msg.From = new MailAddress(Convert.ToString(ConfigurationManager.AppSettings["AppAlertMailID"]), ConfigurationManager.AppSettings["AppAlertName"].ToString());
            msg.Subject = objmail.MailSubject;
            msg.Body = objmail.Mailbody;
            // msg.To.Add("kishor.mindnerves@suzlon.com");
            msg.To.Add(objmail.MailTo);
            msg.CC.Add(objmail.MailCc);
            msg.Bcc.Add("kishor.mindnerves@suzlon.com");
            msg.IsBodyHtml = true;
            //if (!string.IsNullOrEmpty(AttachmentFileName))
            //{
            //    Attachment att = new Attachment(new MemoryStream(attachmentStream), AttachmentFileName);
            //    msg.Attachments.Add(att);
            //}
            SmtpClient client = new SmtpClient(Convert.ToString(ConfigurationManager.AppSettings["SMTPClient"]));
            client.Port = 25;
            ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
            client.Send(msg);
            client.Dispose();

            return true;
        }
        #endregion

        public bool SendMail(string subject, string body, string mailTO, string mailCC, string mailBCC = null, string AttachmentFileName = null, byte[] attachmentStream = null)
        {
            try
            {
                MailMessage msg = new MailMessage();
                msg.From = new MailAddress(Convert.ToString(ConfigurationManager.AppSettings["AppAlertMailID"]), ConfigurationManager.AppSettings["AppAlertName"].ToString());
                if (!String.IsNullOrEmpty(mailTO) && mailTO.Contains(","))
                {
                    string[] mailTo = mailTO.Split(',');
                    for (int i = 0; i < mailTo.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailTo[i]))
                            msg.To.Add(Convert.ToString(mailTo[i].Trim()));
                    }
                }
                else if (!String.IsNullOrEmpty(mailTO))
                {
                    msg.To.Add(Convert.ToString(mailTO));
                }

                if (!String.IsNullOrEmpty(mailCC) && mailCC.Contains(","))
                {
                    string[] mailCc = mailCC.Split(',');
                    for (int i = 0; i < mailCc.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailCc[i]))
                            msg.CC.Add(Convert.ToString(mailCc[i].Trim()));
                    }
                }
                else if (!String.IsNullOrEmpty(mailCC))
                {
                    msg.CC.Add(Convert.ToString(mailCC));
                }

                //
                if (!String.IsNullOrEmpty(mailBCC) && mailBCC.Contains(","))
                {
                    string[] mailBCc = mailBCC.Split(',');
                    for (int i = 0; i < mailBCc.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailBCc[i]))
                            msg.Bcc.Add(Convert.ToString(mailBCc[i].Trim()));
                    }
                }
                else if (!String.IsNullOrEmpty(mailBCC))
                {
                    msg.Bcc.Add(Convert.ToString(mailBCC));
                }
                //


                if (Convert.ToBoolean(ConfigurationManager.AppSettings["IsSRUatEnable"]))
                {
                    msg.To.Clear();
                    msg.CC.Clear();
                    msg.Bcc.Clear();
                    msg.To.Add(Convert.ToString(ConfigurationManager.AppSettings["UATTestMailTo"].ToString()));
                }

                msg.Subject = subject;
                msg.Body = body;
                msg.IsBodyHtml = true;
                if (!string.IsNullOrEmpty(AttachmentFileName))
                {
                    Attachment att = new Attachment(new MemoryStream(attachmentStream), AttachmentFileName);
                    msg.Attachments.Add(att);
                }
                SmtpClient client = new SmtpClient(Convert.ToString(ConfigurationManager.AppSettings["SMTPClient"]));
                client.Port = 25;
                ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                client.Send(msg);
                client.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        #region expense Reimbursement mails
        public void SendMailForExpenseRem(ClsExpenseReimbursement _ExpRModel, string StatusId, byte[] attachbytes, string _RequestHTML = null)
        {
            string to_mails = string.Empty;
            string cc_mails = string.Empty;
            string bcc_mails = string.Empty;

            List<SqlParameter> param = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType=SqlDbType.BigInt, Value= _ExpRModel.RequestId},
            };

            DataTable dt = dbConn.ExecuteReader("[dbo].[Expr_USP_Get_MailTemplate]", param);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    string htmlbody = "";
                    string email_subject = "";
                    string attachName = string.Empty;
                    byte[] attachstream = null;
                    string UserRoleType = Convert.ToString(dr["UserRoleType"]);
                    if (attachbytes != null)
                    {
                        attachstream = attachbytes;
                        attachName = "Reimbursement Claim Voucher-" + _ExpRModel.RequestId.ToString() + ".pdf";
                    }

                    htmlbody = dr["Body"].ToString();
                    htmlbody = htmlbody.Replace("#EmpName#", _ExpRModel.InitiatorName);
                    htmlbody = htmlbody.Replace("#RequestId#", _ExpRModel.RequestId.ToString());
                    htmlbody = htmlbody.Replace("#TotalAmount#", _ExpRModel.GrandTotalAmount.ToString("#,##0.00"));

                    if (_RequestHTML != null && !string.IsNullOrEmpty(_RequestHTML))
                    {
                        htmlbody = htmlbody.Replace("#AmountDetails#", _RequestHTML);
                    }

                    //htmlbody = htmlbody.Replace("#Approver#", _ExpRModel.CurrentUserName);
                    //htmlbody = htmlbody.Replace("#NextUser#", _ExpRModel.NextUserName);

                    if (UserRoleType.ToLower().Trim() == Convert.ToString(ClsEnum.ExpR_User_Action_Types.Initiator.ToLower()))//initiator
                    {
                        to_mails = _ExpRModel.InitiatorEmailId;
                        if (StatusId == Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Saved_1)))
                        {
                            htmlbody = htmlbody.Replace("#Approver#", _ExpRModel.NextUserName);
                        }
                        else if (StatusId == Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Pending_for_approval_8)))
                        {
                            htmlbody = htmlbody.Replace("#Approver#", _ExpRModel.CurrentUserName);
                            htmlbody = htmlbody.Replace("#NextUser#", _ExpRModel.NextUserName);
                        }
                        else if (StatusId == Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Pending_for_approval_2)) ||
                            StatusId == Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Approved_5)) ||
                            StatusId == Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Rejected_4)))
                        {
                            htmlbody = htmlbody.Replace("#Approver#", _ExpRModel.CurrentUserName);
                            if (StatusId.Trim() == Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Approved_5)))
                            {
                                string ExpR_PostingAmountLimit = Convert.ToString(ConfigurationManager.AppSettings["ExpR_PostingAmountLimit"].ToString());
                                if (!string.IsNullOrEmpty(ExpR_PostingAmountLimit) &&
                                    _ExpRModel.GrandTotalAmount > Convert.ToDecimal(ExpR_PostingAmountLimit))
                                {
                                    bcc_mails = ConfigurationManager.AppSettings["ExpR_UATTestMailBCC"].ToString();
                                }
                            }
                        }

                        //if(attachbytes != null)
                        //{
                        //    cc_mails = ConfigurationManager.AppSettings["SantoshMishraEmailId"].ToString();//Get Santosh Mishra EmailId
                        //}
                    }
                    else if (UserRoleType.ToLower().Trim() == Convert.ToString(ClsEnum.ExpR_User_Action_Types.Approver1.ToLower()))//approver1
                    {
                        if (StatusId == Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Saved_1)))
                        {
                            to_mails = _ExpRModel.NextUserEmailId;
                            htmlbody = htmlbody.Replace("#Approver#", _ExpRModel.NextUserName);
                        }
                        else if (StatusId == Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Pending_for_approval_8)) ||
                            StatusId == Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Rejected_4)))
                        {
                            to_mails = _ExpRModel.CurrentUserEmailId;
                            htmlbody = htmlbody.Replace("#Approver#", _ExpRModel.CurrentUserName);
                        }
                        else if (StatusId == Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Pending_for_approval_2)))
                        {
                            to_mails = _ExpRModel.CurrentUserEmailId;
                            htmlbody = htmlbody.Replace("#Approver#", _ExpRModel.CurrentUserName);
                            attachstream = null;
                            attachName = string.Empty;
                        }
                    }
                    else if (UserRoleType.ToLower().Trim() == Convert.ToString(ClsEnum.ExpR_User_Action_Types.Approver2.ToLower()))//approver2
                    {
                        to_mails = _ExpRModel.NextUserEmailId;
                        htmlbody = htmlbody.Replace("#Approver#", _ExpRModel.CurrentUserName);
                        htmlbody = htmlbody.Replace("#NextUser#", _ExpRModel.NextUserName);
                    }
                    else
                    {
                        continue;
                    }

                    if (ConfigurationManager.AppSettings["IsUatEnable"].ToString() == "1")
                    {
                        to_mails = ConfigurationManager.AppSettings["ExpR_UATTestMailTo"].ToString();
                        cc_mails = ConfigurationManager.AppSettings["ExpR_UATTestMailCC"].ToString();
                        bcc_mails = ConfigurationManager.AppSettings["ExpR_UATTestMailBCC"].ToString();
                    }

                    MailConfig objMail = new MailConfig();
                    email_subject = Convert.ToString(dr["MSubject"]);

                    objMail.SendMail(email_subject, htmlbody, to_mails, cc_mails, bcc_mails, attachName, attachstream);
                }
            }
        }

        public void SendMailForExpenseRemWithinLimit(ClsExpenseReimbursement _ExpRModel, string StatusId, byte[] attachbytes)
        {
            string to_mails = string.Empty;
            string cc_mails = string.Empty;
            string bcc_mails = string.Empty;

            List<SqlParameter> param = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType=SqlDbType.BigInt, Value= _ExpRModel.RequestId},
            };

            DataTable dt = dbConn.ExecuteReader("[dbo].[Expr_USP_Get_MailTemplate]", param);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    string htmlbody = "";
                    string email_subject = "";
                    string attachName = string.Empty;
                    byte[] attachstream = null;
                    string UserRoleType = Convert.ToString(dr["UserRoleType"]);
                    if (UserRoleType.ToLower().Trim() == "mobwithinlimit")//initiator
                    {
                        if (attachbytes != null)
                        {
                            attachstream = attachbytes;
                            attachName = "Reimbursement Claim Voucher-" + _ExpRModel.RequestId.ToString() + ".pdf";
                        }
                        htmlbody = dr["Body"].ToString();
                        htmlbody = htmlbody.Replace("#EmpName#", _ExpRModel.InitiatorName);
                        htmlbody = htmlbody.Replace("#RequestId#", _ExpRModel.RequestId.ToString());
                        htmlbody = htmlbody.Replace("#ReqAmount#", _ExpRModel.lstMobileReimbursement.Sum(x => x.BillAmount).ToString("#,##0.00"));

                        to_mails = _ExpRModel.InitiatorEmailId;

                        if (ConfigurationManager.AppSettings["IsUatEnable"].ToString() == "1")
                        {
                            to_mails = ConfigurationManager.AppSettings["ExpR_UATTestMailTo"].ToString();
                            cc_mails = ConfigurationManager.AppSettings["ExpR_UATTestMailCC"].ToString();
                            bcc_mails = ConfigurationManager.AppSettings["ExpR_UATTestMailBCC"].ToString();
                        }

                        MailConfig objMail = new MailConfig();
                        email_subject = Convert.ToString(dr["MSubject"]);

                        objMail.SendMail(email_subject, htmlbody, to_mails, cc_mails, bcc_mails, attachName, attachstream);
                    }
                }
            }
        }

        public void sendSelfApproveExpenseMail(ClsExpenseReimbursement _Exp)
        {
            string to_mails = string.Empty;
            string cc_mails = string.Empty;
            string bcc_mails = string.Empty;
            byte[] attachbytes = null;

            GeneratePDF objPdf = new GeneratePDF();
            attachbytes = objPdf.GetExpenseSelfApprovePDF(_Exp);
            List<SqlParameter> param = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType=SqlDbType.BigInt, Value= _Exp.RequestId},
            };

            DataTable dt = dbConn.ExecuteReader("[dbo].[Expr_USP_Get_MailTemplate]", param);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    string htmlbody = "";
                    string email_subject = "";
                    string attachName = string.Empty;
                    byte[] attachstream = null;
                    string UserRoleType = Convert.ToString(dr["UserRoleType"]);
                    if (UserRoleType.ToLower().Trim() == "selfapprove")//initiator
                    {
                        if (attachbytes != null)
                        {
                            attachstream = attachbytes;
                            attachName = "Reimbursement Claim Voucher-" + _Exp.RequestId.ToString() + ".pdf";
                        }
                        decimal grandtotal = _Exp.lstMobileReimbursement.Sum(x => x.BillAmount) + _Exp.lstOtherReimbursement.Sum(x => x.BillAmount) + _Exp.lstConveyanceReimbursement.Sum(x => x.BillAmount);
                        htmlbody = dr["Body"].ToString();
                        htmlbody = htmlbody.Replace("#EmpName#", _Exp.InitiatorName);
                        htmlbody = htmlbody.Replace("#RequestId#", _Exp.RequestId.ToString());
                        htmlbody = htmlbody.Replace("#ReqAmount#", grandtotal.ToString("#,##0.00"));

                        to_mails = _Exp.InitiatorEmailId;

                        if (ConfigurationManager.AppSettings["IsUatEnable"].ToString() == "1")
                        {
                            to_mails = ConfigurationManager.AppSettings["ExpR_UATTestMailTo"].ToString();
                            cc_mails = ConfigurationManager.AppSettings["ExpR_UATTestMailCC"].ToString();
                            bcc_mails = ConfigurationManager.AppSettings["ExpR_UATTestMailBCC"].ToString();
                        }

                        MailConfig objMail = new MailConfig();
                        email_subject = Convert.ToString(dr["MSubject"]);

                        objMail.SendMail(email_subject, htmlbody, to_mails, cc_mails, bcc_mails, attachName, attachstream);
                    }
                }
            }
        }
        #endregion

        #region Vendor master creation
        public void SendMailForVendorMaster(VendorModel _vendor, string reinit = null)
        {
            string MailTo = string.Empty;
            string MailCC = string.Empty;
            string HtmlMailBody = string.Empty;
            string workHistory = string.Empty;
            List<SqlParameter> Iparam = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType=SqlDbType.BigInt, Value= _vendor.RequestId },
            };
            DataTable WorkflowHistory = dbConn.ExecuteReader("Usp_Get_BK_RequestHistory", Iparam);

            if (WorkflowHistory.Rows.Count > 0)
            {
                foreach (DataRow dr1 in WorkflowHistory.Rows)
                {
                    workHistory += "<tr align='center'>";
                    workHistory += "<td>" + dr1["ChangeBy"].ToString() + "</td>";
                    workHistory += "<td>" + dr1["ChangeOn"].ToString() + "</td>";
                    workHistory += "<td>" + dr1["StausDesc"].ToString() + "</td>";
                    workHistory += "<td>" + dr1["Remarks"].ToString() + "</td>";
                    workHistory += "</tr>";
                }
            }

            List<SqlParameter> param = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType=SqlDbType.BigInt, Value= _vendor.RequestId },
            };
            DataTable dt = dbConn.ExecuteReader("Usp_get_VMC_MailTemplate", param);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    HtmlMailBody = dr["MailBody"].ToString();
                    HtmlMailBody = HtmlMailBody.Replace("#InititorName#", dr["InititorName"].ToString());
                    HtmlMailBody = HtmlMailBody.Replace("#RequestId#", _vendor.RequestId.ToString());
                    HtmlMailBody = HtmlMailBody.Replace("#VenName#", _vendor.VenName);
                    HtmlMailBody = HtmlMailBody.Replace("#PurchaseOrg#", _vendor.PurchaseOrg);
                    HtmlMailBody = HtmlMailBody.Replace("#ApproverName#", dr["ApprovalName"].ToString());
                    HtmlMailBody = HtmlMailBody.Replace("#History#", workHistory);
                    HtmlMailBody = HtmlMailBody.Replace("#ApproverBy#", WorkflowHistory.Rows[0]["ChangeBy"].ToString());
                    HtmlMailBody = HtmlMailBody.Replace("#DuplicatePan#", dr["DuplicatePan"].ToString());

                    string Is_Direct_Post = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["Is_VMC_DirectPost_Enabled"]);
                    if (Is_Direct_Post.ToUpper() == "YES")
                    {
                        HtmlMailBody = HtmlMailBody.Replace("#WILL_BE_GENERATED_IN_24_HRS#", _vendor.VendorNo.ToString());
                    }

                    if (reinit != null)
                        HtmlMailBody = HtmlMailBody.Replace("raised", reinit);
                    MailTo = dr["EmailTo"].ToString();
                    MailCC = dr["MailCC"].ToString();

                    if (Convert.ToBoolean(ConfigurationManager.AppSettings["IsSRUatEnable"]))
                    {
                        MailTo = ConfigurationManager.AppSettings["UATTestMailTo"].ToString();
                        MailCC = ConfigurationManager.AppSettings["UATTestMailCC"].ToString();
                    }
                    this.SendMail(dr["MSubject"].ToString(), HtmlMailBody, MailTo, MailCC, null, null, null);
                }
            }
        }
        #endregion
        #region Vendor Block Unblock
        public void SendMailForVendorBlockUnblock(VendorBUDetailsModel _vendor, string reinit = null)
        {
            string MailTo = string.Empty;
            string MailCC = string.Empty;
            string HtmlMailSubject = string.Empty;
            string HtmlMailBody = string.Empty;
            string workHistory = string.Empty;
            string VendorDetails = string.Empty;

            List<SqlParameter> Vdparam = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType=SqlDbType.BigInt, Value= _vendor.RequestId },               
            };
            DataTable VD = dbConn.ExecuteReader("Usp_Get_VBU_RequestVendordetailsForMail", Vdparam);

            if (VD.Rows.Count > 0)
            {
                foreach (DataRow drvd in VD.Rows)
                {
                    VendorDetails += "<tr align='center'>";
                    VendorDetails += "<td>" + drvd["RequestId"].ToString() + "</td>";
                    VendorDetails += "<td>" + drvd["Company"].ToString() + "</td>";
                    VendorDetails += "<td>" + drvd["VendorCode"].ToString() + "</td>";
                    VendorDetails += "<td>" + drvd["Name"].ToString() + "</td>";
                    VendorDetails += "<td>" + drvd["Reason"].ToString() + "</td>";                    
                    VendorDetails += "</tr>";
                }
            }

            List<SqlParameter> Iparam = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType=SqlDbType.BigInt, Value= _vendor.RequestId },
                new SqlParameter() {ParameterName = "@ActionBy", SqlDbType=SqlDbType.VarChar, Value= "" },
                new SqlParameter() {ParameterName = "@Comments", SqlDbType=SqlDbType.VarChar, Value= "" },
            };
            DataTable WorkflowHistory = dbConn.ExecuteReader("Usp_Get_VBU_RequestHistory", Iparam);

            if (WorkflowHistory.Rows.Count > 0)
            {
                foreach (DataRow dr1 in WorkflowHistory.Rows)
                {
                    workHistory += "<tr align='center'>";
                    workHistory += "<td>" + dr1["ChangeBy"].ToString() + "</td>";
                    workHistory += "<td>" + dr1["ChangeOn"].ToString() + "</td>";
                    workHistory += "<td>" + dr1["StausDesc"].ToString() + "</td>";
                    workHistory += "<td>" + dr1["Remarks"].ToString() + "</td>";
                    workHistory += "</tr>";
                }
            }

            List<SqlParameter> param = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType=SqlDbType.BigInt, Value= _vendor.RequestId },
            };
            DataTable dt = dbConn.ExecuteReader("Usp_get_VBU_MailTemplate", param);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    HtmlMailBody = dr["MailBody"].ToString();
                    //HtmlMailBody = HtmlMailBody.Replace("#InititorName#", dr["InititorName"].ToString());
                    HtmlMailBody = HtmlMailBody.Replace("#RequestId#", _vendor.RequestId.ToString());
                    HtmlMailBody = HtmlMailBody.Replace("#RequestCategory#", _vendor.RequestCatergory.ToString());                   
                    HtmlMailBody = HtmlMailBody.Replace("#ApproverName#", dr["ApprovalName"].ToString());
                    HtmlMailBody = HtmlMailBody.Replace("#VednorDetails#", VendorDetails);
                    HtmlMailBody = HtmlMailBody.Replace("#History#", workHistory);
                    HtmlMailBody = HtmlMailBody.Replace("#ApproverBy#", WorkflowHistory.Rows[0]["ChangeBy"].ToString());
                    //HtmlMailBody = HtmlMailBody.Replace("#DuplicatePan#", dr["DuplicatePan"].ToString());                    

                    if (reinit != null)
                    HtmlMailBody = HtmlMailBody.Replace("raised", reinit);
                    MailTo = dr["EmailTo"].ToString();
                    MailCC = dr["MailCC"].ToString();

                    if (Convert.ToBoolean(ConfigurationManager.AppSettings["IsSRUatEnable"]))
                    {
                        MailTo = ConfigurationManager.AppSettings["UATTestMailTo"].ToString();
                        MailCC = ConfigurationManager.AppSettings["UATTestMailCC"].ToString();
                    }

                    HtmlMailSubject = dr["MSubject"].ToString();
                    HtmlMailSubject = HtmlMailSubject.Replace("#RequestCategory#", _vendor.RequestCatergory.ToString());
                    this.SendMail(HtmlMailSubject, HtmlMailBody, MailTo, MailCC, null, null, null);
                }
            }
        }
        public void SendMailForVendorBlockUnblockafterTransferRequest(TransferBU _VBUModel)
        {
            string MailTo = string.Empty;
            string MailCC = string.Empty;
            string HtmlMailSubject = string.Empty;
            string HtmlMailBody = string.Empty;
            string workHistory = string.Empty;            

            List<SqlParameter> param = new List<SqlParameter>()
            {
                 new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _VBUModel.RequestId },
                 new SqlParameter() {ParameterName = "@TranferFrom", SqlDbType = SqlDbType.VarChar, Value=_VBUModel.TranferFrom },
                 new SqlParameter() {ParameterName = "@TranferTo", SqlDbType = SqlDbType.VarChar, Value=_VBUModel.TranferTo  }
            };
            DataTable dt = dbConn.ExecuteReader("Usp_get_VBU_MailTemplateAfterTransferRequest", param);
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    
                    HtmlMailBody = dr["MailBody"].ToString();
                    //HtmlMailBody = HtmlMailBody.Replace("#ToName#", dr["EmailFromName"].ToString());
                    HtmlMailBody = HtmlMailBody.Replace("#RequestId#", _VBUModel.RequestId.ToString());
                    HtmlMailBody = HtmlMailBody.Replace("#RequestCategory#", dr["RequestCategory"].ToString());
                    int value_row_index = dt.Rows.IndexOf(dr);
                    if (value_row_index == 0)
                    {
                        HtmlMailBody = HtmlMailBody.Replace("#FromName#", "to " + dr["EmailToName"].ToString());
                    }
                    else if (value_row_index == 1)
                    {
                        HtmlMailBody = HtmlMailBody.Replace("#FromName#", "from " + dr["EmailToName"].ToString());
                    }                       

                    MailTo = dr["EmailTo"].ToString();
                    MailCC = dr["MailCC"].ToString();

                    if (Convert.ToBoolean(ConfigurationManager.AppSettings["IsSRUatEnable"]))
                    {
                        MailTo = ConfigurationManager.AppSettings["UATTestMailTo"].ToString();
                        MailCC = ConfigurationManager.AppSettings["UATTestMailCC"].ToString();
                    }

                    HtmlMailSubject = dr["MSubject"].ToString();
                    HtmlMailSubject = HtmlMailSubject.Replace("#RequestCategory#", dr["RequestCategory"].ToString());
                    this.SendMail(HtmlMailSubject, HtmlMailBody, MailTo, MailCC, null, null, null);
                }
            }
        }
        public void SendMailForVendorBlockUnblockafterSAPPosting(VendorBUDetailsModel _vendor, string reinit = null)
        {
            string MailTo = string.Empty;
            string MailCC = string.Empty;
            string HtmlMailSubject = string.Empty;
            string HtmlMailBody = string.Empty;
            string AllTransHistory = string.Empty;
            string PaymentHistory = string.Empty;
            List<SqlParameter> Iparam = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType=SqlDbType.BigInt, Value= _vendor.RequestId },
            };
            DataSet blockunblockHistory = dbConn.ExecuteReaderds("Usp_Get_VBU_Requestblockunblockdetails", Iparam);

            if (blockunblockHistory.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in blockunblockHistory.Tables[0].Rows)
                {
                    AllTransHistory += "<tr align='center'>";
                    AllTransHistory += "<td>" + dr1["RequestId"].ToString() + "</td>";
                    AllTransHistory += "<td>" + dr1["PurOrgCode"].ToString() + "</td>";
                    AllTransHistory += "<td>" + dr1["CompCode"].ToString() + "</td>";
                    AllTransHistory += "<td>" + dr1["VendorCode"].ToString() + "</td>";
                    AllTransHistory += "<td>" + dr1["VendorName"].ToString() + "</td>";
                    AllTransHistory += "<td>" + dr1["Type"].ToString() + "</td>";
                    AllTransHistory += "<td>" + dr1["MESSAGE"].ToString() + "</td>";
                    AllTransHistory += "<td>" + dr1["Reason"].ToString() + "</td>";
                    AllTransHistory += "<td>" + dr1["PostingDate"].ToString() + "</td>";                   
                    AllTransHistory += "</tr>";                   
                }
            }
            if (blockunblockHistory.Tables[1].Rows.Count > 0)
            {
                foreach (DataRow dr1 in blockunblockHistory.Tables[1].Rows)
                {
                    PaymentHistory += "<tr align='center'>";
                    PaymentHistory += "<td>" + dr1["RequestId"].ToString() + "</td>";                   
                    PaymentHistory += "<td>" + dr1["CompCode"].ToString() + "</td>";
                    PaymentHistory += "<td>" + dr1["VendorCode"].ToString() + "</td>";
                    PaymentHistory += "<td>" + dr1["VendorName"].ToString() + "</td>";
                    PaymentHistory += "<td>" + dr1["Type"].ToString() + "</td>";
                    PaymentHistory += "<td>" + dr1["PMESSAGE"].ToString() + "</td>";
                    PaymentHistory += "<td>" + dr1["Reason"].ToString() + "</td>";
                    PaymentHistory += "<td>" + dr1["PostingDate"].ToString() + "</td>";
                    PaymentHistory += "</tr>";
                }
            }

                    List<SqlParameter> param = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType=SqlDbType.BigInt, Value= _vendor.RequestId },
            };
            DataTable dt = dbConn.ExecuteReader("Usp_get_VBU_MailTemplateAfterSAPPosting", param);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    HtmlMailBody = dr["MailBody"].ToString();                    
                    HtmlMailBody = HtmlMailBody.Replace("#RequestId#", _vendor.RequestId.ToString());
                    HtmlMailBody = HtmlMailBody.Replace("#RequestCategory#", _vendor.RequestCatergory.ToString());                   
                    HtmlMailBody = HtmlMailBody.Replace("#AllTransactionHistory#", AllTransHistory);
                    HtmlMailBody = HtmlMailBody.Replace("#PaymentHistory#", PaymentHistory);

                    MailTo = dr["EmailTo"].ToString();
                    MailCC = dr["MailCC"].ToString();

                    if (Convert.ToBoolean(ConfigurationManager.AppSettings["IsSRUatEnable"]))
                    {
                        MailTo = ConfigurationManager.AppSettings["UATTestMailTo"].ToString();
                        MailCC = ConfigurationManager.AppSettings["UATTestMailCC"].ToString();
                    }

                    HtmlMailSubject = dr["MSubject"].ToString();
                    HtmlMailSubject = HtmlMailSubject.Replace("#RequestCategory#", _vendor.RequestCatergory.ToString());
                    this.SendMail(HtmlMailSubject, HtmlMailBody, MailTo, MailCC, null, null, null);
                }
            }
        }
        #endregion

        #region Facility Indent
        public void SendMailForFacility(FacilityModal _fac)
        {
            string MailTo = string.Empty;
            string MailCC = string.Empty;
            string HtmlMailBody = string.Empty;
            string workHistory = string.Empty;
            string facility = string.Empty;
            List<SqlParameter> Iparam = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType=SqlDbType.BigInt, Value= _fac.RequestId },
            };
            DataTable WorkflowHistory = dbConn.ExecuteReader("Usp_Get_BK_RequestHistory", Iparam);

            if (WorkflowHistory.Rows.Count > 0)
            {
                foreach (DataRow dr1 in WorkflowHistory.Rows)
                {
                    workHistory += "<tr align='center'>";
                    workHistory += "<td>" + dr1["ChangeBy"].ToString() + "</td>";
                    workHistory += "<td>" + dr1["ChangeOn"].ToString() + "</td>";
                    workHistory += "<td>" + dr1["StausDesc"].ToString() + "</td>";
                    workHistory += "<td>" + dr1["Remarks"].ToString() + "</td>";
                    workHistory += "</tr>";
                }
            }

            var basic = _fac.BasicFacility.Split(',');
            var optional = _fac.OptionalFacility.Split(',');
            if (basic.Length > 0)
            {
                foreach (var item in basic)
                {
                    if (item.ToString() != "")
                    {
                        facility += "<tr align='center'>";
                        facility += "<td> Basic </td>";
                        facility += "<td>" + item + "</td>";
                        facility += "<td>Not Applicable</td>";
                        facility += "</tr>";
                    }
                }
            }

            if (optional.Length > 0)
            {
                foreach (var item in optional)
                {
                    if (item.ToString() != "")
                    {
                        facility += "<tr align='center'>";
                        facility += "<td> Optinal </td>";
                        facility += "<td>" + item + "</td>";
                        string pname = item.Replace(" ", "").ToString().ToLower(); //SharepointAccess
                        string comment = (string)_fac.GetType().GetProperty(pname, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).GetValue(_fac, null);
                        if (string.IsNullOrEmpty(comment))
                        {
                            facility += "<td>Not applicable</td>";
                        }
                        else
                        {
                            facility += "<td>" + comment + "</td>";
                        }

                        facility += "</tr>";
                    }
                }
            }

            List<SqlParameter> param = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType=SqlDbType.BigInt, Value= _fac.RequestId },
            };
            DataTable dt = dbConn.ExecuteReader("Usp_get_FIF_MailTemplate", param);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    HtmlMailBody = dr["MailBody"].ToString();
                    HtmlMailBody = HtmlMailBody.Replace("#InititorName#", dr["InititorName"].ToString());
                    HtmlMailBody = HtmlMailBody.Replace("#RequestId#", _fac.RequestId.ToString());
                    HtmlMailBody = HtmlMailBody.Replace("#History#", workHistory);
                    HtmlMailBody = HtmlMailBody.Replace("#Facility#", facility);
                    HtmlMailBody = HtmlMailBody.Replace("#Approver#", WorkflowHistory.Rows[0]["ChangeBy"].ToString());
                    HtmlMailBody = HtmlMailBody.Replace("#NextApprover#", dr["ApprovalName"].ToString());
                    MailTo = dr["EmailTo"].ToString();
                    MailCC = dr["MailCC"].ToString();

                    if (Convert.ToBoolean(ConfigurationManager.AppSettings["IsSRUatEnable"]))
                    {
                        MailTo = ConfigurationManager.AppSettings["UATTestMailTo"].ToString();
                        MailCC = ConfigurationManager.AppSettings["UATTestMailCC"].ToString();
                    }
                    this.SendMail(dr["MSubject"].ToString(), HtmlMailBody, MailTo, MailCC, null, null, null);
                }
            }
        }
        #endregion

        #region Bank Key
        public void SendMailForBankKey(BankKeyModel _bankKey)
        {
            string MailTo = string.Empty;
            string MailCC = string.Empty;
            string HtmlMailBody = string.Empty;
            string workHistory = string.Empty;
            List<SqlParameter> Iparam = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType=SqlDbType.BigInt, Value= _bankKey.RequestId },
            };
            DataTable WorkflowHistory = dbConn.ExecuteReader("Usp_Get_BK_RequestHistory", Iparam);

            if (WorkflowHistory.Rows.Count > 0)
            {
                foreach (DataRow dr1 in WorkflowHistory.Rows)
                {
                    workHistory += "<tr align='center'>";
                    workHistory += "<td>" + dr1["ChangeBy"].ToString() + "</td>";
                    workHistory += "<td>" + dr1["ChangeOn"].ToString() + "</td>";
                    workHistory += "<td>" + dr1["StausDesc"].ToString() + "</td>";
                    workHistory += "<td>" + dr1["Remarks"].ToString() + "</td>";
                    workHistory += "</tr>";
                }
            }

            List<SqlParameter> param = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType=SqlDbType.BigInt, Value= _bankKey.RequestId },
            };
            DataTable dt = dbConn.ExecuteReader("Usp_get_BK_MailTemplate", param);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    HtmlMailBody = dr["MailBody"].ToString();
                    HtmlMailBody = HtmlMailBody.Replace("#InititorName#", dr["EmpName"].ToString());
                    HtmlMailBody = HtmlMailBody.Replace("#RequestId#", _bankKey.RequestId.ToString());
                    HtmlMailBody = HtmlMailBody.Replace("#BankInfo#", _bankKey.BankName + "(" + _bankKey.BankKey + ")");
                    HtmlMailBody = HtmlMailBody.Replace("#History#", workHistory);
                    MailTo = dr["EmailTo"].ToString();
                    MailCC = dr["MailCC"].ToString();

                    if (Convert.ToBoolean(ConfigurationManager.AppSettings["IsSRUatEnable"]))
                    {
                        MailTo = ConfigurationManager.AppSettings["UATTestMailTo"].ToString();
                        MailCC = ConfigurationManager.AppSettings["UATTestMailCC"].ToString();
                    }
                    this.SendMail(dr["MSubject"].ToString(), HtmlMailBody, MailTo, MailCC, null, null, null);
                }
            }
        }
        #endregion

        #region Approval Expenses Mail
        public void SendMailForApprovalExpenses(ApprovalExpModel _AppExp)
        {
            try
            {
                string to_mails = string.Empty;
                string cc_mails = string.Empty;
                string bcc_mails = string.Empty;
                string email_subject = string.Empty;
                string attachstream = string.Empty;
                string attachName = string.Empty;
                bool Requstor = true;
                bool CreatorSend = true;
                string App_History = string.Empty;
                bool CheckRequstor = false;

                //Approval History Table create
                AppExpensesDAL objappexp = new AppExpensesDAL();
                List<ApprovalHistory> ApprovalHistoryList = new List<ApprovalHistory>();
                ApprovalHistoryList = objappexp.GetApprovalHistory(_AppExp.RequestId);
                if (ApprovalHistoryList != null)
                {
                    App_History += "<table width='80%' border='1' cellspacing='0' cellpadding='0'>";
                    App_History += "<tbody><tr align='center' style='background-color:#EEEEEE;'><td><b>Action Performed</b></td><td><b>Performer (Name(Domain ID)-Role) </b></td><td><b>Date/Time Of Change</b></td><td><b>Remarks</b></td></tr>";

                    for (int i = 0; i < ApprovalHistoryList.Count; i++)
                    {
                        App_History += "<tr><td>" + ApprovalHistoryList[i].Status + "</td>";
                        App_History += "<td>  " + ApprovalHistoryList[i].EmpName + "</td>";
                        App_History += "<td> " + ApprovalHistoryList[i].CreatedOn + "</td>";
                        App_History += "<td> " + ApprovalHistoryList[i].Remarks + "</td></tr>";
                    }

                    App_History += "</tbody></table>";
                }
                //Close

                //File Attachment
                List<string> UploadedFiles = new List<string>();
                List<FileUploadList> FileUploadList = new List<FileUploadList>();
                string FilePathUpload = ConfigurationManager.AppSettings["UploadDocument_ApprovalExp"].ToString();
                FileUploadList = _AppExp.lstFileUploadDetails.ToList();
                for (int i = 0; i < FileUploadList.Count; i++)
                {
                    UploadedFiles.Add(FilePathUpload + FileUploadList[i].FileName);
                }

                //Close File Attachment
                List<SqlParameter> param = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType=SqlDbType.BigInt, Value= _AppExp.RequestId},
            };

                DataTable dt = dbConn.ExecuteReader("USP_Get_AE_MailTemplate", param);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        string mailBody = dr["Body"].ToString();
                        //Requestor
                        mailBody = mailBody.Replace("#Requester#", _AppExp.CurrEmpName);
                        mailBody = mailBody.Replace("#EmpName#", _AppExp.CurrEmpName);
                        mailBody = mailBody.Replace("#RequestId#", Convert.ToString(_AppExp.RequestId));

                        //Approver
                        mailBody = mailBody.Replace("#Approver#", _AppExp.CurrApproverName);
                        mailBody = mailBody.Replace("#SelectedApprover#", _AppExp.CurrEmpName + ('(' + _AppExp.CurrEmpEmail + ')') + ('-' + _AppExp.CurrApproverRole));
                        mailBody = mailBody.Replace("#NextApproval#", _AppExp.CurrApproverName + ('(' + _AppExp.CurrApproverEmail + ')') + ('-' + _AppExp.NextApproverRole));
                        mailBody = mailBody.Replace("#ApprovalHistory#", App_History);

                        //CreatedUser
                        int CreatedUser = ApprovalHistoryList.Count - 1;
                        mailBody = mailBody.Replace("#CreatedUser#", ApprovalHistoryList[CreatedUser].EmpName);


                        MailConfig objMail = new MailConfig();
                        email_subject = Convert.ToString(dr["MSubject"]);
                        if (Requstor == true)
                        {
                            //to_mails ="nanasaheb.mindnerves@suzlon.com"; //get Current user mail
                            //to_mails = _AppExp.CurrEmpEmail; //get Current user mail
                            Requstor = false;
                        }
                        else
                        {
                            if (_AppExp.Status == "4") //Reject
                            {
                                to_mails = ApprovalHistoryList[CreatedUser].Email;
                                CheckRequstor = true;
                            }

                            else if (_AppExp.Status == "5" && CreatorSend == false) //Accept
                            {
                                to_mails = ApprovalHistoryList[CreatedUser].Email;
                                CheckRequstor = true;
                            }
                            else if (_AppExp.Status == "7") //Closed
                            {
                                to_mails = ApprovalHistoryList[CreatedUser].Email;
                                CheckRequstor = true;
                            }
                            else
                            {
                                //to_mails = "nanasaheb.mindnerves@suzlon.com"; //get Current user mail
                                to_mails = _AppExp.CurrApproverEmail; //get approver user mail
                                CreatorSend = false;
                            }

                        }
                        if (to_mails != "")
                        {
                            objMail.SendMail_ApprovalExpense(email_subject, mailBody, to_mails, cc_mails, bcc_mails, attachName, UploadedFiles, CheckRequstor);
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public bool SendMail_ApprovalExpense(string subject, string body, string mailTO, string mailCC, string mailBCC = null, string AttachmentFileName = null, List<string> UploadedFiles = null, bool Check_Requstor = false)
        {
            try
            {
                MailMessage msg = new MailMessage();
                msg.From = new MailAddress(Convert.ToString(ConfigurationManager.AppSettings["AppAlertMailID"]), ConfigurationManager.AppSettings["AppAlertName"].ToString());
                if (!String.IsNullOrEmpty(mailTO) && mailTO.Contains(","))
                {
                    string[] mailTo = mailTO.Split(',');
                    for (int i = 0; i < mailTo.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailTo[i]))
                            msg.To.Add(Convert.ToString(mailTo[i].Trim()));
                    }
                }
                else if (!String.IsNullOrEmpty(mailTO))
                {
                    msg.To.Add(Convert.ToString(mailTO));
                }

                if (!String.IsNullOrEmpty(mailCC) && mailCC.Contains(","))
                {
                    string[] mailCc = mailCC.Split(',');
                    for (int i = 0; i < mailCc.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailCc[i]))
                            msg.CC.Add(Convert.ToString(mailCc[i].Trim()));
                    }
                }
                else if (!String.IsNullOrEmpty(mailCC))
                {
                    msg.CC.Add(Convert.ToString(mailCC));
                }

                //
                if (!String.IsNullOrEmpty(mailBCC) && mailBCC.Contains(","))
                {
                    string[] mailBCc = mailBCC.Split(',');
                    for (int i = 0; i < mailBCc.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailBCc[i]))
                            msg.Bcc.Add(Convert.ToString(mailBCc[i].Trim()));
                    }
                }
                else if (!String.IsNullOrEmpty(mailBCC))
                {
                    msg.Bcc.Add(Convert.ToString(mailBCC));
                }
                //

                if (Convert.ToBoolean(ConfigurationManager.AppSettings["IsSRUatEnable"]))
                {
                    msg.To.Clear();
                    msg.CC.Clear();
                    msg.Bcc.Clear();
                    msg.To.Add(Convert.ToString(ConfigurationManager.AppSettings["UATTestMailTo"].ToString()));
                }

                msg.Subject = subject;
                msg.Body = body;
                msg.IsBodyHtml = true;

                //Add Attachment
                if (UploadedFiles.Count > 0 && Check_Requstor == false)
                {
                    foreach (string FileNameandPath in UploadedFiles)
                    {
                        msg.Attachments.Add(new Attachment(FileNameandPath));
                    }
                }


                SmtpClient client = new SmtpClient(Convert.ToString(ConfigurationManager.AppSettings["SMTPClient"]));
                client.Port = 25;
                ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                client.Send(msg);
                client.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        #endregion

        #region GL Account Mail
        public void SendMailForGLAccount(GLAccRequestModel _GLAccRequest)
        {
            try
            {
                string to_mails = string.Empty;
                string cc_mails = string.Empty;
                string bcc_mails = string.Empty;
                string email_subject = string.Empty;
                string attachstream = string.Empty;
                string attachName = string.Empty;
                bool Requstor = true;
                string App_History = string.Empty;
                string RequestRenameType = string.Empty;
                string email_Subject_New = string.Empty;

                #region ApprovalHistoryTablecreate
                AppExpensesDAL objappexp = new AppExpensesDAL();
                List<ApprovalHistory> ApprovalHistoryList = new List<ApprovalHistory>();
                ApprovalHistoryList = objappexp.GetApprovalHistory(_GLAccRequest.RequestId);
                if (ApprovalHistoryList != null)
                {
                    App_History += "<table width='80%' border='1' cellspacing='0' cellpadding='0'>";
                    App_History += "<tbody><tr align='center' style='background-color:#EEEEEE;'><td><b>Action Performed</b></td><td><b>Performer (Name(Domain ID)-Role) </b></td><td><b>Date/Time Of Change</b></td><td><b>Remarks</b></td></tr>";

                    for (int i = 0; i < ApprovalHistoryList.Count; i++)
                    {
                        App_History += "<tr><td>" + ApprovalHistoryList[i].Status + "</td>";
                        App_History += "<td>  " + ApprovalHistoryList[i].EmpName + "</td>";
                        App_History += "<td> " + ApprovalHistoryList[i].CreatedOn + "</td>";
                        App_History += "<td> " + ApprovalHistoryList[i].Remarks + "</td></tr>";
                    }

                    App_History += "</tbody></table>";
                }
                #endregion

                int FirstRow = ApprovalHistoryList.Count - 1;
                if (ApprovalHistoryList[FirstRow].RequestType == "CreateNew")
                {
                    RequestRenameType = "New Creation ";
                    email_Subject_New = "New GL Request- " + _GLAccRequest.RequestId;
                }
                else if (ApprovalHistoryList[FirstRow].RequestType == "ExtendExisting")
                {
                    RequestRenameType = "Extension";
                    email_Subject_New = "Extend Existing GL Request- " + _GLAccRequest.RequestId;
                }

                else if (ApprovalHistoryList[FirstRow].RequestType == "UnblockExisting")
                {
                    RequestRenameType = "Unblock";
                    email_Subject_New = "Unblock Existing GL Request- " + _GLAccRequest.RequestId;
                }
                else if (ApprovalHistoryList[FirstRow].RequestType == "blockExisting")
                {
                    RequestRenameType = "Block";
                    email_Subject_New = "Block Existing GL Request- " + _GLAccRequest.RequestId;
                }




                List<SqlParameter> param = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType=SqlDbType.BigInt, Value= _GLAccRequest.RequestId},
            };

                DataTable dt = dbConn.ExecuteReader("[dbo].[USP_Get_AE_MailTemplate]", param);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        string mailBody = dr["Body"].ToString();

                        if (ApprovalHistoryList[FirstRow].RequestType != "CreateNew")
                        {
                            mailBody = mailBody.Replace("#RequestType#", RequestRenameType);
                        }
                        else
                        {

                            if (mailBody.ToString().Contains("You have successfully raised G/L Account #RequestType#  Request. "))
                            {
                                mailBody = mailBody.Replace("You have successfully raised G/L Account #RequestType#  Request. ", "You have successfully raised request for new G/L Account Creation.");
                            }
                            else if (mailBody.Contains("You have received a request for  G/L Account #RequestType#  from <b>#EmpName#</b>"))
                            {
                                mailBody = mailBody.Replace("You have received a request for  G/L Account #RequestType#  from <b>#EmpName#</b>", "You have received a request for New  G/L Account creation from #EmpName#");
                            }


                            else if (mailBody.Contains("You have received a request for G/L Account #RequestType#  from <b>#Requester#</b>"))
                            {
                                mailBody = mailBody.Replace("You have received a request for G/L Account #RequestType#  from <b>#Requester#</b>", "You have received a request for New  G/L Account creation from #Requester#");
                            }


                            else if (mailBody.Contains("Your Request for GL Account #RequestType#  has been resolved by <b>#SelectedApprover#</b>"))
                            {
                                mailBody = mailBody.Replace("Your Request for GL Account #RequestType#  has been resolved by <b>#SelectedApprover#</b>", "Your Request for  new GL Account creation has been resolved  by #SelectedApprover#");
                            }

                        }

                        //Requestor
                        mailBody = mailBody.Replace("#EmpName#", _GLAccRequest.CurrEmpName);     //Current Emp Name
                        mailBody = mailBody.Replace("#SelectedApprover#", _GLAccRequest.CurrEmpName + ('(' + _GLAccRequest.CurrEmpEmail + ')')); //Current Emp Name And Email
                        mailBody = mailBody.Replace("#RequestId#", Convert.ToString(_GLAccRequest.RequestId));
                        mailBody = mailBody.Replace("#NextDept#", _GLAccRequest.NextGroup); //Next Dept

                        //Approver
                        mailBody = mailBody.Replace("#Approver#", _GLAccRequest.NextApproverName);  //Next Emp Name
                        mailBody = mailBody.Replace("#NextApproval#", _GLAccRequest.NextApproverName + ('(' + _GLAccRequest.NextApproverEmail + ')')); //Next Emp Name
                        mailBody = mailBody.Replace("#ApprovalHistory#", App_History);

                        //CreatedUser
                        int CreatedUserGL = ApprovalHistoryList.Count - 1;
                        mailBody = mailBody.Replace("#Requester#", ApprovalHistoryList[CreatedUserGL].EmpName);

                        MailConfig objMail = new MailConfig();
                        email_subject = Convert.ToString(dr["MSubject"]);
                        if (Requstor == true)
                        {
                            to_mails = ApprovalHistoryList[CreatedUserGL].Email; // created User Email
                            Requstor = false;

                            if (_GLAccRequest.Status == "7")
                            {
                                for (int i = 0; i < ApprovalHistoryList.Count; i++)
                                {
                                    int CreatedGL = ApprovalHistoryList.Count - 1;
                                    if (CreatedGL != i)
                                    {
                                        cc_mails += ApprovalHistoryList[i].Email + ',';
                                    }
                                }
                            }
                        }
                        else
                        {
                            to_mails = _GLAccRequest.NextApproverEmail; //Next approver user mail
                        }
                        objMail.SendMail(email_Subject_New, mailBody, to_mails, cc_mails, bcc_mails, attachName, null);
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        #endregion

        #region EmpConfirmation_Final
        public void SendMailForEmpConfirmation(EmpConfirmationModel _EmpConfModel, byte[] attachbytes, byte[] attachbytes_Common)
        {
            try
            {
                string to_mails = string.Empty;
                string cc_mails = string.Empty;
                string bcc_mails = string.Empty;
                string email_subject = string.Empty;
                string attachstream = string.Empty;
                string attachName = string.Empty;
                bool EmpSend = false;
                string App_History = string.Empty;
                string ResType = string.Empty;

                #region HistoryTable 

                AppExpensesDAL objappexp = new AppExpensesDAL();
                List<ApprovalHistory> ApprovalHistoryList = new List<ApprovalHistory>();
                ApprovalHistoryList = objappexp.GetApprovalHistory(_EmpConfModel.RequestId);
                if (ApprovalHistoryList != null)
                {
                    App_History += "<table width='80%' border='1' cellspacing='0' cellpadding='0'>";
                    App_History += "<tbody><tr align='center' style='background-color:#EEEEEE;'><td><b>Action Performed</b></td><td><b>Performer Name </b></td><td><b>Date/Time Of Change</b></td><td><b>Remarks</b></td></tr>";

                    for (int i = 0; i < ApprovalHistoryList.Count; i++)
                    {
                        App_History += "<tr><td>" + ApprovalHistoryList[i].Status + "</td>";
                        App_History += "<td>  " + ApprovalHistoryList[i].EmpName + "</td>";
                        App_History += "<td> " + ApprovalHistoryList[i].CreatedOn + "</td>";
                        App_History += "<td> " + ApprovalHistoryList[i].Remarks + "</td></tr>";
                    }

                    App_History += "</tbody></table>";
                }

                #endregion

                if (attachbytes_Common == null)
                {
                    ResType = "0";
                }
                else
                {
                    if (_EmpConfModel.RecoType == "1")
                    {
                        ResType = "1";
                    }
                    else if (_EmpConfModel.RecoType == "2")
                    {
                        ResType = "2";
                    }
                    else if (_EmpConfModel.RecoType == "3")
                    {
                        ResType = "3";
                    }

                }


                List<SqlParameter> param = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@ResType", SqlDbType=SqlDbType.VarChar, Value= ResType},
                };

                DataTable dt = dbConn.ExecuteReader("[dbo].[USP_Get_EC_MailTemplate]", param);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        string attachName_EC_Common = string.Empty;
                        byte[] attachstream_EC_Common = null;

                        string attachName_EC = string.Empty;
                        byte[] attachstream_EC = null;

                        if (attachbytes_Common != null)
                        {
                            attachstream_EC_Common = attachbytes_Common;
                            attachName_EC_Common = "EvaluationForm-" + _EmpConfModel.RequestId.ToString() + ".pdf";
                        }

                        if (attachbytes != null)
                        {
                            attachstream_EC = attachbytes;
                            if (_EmpConfModel.RecoType == "1")
                            {
                                attachName_EC = "ConfirmationLetter-" + _EmpConfModel.RequestId.ToString() + ".pdf";
                            }
                            else if (_EmpConfModel.RecoType == "2")
                            {
                                attachName_EC = "ExtensionOfProbationOrTraining-" + _EmpConfModel.RequestId.ToString() + ".pdf";

                            }
                            //else if (_EmpConfModel.RecoType == "3")
                            //{
                            //    attachName_EC = "ConfirmationLetter-" + _EmpConfModel.RequestId.ToString() + ".pdf";
                            //}
                        }

                        string mailBody = dr["Body"].ToString();
                        //Requestor
                        mailBody = mailBody.Replace("#HrName#", _EmpConfModel.BUHRNAME);
                        mailBody = mailBody.Replace("#EmpName#", _EmpConfModel.EMPNAME);
                        mailBody = mailBody.Replace("#EmpNumber#", _EmpConfModel.EMPLOYEENUMBER);
                        mailBody = mailBody.Replace("#RMName#", _EmpConfModel.REPORTINGMANAGERNAME);
                        mailBody = mailBody.Replace("#DueDateConfirmation#", ((DateTime)_EmpConfModel.DueDate).ToString("dd/MM/yyyy"));
                        mailBody = mailBody.Replace("#RequestId#", Convert.ToString(_EmpConfModel.RequestId));
                        mailBody = mailBody.Replace("#ApprovalHistory#", App_History);


                        MailConfig objMail = new MailConfig();
                        int CreatedUser_EmpConf = ApprovalHistoryList.Count - 1;
                        email_subject = Convert.ToString(dr["Subject"]);

                        if (attachbytes_Common != null)
                        {
                            if (EmpSend == false)
                            {

                                if (_EmpConfModel.RecoType != "3")
                                {
                                    to_mails = _EmpConfModel.EMAILID; //Emp Mail
                                    cc_mails = _EmpConfModel.BUHREMAILID + ',' + ApprovalHistoryList[CreatedUser_EmpConf].Email + ',' + "hrssc@suzlon.com"; //HR, RM, HRSC
                                }
                                EmpSend = true;

                            }
                            else
                            {
                                to_mails = _EmpConfModel.BUHREMAILID; // HR
                                cc_mails = ApprovalHistoryList[CreatedUser_EmpConf].Email + ',' + "hrssc@suzlon.com"; // RM,HRSSC
                                EmpSend = false;
                            }
                        }
                        else
                        {
                            to_mails = _EmpConfModel.BUHREMAILID; //HR Mail
                        }
                        bcc_mails = "nanasaheb.mindnerves@suzlon.com";
                        objMail.SendMail_EmpConfirmation(email_subject, mailBody, to_mails, cc_mails, bcc_mails, attachName_EC, attachstream_EC, attachName_EC_Common, attachstream_EC_Common, EmpSend);
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public bool SendMail_EmpConfirmation(string subject, string body, string mailTO, string mailCC, string mailBCC = null, string AttachmentFileName = null, byte[] attachmentStream = null, string AttachmentFileName_Common = null, byte[] attachmentStream_Common = null, bool EmpSend = false)
        {
            try
            {
                MailMessage msg = new MailMessage();
                msg.From = new MailAddress(Convert.ToString(ConfigurationManager.AppSettings["AppAlertMailID"]), ConfigurationManager.AppSettings["AppAlertName"].ToString());
                if (!String.IsNullOrEmpty(mailTO) && mailTO.Contains(","))
                {
                    string[] mailTo = mailTO.Split(',');
                    for (int i = 0; i < mailTo.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailTo[i]))
                            msg.To.Add(Convert.ToString(mailTo[i].Trim()));
                    }
                }
                else if (!String.IsNullOrEmpty(mailTO))
                {
                    msg.To.Add(Convert.ToString(mailTO));
                }

                if (!String.IsNullOrEmpty(mailCC) && mailCC.Contains(","))
                {
                    string[] mailCc = mailCC.Split(',');
                    for (int i = 0; i < mailCc.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailCc[i]))
                            msg.CC.Add(Convert.ToString(mailCc[i].Trim()));
                    }
                }
                else if (!String.IsNullOrEmpty(mailCC))
                {
                    msg.CC.Add(Convert.ToString(mailCC));
                }

                //
                if (!String.IsNullOrEmpty(mailBCC) && mailBCC.Contains(","))
                {
                    string[] mailBCc = mailBCC.Split(',');
                    for (int i = 0; i < mailBCc.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailBCc[i]))
                            msg.Bcc.Add(Convert.ToString(mailBCc[i].Trim()));
                    }
                }
                else if (!String.IsNullOrEmpty(mailBCC))
                {
                    msg.Bcc.Add(Convert.ToString(mailBCC));
                }
                //

                msg.Subject = subject;
                msg.Body = body;
                msg.IsBodyHtml = true;
                if (!string.IsNullOrEmpty(AttachmentFileName))
                {
                    Attachment att = new Attachment(new MemoryStream(attachmentStream), AttachmentFileName);
                    msg.Attachments.Add(att);
                }

                if (EmpSend == false)
                {
                    if (!string.IsNullOrEmpty(AttachmentFileName_Common))
                    {
                        Attachment att_Common = new Attachment(new MemoryStream(attachmentStream_Common), AttachmentFileName_Common);
                        msg.Attachments.Add(att_Common);
                    }
                }
                SmtpClient client = new SmtpClient(Convert.ToString(ConfigurationManager.AppSettings["SMTPClient"]));
                client.Port = 25;
                ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                client.Send(msg);
                client.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        #endregion

        #region Price Change Mail
        public void SendMailForPriceChange(PriceChangeModel _priceChange)
        {
            try
            {
                string to_mails = string.Empty;
                string cc_mails = string.Empty;
                string bcc_mails = string.Empty;
                string email_subject = string.Empty;
                string attachstream = string.Empty;
                string attachName = string.Empty;
                bool Requstor = true;
                bool Approver = true;
                bool Creator = true;
                string PriceChange_History = string.Empty;

                //Approval History Table create
                PriceChangeDAL objpricechange = new PriceChangeDAL();
                List<ApprovalHistory_PriceChange> PriceChangeHistoryList = new List<ApprovalHistory_PriceChange>();
                PriceChangeHistoryList = objpricechange.GetApprovalHistory_PriceChange(_priceChange.RequestId);
                if (PriceChangeHistoryList != null)
                {
                    PriceChange_History += "<table width='100%' border='1' cellspacing='0' cellpadding='0'>";
                    PriceChange_History += "<tbody><tr align='center' style='background-color:#EEEEEE;'><td><b>Status Changed By</b></td><td><b>Date Time Of Change </b></td><td><b>Request Status</b></td><td><b>Comments</b></td></tr>";

                    for (int i = 0; i < PriceChangeHistoryList.Count; i++)
                    {
                        PriceChange_History += "<td>  " + PriceChangeHistoryList[i].EmpName + "</td>";
                        PriceChange_History += "<td> " + PriceChangeHistoryList[i].CreatedOn + "</td>";
                        PriceChange_History += "<td>" + PriceChangeHistoryList[i].Status + "</td>";
                        PriceChange_History += "<td> " + PriceChangeHistoryList[i].Remarks + "</td></tr>";
                    }

                    PriceChange_History += "</tbody></table>";
                }
                //Close

                List<SqlParameter> param = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType=SqlDbType.BigInt, Value= _priceChange.RequestId},
            };

                DataTable dt = dbConn.ExecuteReader("USP_Get_AE_MailTemplate", param);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        string mailBody = dr["Body"].ToString();
                        //Requestor-Current User
                        mailBody = mailBody.Replace("#Requester#", _priceChange.UserName);
                        mailBody = mailBody.Replace("#EmpName#", _priceChange.UserName);
                        mailBody = mailBody.Replace("#RequestId#", Convert.ToString(_priceChange.RequestId));
                        mailBody = mailBody.Replace("#SelectedApprover#", _priceChange.UserName + ('(' + _priceChange.CurrentUserEmailId + ')'));

                        if (_priceChange.Status == "9") //Submitted
                        {
                            mailBody = mailBody.Replace("#Approver#", _priceChange.Approvals[0].ApproverName);
                            mailBody = mailBody.Replace("#NextApproval#", _priceChange.Approvals[0].ApproverName + ('(' + _priceChange.Approvals[0].ApproverEmail + ')'));
                        }
                        else if (_priceChange.Status == "5") //Approved
                        {
                            mailBody = mailBody.Replace("#Approver#", _priceChange.NextApproverName);
                            mailBody = mailBody.Replace("#NextApproval#", _priceChange.NextApproverName + ('(' + _priceChange.NextApproverEmail + ')'));
                        }


                        mailBody = mailBody.Replace("#PriceChangeHistory#", PriceChange_History);
                        mailBody = mailBody.Replace("#VendorId#", _priceChange.VendorCode.ToString());
                        mailBody = mailBody.Replace("#VendorName#", _priceChange.VendorName);


                        //CreatedUser
                        int CreatedUser = PriceChangeHistoryList.Count - 1;
                        mailBody = mailBody.Replace("#CreatedUser#", PriceChangeHistoryList[CreatedUser].EmpName);

                        MailConfig objMail = new MailConfig();
                        email_subject = Convert.ToString(dr["MSubject"]);

                        if (_priceChange.Status == "9") //Submitted
                        {
                            if (Requstor == true)
                            {
                                to_mails = _priceChange.CurrentUserEmailId; //get Current user mail
                                Requstor = false;
                            }
                            else
                            {
                                to_mails = _priceChange.Approvals[0].ApproverEmail; //get approver user mail
                            }
                        }
                        else if (_priceChange.Status == "5") //Approved
                        {

                            if (Approver == true)
                            {
                                to_mails = _priceChange.NextApproverEmail; //get Next approver user mail
                                Approver = false;
                            }
                            else if (Creator == true)
                            {
                                to_mails = PriceChangeHistoryList[CreatedUser].Email; //get Creator mail
                                Creator = false;
                            }
                        }
                        else if (_priceChange.Status == "4") //Rejected
                        {

                            to_mails = PriceChangeHistoryList[CreatedUser].Email; //get Creator mail

                        }
                        else if (_priceChange.Status == "7") //Closed
                        {

                            to_mails = PriceChangeHistoryList[CreatedUser].Email; //get Creator mail

                        }
                        else if (_priceChange.Status == "13") //Need Amendment
                        {

                            to_mails = PriceChangeHistoryList[CreatedUser].Email; //get Creator mail

                        }
                        objMail.SendMail(email_subject, mailBody, to_mails, cc_mails, bcc_mails, attachName, null);
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public void SendErrorMail(string errormsg, string erromethodName,long RequestId)
        {
            try
            {
                string to_mails = string.Empty;
                string cc_mails = string.Empty;
                string bcc_mails = string.Empty;
                string email_subject = string.Empty;
                string attachstream = string.Empty;
                string attachName = string.Empty;
                string PriceChange_History = string.Empty;

                bcc_mails = "sushant.mindnerves@suzlon.com,rajendra.kernayak@suzlon.com"; //get Current user mail

                string mailBody =
                    "InfoMessage: " + errormsg + "\r\n" +
                    "Method Name: " + erromethodName + "\r\n" +
                    "Request No: " + RequestId;

                MailConfig objMail = new MailConfig();
                objMail.SendMail("InforAlert", mailBody, "sushant.mindnerves@suzlon.com", cc_mails, bcc_mails, attachName, null);

            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public void SendMailForPriceChange_SapPosting(PriceChangeModel _priceChange, string SapPostingMessage)
        {
            try
            {
                string to_mails = string.Empty;
                string cc_mails = string.Empty;
                string bcc_mails = string.Empty;
                string email_subject = string.Empty;
                string attachstream = string.Empty;
                string attachName = string.Empty;
                bool Requstor = true;
                string PriceChange_History = string.Empty;
                string SapMessage = string.Empty;
                //Approval History Table create
                PriceChangeDAL objpricechange = new PriceChangeDAL();
                List<ApprovalHistory_PriceChange> PriceChangeHistoryList = new List<ApprovalHistory_PriceChange>();
                PriceChangeHistoryList = objpricechange.GetApprovalHistory_PriceChange(_priceChange.RequestId);
                if (PriceChangeHistoryList != null)
                {
                    PriceChange_History += "<table width='100%' border='1' cellspacing='0' cellpadding='0'>";
                    PriceChange_History += "<tbody><tr align='center' style='background-color:#EEEEEE;'><td><b>Status Changed By</b></td><td><b>Date Time Of Change </b></td><td><b>Request Status</b></td><td><b>Comments</b></td></tr>";


                    PriceChange_History += "<tr><td>  SAP Adapter </td>";
                    PriceChange_History += "<td> " + PriceChangeHistoryList[0].CreatedOn + "</td>";
                    PriceChange_History += "<td> Success </td>";
                    PriceChange_History += "<td> " + SapPostingMessage + "</td></tr>";

                    for (int i = 0; i < PriceChangeHistoryList.Count; i++)
                    {
                        PriceChange_History += "<tr><td>  " + PriceChangeHistoryList[i].EmpName + "</td>";
                        PriceChange_History += "<td> " + PriceChangeHistoryList[i].CreatedOn + "</td>";
                        PriceChange_History += "<td>" + PriceChangeHistoryList[i].Status + "</td>";
                        PriceChange_History += "<td> " + PriceChangeHistoryList[i].Remarks + "</td></tr>";
                    }

                    PriceChange_History += "</tbody></table>";
                }

                //for (int i = 0; i < _priceChange.MaterialDetails.Count; i++)
                //{
                //    string[] MaterialName = _priceChange.MaterialDetails[i].MaterialName.Split('(');
                //    string MaterialCode = MaterialName[0].ToString().Trim();

                //    SapMessage += "SAP Status: 1.Info - record 5300385453 of material " + MaterialCode + " purch.org " + _priceChange.PurchaseOrgCode + " of plant " + _priceChange.PlantCode + " price changed to " + _priceChange.MaterialDetails[i].BPBuyerRecommended + " INR";
                //}

                SapMessage = "SAP Status: " + SapPostingMessage + "";


                string mailBody = @" Dear <b>#CreatedUser#</b>, <BR><BR>Your Request for approval of Material Price Change for Vendor ""#VendorId# (#VendorName#)"" has been successfully processed and corresponding info records has been updated successfully.<BR><BR> #SAPDATA#  <BR><BR> Your request id is: <b>#RequestId#</b><BR><BR> <b> Workflow Status</b><BR>#PriceChangeHistory#<BR><BR> Thanks & Regards, <BR>.Net Admin. <BR><BR><b>Note:</b> This is a system-generated e-mail. Please DO NOT reply to it.<br><br>If You have any query please log a call on <b><a href=""https://uat-int.suzlon.com/ITHelpdesk"">IT Help Desk</a></b>. Select Request Area Node as 'Request Area' as ""IT Applications->.NET->Price Change"".You can directly copy and paste the same into Request Area.";

                mailBody = mailBody.Replace("#Requester#", _priceChange.UserName);
                mailBody = mailBody.Replace("#RequestId#", Convert.ToString(_priceChange.RequestId));
                mailBody = mailBody.Replace("#PriceChangeHistory#", PriceChange_History);
                mailBody = mailBody.Replace("#VendorId#", _priceChange.VendorCode.ToString());
                mailBody = mailBody.Replace("#VendorName#", _priceChange.VendorName);
                mailBody = mailBody.Replace("#SAPDATA#", SapMessage);



                //CreatedUser
                int CreatedUser = PriceChangeHistoryList.Count - 1;
                mailBody = mailBody.Replace("#CreatedUser#", PriceChangeHistoryList[CreatedUser].EmpName);


                email_subject = "Vendor Price Change: Approval 4 Req No:" + _priceChange.RequestId + "";

                if (Requstor == true)
                {                    
                    bcc_mails = "sushant.mindnerves@suzlon.com,rajendra.kernayak@suzlon.com"; //get Current user mail
                    to_mails = PriceChangeHistoryList[CreatedUser].Email + ',' + ConfigurationManager.AppSettings["MailTo_SAPPost"].ToString();   // To -Requestor and Assigned by Web Config in SAP Post Time
                    cc_mails = ConfigurationManager.AppSettings["MailCC_SAPPost"].ToString();  // cc in SAP Post Time
                    Requstor = false;

                }

                else
                {
                    //bcc_mails = "nanasaheb.mindnerves@suzlon.com"; //get Creator mail
                    //to_mails = PriceChangeHistoryList[CreatedUser].Email; //get Creator mail
                }

                MailConfig objMail = new MailConfig();
                objMail.SendMail(email_subject, mailBody, to_mails, cc_mails, bcc_mails, attachName, null);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        #endregion
    }
}