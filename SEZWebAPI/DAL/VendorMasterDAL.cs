using CommonLibrary;
using Newtonsoft.Json;
using SavvSAPConnector;
using SEZWebAPI.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Net.Http;
using System.Threading.Tasks;
using System.Net;
using System.Net.Http.Headers;

namespace SEZWebAPI.DAL
{
    public class VendorMasterDAL
    {
        DBConnection SezConn = null;
        ErrorLog _log = null;
        private string SAPConnStr;
        string duplicatePanUsers = string.Empty;
        string duplicateGstUsers = string.Empty;

        public VendorMasterDAL()
        {
            SezConn = new DBConnection();
            _log = new Models.ErrorLog();
            _log.ProcessId = 4;
            SAPConnStr = ConfigurationManager.AppSettings["SAPServer"].ToString();
        }

        public List<Models.VendorAccountGroup> GetVendorAccountGroup(Models.VendorAccountGroup _group)
        {
            List<Models.VendorAccountGroup> lstGrp = new List<Models.VendorAccountGroup>();
            try
            {
                List<SqlParameter> Iparam = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@GroupCode", SqlDbType = SqlDbType.NVarChar, Value = _group.GroupCode },
                    new SqlParameter() {ParameterName = "@GroupName", SqlDbType = SqlDbType.NVarChar, Value = _group.GroupName },
                    new SqlParameter() {ParameterName = "@Range", SqlDbType = SqlDbType.NVarChar, Value = _group.Range },
                    new SqlParameter() {ParameterName = "@Indicator", SqlDbType = SqlDbType.NVarChar, Value = _group.Indicator }
                };
                DataTable dt = SAPHRConnection.ExecuteReader("Usp_Get_VendorAccountGroup", Iparam);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        Models.VendorAccountGroup objgrp = new Models.VendorAccountGroup();
                        objgrp.GroupCode = dr["GroupCode"].ToString();
                        objgrp.GroupName = dr["GroupName"].ToString();
                        objgrp.Range = dr["Range"].ToString();
                        objgrp.Indicator = dr["Indicator"].ToString();
                        lstGrp.Add(objgrp);
                    }
                }
            }
            catch (Exception ex)
            {
                lstGrp = null;
            }
            return lstGrp;
        }

        public List<PurchaseOrg> GetPurchaseOrganisation(long CompCode, string OrgCode)
        {
            List<PurchaseOrg> lstOrg = new List<PurchaseOrg>();
            try
            {
                List<SqlParameter> Iparam = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@CompCode", SqlDbType = SqlDbType.BigInt, Value = CompCode },
                    new SqlParameter() {ParameterName = "@OrgName", SqlDbType = SqlDbType.NVarChar, Value = DBNull.Value },
                    new SqlParameter() {ParameterName = "@OrgCode", SqlDbType = SqlDbType.NVarChar, Value = OrgCode }
                };
                DataTable dt = SAPHRConnection.ExecuteReader("Usp_Get_PurchaseOrganisation", Iparam);

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        PurchaseOrg objOrg = new PurchaseOrg();
                        objOrg.CompCode = Convert.ToInt64(dr["CompCode"]);
                        objOrg.OrgCode = dr["OrgCode"].ToString();
                        objOrg.OrgName = dr["OrgName"].ToString();
                        lstOrg.Add(objOrg);
                    }
                }
            }
            catch (Exception ex)
            {
                lstOrg = null;
            }
            return lstOrg;
        }

        public List<PlantModal> GetPlants(long CompCode, string PlantCode)
        {
            List<PlantModal> lstPlant = new List<PlantModal>();
            try
            {
                List<SqlParameter> Iparam = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@CompCode", SqlDbType = SqlDbType.BigInt, Value = CompCode },
                    new SqlParameter() {ParameterName = "@PlantCode", SqlDbType = SqlDbType.NVarChar, Value = PlantCode }
                };
                DataTable dt = SAPHRConnection.ExecuteReader("Usp_Get_Plants", Iparam);

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        PlantModal objplant = new PlantModal();
                        objplant.CompCode = Convert.ToInt64(dr["CompCode"]);
                        objplant.PlantCode = dr["PlantCode"].ToString();
                        objplant.PlantName = dr["PlantName"].ToString();
                        lstPlant.Add(objplant);
                    }
                }
            }
            catch (Exception ex)
            {
                lstPlant = null;
            }
            return lstPlant;
        }

        public List<Vertical> GetVerticals()
        {
            List<Vertical> lstVer = new List<Vertical>();
            try
            {
                DataTable dt = SezConn.ExecuteReader("Usp_Get_VMC_M_Verticals");

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        Vertical objVer = new Vertical();
                        objVer.VerticalId = Convert.ToInt64(dr["VerticalId"]);
                        objVer.VerticalName = dr["VerticalName"].ToString();
                        lstVer.Add(objVer);
                    }
                }
            }
            catch (Exception ex)
            {
                lstVer = null;
            }
            return lstVer;
        }

        public List<VerticalMatrix> GetVerticalMatrix(long VerticalId, int CategoryType)
        {
            List<VerticalMatrix> lstAppr = new List<VerticalMatrix>();
            try
            {
                List<SqlParameter> Iparam = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@VerticaId", SqlDbType = SqlDbType.BigInt, Value = VerticalId },
                    new SqlParameter() {ParameterName = "@CategoryType", SqlDbType = SqlDbType.Int, Value = CategoryType }
                };
                DataTable dt = SezConn.ExecuteReader("Usp_Get_VMC_M_VerticalApproverMatrix", Iparam);

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        VerticalMatrix objappr = new VerticalMatrix();
                        objappr.SequenceNo = Convert.ToInt32(dr["SeqNo"]);
                        objappr.ApproverId = dr["DomainId"].ToString();
                        objappr.ApproverName = dr["Name"].ToString();
                        objappr.ApproverEmail = dr["EmailAdds"].ToString();
                        objappr.ApprDesiganation = dr["Group"].ToString();
                        lstAppr.Add(objappr);
                    }
                    //DataRow dr = dt.Rows[0];
                    //approvals.VerticalId = Convert.ToInt64(dr["VerticalId"]);
                    //approvals.VerticalName = dr["VerticalName"].ToString();
                    //approvals.VerPurApprId = dr["VerPurApprId"].ToString();
                    //approvals.VerPurAppr = dr["VerPurAppr"].ToString();
                    //approvals.VerPurApprEmail = dr["VerPurApprEmail"].ToString();
                    //approvals.QualityApprId = dr["QualityApprId"].ToString();
                    //approvals.QualityApprName = dr["QualityApprName"].ToString();
                    //approvals.QualityApprEmail = dr["QualityApprEmail"].ToString();
                    //approvals.MEApprId = dr["MEApprId"].ToString();
                    //approvals.MEApprName = dr["MEApprName"].ToString();
                    //approvals.MEApprEmail = dr["MEApprEmail"].ToString();
                    //approvals.FinanceApprId = dr["FinanceApprId"].ToString();
                    //approvals.FinanceApprName = dr["FinanceApprName"].ToString();
                    //approvals.FinanceApprEmail = dr["FinanceApprEmail"].ToString();
                    //approvals.CentralPurApprId = dr["CentralPurApprId"].ToString();
                    //approvals.CentralPurApprName = dr["CentralPurApprName"].ToString();
                    //approvals.CentralPurApprEmail = dr["CentralPurApprEmail"].ToString();
                }
            }
            catch (Exception ex)
            {
                lstAppr = null;
            }
            return lstAppr;
        }

        public ClsResponse ValidatePAN(string panno)
        {
            ClsResponse objRes = new ClsResponse();
            PANinfo objBank = new PANinfo("", SAPConnStr);
            objBank.ValidatePan(panno);
            var data = objBank.resultsTable;
            if (data.Rows.Count > 0)
            {
                foreach (DataRow dr in data.Rows)
                {
                    duplicatePanUsers += dr["VenAccNo"].ToString() + "(" + dr["PanName"].ToString() + "),";
                }
                objRes.IsSuccess = "success";
                objRes.sMessage = duplicatePanUsers;
            }
            return objRes;
        }

        //Kiran
        public ClsResponse ValidateGst(string gstno)
        {
            ClsResponse objRes = new ClsResponse();
            Gstinfo objBank = new Gstinfo("", SAPConnStr);
            objBank.ValidateGst(gstno);
            var data = objBank.resultsTable;
            if (data.Rows.Count > 0)
            {
                foreach (DataRow dr in data.Rows)
                {
                    duplicateGstUsers += dr["VenAccNo"].ToString() + "(" + dr["GstName"].ToString() + "),";
                }
                objRes.IsSuccess = "success";
                objRes.sMessage = duplicateGstUsers;
            }
            return objRes;
        }

        public List<BankKeyModel> GetBankKeys(string BankKey)
        {
            List<BankKeyModel> lstBank = new List<BankKeyModel>();
            BankKey objBank = new BankKey("", SAPConnStr);
            objBank.FetchBankDetails(BankKey);
            var dt = objBank.resultsTable;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    BankKeyModel objbank = new BankKeyModel();
                    objbank.BankKey = dr["BankKey"].ToString();
                    objbank.BankName = dr["BankName"].ToString();
                    objbank.LocalAddress = dr["StreetNo"].ToString();
                    objbank.City = dr["City"].ToString();
                    objbank.SwiftCode = dr["InternationalPayments"].ToString();
                    objbank.Country = dr["BankCountryCode"].ToString();
                    lstBank.Add(objbank);
                }
            }
            return lstBank;
        }

        public ReconAccount GetReconAcc(string VenAccGrp)
        {
            ReconAccount objacc = new ReconAccount();
            List<SqlParameter> Iparam = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@VenAccGroup", SqlDbType = SqlDbType.NVarChar, Value = VenAccGrp }
            };
            DataTable dt = SezConn.ExecuteReader("VMC_Get_M_ReconcilAccount", Iparam);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                objacc.ReconAcc = dr["ReconAcc"].ToString();
                objacc.ReconnAccNo = dr["ReconAccountNo"].ToString();
            }
            return objacc;
        }

        public List<PaymentTermModel> GetPaymentTerm(string TermCode)
        {
            List<PaymentTermModel> lstTerms = new List<PaymentTermModel>();
            List<SqlParameter> Iparam = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@TermCode", SqlDbType = SqlDbType.NVarChar, Value = TermCode }
            };
            var dt = SAPHRConnection.ExecuteReader("Usp_Get_PaymentTerms", Iparam);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    PaymentTermModel objbank = new PaymentTermModel();
                    objbank.TermCode = dr["TermCode"].ToString();
                    objbank.TermName = dr["TermName"].ToString();
                    lstTerms.Add(objbank);
                }
            }
            return lstTerms;
        }

        public List<VenSchemaModel> GetVendorSchema(string PurchaseGroup)
        {
            List<VenSchemaModel> lstschema = new List<VenSchemaModel>();
            List<SqlParameter> lstparam = new List<SqlParameter>() {
                new SqlParameter { ParameterName="@OrgCode", SqlDbType=SqlDbType.NVarChar, Value=PurchaseGroup }
            };
            var dt = SAPHRConnection.ExecuteReader("Usp_Get_VMC_VendorSchema", lstparam);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    VenSchemaModel objschema = new VenSchemaModel();
                    objschema.PurOrgCode = dr["OrgCode"].ToString();
                    objschema.SchemaCode = dr["GrpCode"].ToString();
                    objschema.SchemaName = dr["GrpName"].ToString();
                    lstschema.Add(objschema);
                }
            }
            return lstschema;
        }

        public ClsResponse SaveVendor(VendorModel _ven)
        {
            ClsResponse res = new ClsResponse();
            SqlConnection conn = SezConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();
            try
            {
                List<SqlParameter> lstparam1 = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _ven.RequestId },
                    new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.Int, Value= ClsEnum.Process.Vendor_Master_Creation },
                    new SqlParameter() {ParameterName = "@Status", SqlDbType = SqlDbType.Int , Value= ClsEnum.Status.Saved },
                    new SqlParameter() {ParameterName = "@CurrentUser", SqlDbType =SqlDbType.NVarChar, Value = _ven.ActionBy },
                    new SqlParameter() {ParameterName = "@NextUser", SqlDbType = SqlDbType.NVarChar, Value = DBNull.Value },
                    new SqlParameter() {ParameterName= "@CurrUserName", SqlDbType= SqlDbType.NVarChar, Value = _ven.CurrentUser },
                    new SqlParameter() {ParameterName= "@CurrUserEmail", SqlDbType= SqlDbType.NVarChar, Value = _ven.CurrentUserEmail },
                    new SqlParameter() {ParameterName= "@CurrUserEmpCode", SqlDbType= SqlDbType.NVarChar, Value = DBNull.Value },
                    new SqlParameter() {ParameterName= "@Remarks", SqlDbType= SqlDbType.NVarChar, Value = _ven.Comments },
                };
                _ven.RequestId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_ManageRequest", lstparam1);
                _ven.PanNo = string.Empty;
                this.addUpdateVendor(_ven, conn, sqlTrans);

                res.IsSuccess = "success";
                res.RequestId = _ven.RequestId;
                res.sMessage = "Vendor saved successfully.!!";
                sqlTrans.Commit();

                MailConfig objmail = new MailConfig();
                objmail.SendMailForVendorMaster(_ven);
            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                res.IsSuccess = "error";
                res.sMessage = ex.Message;
            }
            return res;
        }

        public ClsResponse CreateVendor(VendorModel _vendor)
        {
            ClsResponse res = new ClsResponse();
            SqlConnection conn = SezConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();
            try
            {
                if (_vendor.Approvals.Count > 0)
                {
                    List<SqlParameter> lstparam1 = new List<SqlParameter>()
                    {
                        new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _vendor.RequestId },
                        new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.Int, Value= ClsEnum.Process.Vendor_Master_Creation },
                        new SqlParameter() {ParameterName = "@Status", SqlDbType = SqlDbType.Int , Value= ClsEnum.Status.Pending_for_approval },
                        new SqlParameter() {ParameterName = "@CurrentUser", SqlDbType =SqlDbType.NVarChar, Value = _vendor.ActionBy },
                        new SqlParameter() {ParameterName = "@NextUser", SqlDbType = SqlDbType.NVarChar, Value = _vendor.Approvals[0].ApproverId },
                        new SqlParameter() {ParameterName= "@CurrUserName", SqlDbType= SqlDbType.NVarChar, Value = _vendor.CurrentUser },
                        new SqlParameter() {ParameterName= "@CurrUserEmail", SqlDbType= SqlDbType.NVarChar, Value = _vendor.CurrentUserEmail },
                        new SqlParameter() {ParameterName= "@CurrUserEmpCode", SqlDbType= SqlDbType.NVarChar, Value = DBNull.Value },
                        new SqlParameter() {ParameterName= "@Remarks", SqlDbType= SqlDbType.NVarChar, Value = _vendor.Comments },
                    };
                    _vendor.RequestId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_ManageRequest", lstparam1);

                    this.addUpdateVendor(_vendor, conn, sqlTrans);

                    foreach (var item in _vendor.Approvals)
                    {
                        List<SqlParameter> lstAppr = new List<SqlParameter>() {
                            new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _vendor.RequestId },
                            new SqlParameter() {ParameterName = "@DomainId", SqlDbType = SqlDbType.NVarChar, Value= item.ApproverId },
                            new SqlParameter() {ParameterName = "@FName", SqlDbType =SqlDbType.NVarChar, Value= item.ApproverName },
                            new SqlParameter() {ParameterName = "@Email", SqlDbType =SqlDbType.NVarChar, Value= item.ApproverEmail },
                            new SqlParameter() {ParameterName = "@Department", SqlDbType =SqlDbType.NVarChar, Value= item.ApprDesiganation },
                            new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.NVarChar, Value= _vendor.ActionBy }
                        };

                        var ApprId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_Ins_VMC_RequestApprovers", lstAppr);
                    }
                    res.IsSuccess = "success";
                    res.RequestId = _vendor.RequestId;
                    res.sMessage = "Vendor create successfully.!!";
                    sqlTrans.Commit();

                    MailConfig objmail = new MailConfig();
                    objmail.SendMailForVendorMaster(_vendor);
                }
                else
                {
                    res.IsSuccess = "error";
                    res.sMessage = "Approval not found.!!";
                }
            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                res.IsSuccess = "error";
                res.sMessage = ex.Message;
            }
            return res;
        }
        public ClsResponse UpdateVendor_Old_BackUp(VendorModel _vendor, int status)
        {
            ClsResponse res = new ClsResponse();
            try
            {
                int result = 0;
                Boolean IsLastApprover = false;
                if (status == 2 || status == 3)
                {
                    List<SqlParameter> lstparam = new List<SqlParameter>()
                    {
                        new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _vendor.RequestId },
                        new SqlParameter() {ParameterName= "@Remark", SqlDbType= SqlDbType.NVarChar, Value = _vendor.Comments },
                        new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.NVarChar, Value = _vendor.ActionBy },
                        new SqlParameter() {ParameterName = "@Status", SqlDbType=SqlDbType.Int, Value = status }
                    };
                    result = SezConn.ExecuteNonQuery("Usp_Upd_VMC_RequestApprovers", lstparam);

                    List<SqlParameter> lstpara = new List<SqlParameter>()
                    {
                        new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _vendor.RequestId }
                    };
                    IsLastApprover = Convert.ToBoolean(SezConn.ExecuteScalar("Usp_VMC_CheckIsLastApprover", lstpara));
                    if (IsLastApprover)
                        status = 5;
                }

                List<SqlParameter> lstparam1 = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _vendor.RequestId },
                    new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.Int, Value= ClsEnum.Process.Vendor_Master_Creation },
                    new SqlParameter() {ParameterName = "@Status", SqlDbType = SqlDbType.Int , Value= status },
                    new SqlParameter() {ParameterName = "@CurrentUser", SqlDbType =SqlDbType.NVarChar, Value = _vendor.ActionBy },
                    new SqlParameter() {ParameterName = "@NextUser", SqlDbType = SqlDbType.NVarChar, Value = DBNull.Value },
                    new SqlParameter() {ParameterName= "@CurrUserName", SqlDbType= SqlDbType.NVarChar, Value = _vendor.CurrentUser },
                    new SqlParameter() {ParameterName= "@CurrUserEmail", SqlDbType= SqlDbType.NVarChar, Value = _vendor.CurrentUserEmail },
                    new SqlParameter() {ParameterName= "@CurrUserEmpCode", SqlDbType= SqlDbType.NVarChar, Value = DBNull.Value },
                    new SqlParameter() {ParameterName= "@Remarks", SqlDbType= SqlDbType.NVarChar, Value = _vendor.Comments },
                };
                result = SezConn.ExecuteNonQuery("Usp_InsUpd_ManageRequest", lstparam1);

                if (result > 0)
                {
                    res.IsSuccess = "success";
                    res.RequestId = _vendor.RequestId;
                    res.sMessage = "Vendor request updated successfully.!!";

                    MailConfig objmail = new MailConfig();
                    objmail.SendMailForVendorMaster(_vendor);
                    if (IsLastApprover)
                    {
                        this.PostJsonToStatging(res.RequestId);
                        ClsFileTransfer.GenerateDMS(res.RequestId);
                    }
                }
            }
            catch (Exception ex)
            {
                res.IsSuccess = "error";
                res.sMessage = ex.Message;
            }
            return res;
        }

        public class VendorCreationMasterData
        {
            public ClsVendorCreationWrapper details { get; set; }
        }


        public ClsResponse UpdateVendor(VendorModel _vendor, int status)
        {
            ClsResponse _Rsp = new ClsResponse();
            ClsResponse _Rsp_SAP = null;
            bool IsSAP = true;
            try
            {
                int result = 0;
                Boolean IsLastApprover = false;
                //string _Msg_Sap = string.Empty;

                List<SqlParameter> lstpara = new List<SqlParameter>() { new SqlParameter() { ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value = _vendor.RequestId } };
                IsLastApprover = Convert.ToBoolean(SezConn.ExecuteScalar("Usp_VMC_CheckIsLastApprover", lstpara));

                if (IsLastApprover)
                {
                    //_Rsp_SAP = new ClsResponse();
                    //_Rsp_SAP = PostToSAP(_vendor);

                    //if (_Rsp_SAP != null && _Rsp_SAP.IsSuccess == "success")
                    //{
                    //    //_Msg_Sap = _Rsp_SAP.sMessage;
                    //}
                    //else {
                    //    return _Rsp_SAP;
                    //}
                }


                if (status == 2 || status == 3)
                {
                    List<SqlParameter> lstparam = new List<SqlParameter>()
                    {
                        new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _vendor.RequestId },
                        new SqlParameter() {ParameterName = "@Remark", SqlDbType= SqlDbType.NVarChar, Value = _vendor.Comments },
                        new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.NVarChar, Value = _vendor.ActionBy },
                        new SqlParameter() {ParameterName = "@Status", SqlDbType=SqlDbType.Int, Value = status },
                        new SqlParameter() {ParameterName = "@IndustryType", SqlDbType=SqlDbType.NVarChar, Value = (string.IsNullOrEmpty(_vendor.IndustryType) ? "" : _vendor.IndustryType)}
                    };

                    result = SezConn.ExecuteNonQuery("Usp_Upd_VMC_RequestApprovers", lstparam);

                    if (IsLastApprover)
                        status = 5;
                }

                List<SqlParameter> lstparam1 = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _vendor.RequestId },
                    new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.Int, Value= ClsEnum.Process.Vendor_Master_Creation },
                    new SqlParameter() {ParameterName = "@Status", SqlDbType = SqlDbType.Int , Value= status },
                    new SqlParameter() {ParameterName = "@CurrentUser", SqlDbType =SqlDbType.NVarChar, Value = _vendor.ActionBy },
                    new SqlParameter() {ParameterName = "@NextUser", SqlDbType = SqlDbType.NVarChar, Value = DBNull.Value },
                    new SqlParameter() {ParameterName= "@CurrUserName", SqlDbType= SqlDbType.NVarChar, Value = _vendor.CurrentUser },
                    new SqlParameter() {ParameterName= "@CurrUserEmail", SqlDbType= SqlDbType.NVarChar, Value = _vendor.CurrentUserEmail },
                    new SqlParameter() {ParameterName= "@CurrUserEmpCode", SqlDbType= SqlDbType.NVarChar, Value = DBNull.Value },
                    new SqlParameter() {ParameterName= "@Remarks", SqlDbType= SqlDbType.NVarChar, Value = _vendor.Comments },
                };
                result = SezConn.ExecuteNonQuery("Usp_InsUpd_ManageRequest", lstparam1);

                if (result > 0)
                {
                    _Rsp.IsSuccess = "success";
                    _Rsp.RequestId = _vendor.RequestId;
                    if (_Rsp_SAP == null)
                    {
                        _Rsp.sMessage = "Vendor request updated successfully.!!";
                        _Rsp.Is_DMS = false;
                    }
                    else
                    {
                        _Rsp.sMessage = _Rsp_SAP.sMessage;
                        _Rsp.Is_DMS = true;
                    }

                    MailConfig objmail = new MailConfig();
                    objmail.SendMailForVendorMaster(_vendor);
                    if (status!=4)
                    {
                        if (IsLastApprover)
                        {
                            this.PostJsonToStatging(_vendor.RequestId);
                            ClsFileTransfer.GenerateDMS(_vendor.RequestId);
                        }
                    }
                }
                else
                {
                    _Rsp.IsSuccess = "error";
                    _Rsp.sMessage = "Vendor Master Creation fail!";
                }
            }
            catch (Exception ex)
            {
                _Rsp.IsSuccess = "error";
                _Rsp.sMessage = ex.Message;
            }
            return _Rsp;
        }


        private ClsResponse PostToSAP(VendorModel _vendor)
        {
            ClsResponse _Rsp = new ClsResponse();
            VendorCreationMasterData VendorCreationMasterData_Obj = VendorCreationMasterMappingModel(_vendor);

            //this.PostJsonToStatging(_vendor.RequestId);    
            if (VendorCreationMasterData_Obj != null &&
                VendorCreationMasterData_Obj.details != null &&
                VendorCreationMasterData_Obj.details.PIID != null
                )
            {
                ClsFileTransfer.GenerateDMS(_vendor.RequestId);

                var Json_VendorCreationMasterData_OBJ = JsonConvert.SerializeObject(VendorCreationMasterData_Obj);

                SavWFStagingPost.Workflows.VendorCreationWrapper Obj_Wrapper = new SavWFStagingPost.Workflows.VendorCreationWrapper();
                Obj_Wrapper.processTemplateId = Convert.ToString(Convert.ToInt64(ClsEnum.Process_Workflows.Vendor_Master_Creation));
                Obj_Wrapper.processInstanceId = Convert.ToString(_vendor.RequestId);

                _Rsp = PostJsonToStatging(Json_VendorCreationMasterData_OBJ, Obj_Wrapper.processTemplateId, Obj_Wrapper.processInstanceId);
                if (_Rsp != null && _Rsp.IsSuccess == "true")
                {
                    ERPPostResult erpPostResultData = Obj_Wrapper.PostToErp(VendorCreationMasterData_Obj.details);
                    if (erpPostResultData != null && erpPostResultData.IsSuccess == true)
                    {
                        _Rsp = new ClsResponse
                        {
                            IsSuccess = "success",
                            sMessage = Convert.ToString(erpPostResultData.MessageSummary),
                            Is_DMS = true
                        };
                    }
                    else
                    {
                        string _Msg_Sap = (erpPostResultData != null && erpPostResultData.MessageSummary != null) ? erpPostResultData.MessageSummary : "";
                        _Rsp = new ClsResponse
                        {
                            IsSuccess = "error",
                            sMessage = "Vendor Master Creation fail! " + _Msg_Sap,
                            Is_DMS = false
                        };
                    }
                }
                else
                {
                    _Rsp = new ClsResponse
                    {
                        IsSuccess = "error",
                        sMessage = "Vendor Master Creation fail! " + _Rsp.sMessage,
                        Is_DMS = false
                    };
                }
            }
            else
            {
                _Rsp = new ClsResponse
                {
                    IsSuccess = "error",
                    sMessage = "Vendor Master Creation fail! " + _Rsp.sMessage,
                    Is_DMS = false
                };
            }
            return _Rsp;
        }

        private VendorCreationMasterData VendorCreationMasterMappingModel(VendorModel _vendor)
        {
            VendorCreationMasterData VendorCreationMasterData_Obj = new VendorCreationMasterData();
            ClsVendorCreationWrapper lstData = new ClsVendorCreationWrapper();
            lstData.reconAccount = _vendor.ReconAccNo;
            lstData.minorityIndicatorsID = string.IsNullOrEmpty(_vendor.MinorityNo) ? "NA" : _vendor.MinorityNo;
            lstData.bankEmailId = _vendor.SuzlonEmail;
            lstData.serviceTaxNo = "NA";
            lstData.address1 = _vendor.AddressLine1;
            lstData.address2 = _vendor.AddressLine2;
            lstData.city = _vendor.City;
            lstData.bankNo = _vendor.BankKey;
            lstData.emailId = _vendor.Email;
            lstData.postalCode = _vendor.PinCode;
            lstData.bankKeyReq = _vendor.IsBankReq == true ? "YES" : "NO";
            lstData.swiftCode = string.IsNullOrEmpty(_vendor.SwiftCode) ? "NA" : _vendor.SwiftCode;
            lstData.MSMEDRegNo = "NA";
            lstData.purchaseORG = _vendor.PurchaseOrg;
            lstData.telephoneNo = string.IsNullOrEmpty(_vendor.TelNo) ? "NA" : _vendor.TelNo;
            lstData.vendorAccGroup = _vendor.AccGroup;
            lstData.bankAccNumber = _vendor.PayeeAccNo;
            lstData.requestorEmailId = _vendor.requestorEmailId; //"@requestEmail";/////////////////
            lstData.accountNo = "NA";
            lstData.paymentKey = _vendor.PaymentTerm;
            lstData.cstNo = "NA";
            lstData.divisionNo = "NA";
            lstData.vendorSchema = _vendor.VenSchema;
            lstData.accHolderName = _vendor.PayeeNameBankRec;
            lstData.paymentTermsNo = "NA";
            lstData.PANNo = string.IsNullOrEmpty(_vendor.PanNo) ? "" : _vendor.PanNo;
            lstData.faxNo = _vendor.FaxNo;
            lstData.language = "ENG";
            lstData.GSTNo = string.IsNullOrEmpty(_vendor.GstNo) ? "NA" : _vendor.GstNo; //isnull(ven.GstNo,'NA') GSTNo, 
            lstData.region = _vendor.State; //ven.StateCode as region,
            lstData.minorityIndicators = _vendor.Minority;
            lstData.countryKey = _vendor.Country;//ven.CountryCode countryKey,
            lstData.GSTVenClasi = "";
            lstData.currency = _vendor.CurrencyCode; // ven.Currency as currency, 
            lstData.exciseRegNo = "NA";
            lstData.title = _vendor.Title;
            lstData.rangeNo = "NA";
            lstData.district = string.IsNullOrEmpty(_vendor.AddressLine3) ? "NA" : _vendor.AddressLine3;//isnull(ven.AddressLine3,'NA') as district, 
            lstData.eccNo = "NA";
            lstData.shortBankKey = "NA";
            lstData.PIID = "VM" + _vendor.RequestId;
            lstData.vatNo = "NA";
            lstData.companyCode = _vendor.Company;
            lstData.bankCountryKey = _vendor.IsBankReq == true ? _vendor.Country : "NA";//	case when ven.IsBankReq=1 then ven.CountryCode else 'NA' end as bankCountryKey,
            lstData.bankKey = _vendor.BankKey;
            lstData.processname = "VendorMaster_V7#VM" + _vendor.RequestId;
            lstData.trainStation = _vendor.VerticalName; //	ver.[VerticalName] as trainStation, 
            lstData.address4 = string.IsNullOrEmpty(_vendor.AddressLine4) ? "NA" : _vendor.AddressLine4;//isnull(ven.AddressLine4,'NA') as address4, 
            lstData.searchTerm = string.IsNullOrEmpty(_vendor.SearchTerm) ? "NA" : _vendor.SearchTerm;//isnull(ven.SearchTerm,'NA') as searchTerm, 
            lstData.name1 = _vendor.VenName;
            lstData.name2 = _vendor.BankRecVenName;
            lstData.mobileNo = string.IsNullOrEmpty(_vendor.MobNo) ? "NA" : _vendor.MobNo;//isnull(ven.MobNo,'NA') as mobileNo  
            VendorCreationMasterData_Obj.details = lstData;
            return VendorCreationMasterData_Obj;
        }

        public VendorModel GetVendorRequest(long RequestId)
        {
            VendorModel objVen = new VendorModel();
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter { ParameterName="@RequestId", SqlDbType=SqlDbType.BigInt, Value= RequestId }
                };
                var dt = SezConn.ExecuteReader("Usp_Get_VMC_VendorInfo", param);
                if (dt.Rows.Count > 0)
                {
                    #region parameter
                    DataRow dr = dt.Rows[0];
                    objVen.VenRefId = Convert.ToInt64(dr["VenRefId"]);
                    objVen.RequesterId = dr["CreatedBy"].ToString();
                    objVen.Category = dr["Category"].ToString();
                    objVen.AccGroup = dr["AccGroup"].ToString();
                    objVen.Company = dr["Company"].ToString();
                    objVen.VerticalId = Convert.ToInt32(dr["VerticalId"]);
                    objVen.PurchaseOrg = dr["PurchaseOrg"].ToString();
                    objVen.VenType = dr["VenType"].ToString();
                    objVen.IsPanApplicable = Convert.ToBoolean(dr["IsPanApplicable"]);
                    objVen.PanNo = dr["PanNo"].ToString();
                    objVen.PanReason = dr["PanReason"].ToString();
                    objVen.DuplicatePanReason = dr["DuplicatePanReason"].ToString();
                    //objVen.DuplicateGstReason = dr["DuplicateGstReason"].ToString();
                    objVen.IsBankReq = Convert.ToBoolean(dr["IsBankReq"]);
                    objVen.BankReason = dr["BankReason"].ToString();
                    objVen.CurrencyCode = dr["Currency"].ToString();
                    objVen.BankKey = dr["BankKey"].ToString();
                    objVen.ReconAccNo = dr["ReconAccNo"].ToString();
                    objVen.SearchTerm = dr["SearchTerm"].ToString();
                    objVen.ProposedNature = dr["ProposedNature"].ToString();
                    objVen.VenName = dr["VenName"].ToString();
                    objVen.BankRecVenName = dr["BankRecVenName"].ToString();
                    objVen.Title = dr["Title"].ToString();
                    objVen.VenSchema = dr["VenSchema"].ToString();
                    objVen.Plant = dr["Plant"].ToString();
                    objVen.SubCategory = dr["SubCategory"].ToString();
                    objVen.ReasonForNewVen = dr["ReasonForNewVen"].ToString();
                    objVen.ExistingVenName = dr["ExistingVenName"].ToString();
                    objVen.CompCIN = dr["CompCIN"].ToString();
                    objVen.DirectorName = dr["DirectorName"].ToString();
                    objVen.Minority = dr["Minority"].ToString();
                    objVen.MinorityNo = dr["MinorityNo"].ToString();
                    objVen.GstClassification = dr["GstClassification"].ToString();
                    objVen.GstNo = dr["GstNo"].ToString();
                    objVen.AddressLine1 = dr["AddressLine1"].ToString();
                    objVen.AddressLine2 = dr["AddressLine2"].ToString();
                    objVen.AddressLine3 = dr["AddressLine3"].ToString();
                    objVen.AddressLine4 = dr["AddressLine4"].ToString();
                    objVen.Country = dr["CountryCode"].ToString();
                    objVen.State = dr["StateCode"].ToString();
                    objVen.City = dr["City"].ToString();
                    objVen.PinCode = dr["PinCode"].ToString();
                    objVen.TelNo = dr["TelNo"].ToString();
                    objVen.MobNo = dr["MobNo"].ToString();
                    objVen.FaxNo = dr["FaxNo"].ToString();
                    objVen.Email = dr["Email"].ToString();
                    objVen.LocalRepresentative = dr["LocalRepresentative"].ToString();
                    objVen.ManLocAddress = dr["ManLocAddress"].ToString();
                    objVen.SuzlonEmail = dr["SuzlonEmail"].ToString();
                    objVen.PayeeAccNo = dr["PayeeAccNo"].ToString();
                    objVen.PayeeAccType = dr["PayeeAccType"].ToString();
                    objVen.PayeeNameBankRec = dr["PayeeNameBankRec"].ToString();
                    objVen.PayeeAddress = dr["PayeeAddress"].ToString();
                    objVen.PaymentTerm = dr["PaymentTerm"].ToString();
                    objVen.ReconAcc = dr["ReconAcc"].ToString();
                    objVen.BankName = dr["BankName"].ToString();
                    objVen.BankAddress = dr["BankAddress"].ToString();
                    objVen.BankCountry = dr["BankCountry"].ToString();
                    objVen.SwiftCode = dr["SwiftCode"].ToString();
                    objVen.StatusId = Convert.ToInt32(dr["StatusId"]);
                    objVen.ITRStatus = Convert.ToInt32(dr["ITRStatus"]);
                    objVen.requestorEmailId = dr["requestorEmailId"].ToString();//added by MrRtn
                    objVen.VerticalName = dr["VerticalName"].ToString();//added by MrRtn 
                    objVen.IsIRNApplicable = dr["IsIRNApplicable"].ToString();//added by MrRtn 
                    objVen.IndustryType = dr["IndustryType"].ToString();//added by MrRtn 
                    objVen.IsFAndADTTeam = dr["IsFAndADTTeam"].ToString();//added by MrRtn 
                    objVen.VerifiedPanName = dr["VerifiedPanName"].ToString();//added by prashant 
                    objVen.TDSComplience = dr["TDSComplience"].ToString();//added by prashant 
                    objVen.NameAtBank = dr["NameAtBank"].ToString();//added by prashant 
                    objVen.GstTradeName = dr["GstTradeName"].ToString();//added by prashant 
                    objVen.EInvoiceStatus = dr["EInvoiceStatus"].ToString();//added by prashant 
                    objVen.EFillingStatus = dr["EFillingStatus"].ToString();//added by prashant 
                    objVen.DateOfLastAgm = dr["DateOfLastAgm"].ToString();//added by prashant 
                    objVen.DateOfBalancesheet = dr["DateOfBalancesheet"].ToString();//added by prashant 
                    objVen.NameOfTheCompany = dr["NameOfTheCompany"].ToString();//added by prashant 
                    objVen.IntPanVal = Convert.ToBoolean(dr["IntPanVal"]);//added by prashant 
                    objVen.IntIndTypeVal = Convert.ToBoolean(dr["IntIndTypeVal"]);//added by prashant
                    objVen.IntCINVal = Convert.ToBoolean(dr["IntCINVal"]);//added by prashant
                    objVen.IntGstVal = Convert.ToBoolean(dr["IntGstVal"]);//added by prashant
                    objVen.IntIRNVal = Convert.ToBoolean(dr["IntIRNVal"]);//added by prashant
                    objVen.IntAccVal = Convert.ToBoolean(dr["IntAccVal"]);//added by prashant   
                    objVen.IsSuccess = "success";
                    #endregion
                }
            }
            catch (Exception ex)
            {
                objVen.RequestId = RequestId;
                objVen.IsSuccess = "error";
                objVen.sMessage = ex.Message;
            }
            return objVen;
        }

        public ClsResponse PostAmendmentRequest(VendorModel _vendor)
        {
            ClsResponse res = new ClsResponse();
            SqlConnection conn = SezConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();
            try
            {
                List<SqlParameter> lstparam1 = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _vendor.RequestId },
                    new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.Int, Value= ClsEnum.Process.Vendor_Master_Creation },
                    new SqlParameter() {ParameterName = "@Status", SqlDbType = SqlDbType.Int , Value= ClsEnum.Status.Pending_for_approval },
                    new SqlParameter() {ParameterName = "@CurrentUser", SqlDbType =SqlDbType.NVarChar, Value = _vendor.ActionBy },
                    new SqlParameter() {ParameterName = "@NextUser", SqlDbType = SqlDbType.NVarChar, Value = DBNull.Value },
                    new SqlParameter() {ParameterName= "@CurrUserName", SqlDbType= SqlDbType.NVarChar, Value = _vendor.CurrentUser },
                    new SqlParameter() {ParameterName= "@CurrUserEmail", SqlDbType= SqlDbType.NVarChar, Value = _vendor.CurrentUserEmail },
                    new SqlParameter() {ParameterName= "@CurrUserEmpCode", SqlDbType= SqlDbType.NVarChar, Value = DBNull.Value },
                    new SqlParameter() {ParameterName= "@Remarks", SqlDbType= SqlDbType.NVarChar, Value = _vendor.Comments },
                };
                _vendor.RequestId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_ManageRequest", lstparam1);

                this.addUpdateVendor(_vendor, conn, sqlTrans);

                res.IsSuccess = "success";
                res.RequestId = _vendor.RequestId;
                res.sMessage = "Vendor Request updated successfully.!!";
                sqlTrans.Commit();

                MailConfig objmail = new MailConfig();
                objmail.SendMailForVendorMaster(_vendor, "Reinitiated");
            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                res.IsSuccess = "error";
                res.sMessage = ex.Message;
            }
            return res;
        }

        private void PostJsonToStatging(long RequestId)
        {
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= RequestId}
                };
                DataTable dt = SezConn.ExecuteReader("Usp_Get_VMC_JSONFORPOSTING", param);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    var res = SAPHRConnection.PostOnStating(dr["JSONDetails"].ToString(), dr["ProcessTemplateId"].ToString(), dr["ProcessInstanceId"].ToString());
                    if (res <= 0)
                    {
                        MailConfig objmail = new MailConfig();
                        objmail.SendMail("Savvion Migration - VMC posting", "<!Doctype><html><head></head><body><span style='font - family: calibri(Body); font - size: 11pt;'>Error during posting Json on statging server.</span></body></html>", ConfigurationManager.AppSettings["ErrorMailTo"].ToString(), null);
                    }
                }
            }
            catch (Exception ex)
            {
                _log.RequestId = RequestId;
                _log.FuntName = "PostJsonToStatging";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                SezConn.AddErrorLog(_log);
            }
        }


        //private void PostJsonToStatging(long RequestId)
        //{
        //    try
        //    {
        //        List<SqlParameter> param = new List<SqlParameter>()
        //        {
        //            new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= RequestId}
        //        };
        //        DataTable dt = SezConn.ExecuteReader("Usp_Get_VMC_JSONFORPOSTING", param);
        //        if (dt.Rows.Count > 0)
        //        {
        //            DataRow dr = dt.Rows[0];
        //            var res = SAPHRConnection.PostOnStating(dr["JSONDetails"].ToString(), dr["ProcessTemplateId"].ToString(), dr["ProcessInstanceId"].ToString());
        //            if (res <= 0)
        //            {
        //                MailConfig objmail = new MailConfig();
        //                objmail.SendMail("Savvion Migration - VMC posting", "<!Doctype><html><head></head><body><span style='font - family: calibri(Body); font - size: 11pt;'>Error during posting Json on statging server.</span></body></html>", ConfigurationManager.AppSettings["ErrorMailTo"].ToString(), null);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _log.RequestId = RequestId;
        //        _log.FuntName = "PostJsonToStatging";
        //        _log.Message = ex.Message;
        //        _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
        //        SezConn.AddErrorLog(_log);
        //    }
        //}


        public ClsResponse PostJsonToStatging(string JSONDetails, string ProcessTemplateId, string ProcessInstanceId)
        {
            ClsResponse _Rsp = new ClsResponse();
            try
            {
                _Rsp = SezConn.PostOnStating(JSONDetails, ProcessTemplateId, ProcessInstanceId);
                if (_Rsp == null || _Rsp.IsSuccess == "false")
                {
                    _Rsp.sMessage = "fail to submit vendor creation master deatils";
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

        private void addUpdateVendor(VendorModel _vendor, SqlConnection conn, SqlTransaction sqlTrans)
        {
            List<SqlParameter> lstven = new List<SqlParameter>() {
                new SqlParameter() {ParameterName = "@VenRefId", SqlDbType =SqlDbType.BigInt, Value= _vendor.VenRefId },
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= _vendor.RequestId },
                new SqlParameter() {ParameterName = "@Category", SqlDbType =SqlDbType.NVarChar, Value= _vendor.Category },
                new SqlParameter() {ParameterName = "@AccGroup", SqlDbType = SqlDbType.NVarChar, Value= _vendor.AccGroup },
                new SqlParameter() {ParameterName = "@Company", SqlDbType =SqlDbType.NVarChar, Value= _vendor.Company },
                new SqlParameter() {ParameterName = "@VerticalId", SqlDbType =SqlDbType.BigInt, Value= _vendor.VerticalId },
                new SqlParameter() {ParameterName = "@PurchaseOrg", SqlDbType =SqlDbType.NVarChar, Value= _vendor.PurchaseOrg },
                new SqlParameter() {ParameterName = "@VenType", SqlDbType =SqlDbType.NVarChar, Value= _vendor.VenType },
                new SqlParameter() {ParameterName = "@IsPanApplicable", SqlDbType =SqlDbType.Bit, Value= _vendor.IsPanApplicable },
                new SqlParameter() {ParameterName = "@PanNo", SqlDbType =SqlDbType.NVarChar, Value= _vendor.PanNo },
                new SqlParameter() {ParameterName = "@PanReason", SqlDbType =SqlDbType.NVarChar, Value= _vendor.PanReason },
                new SqlParameter() {ParameterName = "@DuplicatePanReason", SqlDbType =SqlDbType.NVarChar, Value= _vendor.DuplicatePanReason },
                //new SqlParameter() {ParameterName = "@DuplicateGstReason", SqlDbType =SqlDbType.NVarChar, Value= _vendor.DuplicateGstReason },
                new SqlParameter() {ParameterName = "@IsBankReq", SqlDbType =SqlDbType.Bit, Value= _vendor.IsBankReq },
                new SqlParameter() {ParameterName = "@BankReason", SqlDbType = SqlDbType.NVarChar, Value= _vendor.BankReason },
                new SqlParameter() {ParameterName = "@Currency", SqlDbType = SqlDbType.NVarChar, Value= _vendor.CurrencyCode },
                new SqlParameter() {ParameterName = "@BankKey", SqlDbType =SqlDbType.NVarChar, Value= _vendor.BankKey },
                new SqlParameter() {ParameterName = "@BankCountry", SqlDbType =SqlDbType.NVarChar, Value= _vendor.BankCountry },
                new SqlParameter() {ParameterName = "@BankName", SqlDbType =SqlDbType.NVarChar, Value= _vendor.BankName },
                new SqlParameter() {ParameterName = "@BankAddress", SqlDbType =SqlDbType.NVarChar, Value= _vendor.BankAddress },
                new SqlParameter() {ParameterName = "@ReconAccNo", SqlDbType =SqlDbType.NVarChar, Value= _vendor.ReconAccNo },
                new SqlParameter() {ParameterName = "@SearchTerm", SqlDbType =SqlDbType.NVarChar, Value= _vendor.SearchTerm },
                new SqlParameter() {ParameterName = "@ProposedNature", SqlDbType =SqlDbType.NVarChar, Value= _vendor.ProposedNature },
                new SqlParameter() {ParameterName = "@VenName", SqlDbType =SqlDbType.NVarChar, Value= _vendor.VenName },
                new SqlParameter() {ParameterName = "@BankRecVenName", SqlDbType =SqlDbType.NVarChar, Value= _vendor.BankRecVenName },
                new SqlParameter() {ParameterName = "@Title", SqlDbType =SqlDbType.NVarChar, Value= _vendor.Title },
                new SqlParameter() {ParameterName = "@VenSchema", SqlDbType =SqlDbType.NVarChar, Value= _vendor.VenSchema },
                new SqlParameter() {ParameterName = "@Plant", SqlDbType =SqlDbType.NVarChar, Value= _vendor.Plant },
                new SqlParameter() {ParameterName = "@SubCategory", SqlDbType =SqlDbType.NVarChar, Value= _vendor.SubCategory },
                new SqlParameter() {ParameterName = "@ReasonForNewVen", SqlDbType =SqlDbType.NVarChar, Value= _vendor.ReasonForNewVen },
                new SqlParameter() {ParameterName = "@ExistingVenName", SqlDbType =SqlDbType.NVarChar, Value= _vendor.ExistingVenName },
                new SqlParameter() {ParameterName = "@CompCIN", SqlDbType =SqlDbType.NVarChar, Value= _vendor.CompCIN },
                new SqlParameter() {ParameterName = "@DirectorName", SqlDbType =SqlDbType.NVarChar, Value= _vendor.DirectorName },
                new SqlParameter() {ParameterName = "@Minority", SqlDbType =SqlDbType.NVarChar, Value= _vendor.Minority },
                new SqlParameter() {ParameterName = "@MinorityNo", SqlDbType =SqlDbType.NVarChar, Value= _vendor.MinorityNo },
                new SqlParameter() {ParameterName = "@GstClassification", SqlDbType =SqlDbType.NVarChar, Value= _vendor.GstClassification },
                new SqlParameter() {ParameterName = "@GstNo", SqlDbType =SqlDbType.NVarChar, Value= _vendor.GstNo },
                new SqlParameter() {ParameterName = "@AddressLine1", SqlDbType =SqlDbType.NVarChar, Value= _vendor.AddressLine1 },
                new SqlParameter() {ParameterName = "@AddressLine2", SqlDbType =SqlDbType.NVarChar, Value= _vendor.AddressLine2 },
                new SqlParameter() {ParameterName = "@AddressLine3", SqlDbType =SqlDbType.NVarChar, Value= _vendor.AddressLine3 },
                new SqlParameter() {ParameterName = "@AddressLine4", SqlDbType =SqlDbType.NVarChar, Value= _vendor.AddressLine4 },
                new SqlParameter() {ParameterName = "@CountryCode", SqlDbType =SqlDbType.NVarChar, Value= _vendor.Country },
                new SqlParameter() {ParameterName = "@StateCode", SqlDbType =SqlDbType.NVarChar, Value= _vendor.State },
                new SqlParameter() {ParameterName = "@City", SqlDbType =SqlDbType.NVarChar, Value= _vendor.City },
                new SqlParameter() {ParameterName = "@PinCode", SqlDbType =SqlDbType.NVarChar, Value= _vendor.PinCode },
                new SqlParameter() {ParameterName = "@TelNo", SqlDbType =SqlDbType.NVarChar, Value= _vendor.TelNo },
                new SqlParameter() {ParameterName = "@MobNo", SqlDbType =SqlDbType.NVarChar, Value= _vendor.MobNo },
                new SqlParameter() {ParameterName = "@FaxNo", SqlDbType =SqlDbType.NVarChar, Value= _vendor.FaxNo },
                new SqlParameter() {ParameterName = "@Email", SqlDbType =SqlDbType.NVarChar, Value= _vendor.Email },
                new SqlParameter() {ParameterName = "@LocalRepresentative", SqlDbType =SqlDbType.NVarChar, Value= _vendor.LocalRepresentative },
                new SqlParameter() {ParameterName = "@ManLocAddress", SqlDbType =SqlDbType.NVarChar, Value= _vendor.ManLocAddress },
                new SqlParameter() {ParameterName = "@SuzlonEmail", SqlDbType =SqlDbType.NVarChar, Value= _vendor.SuzlonEmail },
                new SqlParameter() {ParameterName = "@PayeeAccNo", SqlDbType =SqlDbType.NVarChar, Value= _vendor.PayeeAccNo },
                new SqlParameter() {ParameterName = "@PayeeAccType", SqlDbType =SqlDbType.NVarChar, Value= _vendor.PayeeAccType },
                new SqlParameter() {ParameterName = "@PayeeNameBankRec", SqlDbType =SqlDbType.NVarChar, Value= _vendor.PayeeNameBankRec },
                new SqlParameter() {ParameterName = "@PayeeAddress", SqlDbType =SqlDbType.NVarChar, Value= _vendor.PayeeAddress },
                new SqlParameter() {ParameterName = "@PaymentTerm", SqlDbType =SqlDbType.NVarChar, Value= _vendor.PaymentTerm },
                new SqlParameter() { ParameterName= "@SwiftCode", SqlDbType=SqlDbType.NVarChar, Value= _vendor.SwiftCode },
                new SqlParameter() { ParameterName= "@DuplicatepanUsers", SqlDbType=SqlDbType.NVarChar, Value =
                !string.IsNullOrEmpty(_vendor.duplicatepanUsers) ? Convert.ToString(_vendor.duplicatepanUsers).Replace("'","''") : _vendor.duplicatepanUsers
                },
                //new SqlParameter() { ParameterName= "@DuplicategstUsers", SqlDbType=SqlDbType.NVarChar, Value= _vendor.duplicategstUsers },
                new SqlParameter() { ParameterName= "@ITRStatus", SqlDbType=SqlDbType.Int, Value= _vendor.ITRStatus },
                new SqlParameter() { ParameterName = "@ActionBy", SqlDbType =SqlDbType.NVarChar, Value= _vendor.ActionBy },
                new SqlParameter() { ParameterName= "@IsIRNApplicable", SqlDbType=SqlDbType.NVarChar, Value= _vendor.IsIRNApplicable },
                new SqlParameter() { ParameterName = "@IndustryType", SqlDbType =SqlDbType.NVarChar, Value= _vendor.IndustryType },
                new SqlParameter() { ParameterName = "@VerifiedPanName", SqlDbType =SqlDbType.NVarChar, Value= _vendor.VerifiedPanName },
                new SqlParameter() { ParameterName = "@TDSComplience", SqlDbType =SqlDbType.NVarChar, Value= _vendor.TDSComplience },
                new SqlParameter() { ParameterName = "@NameAtBank", SqlDbType =SqlDbType.NVarChar, Value= _vendor.NameAtBank },
                new SqlParameter() { ParameterName = "@GstTradeName", SqlDbType =SqlDbType.NVarChar, Value= _vendor.GstTradeName },
                new SqlParameter() { ParameterName = "@EInvoiceStatus", SqlDbType =SqlDbType.NVarChar, Value= _vendor.EInvoiceStatus },
                new SqlParameter() { ParameterName = "@EFillingStatus", SqlDbType =SqlDbType.NVarChar, Value= _vendor.EFillingStatus },
                new SqlParameter() { ParameterName = "@DateOfLastAgm", SqlDbType =SqlDbType.NVarChar, Value= _vendor.DateOfLastAgm },
                new SqlParameter() { ParameterName = "@DateOfBalancesheet", SqlDbType =SqlDbType.NVarChar, Value= _vendor.DateOfBalancesheet },
                new SqlParameter() { ParameterName = "@NameOfTheCompany", SqlDbType =SqlDbType.NVarChar, Value= _vendor.NameOfTheCompany },
                new SqlParameter() { ParameterName = "@IntPanVal", SqlDbType =SqlDbType.NVarChar, Value= _vendor.IntPanVal },
                new SqlParameter() { ParameterName = "@IntIndTypeVal", SqlDbType =SqlDbType.NVarChar, Value= _vendor.IntIndTypeVal },
                new SqlParameter() { ParameterName = "@IntCINVal", SqlDbType =SqlDbType.NVarChar, Value= _vendor.IntCINVal },
                new SqlParameter() { ParameterName = "@IntGstVal", SqlDbType =SqlDbType.NVarChar, Value= _vendor.IntGstVal },
                new SqlParameter() { ParameterName = "@IntIRNVal", SqlDbType =SqlDbType.NVarChar, Value= _vendor.IntIRNVal },
                new SqlParameter() { ParameterName = "@IntAccVal", SqlDbType =SqlDbType.NVarChar, Value= _vendor.IntAccVal }
            };

            _vendor.VenRefId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_Ins_VMC_VendorInfo", lstven);
        }

        public DataTable GetReport(VMCFilter filter)
        {
            DataTable dt = new DataTable();
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= filter.RequestId },
                    new SqlParameter() {ParameterName = "@StatusId", SqlDbType = SqlDbType.BigInt, Value= filter.StatusId },
                    new SqlParameter() {ParameterName = "@InitiatedBy", SqlDbType = SqlDbType.NVarChar, Value= filter.InitiatedBy },
                    new SqlParameter() {ParameterName = "@ActivityName", SqlDbType = SqlDbType.NVarChar, Value= filter.ActivityName },
                    new SqlParameter() {ParameterName = "@VerticalId", SqlDbType = SqlDbType.BigInt, Value= filter.VerticalId },
                    new SqlParameter() {ParameterName = "@AppliedFrom", SqlDbType = SqlDbType.Date, Value= filter.AppliedFrom },
                    new SqlParameter() {ParameterName = "@AppliedTill", SqlDbType = SqlDbType.Date, Value= filter.AppliedTill },
                    new SqlParameter() {ParameterName = "@VendorName", SqlDbType = SqlDbType.NVarChar, Value= filter.VendorName },
                    new SqlParameter() {ParameterName = "@CompanyCode", SqlDbType = SqlDbType.NVarChar, Value= filter.CompanyCode }
                };
                dt = SezConn.ExecuteReader("Usp_Get_VMC_Report", param);
            }
            catch (Exception ex)
            {
                _log.FuntName = "GetReport";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                _log.OccureBy = "";
                SezConn.AddErrorLog(_log);
            }
            return dt;
        }

        public List<Status> GetITRStatus()
        {
            List<Status> lstVer = new List<Status>();
            try
            {
                DataTable dt = SezConn.ExecuteReader("Usp_Get_VMC_ITRStatus");

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        Status objStatus = new Status();
                        objStatus.StatusId = Convert.ToInt32(dr["StatusId"]);
                        objStatus.Name = dr["FillingStatus"].ToString();
                        lstVer.Add(objStatus);
                    }
                }
            }
            catch (Exception ex)
            {
                lstVer = null;
            }
            return lstVer;
        }

        public async Task<ClsResponse> AuthenticateApi()
        {
            ClsResponse lstVer = new ClsResponse();           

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
                var sData= await response.Content.ReadAsStringAsync();
                if(response.StatusCode.ToString()=="OK")
                {
                    List<SqlParameter> remparam1 = new List<SqlParameter>()
                            {                            
                            new SqlParameter() {ParameterName = "@JsonAccessToken", SqlDbType =SqlDbType.NVarChar, Value= sData},
                            };
                    DataTable dt1 = SezConn.ExecuteReader("Usp_InsAccessToken", remparam1);                   
                    if (dt1.Rows.Count > 0)
                    {
                        lstVer.sData = Convert.ToString(dt1.Rows[0]["AccessToken"]);
                    }
                }
                
            }
            catch (HttpRequestException ex)
            {
                return null;
            }            
            return lstVer;
        }
        public async Task<ClsResponse> SearchGSTINApi()
        {
            ClsResponse lstVer = new ClsResponse();

            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://api.sandbox.co.in/gsp/public/gstin/27AADCS0472N1Z2"),
                Headers ={
                     { "accept", "application/json" },
                    { "Authorization", "eyJhbGciOiJIUzUxMiJ9.eyJhdWQiOiJBUEkiLCJyZWZyZXNoX3Rva2VuIjoiZXlKaGJHY2lPaUpJVXpVeE1pSjkuZXlKaGRXUWlPaUpCVUVraUxDSnpkV0lpT2lKbVlYTnpZeTVrZEVCemRYcHNiMjR1WTI5dElpd2lZWEJwWDJ0bGVTSTZJbXRsZVY5c2FYWmxYMVkzY1ZKWE1rdFlOWEV3UnpobWJEaG5iVmQzYzFodlJXOUJlWFptYkVKc0lpd2lhWE56SWpvaVlYQnBMbk5oYm1SaWIzZ3VZMjh1YVc0aUxDSmxlSEFpT2pFM01qTTROekV5T1RBc0ltbHVkR1Z1ZENJNklsSkZSbEpGVTBoZlZFOUxSVTRpTENKcFlYUWlPakUyT1RJeU5EZzRPVEI5LkJJcUtVaGFPUFRNRzVDWkNyNDREcGl3VndBeTUzb29mQ1ZSbUdjMnlEZWExSy1nQ1FoUzB2N1ZTcW1oOXdTeUtrR2FnSDhRYXZsVUotbzREelBCdTZRIiwic3ViIjoiZmFzc2MuZHRAc3V6bG9uLmNvbSIsImFwaV9rZXkiOiJrZXlfbGl2ZV9WN3FSVzJLWDVxMEc4Zmw4Z21Xd3NYb0VvQXl2ZmxCbCIsImlzcyI6ImFwaS5zYW5kYm94LmNvLmluIiwiZXhwIjoxNjkyMzM1MjkwLCJpbnRlbnQiOiJBQ0NFU1NfVE9LRU4iLCJpYXQiOjE2OTIyNDg4OTB9.DMgQGHQU-m0I-vMfoy8RRHfBCGbjyK2bRd0H60FD2K2T1rt6ZTSiBfeyI48CWOysTouyU22Sg1RS2ljtPECO0w" },
                    { "x-api-key", "key_live_V7qRW2KX5q0G8fl8gmWwsXoEoAyvflBl" },
                    { "x-api-version", "1.0" },

                    },
            };
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            using (var response = await client.SendAsync(request))
            {
                //response.EnsureSuccessStatusCode();
                lstVer.sData = await response.Content.ReadAsStringAsync();
                //Console.WriteLine(body);
            }

            return lstVer;

        }
        public async Task<ClsResponse> GetPanVerificationAdvanceApi(string PanNo)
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
                        Method = HttpMethod.Post,
                        RequestUri = new Uri("https://api.sandbox.co.in/kyc/pan"),
                        Headers =
                    {
                        { "accept", "application/json" },
                        { "Authorization",AccessToken},
                        { "x-api-key", "key_live_V7qRW2KX5q0G8fl8gmWwsXoEoAyvflBl" },
                        { "x-api-version", "1.0" },
                    },
                        Content = new StringContent("{\"reason\":\"FOR TESTING\",\"consent\":\"Y\",\"pan\":\""+ PanNo + "\"}")
                        {
                            Headers =
                                {
                                    ContentType = new MediaTypeHeaderValue("application/json")
                                }
                        }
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
                _log.FuntName = "Search Pan API";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                SezConn.AddErrorLog(_log);
                lstVer.sData = null;
            }

            return lstVer;

        }
        public async Task<ClsResponse> GetTdsComplianceApi(string PanNo)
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
                        RequestUri = new Uri("https://api.sandbox.co.in/itd/reporting-portal/tds/206-ab/"+ PanNo +""),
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
                _log.FuntName = "Tds Compliance Pan API";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                SezConn.AddErrorLog(_log);
                lstVer.sData = null;
            }

            return lstVer;

        }
        public async Task<ClsResponse> GetBankVerificationApi(string PayeeAccNo, string BankKey)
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
                        RequestUri = new Uri("https://api.sandbox.co.in/bank/"+ BankKey + "/accounts/"+ PayeeAccNo + "/verify"),
                        Headers =
                    {
                        { "accept", "application/json" },
                        { "Authorization",AccessToken},
                        { "x-api-key", "key_live_V7qRW2KX5q0G8fl8gmWwsXoEoAyvflBl" },
                        { "x-api-version", "2.0" },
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
                _log.FuntName = "Bank Verification API";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                SezConn.AddErrorLog(_log);
                lstVer.sData = null;
            }

            return lstVer;

        }
        public async Task<ClsResponse> GetGSTINVerificationApi(string GstNo)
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
                        RequestUri = new Uri("https://api.sandbox.co.in/gsp/public/gstin/"+ GstNo+""),
                        Headers =
                    {
                        { "accept", "application/json" },
                        { "Authorization",AccessToken},
                        { "x-api-key", "key_live_V7qRW2KX5q0G8fl8gmWwsXoEoAyvflBl" },
                        { "x-api-version", "2.0" },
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
                _log.FuntName = "GSTIN Verification API";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                SezConn.AddErrorLog(_log);
                lstVer.sData = null;
            }

            return lstVer;

        }
        public async Task<ClsResponse> GetCompanyMasterDataApi(string CINNo)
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
                        RequestUri = new Uri("https://api.sandbox.co.in/mca/companies/"+CINNo+"?consent=y&reason=This%20Api%20used%20for%20CIN%20Number%20Verification"),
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
                _log.FuntName = "Bank Verification API";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                SezConn.AddErrorLog(_log);
                lstVer.sData = null;
            }

            return lstVer;

        }
        public async Task<ClsResponse> GetTestApi()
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
                        RequestUri = new Uri("https://api.sandbox.co.in/mca/companies/L40100GJ1995PLC025447?consent=y&reason=This%20Api%20used%20for%20CIN%20Number%20Verification"),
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
            catch(Exception ex)
            {
                _log.RequestId = 0;
                _log.FuntName = "Bank Verification API";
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
                if (dt.Rows.Count== 0)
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
                            if(dt1.Rows.Count>0)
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
    }
}