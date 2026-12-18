using SEZWebAPI.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using SEZWebAPI.Models;
using Newtonsoft.Json;
using System.IO;
using System.Net.Http.Headers;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using SavWFStagingPost;
using CommonLibrary;

namespace SEZWebAPI.Controllers
{
    public class ExpenseReimbursementController : ApiController
    {
        ExpenseReimbursementDAL ObjDALExpRem = null;
        DBConnection SezConn = null;
        public ExpenseReimbursementController()
        {
            // ClsPostingToSAP _Obj_SAP_Post = new ClsPostingToSAP(Convert.ToInt64(90));
            // dynamic _ResultsJson = _Obj_SAP_Post.Post_Request_To_SAP();
            this.ObjDALExpRem = new ExpenseReimbursementDAL();
            this.SezConn = new DBConnection();
        }

        [ActionName("GetVehicleReimburseType")]
        public IHttpActionResult GetVehicleReimburseType()
        {
            return Ok(ObjDALExpRem.GetVehicleReimburseType());
        }

        [ActionName("GetFuelReimbursementRate")]
        public IHttpActionResult GetFuelReimbursementRate()
        {
            return Ok(ObjDALExpRem.GetFuelReimbursementRate());
        }

        [ActionName("GetConveyanceReimbursement")]
        public IHttpActionResult GetConveyanceReimbursement(string RequestId)
        {
            return Ok(ObjDALExpRem.GetConveyanceReimbursement(RequestId));
        }

        [ActionName("GetOtherReimbursement")]
        public IHttpActionResult GetOtherReimbursement(string RequestId)
        {
            return Ok(ObjDALExpRem.GetOtherReimbursement(RequestId));
        }

        [ActionName("GetMobileReimbursement")]
        public IHttpActionResult GetMobileReimbursement(string RequestId)
        {
            return Ok(ObjDALExpRem.GetMobileReimbursement(RequestId));
        }

        [ActionName("GetReimbursementRequestDeatils")]
        public IHttpActionResult GetReimbursementRequestDeatils(string RequestId)
        {
            ClsExpenseReimbursement OblReqDetails = new ClsExpenseReimbursement();
            OblReqDetails.lstConveyanceReimbursement = ObjDALExpRem.GetConveyanceReimbursement(RequestId);
            OblReqDetails.lstMobileReimbursement = ObjDALExpRem.GetMobileReimbursement(RequestId);
            OblReqDetails.lstOtherReimbursement = ObjDALExpRem.GetOtherReimbursement(RequestId);


            if (OblReqDetails != null && OblReqDetails.lstConveyanceReimbursement != null &&
                OblReqDetails.lstConveyanceReimbursement.Count > 0 &&
                OblReqDetails.lstConveyanceReimbursement[0].IsSuccess == "success")
            {
                OblReqDetails.InitiatorEmpCode = OblReqDetails.lstConveyanceReimbursement[0].InitiatorEmpCode;
                OblReqDetails.InitiatorDomainId = OblReqDetails.lstConveyanceReimbursement[0].CreatedByDomainId;
                OblReqDetails.CreatedOn = OblReqDetails.lstConveyanceReimbursement[0].CreatedOn;

            }
            else if (OblReqDetails != null && OblReqDetails.lstOtherReimbursement != null &&
                OblReqDetails.lstOtherReimbursement.Count > 0 &&
                OblReqDetails.lstOtherReimbursement[0].IsSuccess == "success")
            {
                OblReqDetails.InitiatorEmpCode = OblReqDetails.lstOtherReimbursement[0].InitiatorEmpCode;
                OblReqDetails.InitiatorDomainId = OblReqDetails.lstOtherReimbursement[0].CreatedByDomainId;
                OblReqDetails.CreatedOn = OblReqDetails.lstOtherReimbursement[0].CreatedOn;
            }
            else if (OblReqDetails != null && OblReqDetails.lstMobileReimbursement != null &&
               OblReqDetails.lstMobileReimbursement.Count > 0 &&
               OblReqDetails.lstMobileReimbursement[0].IsSuccess == "success")
            {
                OblReqDetails.InitiatorEmpCode = OblReqDetails.lstMobileReimbursement[0].InitiatorEmpCode;
                OblReqDetails.InitiatorDomainId = OblReqDetails.lstMobileReimbursement[0].CreatedByDomainId;
                OblReqDetails.CreatedOn = OblReqDetails.lstMobileReimbursement[0].CreatedOn;
            }



            return Ok(OblReqDetails);
        }

        [ActionName("GetMobileExpenseLimit")]
        public IHttpActionResult GetMobileExpenseLimit(string EmpCode)
        {
            return Ok(ObjDALExpRem.GetMobileExpenseLimit(EmpCode));
        }

        [ActionName("InsertExpenseReimbursement")]
        public IHttpActionResult InsertExpenseReimbursement(ClsExpenseReimbursement _ExpRModel)
        {
            byte[] attachbytes = null;
            bool IsMobLExceed = true;
            bool IsSelfApproved = false;
            string sMessage = string.Empty;
            string _RequestHTML = string.Empty;
            string JsonRequestData = string.Empty;
            string JsonRequestDetailsData = string.Empty;
            string JsonConveyanceReimData = string.Empty;
            string JsonOtherReimData = string.Empty;
            string JsonMobileReimData = string.Empty;

            _ExpRModel.ProcessId = Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Process_Types.Expense_Reimbursment));
            _ExpRModel.StatusId = Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Saved_1));

            ClsResponse sResponse = null;
            if (_ExpRModel != null &&
                !string.IsNullOrEmpty(_ExpRModel.CurrentUserDomainId) &&
                !string.IsNullOrEmpty(_ExpRModel.InitiatorEmpCode)
                )
            {
                //
                sResponse = new ClsResponse();
                sResponse = CheckMobile(_ExpRModel);
                if (sResponse.IsSuccess == "success")
                {
                    sResponse = new ClsResponse();
                    sResponse = CheckMobiDuplicate(_ExpRModel);
                    if (sResponse.IsSuccess == "success")
                    {
                        sResponse = new ClsResponse();
                        sResponse = CheckConvDuplicate(_ExpRModel);
                        if (sResponse.IsSuccess == "success")
                        {
                            sResponse = new ClsResponse();
                            sResponse = CheckOthrDuplicate(_ExpRModel);
                            if (sResponse.IsSuccess == "success")
                            {
                                List<ClsEmployeeReportingLine> lstReportingLine = new List<ClsEmployeeReportingLine>();
                                lstReportingLine = ObjDALExpRem.GetEmployeeReportingLine(Convert.ToString(_ExpRModel.InitiatorEmpCode));

                                if (ObjDALExpRem.checkIsExistForSelfApprove(_ExpRModel.CurrentUserDomainId))
                                {
                                    IsSelfApproved = true;
                                }

                                if ((lstReportingLine != null && lstReportingLine.Count > 1) || IsSelfApproved==true)
                                {
                                    _ExpRModel.InitiatorName = Convert.ToString(lstReportingLine[0].Firstname) + " " + Convert.ToString(lstReportingLine[0].LastName);
                                    _ExpRModel.CostCenterCode = Convert.ToString(lstReportingLine[0].CostCenter);
                                    _ExpRModel.InitiatorPlace = Convert.ToString(lstReportingLine[0].NameOfLocation);
                                    _ExpRModel.InitiatorEmailId = _ExpRModel.CurrentUserEmailId;
                                    //Added By Prashant Start
                                    if (lstReportingLine != null && lstReportingLine.Count > 1)
                                    {
                                        _ExpRModel.NextUser = lstReportingLine?.Skip(1)?.FirstOrDefault().ReportingUsrid;
                                        _ExpRModel.NextUserName = Convert.ToString(lstReportingLine?.Skip(1)?.FirstOrDefault().Firstname) + " " + Convert.ToString(lstReportingLine?.Skip(1)?.FirstOrDefault().LastName);
                                        _ExpRModel.NextUserEmailId = Convert.ToString(lstReportingLine?.Skip(1)?.FirstOrDefault().EmailId);
                                    }
                                    //End
                                    //_ExpRModel.LastApproverNotCashierName = Convert.ToString(lstReportingLine?.Skip(1)?.FirstOrDefault().Firstname) + " " + Convert.ToString(lstReportingLine?.Skip(1)?.FirstOrDefault().LastName);

                                    ClsManageRequest ClsReq = new ClsManageRequest();
                                    ClsReq.RequestId = _ExpRModel.RequestId;
                                    ClsReq.CurrentUser = _ExpRModel.CurrentUserDomainId.ToLower();
                                    //Added By Prashant Start
                                    if (lstReportingLine != null && lstReportingLine.Count > 1)
                                    {
                                        ClsReq.NextUser = _ExpRModel.NextUser.ToLower();
                                    }
                                    //End
                                    ClsReq.ProcessId = Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Process_Types.Expense_Reimbursment));
                                    ClsReq.StatusId = Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Saved_1));

                                    if (_ExpRModel.lstMobileReimbursement.Count > 0 && _ExpRModel.lstConveyanceReimbursement.Count == 0 && _ExpRModel.lstOtherReimbursement.Count == 0)
                                    {
                                        var _ExceedCount = _ExpRModel.lstMobileReimbursement.Where(x => x.IsRequestForExcess == true).ToList().Count;
                                        if (_ExceedCount == 0)
                                        {
                                            IsMobLExceed = false;
                                            var lstfinalApprover = ObjDALExpRem.GetExprFinalApproverOrCasherDetails();
                                            ClsReq.NextUser = lstfinalApprover[0].DomainId.ToString().ToLower();
                                            ClsReq.StatusId = Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Pending_for_approval_2));
                                        }
                                    }

                                    if (ObjDALExpRem.checkIsExistForSelfApprove(_ExpRModel.CurrentUserDomainId))
                                    {
                                        IsSelfApproved = true;
                                        var lstfinalApprover = ObjDALExpRem.GetExprFinalApproverOrCasherDetails();
                                        ClsReq.NextUser = lstfinalApprover[0].DomainId.ToString().ToLower();
                                        ClsReq.StatusId = Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Pending_for_approval_2));
                                    }

                                    ClsManageRequestDetails ClsRequestDetails = new ClsManageRequestDetails();
                                    ClsRequestDetails.Name = _ExpRModel.CurrentUserName;
                                    ClsRequestDetails.EmpCode = (_ExpRModel.CurrentUserEmpCode == null || Convert.ToString(_ExpRModel.CurrentUserEmpCode) == "" || Convert.ToString(_ExpRModel.CurrentUserEmpCode) == "undefined") ? 0 : Convert.ToInt64(_ExpRModel.CurrentUserEmpCode);
                                    ClsRequestDetails.DomainId = _ExpRModel.CurrentUserDomainId;
                                    ClsRequestDetails.EmailId = _ExpRModel.CurrentUserEmailId;
                                    ClsRequestDetails.UserType = ClsEnum.ExpR_User_Action_Types.Initiator;

                                    if (ClsReq != null && !string.IsNullOrEmpty(ClsReq.CurrentUser))
                                    {
                                        JsonRequestData = JsonConvert.SerializeObject(ClsReq);
                                    }

                                    if (ClsRequestDetails != null && !string.IsNullOrEmpty(ClsRequestDetails.DomainId))
                                    {
                                        JsonRequestDetailsData = JsonConvert.SerializeObject(ClsRequestDetails);
                                    }

                                    if (_ExpRModel.lstConveyanceReimbursement != null && _ExpRModel.lstConveyanceReimbursement.Count > 0)
                                    {
                                        JsonConveyanceReimData = JsonConvert.SerializeObject(_ExpRModel.lstConveyanceReimbursement);
                                    }

                                    if (_ExpRModel.lstOtherReimbursement != null && _ExpRModel.lstOtherReimbursement.Count > 0)
                                    {
                                        JsonOtherReimData = JsonConvert.SerializeObject(_ExpRModel.lstOtherReimbursement);
                                    }

                                    if (_ExpRModel.lstMobileReimbursement != null && _ExpRModel.lstMobileReimbursement.Count > 0)
                                    {
                                        JsonMobileReimData = JsonConvert.SerializeObject(_ExpRModel.lstMobileReimbursement);
                                    }

                                    if (string.IsNullOrEmpty(JsonConveyanceReimData) && string.IsNullOrEmpty(JsonOtherReimData) && string.IsNullOrEmpty(JsonMobileReimData))
                                    {
                                        sResponse = new ClsResponse
                                        {
                                            IsSuccess = "fail",
                                            sMessage = "Invalid Reimbursement Json data"
                                        };
                                    }
                                    else
                                    {

                                        if (!string.IsNullOrEmpty(JsonRequestData))
                                        {
                                            string RequestId = ClsReq.RequestId;
                                            sMessage = ObjDALExpRem.InsertExpenseReimbursement(ref RequestId,
                                                ClsReq.CurrentUser,
                                                _ExpRModel.InitiatorEmpCode,
                                                JsonRequestData,
                                                JsonRequestDetailsData,
                                                JsonConveyanceReimData,
                                                JsonOtherReimData,
                                                JsonMobileReimData);

                                            if (sMessage == "success")
                                            {
                                                sResponse = new ClsResponse
                                                {
                                                    IsSuccess = "success",
                                                    sMessage = "Reimbursement request raised successfuly..!"
                                                };
                                                _ExpRModel.RequestId = RequestId;
                                                _RequestHTML = ObjDALExpRem.GetRequstBill(_ExpRModel);
                                                MailConfig objMail = new MailConfig();
                                                if (IsSelfApproved)
                                                {
                                                    objMail.sendSelfApproveExpenseMail(_ExpRModel);
                                                }
                                                else if (IsMobLExceed)
                                                {
                                                    objMail.SendMailForExpenseRem(_ExpRModel, ClsReq.StatusId, null, _RequestHTML);
                                                }
                                                else
                                                {
                                                    GeneratePDF objpdf = new GeneratePDF();
                                                    attachbytes = objpdf.ExpenseMobileWithinLimitReimbursement(_ExpRModel);
                                                    objMail.SendMailForExpenseRemWithinLimit(_ExpRModel, ClsReq.StatusId, attachbytes);
                                                }

                                                ClsActivityLog logAct = new ClsActivityLog();
                                                logAct.ProcessName = Convert.ToString(ClsEnum.ExpR_User_Process_Types.Expense_Reimbursment);
                                                logAct.RequestId = _ExpRModel.RequestId;
                                                logAct.StatusId = _ExpRModel.StatusId;
                                                logAct.LogDescription = Convert.ToString(ClsEnum.ExpR_User_Activity_Log_Actions.Request_Raised_By_Initiator);
                                                logAct.CurrentUser = ClsReq.CurrentUser;
                                                logAct.Remarks = "";
                                                ObjDALExpRem.InsertActivityLog(logAct);
                                            }
                                            else
                                            {
                                                sResponse = new ClsResponse
                                                {
                                                    IsSuccess = "fail",
                                                    sMessage = sMessage
                                                };
                                            }
                                        }
                                        else
                                        {

                                            sResponse = new ClsResponse
                                            {
                                                IsSuccess = "fail",
                                                sMessage = "Invalid Request Json data"
                                            };
                                        }
                                    }
                                }
                                else
                                {
                                    //reporting line not found...
                                }
                            }
                            else
                            {
                                //duplicate other bill number
                            }
                        }
                        else
                        {
                            //duplicate convey bill number
                        }
                    }
                    else
                    {
                        //duplicate mobile bill number
                    }
                }
                else
                {
                    ////alrady reimburse for this month and year for this mobile number
                }
                //
            }
            else
            {
                sResponse = new ClsResponse
                {
                    IsSuccess = "fail",
                    sMessage = "Invalid Reimbursement data"
                };
            }

            return Ok(sResponse);
        }


        [ActionName("SubmitExpenseReimbursement")]
        public IHttpActionResult SubmitExpenseReimbursement(ClsExpenseReimbursement _ExpRModel)
        {
            string sMessage = string.Empty;
            string _RequestHTML = string.Empty;
            bool IsSelfApproved = false;
            //decimal TotalBillAmountMobR = 0;
            //decimal TotalBillAmountConR = 0;
            //decimal TotalBillAmountOthR = 0;

            byte[] attachbytes = null;
            string JsonRequestData = string.Empty;
            string JsonRequestDetailsData = string.Empty;
            string JsonConveyanceReimData = string.Empty;
            string JsonOtherReimData = string.Empty;
            string JsonMobileReimData = string.Empty;
            ClsExpenseReimbursementWrapper lstRequestData = new ClsExpenseReimbursementWrapper();
            ClsResponse sResponse = null;

            if (_ExpRModel != null &&
                !string.IsNullOrEmpty(_ExpRModel.CurrentUserDomainId) &&
                !string.IsNullOrEmpty(_ExpRModel.InitiatorEmpCode)
                )
            {

                ClsActivityLog logAct = new ClsActivityLog();
                logAct.ProcessName = Convert.ToString(ClsEnum.ExpR_User_Process_Types.Expense_Reimbursment);
                logAct.Remarks = "";
                logAct.RequestId = _ExpRModel.RequestId;
                logAct.CurrentUser = _ExpRModel.CurrentUserDomainId;

                _ExpRModel.IsGeneratePdf = false;
                List<ClsExpApproverDetails> lstfinalApprover = new List<ClsExpApproverDetails>();
                lstfinalApprover = ObjDALExpRem.GetExprFinalApproverOrCasherDetails();
                if (lstfinalApprover != null && lstfinalApprover.Count > 0 && lstfinalApprover[0].IsSuccess == "success")
                {
                    List<ClsEmployeeReportingLine> lstReportingLine = new List<ClsEmployeeReportingLine>();
                    lstReportingLine = ObjDALExpRem.GetEmployeeReportingLine(Convert.ToString(_ExpRModel.InitiatorEmpCode));

                    if (ObjDALExpRem.checkIsExistForSelfApprove(_ExpRModel.InitiatorDomainId))
                    {
                        IsSelfApproved = true;
                    }

                    if ((lstReportingLine != null && lstReportingLine.Count > 1)|| IsSelfApproved==true)
                    {
                        _ExpRModel.InitiatorName = lstReportingLine[0].Firstname + " " + lstReportingLine[0].LastName;// +" (" +lstReportingLine[0].EmpCode+")";
                        _ExpRModel.CostCenterCode = Convert.ToString(lstReportingLine[0].CostCenter);
                        _ExpRModel.InitiatorPlace = Convert.ToString(lstReportingLine[0].NameOfLocation);
                        _ExpRModel.InitiatorEmailId = Convert.ToString(lstReportingLine[0].EmailId);

                        ClsManageRequest ClsReq = new ClsManageRequest();
                        ClsReq.RequestId = _ExpRModel.RequestId;
                        ClsReq.CurrentUser = _ExpRModel.CurrentUserDomainId.ToLower();

                        ClsManageRequestDetails ClsRequestDetails = new ClsManageRequestDetails();
                        ClsRequestDetails.Name = _ExpRModel.CurrentUserName;
                        ClsRequestDetails.EmpCode = (_ExpRModel.CurrentUserEmpCode == null || Convert.ToString(_ExpRModel.CurrentUserEmpCode) == "") ? 0 : Convert.ToInt64(_ExpRModel.CurrentUserEmpCode);
                        ClsRequestDetails.DomainId = _ExpRModel.CurrentUserDomainId;
                        ClsRequestDetails.EmailId = _ExpRModel.CurrentUserEmailId;

                        List<ClsExpApproverDetails> IsThisfinalApprover = lstfinalApprover.Where(m => m.DomainId.ToLower() == _ExpRModel.CurrentUserDomainId.ToLower()).ToList();
                        //Checking it(Current User is) if final approver/Casher or not
                        if (IsThisfinalApprover != null && IsThisfinalApprover.Count > 0)
                        {
                            ClsReq.NextUser = _ExpRModel.CurrentUserDomainId.ToLower();
                            ClsRequestDetails.UserType = ClsEnum.ExpR_User_Action_Types.Cashier;
                            if (_ExpRModel.StatusId.ToLower() == "Accepted".ToLower())
                            {
                                //7	Approved //Request Accepted and closed by Casher / Final User
                                ClsReq.StatusId = Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Approved_5));
                                //_ExpRModel.LastApproverNotCashierName = lstReportingLine[1].Firstname + " " + lstReportingLine[1].LastName;
                                logAct.StatusId = Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Approved_5));
                                logAct.LogDescription = Convert.ToString(ClsEnum.ExpR_User_Activity_Log_Actions.Request_Completed_By_Cashier);
                            }
                            else
                            {
                                //Request Rejected by Casher / Final User
                                ClsReq.StatusId = Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Rejected_4));
                                logAct.StatusId = Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Rejected_4));
                                logAct.LogDescription = Convert.ToString(ClsEnum.ExpR_User_Activity_Log_Actions.Request_Rejected_By_Cashier);
                            }
                        }
                        else
                        {
                            //if current user is not final approver or casher then
                            List<ClsEmployeeReportingLine> lstSelRptLine = new List<ClsEmployeeReportingLine>();
                            lstSelRptLine = lstReportingLine.Where(m => m.ReportingUsrid.TrimStart(new Char[] { '0' }).ToLower() == _ExpRModel.CurrentUserDomainId.ToLower()).ToList();
                            //lstSelRptLine = lstReportingLine.Where(m => m.ReportingUsrid.ToLower() == "34116").ToList();
                            //lstSelRptLine = lstReportingLine.Where(m => m.ReportingUsrid.ToLower() == "mrupesh").ToList();
                            if (lstSelRptLine != null && lstSelRptLine.Count > 0)
                            {
                                if (lstSelRptLine[0].Grade.ToLower() == "s1" ||
                                    lstSelRptLine[0].Grade.ToLower() == "s2" ||
                                    lstSelRptLine[0].Grade.ToLower() == "s3" ||
                                        lstSelRptLine[0].Grade.ToLower() == "s4" ||
                                        lstSelRptLine[0].Grade.ToLower() == "d0" ||
                                        lstSelRptLine[0].Grade.ToLower() == "director"
                                    )
                                {
                                    if (lstReportingLine[1].Grade.ToLower() == "s1" ||
                                          lstReportingLine[1].Grade.ToLower() == "s2" ||
                                          lstReportingLine[1].Grade.ToLower() == "s3" ||
                                          lstReportingLine[1].Grade.ToLower() == "s4" ||
                                          lstReportingLine[1].Grade.ToLower() == "d0" ||
                                          lstReportingLine[1].Grade.ToLower() == "director")
                                    {
                                        ClsRequestDetails.UserType = ClsEnum.ExpR_User_Action_Types.Approver1;
                                    }
                                    else
                                    {
                                        ClsRequestDetails.UserType = ClsEnum.ExpR_User_Action_Types.Approver2;
                                    }

                                    if (_ExpRModel.StatusId.ToLower() == "Accepted".ToLower())
                                    {
                                        //5	Approved //Request Accepted by approver
                                        ClsReq.StatusId = Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Pending_for_approval_2));
                                        ClsReq.NextUser = lstfinalApprover[0].DomainId.ToLower();
                                        _ExpRModel.IsGeneratePdf = true;
                                        logAct.LogDescription = Convert.ToString(ClsEnum.ExpR_User_Activity_Log_Actions.Request_Approved_By_Approver) + " " + ClsRequestDetails.UserType;
                                        logAct.StatusId = Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Pending_for_approval_2));
                                    }
                                    else
                                    {
                                        //Request Rejected by Approver
                                        ClsReq.StatusId = Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Rejected_4));
                                        ClsReq.NextUser = _ExpRModel.CurrentUserDomainId.ToLower();
                                        logAct.LogDescription = Convert.ToString(ClsEnum.ExpR_User_Activity_Log_Actions.Request_Rejected_By_Approver) + " " + ClsRequestDetails.UserType;
                                        logAct.StatusId = Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Rejected_4));
                                    }
                                }
                                else
                                {
                                    //if current approver (current user grade is below then) s1 and exclude initiatior user
                                    lstSelRptLine = new List<ClsEmployeeReportingLine>();
                                    lstSelRptLine = lstReportingLine.Where(
                                        m => m.ReportingUsrid.TrimStart(new Char[] { '0' }).ToLower() != _ExpRModel.CurrentUserDomainId.ToLower() &&
                                        m.ReportingUsrid.ToLower() != lstReportingLine[0].ReportingUsrid.ToLower() &&
                                        (m.Grade.ToLower() == "s1" ||
                                         m.Grade.ToLower() == "s2" ||
                                         m.Grade.ToLower() == "s3" ||
                                         m.Grade.ToLower() == "s4" ||
                                         m.Grade.ToLower() == "d0" ||
                                         m.Grade.ToLower() == "director")
                                        ).OrderBy(n => n.Level).ToList();

                                    if (lstSelRptLine != null && lstSelRptLine.Count > 0)
                                    {
                                        ClsRequestDetails.UserType = ClsEnum.ExpR_User_Action_Types.Approver1;
                                        if (_ExpRModel.StatusId.ToLower() == "Accepted".ToLower())
                                        {
                                            //5	Approved //Request Accepted by approver
                                            ClsReq.StatusId = Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Pending_for_approval_8));
                                            ClsReq.NextUser = lstSelRptLine[0].ReportingUsrid.ToLower();
                                            _ExpRModel.NextUser = lstSelRptLine[0].ReportingUsrid.ToLower();
                                            _ExpRModel.NextUserName = Convert.ToString(lstSelRptLine[0].Firstname) + " " + Convert.ToString(lstSelRptLine[0].LastName);
                                            _ExpRModel.NextUserEmailId = Convert.ToString(lstSelRptLine[0].EmailId);
                                            logAct.LogDescription = Convert.ToString(ClsEnum.ExpR_User_Activity_Log_Actions.Request_Approved_By_Approver) + " " + "Approver1";
                                            logAct.StatusId = Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Pending_for_approval_8));
                                        }
                                        else
                                        {
                                            //Request Rejected by Approver
                                            ClsReq.StatusId = Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Rejected_4));
                                            ClsReq.NextUser = _ExpRModel.CurrentUserDomainId.ToLower();
                                            logAct.LogDescription = Convert.ToString(ClsEnum.ExpR_User_Activity_Log_Actions.Request_Rejected_By_Approver) + " " + "Approver1";
                                            logAct.StatusId = Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Rejected_4));
                                        }
                                    }
                                    else
                                    {
                                        //not found any user with grade in (s1, s2, s3, s4, d0, director) for this initator 
                                    }

                                }
                            }
                            else
                            {
                                //start: below lines and comments added by MrRtn on 17-may-2022
                                //if action perfomer is not in the reporting line don't allow to approver
                                //sResponse = new ClsResponse
                                //{
                                //    IsSuccess = "fail",
                                //    sMessage = "Invalid Request Json data"
                                //};
                                //return sResponse;
                                //end: below lines and comments added by MrRtn on 17-may-2022
                            }
                        }

                        if (ClsReq != null && !string.IsNullOrEmpty(ClsReq.CurrentUser))
                        {
                            JsonRequestData = JsonConvert.SerializeObject(ClsReq);
                        }

                        if (ClsRequestDetails != null && !string.IsNullOrEmpty(ClsRequestDetails.DomainId))
                        {
                            JsonRequestDetailsData = JsonConvert.SerializeObject(ClsRequestDetails);
                        }

                        if (_ExpRModel.lstMobileReimbursement != null && _ExpRModel.lstMobileReimbursement.Count > 0)
                        {
                            JsonMobileReimData = JsonConvert.SerializeObject(_ExpRModel.lstMobileReimbursement);

                            var lstMobR = _ExpRModel.lstMobileReimbursement.Where(x => x.IsAccepted == true).ToList();
                            _ExpRModel.AmountTotalMobR = lstMobR.Sum(x => x.ApprovedAmount);
                            _RequestHTML = string.Empty;
                            decimal TotalBillAmountMobR = _ExpRModel.lstMobileReimbursement.Sum(x => x.BillAmount);
                            decimal MobR_RejectedAmt = (TotalBillAmountMobR) - (_ExpRModel.AmountTotalMobR);
                            if (_ExpRModel.lstMobileReimbursement != null && _ExpRModel.lstMobileReimbursement.Count > 0)
                            {
                                var i = 0;
                                _RequestHTML += "<BR><BR><table  width='100%' border='1' cellspacing='0' cellpadding='0' style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt;'>" +
                                                   "<thead><tr align='center' style='background-color:#EEEEEE;'><td colspan='8'><b>Mobile(IOCP) Reimbursement</b></td></tr></thead><thead>" +
                                                    "<tr align='center' style='background-color:#EEEEEE;'>" +
                                                    "<td style='text-align: center;'>Sr No.</td>" +
                                                    "<td style='text-align: center;'>Month</td>" +
                                                    "<td style='text-align: center;'>Date</td>" +
                                                    "<td style='text-align: center;'>Bill No</td>" +
                                                    "<td style='text-align: center;'>Remarks</td>" +
                                                    "<td style='text-align: center;'>Bill Amount(Rs.)</td>" +
                                                    "<td style='text-align: center;'>Approve Amount(Rs.)</td>" +
                                                    "<td style='text-align: center;'>Approver Remarks</td>" +
                                                    "</tr></thead><tbody>";

                                foreach (var item in _ExpRModel.lstMobileReimbursement)
                                {
                                    i += 1;
                                    _RequestHTML += "<tr>" +
                                                "<td style='text-align: center;border : 1px solid;'>" + i + "</td>" +
                                                "<td style='text-align: center;border : 1px solid;'>" + item.Month + " - " + item.Year + "</td>" +
                                                "<td style='text-align: center;border : 1px solid;'>" + item.BillDate + "</td>" +
                                                "<td style='text-align: center;border : 1px solid;'>" + item.BillNumber + "</td>" +
                                                "<td style='text-align: center;border : 1px solid;'>" + item.Remarks.Replace("&", "&amp;") + "</td>" +
                                                "<td style='text-align: right;border : 1px solid;'>" + item.BillAmount.ToString("#,##0.00") + "</td>" +
                                                "<td style='text-align: right;border : 1px solid;'>" + item.ApprovedAmount.ToString("#,##0.00") + "</td>" +
                                                "<td style='text-align: center;border : 1px solid;'>" + item.ApproverRemarks.Replace("&", "&amp;").ToString() + "</td>" +
                                                "</tr>";
                                    if (ClsReq.StatusId == Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Approved_5)))
                                    {
                                        if (item.IsAccepted == true)
                                        {
                                            lstRequestData.telTotal = new List<TelDetails>();
                                            lstRequestData.telTotal.Add(new TelDetails
                                            {
                                                Glcode = Convert.ToString(item.Glcode),
                                                EmpID = Convert.ToString(_ExpRModel.InitiatorEmpCode),
                                                HeaderText = "Post By " + _ExpRModel.CurrentUserDomainId,
                                                TeleDesc = Convert.ToString(item.Remarks),
                                                ComCode = Convert.ToString(item.ComCode),
                                                TeleTotal = Convert.ToString(_ExpRModel.AmountTotalMobR)
                                            });
                                            lstRequestData.ComCode = Convert.ToString(item.ComCode);
                                        }
                                    }

                                }
                                _RequestHTML += "<tr><td  colspan='3' style='text-align: left; border:none;padding-right:5px;'><b>Mobile Requested Bills Total : " + TotalBillAmountMobR.ToString("#,##0.00") + "</b></td>" +
                                                "<td colspan='3' style='text-align: right; border:none;padding-right:5px;'><b>Mobile Rejected Bills Total : " + MobR_RejectedAmt.ToString("#,##0.00") + "</b></td>" +
                                                "<td  colspan='3' style='text-align: right; border:none;padding-right:5px;'><b>Mobile Approved Bills Total: " + _ExpRModel.AmountTotalMobR.ToString("#,##0.00") + "</b></td></tr></tbody></table>";
                            }
                        }

                        if (_ExpRModel.lstConveyanceReimbursement != null && _ExpRModel.lstConveyanceReimbursement.Count > 0)
                        {
                            JsonConveyanceReimData = JsonConvert.SerializeObject(_ExpRModel.lstConveyanceReimbursement);
                            var lstConR = _ExpRModel.lstConveyanceReimbursement.Where(x => x.IsAccepted == true).ToList();
                            _ExpRModel.AmountTotalConR = lstConR.Sum(x => x.ApprovedAmount);

                            decimal TotalBillAmountConR = _ExpRModel.lstConveyanceReimbursement.Sum(x => x.BillAmount);
                            decimal RejectedAmtTotal = (TotalBillAmountConR) - (_ExpRModel.AmountTotalConR);

                            if (_ExpRModel.lstConveyanceReimbursement != null && _ExpRModel.lstConveyanceReimbursement.Count > 0)
                            {
                                var i = 0;
                                _RequestHTML += "<BR><BR> <table  width='100%' border='1' cellspacing='0' cellpadding='0' style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt;'>" +
                                                   "<thead><tr align='center' style='background-color:#EEEEEE;'><td colspan='10'><b>Conveyance Reimbursement</b></td></tr></thead><thead>" +
                                                    "<tr align='center' style='background-color:#EEEEEE;'>" +
                                                      "<td style='text-align: center;'>Sr No.</td>" +
                                                      "<td style='text-align: center;'>Date</td>" +
                                                      "<td style='text-align: center;'>Bill No</td>" +
                                                      "<td style='text-align: center;'>Vehicle Type</td>" +
                                                      "<td style='text-align: center;'>Distance In Kms</td>" +
                                                      "<td style='text-align: center;'>Remarks</td>" +
                                                      "<td style='text-align: center;'>Bill Amount(Rs.)</td>" +
                                                      "<td style='text-align: center;'>Approve Amount(Rs.)</td>" +
                                                      "<td style='text-align: center;'>Approver Remarks</td>" +
                                                      "</tr></thead><tbody>";

                                foreach (var item in _ExpRModel.lstConveyanceReimbursement)
                                {

                                    i += 1;
                                    _RequestHTML += "<tr>" +
                                                "<td style='text-align: center;border : 1px solid;'>" + i + "</td>" +
                                                "<td style='text-align: center;border : 1px solid;'>" + item.JourneyDate + "</td>" +
                                                "<td style='text-align: center;border : 1px solid;'>" + item.BillNumber + "</td>" +
                                                "<td style='text-align: center;border : 1px solid;'>" + item.VehicleReimTypeName + "</td>" +
                                                "<td style='text-align: center;border : 1px solid;'>" + item.DistanceInKm + "</td>" +
                                                "<td style='text-align: center;border : 1px solid;'>" + item.Remarks.Replace("&", "&amp;") + "</td>" +
                                                "<td style='text-align: right;border : 1px solid;'>" + item.BillAmount.ToString("#,##0.00") + "</td>" +
                                                "<td style='text-align: right;border : 1px solid;'>" + item.ApprovedAmount.ToString("#,##0.00") + "</td>" +
                                                "<td style='text-align: center;border : 1px solid;'>" + item.ApproverRemarks.Replace("&", "&amp;").ToString() + "</td>" +
                                                "</tr>";

                                    if (ClsReq.StatusId == Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Approved_5)))
                                    {
                                        if (item.IsAccepted == true)
                                        {
                                            lstRequestData.convTotal = new List<ConvDetails>();
                                            lstRequestData.convTotal.Add(new ConvDetails
                                            {
                                                Glcode = Convert.ToString(item.Glcode),
                                                EmpID = Convert.ToString(_ExpRModel.InitiatorEmpCode),
                                                HeaderText = "Post By " + _ExpRModel.CurrentUserDomainId,
                                                ConvDesc = Convert.ToString(item.VehicleReimTypeName),
                                                ComCode = Convert.ToString(item.ComCode),
                                                ConvTotal = Convert.ToString(_ExpRModel.AmountTotalConR)
                                            });
                                            lstRequestData.ComCode = Convert.ToString(item.ComCode);
                                        }
                                    }
                                }
                                _RequestHTML += "<tr><td colspan='3' style='text-align: left; border:none;padding-right:5px;'><b>Conveyance Requested Bills Total : " + TotalBillAmountConR.ToString("#,##0.00") + "</b></td>" +
                                                "<td colspan='3' style='text-align: right; border:none;padding-right:5px;'><b>Conveyance Rejected Bills Total : " + RejectedAmtTotal.ToString("#,##0.00") + "</b></td>" +
                                                "<td colspan='3' style='text-align: right; border:none;padding-right:5px;'><b>Conveyance Approved Bills Total : " + _ExpRModel.AmountTotalConR.ToString("#,##0.00") + "</b></td></tr></tbody></table>";

                            }
                        }

                        if (_ExpRModel.lstOtherReimbursement != null && _ExpRModel.lstOtherReimbursement.Count > 0)
                        {
                            JsonOtherReimData = JsonConvert.SerializeObject(_ExpRModel.lstOtherReimbursement);
                            var lstOthR = _ExpRModel.lstOtherReimbursement.Where(x => x.IsAccepted == true).ToList();
                            _ExpRModel.AmountTotalOthR = lstOthR.Sum(x => x.ApprovedAmount);


                            decimal TotalBillAmountOthR = _ExpRModel.lstOtherReimbursement.Sum(x => x.BillAmount);
                            decimal RejectedAmtTotal = (TotalBillAmountOthR) - (_ExpRModel.AmountTotalOthR);

                            if (_ExpRModel.lstOtherReimbursement != null && _ExpRModel.lstOtherReimbursement.Count > 0)
                            {
                                var i = 0;
                                _RequestHTML += "<BR><BR><table  width='100%' border='1' cellspacing='0' cellpadding='0' style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt;'>" +
                                                   "<thead><tr align='center' style='background-color:#EEEEEE;'><td colspan='8'><b>Other Reimbursement</b></td></tr></thead><thead>" +
                                                    "<tr align='center' style='background-color:#EEEEEE;'>" +
                                                      "<td style='text-align: center;'>Sr No.</td>" +
                                                      "<td style='text-align: center;'>Reimburse Type</td>" +
                                                      "<td style='text-align: center;'>Date</td>" +
                                                      "<td style='text-align: center;'>Bill No</td>" +
                                                      "<td style='text-align: center;'>Remarks</td>" +
                                                      "<td style='text-align: center;'>Bill Amount(Rs.)</td>" +
                                                      "<td style='text-align: center;'>Approve Amount(Rs.)</td>" +
                                                      "<td style='text-align: center;'>Approver Remarks</td>" +
                                                      "</tr></thead><tbody>";

                                foreach (var item in _ExpRModel.lstOtherReimbursement)
                                {
                                    i += 1;
                                    _RequestHTML += "<tr>" +
                                                "<td style='text-align: center;border : 1px solid;'>" + i + "</td>" +
                                                "<td style='text-align: center;border : 1px solid;'>" + item.VehicleReimTypeName + "</td>" +
                                                "<td style='text-align: center;border : 1px solid;'>" + item.BillDate + "</td>" +
                                                "<td style='text-align: center;border : 1px solid;'>" + item.BillNumber + "</td>" +
                                                "<td style='text-align: center;border : 1px solid;'>" + item.Remarks.Replace("&", "&amp;") + "</td>" +
                                                "<td style='text-align: right;border : 1px solid;'>" + item.BillAmount.ToString("#,##0.00") + "</td>" +
                                                "<td style='text-align: right;border : 1px solid;'>" + item.ApprovedAmount.ToString("#,##0.00") + "</td>" +
                                                "<td style='text-align: center;border : 1px solid;'>" + item.ApproverRemarks.Replace("&", "&amp;").ToString() + "</td>" +
                                                "</tr>";

                                    if (ClsReq.StatusId == Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Approved_5)))
                                    {
                                        if (item.IsAccepted == true)
                                        {
                                            lstRequestData.glDetails = new List<GLDetails>();
                                            lstRequestData.glDetails.Add(new GLDetails
                                            {
                                                Glcode = Convert.ToString(item.Glcode),
                                                EmpID = Convert.ToString(_ExpRModel.InitiatorEmpCode),
                                                HeaderText = "SAV_SE" + ClsReq.RequestId,
                                                ConvDesc = Convert.ToString(item.VehicleReimTypeName),
                                                ComCode = Convert.ToString(item.ComCode),
                                                ConvTotal = Convert.ToString(_ExpRModel.AmountTotalOthR)
                                            });
                                            lstRequestData.ComCode = Convert.ToString(item.ComCode);
                                        }
                                    }

                                }

                                _RequestHTML += "<tr><td colspan = '3' style='text-align: left; border:none;padding-right:5px;'><b>Other Requested Bills Total : " + TotalBillAmountOthR.ToString("#,##0.00") + "</b></td>" +
                                                "<td colspan = '3' style='text-align: right; border:none;padding-right:5px;'><b>Other Rejected Bills Total : " + RejectedAmtTotal.ToString("#,##0.00") + " </b></td>" +
                                                "<td colspan = '3' style='text-align: right; border:none;padding-right:5px;'><b>Other Approved Bills Total : " + _ExpRModel.AmountTotalOthR.ToString("#,##0.00") + "</b></td></tr></tbody></table>";
                            }
                        }


                        if (string.IsNullOrEmpty(JsonConveyanceReimData) && string.IsNullOrEmpty(JsonOtherReimData) && string.IsNullOrEmpty(JsonMobileReimData))
                        {
                            sResponse = new ClsResponse
                            {
                                IsSuccess = "fail",
                                sMessage = "Invalid Reimbursement Json data"
                            };
                        }
                        else
                        {

                            if (!string.IsNullOrEmpty(JsonRequestData))
                            {

                                //if (sMessage == "success")
                                //{
                                if (ClsReq.StatusId == Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Approved_5)))
                                {

                                    //lstRequestData = ObjDALExpRem.GetExpenseReimbursementJson(ClsReq.RequestId); //comments By MrRtn
                                    _ExpRModel.GrandTotalAmount = _ExpRModel.AmountTotalConR + _ExpRModel.AmountTotalOthR + _ExpRModel.AmountTotalMobR;
                                    lstRequestData.EmpID = Convert.ToString(_ExpRModel.InitiatorEmpCode);
                                    lstRequestData.empItemTxt = ClsReq.RequestId + " dated  " + DateTime.Now.ToString("dd-MM-yyyy");  //CAST(TMR.[RequestId] AS NVARCHAR(20)) +' dated  '+  FORMAT(ISNULL(TMR.[ModifiedOn],''), 'dd-MM-yyyy') AS 'empItemTxt'
                                    lstRequestData.HeaderText = "Post By " + _ExpRModel.CurrentUserDomainId; //ClsReq.CurrentUser; //ISNULL(TMR.[ModifiedBy], '');
                                    lstRequestData.processInstanceId = ClsReq.RequestId;
                                    lstRequestData.processTemplateId = Convert.ToString(Convert.ToInt64(ClsEnum.Process_Workflows.Expense_Reimbursement));
                                    lstRequestData.RefDoctext = "DOTNET_" + ClsReq.RequestId;
                                    lstRequestData.RequestTotal = Convert.ToString(_ExpRModel.GrandTotalAmount);

                                    ClsResponse _Rsp = new ClsResponse();

                                    if (lstRequestData != null)
                                    {
                                        var Json_lstRequestData = JsonConvert.SerializeObject(lstRequestData);
                                        //int iRowsAffected = SAPHRConnection.PostOnStating(Json_lstRequestData, lstRequestData.processTemplateId, lstRequestData.processInstanceId);
                                        _Rsp = SezConn.PostOnStating(Json_lstRequestData, lstRequestData.processTemplateId, lstRequestData.processInstanceId);
                                        if (_Rsp != null && _Rsp.IsSuccess == "true")
                                        {
                                            SavWFStagingPost.Workflows.ExpenseReimbursementWrapper Obj_Wrapper = new SavWFStagingPost.Workflows.ExpenseReimbursementWrapper();
                                            ERPPostResult erpPostResultData = Obj_Wrapper.PostToErp(lstRequestData);

                                            if (erpPostResultData != null &&
                                                erpPostResultData.IsSuccess == true)
                                            {
                                                string RequestId = ClsReq.RequestId;
                                                string _Msg_Sap = erpPostResultData.MessageSummary;
                                                sMessage = ObjDALExpRem.InsertExpenseReimbursement(ref RequestId,
                                                    ClsReq.CurrentUser,
                                                    _ExpRModel.InitiatorEmpCode,
                                                    JsonRequestData,
                                                    JsonRequestDetailsData,
                                                    JsonConveyanceReimData,
                                                    JsonOtherReimData,
                                                    JsonMobileReimData);

                                                sResponse = new ClsResponse
                                                {
                                                    IsSuccess = "success",
                                                    sMessage = "Reimbursement is complete successfuly..!" + _Msg_Sap,
                                                    Is_DMS = true
                                                };

                                                MailConfig objMail = new MailConfig();
                                                objMail.SendMailForExpenseRem(_ExpRModel, ClsReq.StatusId, attachbytes, _RequestHTML);
                                                ObjDALExpRem.InsertActivityLog(logAct);
                                            }
                                            else
                                            {

                                                string _Msg_Sap = (erpPostResultData != null && erpPostResultData.MessageSummary != null) ? erpPostResultData.MessageSummary : "";

                                                sResponse = new ClsResponse
                                                {
                                                    IsSuccess = "fail",
                                                    sMessage = "Reimbursement is not complete succsessfully..!" +_Msg_Sap,
                                                    Is_DMS = true
                                                };
                                            }
                                        }
                                        else
                                        {
                                            sResponse = new ClsResponse
                                            {
                                                IsSuccess = "fail",
                                                sMessage = "Reimbursement is not complete succsessfully..!"
                                            };
                                        }
                                    }
                                }
                                else
                                //if (ClsReq.StatusId == "2")
                                {
                                    // TotalAmount.ToString("#,##0.00");

                                    _ExpRModel.GrandTotalAmount = _ExpRModel.AmountTotalConR + _ExpRModel.AmountTotalOthR + _ExpRModel.AmountTotalMobR;

                                    string RequestId = ClsReq.RequestId;
                                    sMessage = ObjDALExpRem.InsertExpenseReimbursement(ref RequestId,
                                        ClsReq.CurrentUser,
                                        _ExpRModel.InitiatorEmpCode,
                                        JsonRequestData,
                                        JsonRequestDetailsData,
                                        JsonConveyanceReimData,
                                        JsonOtherReimData,
                                        JsonMobileReimData);

                                    if (sMessage == "success")
                                    {
                                        if (_ExpRModel.IsGeneratePdf == true)
                                        {
                                            List<ClsManageRequestDetails> ManageRequestDetails = new List<ClsManageRequestDetails>();
                                            ManageRequestDetails = ObjDALExpRem.GetManageRequestDetails(_ExpRModel.RequestId);
                                            if (ManageRequestDetails != null && ManageRequestDetails.Count > 0 && ManageRequestDetails[0].IsSuccess == "success")
                                            {
                                                GeneratePDF objpdf = new GeneratePDF();
                                                attachbytes = objpdf.ExpenseReimbursement(_ExpRModel, ManageRequestDetails);
                                            }
                                        }

                                        MailConfig objMail = new MailConfig();
                                        objMail.SendMailForExpenseRem(_ExpRModel, ClsReq.StatusId, attachbytes, _RequestHTML);

                                        sResponse = new ClsResponse
                                        {
                                            IsSuccess = "success",
                                            sMessage = "Reimbursement submitted successfuly..!"
                                        };

                                        ObjDALExpRem.InsertActivityLog(logAct);
                                    }
                                    else
                                    {
                                        sResponse = new ClsResponse
                                        {
                                            IsSuccess = "fail",
                                            sMessage = "Invalid Reimbursement Json data"
                                        };
                                    }


                                }
                                //}
                                //else
                                //{
                                //    sResponse = new ClsResponse
                                //    {
                                //        IsSuccess = "fail",
                                //        sMessage = "Invalid Reimbursement Json data"
                                //    };
                                //}
                            }
                            else
                            {
                                sResponse = new ClsResponse
                                {
                                    IsSuccess = "fail",
                                    sMessage = "Invalid Request Json data"
                                };
                            }
                        }
                    }
                    else
                    {
                        //reporting line not found...
                        sResponse = new ClsResponse
                        {
                            IsSuccess = "fail",
                            sMessage = "reporting line not found"
                        };
                    }
                }
                else
                {
                    //expense reim casher / final approver not found...
                    sResponse = new ClsResponse
                    {
                        IsSuccess = "fail",
                        sMessage = "casher / final approver not found"
                    };
                }
            }
            else
            {
                sResponse = new ClsResponse
                {
                    IsSuccess = "fail",
                    sMessage = "Invalid Reimbursement data"
                };
            }

            return Ok(sResponse);
        }

       
        [ActionName("GetMobileExpenseLimitAllEmployee")]
        public IHttpActionResult GetMobileExpenseLimitAllEmployee()
        {
            return Ok(ObjDALExpRem.GetMobileExpenseLimitAllEmployee());
        }

        [ActionName("InsertMobileExpenseLimit")]
        public IHttpActionResult InsertMobileExpenseLimit(ClsMobileExpenseLimitMaster _ExpRModel)
        {
            string sMessage = string.Empty;
            string JsonData = string.Empty;
            string CurrentUser = string.Empty;
            ClsResponse sResponse = null;

            if (_ExpRModel != null && !string.IsNullOrEmpty(_ExpRModel.CurrentUser))
            {
                CurrentUser = _ExpRModel.CurrentUser;
                JsonData = JsonConvert.SerializeObject(_ExpRModel);
                if (string.IsNullOrEmpty(JsonData))
                {
                    sResponse = new ClsResponse
                    {
                        IsSuccess = "fail",
                        sMessage = "Invalid Json data"
                    };
                }
                else
                {

                    sMessage = ObjDALExpRem.InsertMobileExpenseLimit(CurrentUser, JsonData);
                    if (sMessage == "success")
                    {
                        sResponse = new ClsResponse
                        {
                            IsSuccess = "success",
                            sMessage = "Mobile number configure successfuly..!"
                        };
                    }
                    else
                    {
                        sResponse = new ClsResponse
                        {
                            IsSuccess = "fail",
                            sMessage = sMessage
                        };
                    }
                }
            }
            else
            {
                sResponse = new ClsResponse
                {
                    IsSuccess = "fail",
                    sMessage = "Invalid data"
                };
            }

            return Ok(sResponse);
        }



        private ClsResponse CheckConvDuplicate(ClsExpenseReimbursement _ExpRModel)
        {
            ClsResponse _Response = new ClsResponse();
            if (_ExpRModel.lstConveyanceReimbursement != null &&
                _ExpRModel.lstConveyanceReimbursement.Count > 0 &&
                _ExpRModel.lstConveyanceReimbursement[0].BillNumber != null &&
                Convert.ToString(_ExpRModel.lstConveyanceReimbursement[0].BillNumber) != "")
            {

                var lstR = _ExpRModel.lstConveyanceReimbursement.Where(x => Convert.ToString(x.BillNumber).Trim() != "").Select(y => y.BillNumber).ToArray();
                string sData = String.Join(",", lstR);

                if (!string.IsNullOrEmpty(sData))
                {
                    _Response = ObjDALExpRem.CheckDuplicateBillNumber(sData, "CON", Convert.ToString(_ExpRModel.InitiatorEmpCode));
                }
                else
                {
                    _Response.IsSuccess = "fail";
                    _Response.sMessage = "invalid bill number";
                }

            }
            else
            {
                _Response.IsSuccess = "success";
                _Response.sMessage = "success";
            }
            return _Response;
        }


        private ClsResponse CheckMobile(ClsExpenseReimbursement _ExpRModel)
        {
            ClsResponse _Response = new ClsResponse();
            if (_ExpRModel.lstMobileReimbursement != null &&
                _ExpRModel.lstMobileReimbursement.Count > 0 &&
                _ExpRModel.lstMobileReimbursement[0].BillNumber != null &&
                Convert.ToString(_ExpRModel.lstMobileReimbursement[0].BillNumber) != "")
            {

                foreach (var item in _ExpRModel.lstMobileReimbursement)
                {
                    ClsResponse _Rsp = new ClsResponse();
                    _Rsp = ObjDALExpRem.CheckPaidMobileBill(Convert.ToString(_ExpRModel.InitiatorEmpCode), Convert.ToString(item.MobileNo), Convert.ToString(item.Month), Convert.ToString(item.Year));
                    if (_Rsp.IsSuccess == "duplicate")
                    {
                        _Response = _Rsp;
                        break;
                    }
                    else
                    {
                        if (_Rsp.IsSuccess == "fail")
                        {
                            _Response = _Rsp;
                        }
                        else
                        {
                            _Response.IsSuccess = "success";
                            _Response.sMessage = "success";
                        }
                    }
                }
            }
            else
            {
                _Response.IsSuccess = "success";
                _Response.sMessage = "success";
            }
            return _Response;
        }

        private ClsResponse CheckMobiDuplicate(ClsExpenseReimbursement _ExpRModel)
        {
            ClsResponse _Response = new ClsResponse();
            if (_ExpRModel.lstMobileReimbursement != null &&
                _ExpRModel.lstMobileReimbursement.Count > 0 &&
                _ExpRModel.lstMobileReimbursement[0].BillNumber != null &&
                Convert.ToString(_ExpRModel.lstMobileReimbursement[0].BillNumber) != "")
            {

                var lstR = _ExpRModel.lstMobileReimbursement.Where(x => Convert.ToString(x.BillNumber).Trim() != "").Select(y => y.BillNumber).ToArray();
                string sData = String.Join(",", lstR);

                if (!string.IsNullOrEmpty(sData))
                {
                    _Response = ObjDALExpRem.CheckDuplicateBillNumber(sData, "MOB", Convert.ToString(_ExpRModel.InitiatorEmpCode));
                }
                else
                {
                    _Response.IsSuccess = "fail";
                    _Response.sMessage = "invalid bill number";
                }
            }
            else
            {
                _Response.IsSuccess = "success";
                _Response.sMessage = "success";
            }
            return _Response;
        }


        private ClsResponse CheckOthrDuplicate(ClsExpenseReimbursement _ExpRModel)
        {
            ClsResponse _Response = new ClsResponse();
            if (_ExpRModel.lstOtherReimbursement != null &&
                _ExpRModel.lstOtherReimbursement.Count > 0 &&
                _ExpRModel.lstOtherReimbursement[0].BillNumber != null &&
                Convert.ToString(_ExpRModel.lstOtherReimbursement[0].BillNumber) != "")
            {
                var lstR = _ExpRModel.lstOtherReimbursement.Where(x => Convert.ToString(x.BillNumber).Trim() != "").Select(y => y.BillNumber).ToArray();
                string sData = String.Join(",", lstR);
                if (!string.IsNullOrEmpty(sData))
                {
                    _Response = ObjDALExpRem.CheckDuplicateBillNumber(sData, "OTH", Convert.ToString(_ExpRModel.InitiatorEmpCode));
                }
                else
                {
                    _Response.IsSuccess = "fail";
                    _Response.sMessage = "invalid bill number";
                }
            }
            else
            {
                _Response.IsSuccess = "success";
                _Response.sMessage = "success";
            }
            return _Response;
        }


        [ActionName("GetSearchUser")]
        public IHttpActionResult GetSearchUser(string searchText)
        {
            return Ok(ClsCommon.searchUser(searchText));
        }

        private List<ClsExpReports> GetReportData(string RequestId = null, string EmpCode = null, string InitiateFromDate = null, string InitiateToDate = null, string PendingWith = null, long? StatusId = 0)
        {
            RequestId = ((RequestId == null) || (string.IsNullOrEmpty(RequestId)) ? "" : Convert.ToString(RequestId));
            EmpCode = ((EmpCode == null) || (string.IsNullOrEmpty(EmpCode)) ? "" : Convert.ToString(EmpCode));
            InitiateFromDate = ((InitiateFromDate == null) || (string.IsNullOrEmpty(InitiateFromDate)) ? "" : Convert.ToString(InitiateFromDate));
            InitiateToDate = ((InitiateToDate == null) || (string.IsNullOrEmpty(InitiateToDate)) ? "" : Convert.ToString(InitiateToDate));
            PendingWith = ((PendingWith == null) || (string.IsNullOrEmpty(PendingWith)) ? "" : Convert.ToString(PendingWith));
            return ObjDALExpRem.GetExpenseReports(RequestId, EmpCode, InitiateFromDate, InitiateToDate, PendingWith, StatusId);
        }

        [ActionName("GetExpenseReports")]
        public IHttpActionResult GetExpenseReports(string RequestId = null, string EmpCode = null, string InitiateFromDate = null, string InitiateToDate = null, string PendingWith = null, long? StatusId = 0)
        {
            return Ok(GetReportData(RequestId, EmpCode, InitiateFromDate, InitiateToDate, PendingWith, StatusId));
        }


        [ActionName("ExportExcel")]
        public HttpResponseMessage GetExportToExcel(string RequestId = null, string EmpCode = null, string InitiateFromDate = null, string InitiateToDate = null, string PendingWith = null, long? StatusId = 0)
        {

            var res = GetReportData(RequestId, EmpCode, InitiateFromDate, InitiateToDate, PendingWith, StatusId);
            MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(GetReimburseTable(res)));
            var result = Request.CreateResponse(HttpStatusCode.OK);
            result.Content = new StreamContent(stream);
            result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = "ExpenseReimbursement_" + DateTime.Now.ToString("dd-MMM-yyyy") + ".xls"
            };
            return result;
        }

        [ActionName("ExportPDF")]
        public HttpResponseMessage GetExportToPDF(string RequestId = null, string EmpCode = null, string InitiateFromDate = null, string InitiateToDate = null, string PendingWith = null, long? StatusId = 0)
        {
            var res = GetReportData(RequestId, EmpCode, InitiateFromDate, InitiateToDate, PendingWith, StatusId);
            GeneratePDF objPdf = new GeneratePDF();
            var result = Request.CreateResponse(HttpStatusCode.OK);
            result.Content = new ByteArrayContent(objPdf.GetSRReportPDF(GetReimburseTable(res)));
            result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = "ExpenseReimbursement_" + DateTime.Now.ToString("dd-MMM-yyyy") + ".pdf"
            };
            return result;
        }


        private string GetReimburseTable(List<ClsExpReports> lstReport)
        {
            string result = "";
            //StringBuilder str = new StringBuilder();
            if (lstReport != null && lstReport.Count > 0 && lstReport[0].IsSuccess == "success")
            {
                result += "<table border=`" + "1px" + "`b>";
                result += "<tr>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>S.NO.</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Request Id</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Initiator</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Request Date</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Status</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Pending With</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Mobile Reimbursement Requested Amount</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Mobile Reimbursement Approved Amount</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Conveyance Reimbursement Requested Amount</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Conveyance Reimbursement Approved Amount</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Other Reimbursement Requested Amount</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Other Reimbursement Approved Amount</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>1st Approver</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>1st Approver Date</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>2nd Approver</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>2nd Approver Date</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Posting Date</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Posting Message</font></b></td>";
                result += "</tr>";

                string customerList = string.Empty;
                // result += "<tr>";

                var lst_strings = (from item in lstReport
                                   select
                    @"<tr><td><font face=Arial Narrow size=" + "14px" + ">" + item.SrNo.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.RequestId.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.Initiator.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.InitiatorDate.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.InstanceStatus.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.NextUser.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.MobReimRequestedAmt.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.MobReimApprovedAmt.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.ConReimRequestedAmt.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.ConReimApprovedAmt.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.OthReimRequestedAmt.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.OthReimApprovedAmt.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.Approver1.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.Approver1Date.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.Approver2.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.Approver2Date.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.PostingDate.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.PostingMsg.ToString() + "</font></td></tr>"


                 ).ToList();

                string strings_html = string.Empty;
                if (lst_strings != null && lst_strings.Count > 0)
                {
                    strings_html = string.Join("", lst_strings.ToArray());
                    if (!string.IsNullOrEmpty(strings_html))
                    {
                        result += strings_html;
                    }
                }

                //result += "</tr>";

                //foreach (var item in lstReport)
                //{
                //    result +="<tr>";
                //    result +="<td><font face=Arial Narrow size=" + "14px" + ">" + item.SrNo.ToString() + "</font></td>";
                //    result +="<td><font face=Arial Narrow size=" + "14px" + ">" + item.RequestId.ToString() + "</font></td>";
                //    result +="<td><font face=Arial Narrow size=" + "14px" + ">" + item.Initiator.ToString() + "</font></td>";
                //    result +="<td><font face=Arial Narrow size=" + "14px" + ">" + item.InitiatorDate.ToString() + "</font></td>";
                //    result +="<td><font face=Arial Narrow size=" + "14px" + ">" + item.InstanceStatus.ToString() + "</font></td>";
                //    result +="<td><font face=Arial Narrow size=" + "14px" + ">" + item.NextUser.ToString() + "</font></td>";
                //    result +="<td><font face=Arial Narrow size=" + "14px" + ">" + item.MobReimRequestedAmt.ToString() + "</font></td>";
                //    result +="<td><font face=Arial Narrow size=" + "14px" + ">" + item.MobReimApprovedAmt.ToString() + "</font></td>";
                //    result +="<td><font face=Arial Narrow size=" + "14px" + ">" + item.ConReimRequestedAmt.ToString() + "</font></td>";
                //    result +="<td><font face=Arial Narrow size=" + "14px" + ">" + item.ConReimApprovedAmt.ToString() + "</font></td>";
                //    result +="<td><font face=Arial Narrow size=" + "14px" + ">" + item.OthReimRequestedAmt.ToString() + "</font></td>";
                //    result +="<td><font face=Arial Narrow size=" + "14px" + ">" + item.OthReimApprovedAmt.ToString() + "</font></td>";
                //    result +="<td><font face=Arial Narrow size=" + "14px" + ">" + item.Approver1.ToString() + "</font></td>";
                //    result +="<td><font face=Arial Narrow size=" + "14px" + ">" + item.Approver1Date.ToString() + "</font></td>";
                //    result +="<td><font face=Arial Narrow size=" + "14px" + ">" + item.Approver2.ToString() + "</font></td>";
                //    result +="<td><font face=Arial Narrow size=" + "14px" + ">" + item.Approver2Date.ToString() + "</font></td>";
                //    result += "</tr>";

                //}

                result += "</table>";
            }
            return result;
        }

        #region Manual Operation for admin(in case pdf is not generated or posting is not done)
        [ActionName("GeneratePDF")]
        public HttpResponseMessage GetGeneratePDF(string RequestId, bool isMobLimit = false)
        {
            string _RequestHTML = string.Empty;
            string JsonRequestData = string.Empty;
            string JsonRequestDetailsData = string.Empty;
            string JsonConveyanceReimData = string.Empty;
            string JsonOtherReimData = string.Empty;
            string JsonMobileReimData = string.Empty;
            bool isSelfApprove = false;

            ClsExpenseReimbursement _ExpRModel = new ClsExpenseReimbursement();
            _ExpRModel.lstConveyanceReimbursement = ObjDALExpRem.GetConveyanceReimbursement(RequestId);
            _ExpRModel.lstMobileReimbursement = ObjDALExpRem.GetMobileReimbursement(RequestId);
            _ExpRModel.lstOtherReimbursement = ObjDALExpRem.GetOtherReimbursement(RequestId);
            _ExpRModel.RequestId = RequestId;
            _ExpRModel.GrandTotalAmount = 0;
            if (_ExpRModel != null && _ExpRModel.lstConveyanceReimbursement != null &&
                _ExpRModel.lstConveyanceReimbursement.Count > 0 &&
                _ExpRModel.lstConveyanceReimbursement[0].IsSuccess == "success")
            {
                _ExpRModel.InitiatorEmpCode = _ExpRModel.lstConveyanceReimbursement[0].InitiatorEmpCode;
                _ExpRModel.InitiatorDomainId = _ExpRModel.lstConveyanceReimbursement[0].CreatedByDomainId;
                _ExpRModel.CreatedOn = _ExpRModel.lstConveyanceReimbursement[0].CreatedOn;
                _ExpRModel.AmountTotalConR = _ExpRModel.lstConveyanceReimbursement.Sum(x => x.ApprovedAmount);
                _ExpRModel.GrandTotalAmount += _ExpRModel.AmountTotalConR;
            }

            if (_ExpRModel != null && _ExpRModel.lstOtherReimbursement != null &&
                _ExpRModel.lstOtherReimbursement.Count > 0 &&
                _ExpRModel.lstOtherReimbursement[0].IsSuccess == "success")
            {
                _ExpRModel.InitiatorEmpCode = _ExpRModel.lstOtherReimbursement[0].InitiatorEmpCode;
                _ExpRModel.InitiatorDomainId = _ExpRModel.lstOtherReimbursement[0].CreatedByDomainId;
                _ExpRModel.CreatedOn = _ExpRModel.lstOtherReimbursement[0].CreatedOn;
                _ExpRModel.AmountTotalOthR = _ExpRModel.lstOtherReimbursement.Sum(x => x.ApprovedAmount);
                _ExpRModel.GrandTotalAmount += _ExpRModel.AmountTotalOthR;
            }

            if (_ExpRModel != null && _ExpRModel.lstMobileReimbursement != null &&
               _ExpRModel.lstMobileReimbursement.Count > 0 &&
               _ExpRModel.lstMobileReimbursement[0].IsSuccess == "success")
            {
                _ExpRModel.InitiatorEmpCode = _ExpRModel.lstMobileReimbursement[0].InitiatorEmpCode;
                _ExpRModel.InitiatorDomainId = _ExpRModel.lstMobileReimbursement[0].CreatedByDomainId;
                _ExpRModel.CreatedOn = _ExpRModel.lstMobileReimbursement[0].CreatedOn;
                _ExpRModel.AmountTotalMobR = _ExpRModel.lstMobileReimbursement.Sum(x => x.ApprovedAmount);
                _ExpRModel.GrandTotalAmount += _ExpRModel.AmountTotalMobR;
            }

            List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@empCode", SqlDbType =SqlDbType.NVarChar, Value= DBNull.Value },
                    new SqlParameter() {ParameterName = "@emailId", SqlDbType = SqlDbType.NVarChar, Value= DBNull.Value },
                    new SqlParameter() {ParameterName = "@domainId", SqlDbType =SqlDbType.NVarChar, Value= _ExpRModel.InitiatorDomainId }
                };
            DataTable dt = SAPHRConnection.ExecuteReader("GetEmployeeBasic", param);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                _ExpRModel.InitiatorName = dr["EmpName"].ToString();
                _ExpRModel.CostCenterCode = dr["CostCenterCode"].ToString();
                _ExpRModel.CompanyName = dr["CompanyName"].ToString();
                _ExpRModel.InitiatorPlace = dr["EmpLocation"].ToString();
            }
            isSelfApprove = ObjDALExpRem.checkIsExistForSelfApprove(_ExpRModel.InitiatorDomainId);
            GeneratePDF objPdf = new GeneratePDF();
            List<ClsManageRequestDetails> ManageRequestDetails = new List<ClsManageRequestDetails>();
            ManageRequestDetails = ObjDALExpRem.GetManageRequestDetails(_ExpRModel.RequestId);
            var result = Request.CreateResponse(HttpStatusCode.OK);
            
            if (isSelfApprove)
                result.Content = new ByteArrayContent(objPdf.GetExpenseSelfApprovePDF(_ExpRModel));
            else if (isMobLimit)
                result.Content = new ByteArrayContent(objPdf.ExpenseMobileWithinLimitReimbursement(_ExpRModel));
            else
                result.Content = new ByteArrayContent(objPdf.ExpenseReimbursement(_ExpRModel, ManageRequestDetails));

            result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = "Reimbursement Claim Voucher-" + _ExpRModel.RequestId.ToString() + ".pdf"
            };
            return result;
        }

      
        [ActionName("GetGeneratePDFDownload")]
        public HttpResponseMessage GetGeneratePDFDownload(string RequestId)
        {
            string _RequestHTML = string.Empty;
            string JsonRequestData = string.Empty;
            string JsonRequestDetailsData = string.Empty;
            string JsonConveyanceReimData = string.Empty;
            string JsonOtherReimData = string.Empty;
            string JsonMobileReimData = string.Empty;
            bool isSelfApprove = false;

            ClsExpenseReimbursement _ExpRModel = new ClsExpenseReimbursement();
            _ExpRModel.lstConveyanceReimbursement = ObjDALExpRem.GetConveyanceReimbursement(RequestId);
            _ExpRModel.lstMobileReimbursement = ObjDALExpRem.GetMobileReimbursement(RequestId);
            _ExpRModel.lstOtherReimbursement = ObjDALExpRem.GetOtherReimbursement(RequestId);
            _ExpRModel.RequestId = RequestId;
            _ExpRModel.GrandTotalAmount = 0;
            if (_ExpRModel != null && _ExpRModel.lstConveyanceReimbursement != null &&
                _ExpRModel.lstConveyanceReimbursement.Count > 0 &&
                _ExpRModel.lstConveyanceReimbursement[0].IsSuccess == "success")
            {
                _ExpRModel.InitiatorEmpCode = _ExpRModel.lstConveyanceReimbursement[0].InitiatorEmpCode;
                _ExpRModel.InitiatorDomainId = _ExpRModel.lstConveyanceReimbursement[0].CreatedByDomainId;
                _ExpRModel.CreatedOn = _ExpRModel.lstConveyanceReimbursement[0].CreatedOn;
                _ExpRModel.AmountTotalConR = _ExpRModel.lstConveyanceReimbursement.Sum(x => x.ApprovedAmount);
                _ExpRModel.GrandTotalAmount += _ExpRModel.AmountTotalConR;
            }

            if (_ExpRModel != null && _ExpRModel.lstOtherReimbursement != null &&
                _ExpRModel.lstOtherReimbursement.Count > 0 &&
                _ExpRModel.lstOtherReimbursement[0].IsSuccess == "success")
            {
                _ExpRModel.InitiatorEmpCode = _ExpRModel.lstOtherReimbursement[0].InitiatorEmpCode;
                _ExpRModel.InitiatorDomainId = _ExpRModel.lstOtherReimbursement[0].CreatedByDomainId;
                _ExpRModel.CreatedOn = _ExpRModel.lstOtherReimbursement[0].CreatedOn;
                _ExpRModel.AmountTotalOthR = _ExpRModel.lstOtherReimbursement.Sum(x => x.ApprovedAmount);
                _ExpRModel.GrandTotalAmount += _ExpRModel.AmountTotalOthR;
            }

            bool isMobLimit = false;

            if (_ExpRModel != null && _ExpRModel.lstMobileReimbursement != null &&
               _ExpRModel.lstMobileReimbursement.Count > 0 &&
               _ExpRModel.lstMobileReimbursement[0].IsSuccess == "success")
            {
                _ExpRModel.InitiatorEmpCode = _ExpRModel.lstMobileReimbursement[0].InitiatorEmpCode;
                _ExpRModel.InitiatorDomainId = _ExpRModel.lstMobileReimbursement[0].CreatedByDomainId;
                _ExpRModel.CreatedOn = _ExpRModel.lstMobileReimbursement[0].CreatedOn;
                _ExpRModel.AmountTotalMobR = _ExpRModel.lstMobileReimbursement.Sum(x => x.ApprovedAmount);
                _ExpRModel.GrandTotalAmount += _ExpRModel.AmountTotalMobR;

                if (_ExpRModel.lstMobileReimbursement.Where(x => x.IsRequestForExcess == true).ToList().Count > 0)
                {
                    isMobLimit = false;
                }
                else {
                    isMobLimit = true;
                }

                //var _ExceedCount = _ExpRModel.lstMobileReimbursement.Where(x => x.IsRequestForExcess == true).ToList().Count;
                //if (_ExceedCount == 0)
                //{
                //    //IsMobLExceed = false;
                //    //var lstfinalApprover = ObjDALExpRem.GetExprFinalApproverOrCasherDetails();
                //    //ClsReq.NextUser = lstfinalApprover[0].DomainId.ToString().ToLower();
                //    //ClsReq.StatusId = Convert.ToString(Convert.ToInt32(ClsEnum.ExpR_User_Request_Status.Pending_for_approval_2));
                //}
            }

            List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@empCode", SqlDbType =SqlDbType.NVarChar, Value= DBNull.Value },
                    new SqlParameter() {ParameterName = "@emailId", SqlDbType = SqlDbType.NVarChar, Value= DBNull.Value },
                    new SqlParameter() {ParameterName = "@domainId", SqlDbType =SqlDbType.NVarChar, Value= _ExpRModel.InitiatorDomainId }
                };
            DataTable dt = SAPHRConnection.ExecuteReader("GetEmployeeBasic", param);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                _ExpRModel.InitiatorName = dr["EmpName"].ToString();
                _ExpRModel.CostCenterCode = dr["CostCenterCode"].ToString();
                _ExpRModel.CompanyName = dr["CompanyName"].ToString();
                _ExpRModel.InitiatorPlace = dr["EmpLocation"].ToString();
            }
            isSelfApprove = ObjDALExpRem.checkIsExistForSelfApprove(_ExpRModel.InitiatorDomainId);
            GeneratePDF objPdf = new GeneratePDF();
            List<ClsManageRequestDetails> ManageRequestDetails = new List<ClsManageRequestDetails>();
            ManageRequestDetails = ObjDALExpRem.GetManageRequestDetails(_ExpRModel.RequestId);
            var result = Request.CreateResponse(HttpStatusCode.OK);

            
            if (isSelfApprove)
                result.Content = new ByteArrayContent(objPdf.GetExpenseSelfApprovePDF(_ExpRModel));
            else if (isMobLimit)
                result.Content = new ByteArrayContent(objPdf.ExpenseMobileWithinLimitReimbursement(_ExpRModel));
            else
                result.Content = new ByteArrayContent(objPdf.ExpenseReimbursement(_ExpRModel, ManageRequestDetails));

            result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = "Reimbursement Claim Voucher-" + _ExpRModel.RequestId.ToString() + ".pdf"
            };
            return result;
        }


        [ActionName("GetExpJSONManualPost")]
        public IHttpActionResult GetManualJsonPost(string RequestId)
        {
            ClsResponse sResponse = new ClsResponse();
            ClsExpenseReimbursementWrapper lstRequestData = new ClsExpenseReimbursementWrapper();
            lstRequestData = ObjDALExpRem.GetExpenseReimbursementJson(RequestId);
            if (lstRequestData != null)
            {
                var Json_lstRequestData = JsonConvert.SerializeObject(lstRequestData);
                int iRowsAffected = SAPHRConnection.PostOnStating(Json_lstRequestData, lstRequestData.processTemplateId, lstRequestData.processInstanceId);
                if (iRowsAffected > 0)
                {
                    sResponse.IsSuccess = "success";
                    sResponse.sMessage = "Reimbursement is complete successfuly..!";
                }
                else
                {
                    sResponse.IsSuccess = "Error";
                }
            }
            return Ok(sResponse);
        }
        #endregion

        #region
        //Code By  MrRtn for Mannual posting if it's not if request fail save in SAPHR Database for posting
        [ActionName("Post_Request_In_SAPHR_Manually")]
        public IHttpActionResult Post_Request_In_SAPHR_Manually(string RequestId)
        {
            ClsResponse sResponse = new ClsResponse();
            ClsExpenseReimbursementWrapper lstRequestData = new ClsExpenseReimbursementWrapper();
            //lstRequestData = ObjDALExpRem.GetExpenseReimbursementJson("388252");
            lstRequestData = ObjDALExpRem.GetExpenseReimbursementJson(RequestId);
            if (lstRequestData != null)
            {
                var Json_lstRequestData = JsonConvert.SerializeObject(lstRequestData);
                int iRowsAffected = SAPHRConnection.PostOnStating(Json_lstRequestData, lstRequestData.processTemplateId, lstRequestData.processInstanceId);
                if (iRowsAffected > 0)
                {
                    sResponse.IsSuccess = "success";
                    sResponse.sMessage = "Reimbursement is manually posted successfuly..!";
                }
                else
                {
                    sResponse.IsSuccess = "Error";
                }
            }

            return Ok(sResponse);
        }
        #endregion


        private string GetOtherReimburseTable(List<ClsExpReports> lstReport)
        {
            string result = "";
            //StringBuilder str = new StringBuilder();
            if (lstReport != null && lstReport.Count > 0 && lstReport[0].IsSuccess == "success")
            {
                result += "<table border=" + "1px" + "b>";
                result += "<tr>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Sr.No.</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Request Id</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Initiator </font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Employee Code</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Initiator Date</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Instance Status</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Pending With</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Reimburse Type</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Bill Date</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Bill Number</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Vendor Name</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Bill Amount</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Remarks</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Approved Amount</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Approver Remarks</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Company Code</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Other Reimbursement Request Amount</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Other Reimbursement Approved Amount</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>1st Approver</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>1st Approver Date</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>2nd Approver</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>2nd Approver Date</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Posting Date</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Posting Message</font></b></td>";

                string customerList = string.Empty;
                //result += "<tr>";

                var lst_strings = (from item in lstReport
                                   select
                                   @"<tr><td><font face=Arial Narrow size=" + "14px" + ">" + item.SrNo.ToString() + "</font></td>" +
                                   "<td><font face=Arial Narrow size=" + "14px" + ">" + item.RequestId.ToString() + "</font></td>" +
                                   "<td><font face=Arial Narrow size=" + "14px" + ">" + item.Initiator.ToString() + "</font></td>" +
                                   "<td><font face=Arial Narrow size=" + "14px" + ">" + item.EmpCode.ToString() + "</font></td>" +
                                   "<td><font face=Arial Narrow size=" + "14px" + ">" + item.InitiatorDate.ToString() + "</font></td>" +
                                   "<td><font face=Arial Narrow size=" + "14px" + ">" + item.InstanceStatus.ToString() + "</font></td>" +
                                   "<td><font face=Arial Narrow size=" + "14px" + ">" + item.NextUser.ToString() + "</font></td>" +
                                   "<td><font face=Arial Narrow size=" + "14px" + ">" + item.VehicleReimTypeName.ToString() + "</font></td>" +
                                   "<td><font face=Arial Narrow size=" + "14px" + ">" + item.BillDate.ToString() + "</font></td>" +
                                   "<td><font face=Arial Narrow size=" + "14px" + ">" + item.BillNumber.ToString() + "</font></td>" +
                                   "<td><font face=Arial Narrow size=" + "14px" + ">" + item.VendorName.ToString() + "</font></td>" +
                                   "<td><font face=Arial Narrow size=" + "14px" + ">" + item.BillAmount.ToString() + "</font></td>" +
                                   "<td><font face=Arial NArrow size=" + "14px" + ">" + item.Remarks.ToString() + "</font></td>" +
                                   "<td><font face=Arial Narrow size=" + "14px" + ">" + item.ApprovedAmount.ToString() + "</font></td>" +
                                   "<td><font face=Arial Narrow size=" + "14px" + ">" + item.ApproverRemarks.ToString() + "</font></td>" +
                                   "<td><font face=Arial Narrow size=" + "14px" + ">" + item.CompanyCode.ToString() + "</font></td>" +
                                   "<td><font face=Arial Narrow size=" + "14px" + ">" + item.OthReimRequestedAmt.ToString() + "</font></td>" +
                                   "<td><font face=Arial Narrow size=" + "14px" + ">" + item.OthReimApprovedAmt.ToString() + "</font></td>" +
                                   "<td><font face=Arial Narrow size=" + "14px" + ">" + item.Approver1.ToString() + "</font></td>" +
                                   "<td><font face=Arial Narrow size=" + "14px" + ">" + item.Approver1Date.ToString() + "</font></td>" +
                                   "<td><font face=Arial Narrow size=" + "14px" + ">" + item.Approver2.ToString() + "</font></td>" +
                                   "<td><font face=Arial Narrow size=" + "14px" + ">" + item.Approver2Date.ToString() + "</font></td>" +
                                   "<td><font face=Arial Narrow size=" + "14px" + ">" + item.PostingDate.ToString() + "</font></td>" +
                                   "<td><font face=Arial Narrow size=" + "14px" + ">" + item.PostingMsg.ToString() + "</font></td></tr>").ToList();

                string strings_html = string.Empty;
                if (lst_strings != null && lst_strings.Count > 0)
                {
                    strings_html = string.Join("", lst_strings.ToArray());
                    if (!string.IsNullOrEmpty(strings_html))
                    {
                        result += strings_html;
                    }
                }

                result += "</table>";
            }
            return result;
        }
        private List<ClsExpReports> GetOtherReportData(string RequestId = null, string EmpCode = null, string InitiateFromDate = null, string InitiateToDate = null, long? StatusId = 0)
        {
            RequestId = ((RequestId == null) || (string.IsNullOrEmpty(RequestId)) ? "" : Convert.ToString(RequestId));
            EmpCode = ((EmpCode == null) || (string.IsNullOrEmpty(EmpCode)) ? "" : Convert.ToString(EmpCode));
            InitiateFromDate = ((InitiateFromDate == null) || (string.IsNullOrEmpty(InitiateFromDate)) ? "" : Convert.ToString(InitiateFromDate));
            InitiateToDate = ((InitiateToDate == null) || (string.IsNullOrEmpty(InitiateToDate)) ? "" : Convert.ToString(InitiateToDate));
            return ObjDALExpRem.GetOtherExpenseReport(RequestId, EmpCode, InitiateFromDate, InitiateToDate, StatusId);
        }

        public IHttpActionResult GetOtherExpenseReport(string RequestId = null, string EmpCode = null, string InitiateFromDate = null, string InitiateToDate = null, long? StatusId = 0)
        {
            return Ok(GetOtherReportData(RequestId, EmpCode, InitiateFromDate, InitiateToDate, StatusId));

        }



        [ActionName("ExportToExcel")]
        public HttpResponseMessage GetOtherExportToExcel(string RequestId = null, string EmpCode = null, string InitiateFromDate = null, string InitiateToDate = null, long? StatusId = 0)
        {
            var res = GetOtherReportData(RequestId, EmpCode, InitiateFromDate, InitiateToDate, StatusId);
            MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(GetOtherReimburseTable(res)));
            var result = Request.CreateResponse(HttpStatusCode.OK);
            result.Content = new StreamContent(stream);
            result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = "OtherExpenseReimbursement_" + DateTime.Now.ToString("dd-MMM-yyyy") + ".xls"
            };
            return result;
        }

    }
}
