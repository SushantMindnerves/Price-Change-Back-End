using CommonLibrary;
using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using SavvSAPConnector;
using SavWFStagingPost.Workflows;
using SEZWebAPI.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using static SavvSAPConnector.SearchWR;

namespace SEZWebAPI.DAL
{
    public class VendorBlockUnblockDAL
    {
        string SQLConString = Convert.ToString(ConfigurationManager.ConnectionStrings["SEZConn"]);
        SqlConnection SqlCon = null;
        DBConnection SezConn = null;
        SqlCommand SqlCmd = null;
        SqlDataReader dr;
        ErrorLog _log = null;
        private string SAPConnStr;
        public VendorBlockUnblockDAL()
        {
            SezConn = new DBConnection();
            _log = new Models.ErrorLog();
            _log.ProcessId = 4;
            SAPConnStr = ConfigurationManager.AppSettings["SAPServer"].ToString();
        }
        public List<VerticalBU> GetBUVerticals(string DomainId,string RType)
        {
            List<VerticalBU> lstVer = new List<VerticalBU>();
            try
            {
                List<SqlParameter> Iparam = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@DomainId", SqlDbType = SqlDbType.VarChar, Value = DomainId },
                    new SqlParameter() {ParameterName = "@RType", SqlDbType = SqlDbType.VarChar, Value = RType }
                };
                DataTable dt = SezConn.ExecuteReader("Usp_Get_VBU_Verticals", Iparam);

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        VerticalBU objVer = new VerticalBU();
                        objVer.VerticalId = Convert.ToInt64(dr["Id"]);
                        objVer.VerticalName = dr["Vertical"].ToString();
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

        public List<ReasonsBU> GetBUReasons()
        {
            List<ReasonsBU> lstVer = new List<ReasonsBU>();
            try
            {                
                DataTable dt = SezConn.ExecuteReader("Usp_Get_VBU_Reasons");

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        ReasonsBU objVer = new ReasonsBU();
                        objVer.ReasonId = Convert.ToInt64(dr["Id"]);
                        objVer.Reason = dr["Reasons"].ToString();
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
        public List<SubVerticalBU> GetBUSubVerticals(string DomainId, string RType)
        {
            List<SubVerticalBU> lstVer = new List<SubVerticalBU>();
            try
            {
                List<SqlParameter> Iparam = new List<SqlParameter>()
                {                    
                    new SqlParameter() {ParameterName = "@DomainId", SqlDbType = SqlDbType.VarChar, Value = DomainId },
                    new SqlParameter() {ParameterName = "@RType", SqlDbType = SqlDbType.VarChar, Value = RType }
                };
                DataTable dt = SezConn.ExecuteReader("Usp_Get_VBU_SubVerticals", Iparam);

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        SubVerticalBU objVer = new SubVerticalBU();
                        objVer.VerticalId = Convert.ToInt64(dr["Id"]);
                        objVer.SubVerticalName = dr["Vertical"].ToString();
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
        public List<Approvars> GetBUApprovarsByVerticals(string VerticalId)
        {
            List<Approvars> lstVer = new List<Approvars>();
            try
            {
                List<SqlParameter> Iparam = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@VerticalId", SqlDbType = SqlDbType.VarChar, Value = VerticalId }
                };
                DataTable dt = SezConn.ExecuteReader("Usp_Get_VBU_ApproveerDetails", Iparam);

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        Approvars objVer = new Approvars();
                        objVer.Name = dr["BUController"].ToString();
                        objVer.Domain = dr["BUControllerDomainId"].ToString();
                        objVer.Email = dr["BUControllerEmail"].ToString();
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
       
        public VendorBUDetailsModel GetAllVendorDetails(SearchVendor _VBUModel)
        {
            
            VendorBUDetailsModel lstVBUDetails = new VendorBUDetailsModel();
            List<VendorBUDetails> lstVBUDet = new List<VendorBUDetails>();
            List<VendorBUFiltDetails> lstVBUFiDet = new List<VendorBUFiltDetails>();
            //List<VendorBUFiltDetails> lstVBUFiDetTemp = new List<VendorBUFiltDetails>();
            List<VendorBUPurOrgCode> lstVBUPODet = new List<VendorBUPurOrgCode>();
            VendorBlockUnblock objBank = new VendorBlockUnblock("", SAPConnStr);            
            SearchWR objsear = new SearchWR();
            objsear.CompanyCode = _VBUModel.CompanyCode;

            if (_VBUModel.lstVendorBUVen.Count > 0)
            {
                List<ConVendorBUVen> SearchBUVen = new List<ConVendorBUVen>();
                SearchBUVen = (from item in _VBUModel.lstVendorBUVen
                               select new ConVendorBUVen()
                               {
                                   VenName =item.Name== null ? "": Convert.ToString(item.Name)
                               }).ToList();
                objsear.lstVendorBUVen = SearchBUVen;
            }
            if (_VBUModel.lstVendorBUPan.Count > 0)
            {
                List<ConVendorBUPan> SearchBUPan = new List<ConVendorBUPan>();
                SearchBUPan = (from item in _VBUModel.lstVendorBUPan
                               select new ConVendorBUPan()
                               {
                                   PanNo = item.Name == null ? "" : Convert.ToString(item.Name)
                               }).ToList();
                objsear.lstVendorBUPan = SearchBUPan;
            }
            if (_VBUModel.lstVendorBUGst.Count > 0)
            {
                List<ConVendorBUGst> SearchBUGst = new List<ConVendorBUGst>();
                SearchBUGst = (from item in _VBUModel.lstVendorBUGst
                               select new ConVendorBUGst()
                               {
                                   GstNo = item.Name == null ? "" : Convert.ToString(item.Name)
                               }).ToList();
                objsear.lstVendorBUGst = SearchBUGst;
            }        

            objBank.FetchFromSAP(objsear);
            var dt = objBank.resultsTable;
            if (_VBUModel.Category == "Block")
            {
                if (dt.Tables[0].Rows.Count > 0)
                {                    
                    var reobjbu = (from DataRow dr in dt.Tables[0].Rows
                                   select new VendorBUDetails()
                                   {
                                       VendorCode = Convert.ToString(dr["LIFNR"]).Trim(),
                                       VendorName = Convert.ToString(dr["NAME1"]).Trim(),
                                       CompanyCode = Convert.ToString(dr["BUKRS"]).Trim(),
                                       State = Convert.ToString(dr["BEZEI"]).Trim(),
                                       GSTN = Convert.ToString(dr["STCD3"]).Trim(),
                                       PAN = Convert.ToString(dr["STENR"]).Trim(),
                                       BlockForAll = Convert.ToString(dr["SPERR"]).Trim() == "X" ? true : false,
                                       BlockForPayment = Convert.ToString(dr["ZSPERR"]).Trim() == "X" ? true : false,
                                       BlockForAllO = Convert.ToString(dr["SPERR"]).Trim() == "X" ? true : false,
                                       BlockForPaymentO = Convert.ToString(dr["ZSPERR"]).Trim() == "X" ? true : false,
                                   }).Select(m => new {
                                       m.VendorCode,
                                       m.VendorName,
                                       m.CompanyCode,
                                       m.State,
                                       m.GSTN,
                                       m.PAN,
                                       m.BlockForAll,
                                       m.BlockForPayment,
                                       m.BlockForAllO,
                                       m.BlockForPaymentO
                                   }).Distinct().ToList();

                    lstVBUDet = (from item in reobjbu
                                 select new VendorBUDetails()
                                 {
                                     VendorCode = item.VendorCode,
                                     VendorName = item.VendorName,
                                     CompanyCode = item.CompanyCode,
                                     State = item.State,
                                     GSTN = item.GSTN,
                                     PAN = item.PAN,
                                     BlockForAll = item.BlockForAll,
                                     BlockForPayment = item.BlockForPayment,
                                     BlockForAllO = item.BlockForAllO,
                                     BlockForPaymentO = item.BlockForPaymentO,
                                 }).ToList();                   
                }
            }
            else if (_VBUModel.Category == "Unblock")
            {
                if (dt.Tables[0].Rows.Count > 0)
                {                                                                
                  var reobjbu = (from DataRow dr in dt.Tables[0].Rows
                                                       select new VendorBUDetails()
                                                       {
                                                            VendorCode = Convert.ToString(dr["LIFNR"]).Trim(),
                                                            VendorName = Convert.ToString(dr["NAME1"]).Trim(),
                                                            CompanyCode = Convert.ToString(dr["BUKRS"]).Trim(),
                                                            State = Convert.ToString(dr["BEZEI"]).Trim(),
                                                            GSTN = Convert.ToString(dr["STCD3"]).Trim(),
                                                            PAN = Convert.ToString(dr["STENR"]).Trim(),
                                                            BlockForAll = Convert.ToString(dr["SPERR"]).Trim() == "X" ? false : true,
                                                           BlockForPayment = Convert.ToString(dr["ZSPERR"]).Trim() == "X" ? false : true,
                                                           BlockForAllO = Convert.ToString(dr["SPERR"]).Trim() == "X" ? false : true,
                                                           BlockForPaymentO = Convert.ToString(dr["ZSPERR"]).Trim() == "X" ? false : true,
                                                       }).Select(m => new {
                                                           m.VendorCode,
                                                           m.VendorName,
                                                           m.CompanyCode,
                                                           m.State,
                                                           m.GSTN,
                                                           m.PAN,
                                                           m.BlockForAll,
                                                           m.BlockForPayment,
                                                           m.BlockForAllO,
                                                           m.BlockForPaymentO
                                                       }).Distinct().ToList();

                    lstVBUDet = (from item in reobjbu
                                   select new VendorBUDetails()
                                   {                                        
                                        VendorCode = item.VendorCode,
                                        VendorName = item.VendorName,
                                        CompanyCode = item.CompanyCode,
                                        State = item.State,
                                        GSTN = item.GSTN,
                                        PAN = item.PAN,
                                        BlockForAll = item.BlockForAll,
                                        BlockForPayment = item.BlockForPayment,
                                        BlockForAllO = item.BlockForAllO,
                                        BlockForPaymentO = item.BlockForPaymentO,
                }).ToList();                    
                }
            }

            if (dt.Tables[0].Rows.Count > 0)
            {
                lstVBUPODet = (from DataRow dr in dt.Tables[0].Rows
                               select new VendorBUPurOrgCode()
                               {
                                   CompCode = Convert.ToString(dr["BUKRS"]).Trim(),
                                   PurOrgCode = Convert.ToString(dr["EKORG"]).Trim(),
                                   VendorCode = Convert.ToString(dr["LIFNR"]).Trim()
                               }).ToList();
            }

            if (dt.Tables[1].Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Tables[1].Rows)
                {
                    VendorBUFiltDetails objbuf = new VendorBUFiltDetails();
                    objbuf.VendorCode = dr["LIFNR"].ToString();
                    objbuf.CompanyCode = dr["BUKRS"].ToString();
                    objbuf.BlockForAll = dr["SPERR"].ToString();
                    objbuf.VendorName = dr["NAME1"].ToString();
                    objbuf.State = dr["BEZEI"].ToString();
                    objbuf.GSTN = dr["STCD3"].ToString();
                    objbuf.PAN = dr["STENR"].ToString();
                    objbuf.BlockForPayment = dr["ZSPERR"].ToString();
                    lstVBUFiDet.Add(objbuf);
                }
            }
            //lstVBUFiDet=lstVBUFiDetTemp.Join(lstVBUDet, a => a.PAN, b => b.PAN, (a, b) => new { a.CName, b.SName }).ToList();
            lstVBUDetails.lstVendorBUDetails = lstVBUDet;
            lstVBUDetails.lstVendorBUFiltDetails = lstVBUFiDet;
            lstVBUDetails.lstVendorBUPurOrgCodeDetails = lstVBUPODet;

            return lstVBUDetails;
        }

        public List<VPGList> GetAllVendorDetailsByReason(SearchVendor _group)
        {
            List<VPGList> lstVBUApprDetails = new List<VPGList>();                     

            try
            {
                List<SqlParameter> Iparam = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@Category", SqlDbType = SqlDbType.VarChar, Value = _group.Category },
                    new SqlParameter() {ParameterName = "@CompanyCode", SqlDbType = SqlDbType.VarChar, Value = _group.CompanyCode },
                    new SqlParameter() {ParameterName = "@lblVPG", SqlDbType = SqlDbType.VarChar, Value = _group.lblVPG },
                    new SqlParameter() {ParameterName = "@lstVendorBUVen", SqlDbType = SqlDbType.NVarChar, Value =JsonConvert.SerializeObject(_group.lstVendorBUVen)},
                    new SqlParameter() {ParameterName = "@lstVendorBUPan", SqlDbType = SqlDbType.NVarChar, Value =JsonConvert.SerializeObject(_group.lstVendorBUPan)},
                    new SqlParameter() {ParameterName = "@lstVendorBUGst", SqlDbType = SqlDbType.NVarChar, Value =JsonConvert.SerializeObject(_group.lstVendorBUGst)}
                };
                DataTable dt = SezConn.ExecuteReader("Usp_GetAllVendorDetailsByReason", Iparam);

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        VPGList objVer = new VPGList();
                        objVer.Name = dr["Name"].ToString();                       
                        lstVBUApprDetails.Add(objVer);
                    }
                }
            }
            catch (Exception ex)
            {
                lstVBUApprDetails = null;
            }

            return lstVBUApprDetails;
        }

        //Usp_Get_VBUFinal_ApproveerDetailsForBlock
        public List<Approvars> GetAllApproversDetailsForBlock(Models.SearchApprovers _group)
        {
            List<Approvars> lstVBUApprDetails = new List<Approvars>();
            try
            {
                List<SqlParameter> Iparam = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@One", SqlDbType = SqlDbType.Bit, Value = _group.One },
                    new SqlParameter() {ParameterName = "@Two", SqlDbType = SqlDbType.Bit, Value = _group.Two },
                    new SqlParameter() {ParameterName = "@Three", SqlDbType = SqlDbType.Bit, Value = _group.Three },
                    new SqlParameter() {ParameterName = "@Four", SqlDbType = SqlDbType.Bit, Value = _group.Four },
                    new SqlParameter() {ParameterName = "@Five", SqlDbType = SqlDbType.Bit, Value = _group.Five },
                    new SqlParameter() {ParameterName = "@VId", SqlDbType = SqlDbType.VarChar, Value = _group.VId }
                };
                DataTable dt = SezConn.ExecuteReader("Usp_Get_VBUFinal_ApproveerDetailsForBlock", Iparam);

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        Approvars objVer = new Approvars();
                        objVer.Name = dr["BUController"].ToString();
                        objVer.Domain = dr["BUControllerDomainId"].ToString();
                        objVer.Email = dr["BUControllerEmail"].ToString();
                        lstVBUApprDetails.Add(objVer);
                    }
                }
            }
            catch (Exception ex)
            {
                lstVBUApprDetails = null;
            }

            return lstVBUApprDetails;
        }
        public List<Approvars> GetAllApproversDetails(Models.SearchApprovers _group)
        {
            List<Approvars> lstVBUApprDetails = new List<Approvars>();
            try
            {
                List<SqlParameter> Iparam = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@One", SqlDbType = SqlDbType.Bit, Value = _group.One },
                    new SqlParameter() {ParameterName = "@Two", SqlDbType = SqlDbType.Bit, Value = _group.Two },
                    new SqlParameter() {ParameterName = "@Three", SqlDbType = SqlDbType.Bit, Value = _group.Three },
                    new SqlParameter() {ParameterName = "@Four", SqlDbType = SqlDbType.Bit, Value = _group.Four },
                    new SqlParameter() {ParameterName = "@Five", SqlDbType = SqlDbType.Bit, Value = _group.Five },
                    new SqlParameter() {ParameterName = "@VId", SqlDbType = SqlDbType.VarChar, Value = _group.VId }
                };
                DataTable dt = SezConn.ExecuteReader("Usp_Get_VBUFinal_ApproveerDetails", Iparam);

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        Approvars objVer = new Approvars();
                        objVer.Name = dr["BUController"].ToString();
                        objVer.Domain = dr["BUControllerDomainId"].ToString();
                        objVer.Email = dr["BUControllerEmail"].ToString();
                        lstVBUApprDetails.Add(objVer);
                    }
                }
            }
            catch (Exception ex)
            {
                lstVBUApprDetails = null;
            }

            return lstVBUApprDetails;
        }

        public ClsResponse CreateVBURequest(VendorBUDetailsModel _VBUModel, string JsonVendorBUDetails, string JsonVendorBUApproversDetails,string JsonVendorBUPurOrgCodeDetails)
        {
            ClsResponse res = new ClsResponse();
            try
            {
                this.addUpdateVBURequest(_VBUModel, JsonVendorBUDetails, JsonVendorBUApproversDetails, JsonVendorBUPurOrgCodeDetails);
                if (_VBUModel.RequestId > 0)
                {
                    res.RequestId = _VBUModel.RequestId;
                    res.IsSuccess = "success";
                    res.sMessage = "Request Create Successfully!!";

                    //Email Send
                    MailConfig objMail = new MailConfig();
                    objMail.SendMailForVendorBlockUnblock(_VBUModel);
                }
            }
            catch (Exception ex)
            {
                res.IsSuccess = "error";
                res.sMessage = ex.Message;
            }
            return res;
        }
        public ClsResponse TransferVBURequest(TransferBU _VBUModel)
        {
            ClsResponse res = new ClsResponse();                       
            try
            {                                                                           
                    List<SqlParameter> lstparam1 = new List<SqlParameter>()
                    {
                        new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _VBUModel.RequestId },
                        new SqlParameter() {ParameterName = "@TranferFrom", SqlDbType = SqlDbType.VarChar, Value=_VBUModel.TranferFrom },
                        new SqlParameter() {ParameterName = "@TranferTo", SqlDbType = SqlDbType.VarChar, Value=_VBUModel.TranferTo  }                       
                    };
                    long i = SezConn.ExecuteNonQuery("Usp_TransferRequest", lstparam1);
                if(i>0)
                {
                    res.IsSuccess = "success";
                    res.sMessage = "Request Transfer Successfully!!";
                    MailConfig objmail = new MailConfig();
                    objmail.SendMailForVendorBlockUnblockafterTransferRequest(_VBUModel);

                }
                    else
                {
                    res.IsSuccess = "error";
                    res.sMessage = "Request Transfer failed!!";
                }
                   
                   
                   
            }
            catch (Exception ex)
            {                
                res.IsSuccess = "error";
                res.sMessage = ex.Message;
            }
            return res;
        }
        public ClsResponse NeedCorrectionVBURequest(VendorBUDetailsModel _VBUModel, string JsonVendorBUDetails, string JsonVendorBUApproversDetails, string JsonVendorBUPurOrgCodeDetails)
        {
            ClsResponse res = new ClsResponse();
            try
            {
                this.NeedCorrectVBURequest(_VBUModel, JsonVendorBUDetails, JsonVendorBUApproversDetails, JsonVendorBUPurOrgCodeDetails);
                if (_VBUModel.IsSuccess=="success")
                {
                    res.RequestId = _VBUModel.RequestId;
                    res.IsSuccess = "success";
                    res.sMessage = "Request Create Successfully!!";

                    //Email Send
                    MailConfig objMail = new MailConfig();
                    objMail.SendMailForVendorBlockUnblock(_VBUModel);
                }
            }
            catch (Exception ex)
            {
                res.IsSuccess = "error";
                res.sMessage = ex.Message;
            }
            return res;
        }
        private void addUpdateVBURequest(VendorBUDetailsModel _VBUModel, string JsonVendorBUDetails, string JsonVendorBUApproversDetails,string JsonVendorBUPurOrgCodeDetails)
        {
            SqlConnection conn = SezConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();
            try
            {
                //Insert ManageRequest
                List<SqlParameter> lstparam1 = new List<SqlParameter>()
                    {
                        new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _VBUModel.RequestId },
                        new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.Int, Value= ClsEnum.Process.Vendor_Block },
                        new SqlParameter() {ParameterName = "@Status", SqlDbType = SqlDbType.Int , Value= ClsEnum.Status.Pending_for_approval },
                        new SqlParameter() {ParameterName = "@CurrentUser", SqlDbType =SqlDbType.NVarChar, Value = _VBUModel.ActionBy },
                        new SqlParameter() {ParameterName = "@NextUser", SqlDbType = SqlDbType.NVarChar, Value = _VBUModel.lstVendorBUApproversDetails[0].Domain },
                        new SqlParameter() {ParameterName= "@CurrUserName", SqlDbType= SqlDbType.NVarChar, Value = _VBUModel.CurrentUser },
                        new SqlParameter() {ParameterName= "@CurrUserEmail", SqlDbType= SqlDbType.NVarChar, Value = _VBUModel.CurrentUserEmail },
                        new SqlParameter() {ParameterName= "@CurrUserEmpCode", SqlDbType= SqlDbType.NVarChar, Value = DBNull.Value },
                        new SqlParameter() {ParameterName= "@Remarks", SqlDbType= SqlDbType.NVarChar, Value = _VBUModel.Comments },
                    };
                    _VBUModel.RequestId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_ManageRequest", lstparam1);
                if (_VBUModel.RequestId > 0)
                {
                    //Insert VBU_RequestVendors
                    if (_VBUModel != null)
                    {
                        List<SqlParameter> remparam1 = new List<SqlParameter>()
                            {
                            new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _VBUModel.RequestId },
                            new SqlParameter() {ParameterName = "@RequestCatergory", SqlDbType =SqlDbType.VarChar, Value= _VBUModel.RequestCatergory },
                            new SqlParameter() {ParameterName = "@Vertical", SqlDbType =SqlDbType.BigInt, Value= _VBUModel.Vertical },
                            new SqlParameter() {ParameterName = "@SubVertical", SqlDbType =SqlDbType.BigInt, Value= _VBUModel.SubVertical },
                            new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.VarChar, Value= _VBUModel.ActionBy },
                            new SqlParameter() {ParameterName = "@ReasonO", SqlDbType =SqlDbType.Bit, Value= _VBUModel.ReasonO },
                            new SqlParameter() {ParameterName = "@ReasonT", SqlDbType =SqlDbType.Bit, Value= _VBUModel.ReasonT },
                            new SqlParameter() {ParameterName = "@ReasonTh", SqlDbType =SqlDbType.Bit, Value= _VBUModel.ReasonTh },
                            new SqlParameter() {ParameterName = "@ReasonF", SqlDbType =SqlDbType.Bit, Value= _VBUModel.ReasonF },
                            new SqlParameter() {ParameterName = "@ReasonFi", SqlDbType =SqlDbType.Bit, Value= _VBUModel.ReasonFi },
                            new SqlParameter() {ParameterName = "@VendorCode", SqlDbType =SqlDbType.VarChar, Value= _VBUModel.VendorCode },
                            new SqlParameter() {ParameterName = "@PanNo", SqlDbType =SqlDbType.VarChar, Value= _VBUModel.PanNo },
                            new SqlParameter() {ParameterName = "@GSTN", SqlDbType =SqlDbType.VarChar, Value= _VBUModel.GSTN },
                            new SqlParameter() {ParameterName = "@CompanyCode", SqlDbType =SqlDbType.VarChar, Value= _VBUModel.CompanyCode},
                            new SqlParameter() {ParameterName = "@Comments", SqlDbType =SqlDbType.VarChar, Value= _VBUModel.Comments},
                            };
                        int icount = Convert.ToInt32(SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_VBU_Request", remparam1));

                    }
                    //Insert VBU_RequestVendors
                    if (JsonVendorBUDetails != "")
                    {
                        List<SqlParameter> remparam1 = new List<SqlParameter>()
                            {
                            new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _VBUModel.RequestId },
                            new SqlParameter() {ParameterName = "@JsonVendorBUDetails", SqlDbType =SqlDbType.NVarChar, Value= JsonVendorBUDetails},
                            };
                        int icount = Convert.ToInt32(SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_VBU_RequestVendorsDetails", remparam1));

                    }
                    //Insert VBU_PurchaseOrg
                    if (JsonVendorBUPurOrgCodeDetails != "")
                    {
                        List<SqlParameter> remparam1 = new List<SqlParameter>()
                            {
                            new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _VBUModel.RequestId },
                            new SqlParameter() {ParameterName = "@JsonVendorBUPurOrgCodeDetails", SqlDbType =SqlDbType.NVarChar, Value= JsonVendorBUPurOrgCodeDetails},
                            };
                        int icount = Convert.ToInt32(SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_VBU_RequestPurOrgDetails", remparam1));

                    }
                    //Insert VBU_RequestApprovers
                    if (JsonVendorBUApproversDetails != "")
                    {
                        List<SqlParameter> remparam1 = new List<SqlParameter>()
                            {
                            new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _VBUModel.RequestId },
                            new SqlParameter() {ParameterName = "@JsonVendorBUApproversDetails", SqlDbType =SqlDbType.NVarChar, Value= JsonVendorBUApproversDetails},
                            };
                        int icount = Convert.ToInt32(SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_VBU_RequestApproversDetails", remparam1));

                    }
                }
                    sqlTrans.Commit();
            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                // print error log
                _log.OccureBy = "";
                _log.RequestId = _VBUModel.RequestId;
                _log.FuntName = "InsertVBURequest";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                SezConn.AddErrorLog(_log);
            }
        }
        private void NeedCorrectVBURequest(VendorBUDetailsModel _VBUModel, string JsonVendorBUDetails, string JsonVendorBUApproversDetails, string JsonVendorBUPurOrgCodeDetails)
        {
            SqlConnection conn = SezConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();
            try
            {
                
                //if (_VBUModel.RequestId > 0)
                //{
                    //Insert VBU_RequestVendors
                    if (_VBUModel != null)
                    {
                        List<SqlParameter> remparam1 = new List<SqlParameter>()
                            {
                            new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _VBUModel.RequestId },
                            new SqlParameter() {ParameterName = "@RequestCatergory", SqlDbType =SqlDbType.VarChar, Value= _VBUModel.RequestCatergory },
                            new SqlParameter() {ParameterName = "@Vertical", SqlDbType =SqlDbType.BigInt, Value= _VBUModel.Vertical },
                            new SqlParameter() {ParameterName = "@SubVertical", SqlDbType =SqlDbType.BigInt, Value= _VBUModel.SubVertical },
                            new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.VarChar, Value= _VBUModel.ActionBy },
                            new SqlParameter() {ParameterName = "@ReasonO", SqlDbType =SqlDbType.Bit, Value= _VBUModel.ReasonO },
                            new SqlParameter() {ParameterName = "@ReasonT", SqlDbType =SqlDbType.Bit, Value= _VBUModel.ReasonT },
                            new SqlParameter() {ParameterName = "@ReasonTh", SqlDbType =SqlDbType.Bit, Value= _VBUModel.ReasonTh },
                            new SqlParameter() {ParameterName = "@ReasonF", SqlDbType =SqlDbType.Bit, Value= _VBUModel.ReasonF },
                            new SqlParameter() {ParameterName = "@ReasonFi", SqlDbType =SqlDbType.Bit, Value= _VBUModel.ReasonFi },
                            new SqlParameter() {ParameterName = "@VendorCode", SqlDbType =SqlDbType.VarChar, Value= _VBUModel.VendorCode },
                            new SqlParameter() {ParameterName = "@PanNo", SqlDbType =SqlDbType.VarChar, Value= _VBUModel.PanNo },
                            new SqlParameter() {ParameterName = "@GSTN", SqlDbType =SqlDbType.VarChar, Value= _VBUModel.GSTN },
                            new SqlParameter() {ParameterName = "@CompanyCode", SqlDbType =SqlDbType.VarChar, Value= _VBUModel.CompanyCode},
                            new SqlParameter() {ParameterName = "@Comments", SqlDbType =SqlDbType.VarChar, Value= _VBUModel.Comments},
                            };
                        int icount = Convert.ToInt32(SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_VBU_Request", remparam1));

                    }
                    //Insert VBU_RequestVendors
                    if (JsonVendorBUDetails != "")
                    {
                        List<SqlParameter> remparam1 = new List<SqlParameter>()
                            {
                            new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _VBUModel.RequestId },
                            new SqlParameter() {ParameterName = "@JsonVendorBUDetails", SqlDbType =SqlDbType.NVarChar, Value= JsonVendorBUDetails},
                            };
                        int icount = Convert.ToInt32(SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_VBU_RequestVendorsDetails", remparam1));

                    }
                    //Insert VBU_PurchaseOrg
                    if (JsonVendorBUPurOrgCodeDetails != "")
                    {
                        List<SqlParameter> remparam1 = new List<SqlParameter>()
                            {
                            new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _VBUModel.RequestId },
                            new SqlParameter() {ParameterName = "@JsonVendorBUPurOrgCodeDetails", SqlDbType =SqlDbType.NVarChar, Value= JsonVendorBUPurOrgCodeDetails},
                            };
                        int icount = Convert.ToInt32(SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_VBU_RequestPurOrgDetails", remparam1));

                    }
                    //Insert VBU_RequestApprovers
                    if (JsonVendorBUApproversDetails != "")
                    {
                        List<SqlParameter> remparam1 = new List<SqlParameter>()
                            {
                            new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _VBUModel.RequestId },
                            new SqlParameter() {ParameterName = "@JsonVendorBUApproversDetails", SqlDbType =SqlDbType.NVarChar, Value= JsonVendorBUApproversDetails},
                            };
                        int icount = Convert.ToInt32(SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_VBU_RequestApproversDetails", remparam1));

                    }
                    if (_VBUModel != null)
                    {
                    //Insert ManageRequest
                    List<SqlParameter> lstparam1 = new List<SqlParameter>()
                    {
                        new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _VBUModel.RequestId },
                        new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.Int, Value= ClsEnum.Process.Vendor_Block },
                        new SqlParameter() {ParameterName = "@Status", SqlDbType = SqlDbType.Int , Value= ClsEnum.Status.Pending_for_approval },
                        new SqlParameter() {ParameterName = "@CurrentUser", SqlDbType =SqlDbType.NVarChar, Value = _VBUModel.ActionBy },
                        new SqlParameter() {ParameterName = "@NextUser", SqlDbType = SqlDbType.NVarChar, Value = _VBUModel.lstVendorBUApproversDetails[0].Domain },
                        new SqlParameter() {ParameterName= "@CurrUserName", SqlDbType= SqlDbType.NVarChar, Value = _VBUModel.CurrentUser },
                        new SqlParameter() {ParameterName= "@CurrUserEmail", SqlDbType= SqlDbType.NVarChar, Value = _VBUModel.CurrentUserEmail },
                        new SqlParameter() {ParameterName= "@CurrUserEmpCode", SqlDbType= SqlDbType.NVarChar, Value = DBNull.Value },
                        new SqlParameter() {ParameterName= "@Remarks", SqlDbType= SqlDbType.NVarChar, Value = _VBUModel.Comments },
                    };
                    int icount = Convert.ToInt32(SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_ManageRequest", lstparam1));
                    }

                //}
                sqlTrans.Commit();
                conn.Close();
                _VBUModel.IsSuccess = "success";
            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                conn.Close();
                _VBUModel.IsSuccess = "error";
                // print error log
                _log.OccureBy = "";
                _log.RequestId = _VBUModel.RequestId;
                _log.FuntName = "InsertVBURequest";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                SezConn.AddErrorLog(_log);
            }
        }
        public VendorBUDetailsModel GetVendorBURequest(long RequestId)
        {
            VendorBUDetailsModel objVen = new VendorBUDetailsModel();
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter { ParameterName="@RequestId", SqlDbType=SqlDbType.BigInt, Value= RequestId }
                };
                DataSet ds = SezConn.ExecuteReaderds("Usp_Get_VBU_VendorRequest", param);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    #region parameter
                    DataRow dr = ds.Tables[0].Rows[0];                    
                    objVen.RequestCatergory = Convert.ToString(dr["RequestCatergory"]);
                    objVen.Vertical = Convert.ToInt32(dr["Vertical"]);
                    objVen.SubVertical = Convert.ToInt32(dr["SubVertical"]);                   
                    objVen.CreatedBy = Convert.ToString(dr["CreatedBy"]);
                    objVen.ReasonO = Convert.ToBoolean(dr["ReasonOne"]);
                    objVen.ReasonT = Convert.ToBoolean(dr["ReasonTwo"]);
                    objVen.ReasonTh = Convert.ToBoolean(dr["ReasonThree"]);
                    objVen.ReasonF = Convert.ToBoolean(dr["Reasonfour"]);
                    objVen.ReasonFi = Convert.ToBoolean(dr["ReasonFive"]);
                    objVen.VendorCode = Convert.ToString(dr["VendorCode"]);
                    objVen.PanNo = Convert.ToString(dr["PanNo"]);
                    objVen.GSTN = Convert.ToString(dr["GSTN"]);                                    
                    objVen.CompanyCode = Convert.ToString(dr["CompanyCode"]);
                    objVen.Comments = Convert.ToString(dr["Comments"]);
                    objVen.StatusId = Convert.ToInt32(dr["StatusId"]);

                    if (ds.Tables[1].Rows.Count > 0)
                    {                          
                        List<VendorBUDetails> VendorBUDetailsList = new List<VendorBUDetails>();
                        VendorBUDetailsList = (from DataRow drr in ds.Tables[1].Rows
                                       select new VendorBUDetails()
                                       {
                                           IsSelected=true,                                          
                                           VendorCode = Convert.ToString(drr["VendorCode"]),
                                           VendorName = Convert.ToString(drr["Name"]),
                                           CompanyCode = Convert.ToString(drr["Company"]),
                                           State = Convert.ToString(drr["State"]),
                                           GSTN = Convert.ToString(drr["Gstn"]),
                                           PAN = Convert.ToString(drr["PAN"]),
                                           BlockForAll = Convert.ToBoolean(drr["BlockForAll"]),
                                           BlockForPayment = Convert.ToBoolean(drr["BlockForPayment"]),
                                           BlockForAllO = Convert.ToBoolean(drr["BlockForAllO"]),
                                           BlockForPaymentO = Convert.ToBoolean(drr["BlockForPaymentO"]),
                                       }).ToList();
                        objVen.lstVendorBUDetails = VendorBUDetailsList;
                    }
                    if (ds.Tables[2].Rows.Count > 0)
                    {
                        List<VendorBUApprovers> VendorBUDetailsApprList = new List<VendorBUApprovers>();
                        VendorBUDetailsApprList = (from DataRow drr in ds.Tables[2].Rows
                                               select new VendorBUApprovers()
                                               {                                                   
                                                   Name = Convert.ToString(drr["ApproverName"]),
                                                   Domain = Convert.ToString(drr["Domain"]),
                                                   Email = Convert.ToString(drr["Email"])                                                  
                                               }).ToList();
                        objVen.lstVendorBUApproversDetails = VendorBUDetailsApprList;
                    }
                    if (ds.Tables[3].Rows.Count > 0)
                    {
                        List<VendorBUPurOrgCode> lstVBUPODet = new List<VendorBUPurOrgCode>();
                        lstVBUPODet = (from DataRow drr in ds.Tables[3].Rows
                                       select new VendorBUPurOrgCode()
                                       {
                                           CompCode = Convert.ToString(drr["CompCode"]).Trim(),
                                           PurOrgCode = Convert.ToString(drr["PurOrgCode"]).Trim(),
                                           VendorCode = Convert.ToString(drr["VendorCode"]).Trim()
                                       }).ToList();
                        objVen.lstVendorBUPurOrgCodeDetails = lstVBUPODet;
                    }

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
        //GetWorkFlowHistory
        public List<VendorBUWorkflow>  GetWorkFlowHistory(long RequestId)
        {
            List<VendorBUWorkflow> lstVBUWorkFlowDetails = new List<VendorBUWorkflow>();
            try
            {
                List<SqlParameter> Iparam = new List<SqlParameter>()
                {
                   new SqlParameter { ParameterName="@RequestId", SqlDbType=SqlDbType.BigInt, Value= RequestId }
                };
                DataTable dt = SezConn.ExecuteReader("USP_Get_VBU_ApprovalHistory", Iparam);

                if (dt.Rows.Count > 0)
                {
                    List<VendorBUWorkflow> VendorBUWorkflowDetailsList = new List<VendorBUWorkflow>();
                    VendorBUWorkflowDetailsList = (from DataRow dr in dt.Rows
                                           select new VendorBUWorkflow()
                                           {
                                               Status = Convert.ToString(dr["Status"]),
                                               EmpName = Convert.ToString(dr["EmpName"]),
                                               Remarks = Convert.ToString(dr["Remarks"]),                                               
                                               CreatedOn = Convert.ToString(dr["CreatedOn"]),
                                               RequestType=Convert.ToString(dr["RequestType"])
                                           }).ToList();
                    lstVBUWorkFlowDetails = VendorBUWorkflowDetailsList;


                }
            }
            catch (Exception ex)
            {
                lstVBUWorkFlowDetails = null;
            }

            return lstVBUWorkFlowDetails;
        }
        public ClsResponse UpdateVendor(VendorBUDetailsModel _vendor, int status)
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
                IsLastApprover = Convert.ToBoolean(SezConn.ExecuteScalar("Usp_VBU_CheckIsLastApprover", lstpara));

                if (status!=4)
                {
                    if (status!=3)
                    {
                        if (IsLastApprover)
                        {
                            _Rsp_SAP = new ClsResponse();
                            _Rsp_SAP = PostToSAP(_vendor);

                            if (_Rsp_SAP != null && _Rsp_SAP.IsSuccess == "success")
                            {
                                //_vendor.VendorNo = "";
                            }
                            else
                            {
                                return _Rsp_SAP;
                            }
                        }
                    }
                }


                if (status == 2 || status == 3 || status == 4)
                {
                    List<SqlParameter> lstparam = new List<SqlParameter>()
                    {
                        new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _vendor.RequestId },
                        new SqlParameter() {ParameterName = "@Remark", SqlDbType= SqlDbType.NVarChar, Value = _vendor.Comments },
                        new SqlParameter() {ParameterName = "@ActionBy", SqlDbType =SqlDbType.NVarChar, Value = _vendor.ActionBy },
                        new SqlParameter() {ParameterName = "@Status", SqlDbType=SqlDbType.Int, Value = status }                        
                    };

                    result = SezConn.ExecuteNonQuery("Usp_Upd_VBU_RequestApprovers", lstparam);

                    if (status != 4)
                    {
                        if (status != 3)
                        {
                            if (IsLastApprover)
                                status = 5;
                        }
                    }
                }

                List<SqlParameter> lstparam1 = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _vendor.RequestId },
                    new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.Int, Value= ClsEnum.Process.Vendor_Block },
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
                        _Rsp.sMessage = "Request updated successfully.!!";
                        _Rsp.Is_DMS = false;
                    }
                    else
                    {
                        _Rsp.sMessage = _Rsp_SAP.sMessage;
                        _Rsp.Is_DMS = true;
                    }

                    MailConfig objmail = new MailConfig();
                    objmail.SendMailForVendorBlockUnblock(_vendor);
                    if (status != 4)
                    {
                        if (status != 3)
                        {
                            if (IsLastApprover)
                            {
                                objmail.SendMailForVendorBlockUnblockafterSAPPosting(_vendor);
                            }
                        }
                    }

                }
                else
                {
                    _Rsp.IsSuccess = "error";
                    _Rsp.sMessage = "Request fail!";
                }
            }
            catch (Exception ex)
            {
                _Rsp.IsSuccess = "error";
                _Rsp.sMessage = ex.Message;
            }
            return _Rsp;
        }
        private ClsResponse PostToSAP(VendorBUDetailsModel _vendor)
        {
            ClsResponse _Rsp = new ClsResponse();           

            List<SqlParameter> lstpara = new List<SqlParameter>() {
                new SqlParameter() { ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value = _vendor.RequestId },
                new SqlParameter() { ParameterName = "@RequestCatergory", SqlDbType = SqlDbType.VarChar, Value = _vendor.RequestCatergory }
            };
            DataTable dt = SezConn.ExecuteReader("Usp_VBU_BlockUnblockVendorsData", lstpara);
            if (dt.Rows.Count > 0)
            {
                ClsVendorBlockUnblockMapper VendorBUData_Obj = new ClsVendorBlockUnblockMapper();              

                if (dt.Rows.Count > 0 && dt !=null)
                {
                    GenerateWorkflowHistoryPDF(_vendor);

                    ClsFileTransfer.GenerateDMSVBU(_vendor.RequestId);


                    SavWFStagingPost.Workflows.VendorBlockUnblockWrapper Obj_Wrapper = new SavWFStagingPost.Workflows.VendorBlockUnblockWrapper(); 
                
                        Obj_Wrapper.processInstanceId = Convert.ToString(_vendor.RequestId);
                        Obj_Wrapper.processTemplateId = Convert.ToString(Convert.ToInt64(ClsEnum.Process.Vendor_Block));
                        
                        
                        ERPPostResult erpPostResultData = Obj_Wrapper.PostToErp(dt, ConfigurationManager.AppSettings["FolderNameVBU"].ToString(),_vendor.RequestId);
                        if (erpPostResultData != null && erpPostResultData.IsSuccess == true)
                            {
                                _Rsp = new ClsResponse
                                {
                                    IsSuccess = "success",
                                    sMessage = "Vendor'"+ _vendor.RequestCatergory+ "' Request Posted Successfully.",
                                    //Is_DMS = true
                                };                        
                            }
                        else
                            {
                                string _Msg_Sap = (erpPostResultData != null && erpPostResultData.MessageSummary != null) ? erpPostResultData.MessageSummary : "";
                                _Rsp = new ClsResponse
                                {
                                    IsSuccess = "error",
                                    sMessage = "Vendor Block Or Unblock fail! " + _Msg_Sap,
                                    //Is_DMS = false
                                };
                            }
                    

                }
            else
            {
                _Rsp = new ClsResponse
                {
                    IsSuccess = "error",
                    sMessage = "Vendor Block Or Unblock fail! " + _Rsp.sMessage,
                    //Is_DMS = false
                };
            }
            }
            return _Rsp;
        }
        public string CurrentStatus(string RequestId)
        {
            string CurrentStatus = string.Empty;
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequetID", SqlDbType =SqlDbType.NVarChar, Value= RequestId },
                };
                DataTable dt = SezConn.ExecuteReader("Usp_Get_VBU_CurrentStatus", param);

                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    CurrentStatus = dr["StatusId"].ToString();
                }
            }
            catch (Exception ex)
            {

            }
            return CurrentStatus;
        }
        public void GenerateWorkflowHistoryPDF(VendorBUDetailsModel _vendor)
        {
            string pdfPath = "";
            string basePath = ConfigurationManager.AppSettings["vendorInvoicePDF"];
            string destinationPath = ConfigurationManager.AppSettings["UploadDocumentPath"];           
            string htmlFileName = string.Empty;
            string pdfFileName = string.Empty;           
            string body = string.Empty;
            htmlFileName = "WorkFlowHistoryPDF.html";
            pdfFileName = _vendor.RequestId +"_WorkFlowHistoryPDF.pdf";           

            string file = Path.Combine(basePath, "WorkflowTemplate", htmlFileName);
            string pdfFilePath = Path.Combine(destinationPath, pdfFileName);
            using (StreamReader reader = new StreamReader(file))
            {
                body = reader.ReadToEnd();
            }

            body = body.Replace("#WorkflowHistoryDetails", GetWorkflowDetailsHTML(_vendor));

            //var result = GenerateDebitNotePdf(body, pdfFilePath);
        }
        private string GetWorkflowDetailsHTML(VendorBUDetailsModel _vendor)
        {
            var itemDetailHtml = "";
            
            List<SqlParameter> Iparam = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType=SqlDbType.BigInt, Value= _vendor.RequestId },
                new SqlParameter() {ParameterName = "@ActionBy", SqlDbType=SqlDbType.VarChar, Value= _vendor.ActionBy },
                new SqlParameter() {ParameterName = "@Comments", SqlDbType=SqlDbType.VarChar, Value= _vendor.Comments }
            };
            DataTable WorkflowHistory = SezConn.ExecuteReader("Usp_Get_VBU_RequestHistory", Iparam);

            if (WorkflowHistory.Rows.Count > 0)
            {
                foreach (DataRow dr1 in WorkflowHistory.Rows)
                {                                 
                    itemDetailHtml = itemDetailHtml + "<tr style='text - align:center;'>" +
                                        "<td style='border: 1px solid;'>" + dr1["ChangeBy"].ToString() + "</td>" +
                                        "<td style='border: 1px solid;'>" + dr1["ChangeOn"].ToString() + "</td>" +
                                        "<td style='border: 1px solid;'>" + dr1["StausDesc"].ToString() + "</td>" +
                                        "<td style='border: 1px solid;'>" + dr1["Remarks"].ToString() + "</td>" +
                                        "</tr> ";
                }
            }            

            return itemDetailHtml;
        }
        //public string GenerateDebitNotePdf(string body, string pdfFilePath)
        //{
        //    NReco.PdfGenerator.HtmlToPdfConverter htmltopdf = new NReco.PdfGenerator.HtmlToPdfConverter();
        //    htmltopdf.Size = NReco.PdfGenerator.PageSize.A4;
        //    htmltopdf.Orientation = NReco.PdfGenerator.PageOrientation.Portrait;
        //    if (File.Exists(pdfFilePath))
        //    {
        //        File.Delete(pdfFilePath);
        //    }
        //    htmltopdf.GeneratePdf(body, null, pdfFilePath);

        //    return pdfFilePath;
        //}

        #region  GetVendorBlockUnblockReports
        public List<ClsVBUReports> GetVendorBlockUnblockReports(string RequestId, string VenCode,
            string InitiateFromDate, string InitiateToDate, string PendingWith, long? StatusId = 0)
        {            
            List<ClsVBUReports> lstData = new List<ClsVBUReports>();
            try
            {                 
                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[VBU_USP_Get_BlockUnblockRPT]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", Convert.ToString(RequestId));
                    SqlCmd.Parameters.AddWithValue("@VenCode", Convert.ToString(VenCode));
                    SqlCmd.Parameters.AddWithValue("@InitiateFromDate", Convert.ToString(InitiateFromDate));
                    SqlCmd.Parameters.AddWithValue("@InitiateToDate", Convert.ToString(InitiateToDate));
                    SqlCmd.Parameters.AddWithValue("@StatusId", Convert.ToString(StatusId));
                    SqlCmd.Parameters.AddWithValue("@PendingWith", Convert.ToString(PendingWith));

                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            lstData.Add(new ClsVBUReports
                            {
                                SrNo = Convert.ToString(dr["SrNo"]),
                                RequestId = Convert.ToString(dr["RequestId"]),
                                CreatedBy = Convert.ToString(dr["CreatedBy"]),
                                CreatedDate = Convert.ToString(dr["CreatedDate"]),
                                RequestCatergory = Convert.ToString(dr["RequestCatergory"]),
                                Vertical = Convert.ToString(dr["Vertical"]),
                                SubVertical = Convert.ToString(dr["SubVertical"]),
                                VerticalName = Convert.ToString(dr["VerticalName"]),
                                SubVerticalName = Convert.ToString(dr["SubVerticalName"]),
                                Reason = Convert.ToString(dr["Reason"]),
                                Comments = Convert.ToString(dr["Comments"]),
                                CompanyCode = Convert.ToString(dr["CompanyCode"]),
                                Name = Convert.ToString(dr["Name"]),
                                State = Convert.ToString(dr["State"]),
                                Gstn = Convert.ToString(dr["Gstn"]),
                                PAN = Convert.ToString(dr["PAN"]),
                                BlockForAll = Convert.ToString(dr["BlockForAll"]),
                                BlockForPayment = Convert.ToString(dr["BlockForPayment"]),
                                InstanceStatus = Convert.ToString(dr["InstanceStatus"]),
                                NextUser = Convert.ToString(dr["NextUser"]),
                                ProcessId = Convert.ToString(dr["ProcessId"]),
                                ProcessName = Convert.ToString(dr["ProcessName"]),
                                StatusId = Convert.ToString(dr["StatusId"]),                            
                                IsSuccess = "success",
                                sMessage = "success"

                            });
                        }
                    }
                    else
                    {
                        lstData.Add(new ClsVBUReports
                        {
                            IsSuccess = "fail",
                            sMessage = "No any Record found"
                        });
                    }
                }                
            }
            catch (Exception exp)
            {
                lstData.Add(new ClsVBUReports
                {
                    IsSuccess = "fail",
                    sMessage = "Exception Message :-" + Convert.ToString(exp.Message)
                });
            }
            return lstData;
        }
        #endregion

    }
}
