using SEZWebAPI.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;

namespace SEZWebAPI.DAL
{
    public class CommonDAL
    {
        DBConnection SezConn = null;
        ErrorLog _log = null;

        public CommonDAL()
        {
            SezConn = new DBConnection();
            _log = new Models.ErrorLog();
            _log.ProcessId = 2;
        }

        public List<Country> GetAllCountries(string CountryCode)
        {
            List<Country> lstData = new List<Country>();
            try
            {
                List<SqlParameter> Iparam = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@CountryCode", SqlDbType =SqlDbType.NVarChar, Value = CountryCode }
                };
                DataTable dt = SAPHRConnection.ExecuteReader("Usp_Get_Countries", Iparam);
                if (dt.Rows.Count > 0)
                {
                    foreach(DataRow dr in dt.Rows)
                    {
                        Country objCty = new Country();
                        objCty.CountryCode = dr["CountryCode"].ToString();
                        objCty.CountryName = dr["CountryName"].ToString();
                        lstData.Add(objCty);
                    }
                }
            }
            catch (Exception ex)
            {
                _log.RequestId = 0;
                _log.FuntName = "GetAllCountries";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                _log.OccureBy = "";
                SezConn.AddErrorLog(_log);
                throw;
            }
            return lstData;
        }

        public List<State> GetAllStates(string CountryCode, string StateCode)
        {
            List<State> lstData = new List<State>();
            try
            {
                List<SqlParameter> Iparam = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@CountryCode", SqlDbType =SqlDbType.NVarChar, Value = CountryCode },
                    new SqlParameter() {ParameterName = "@StateCode", SqlDbType =SqlDbType.NVarChar, Value = StateCode }
                };
                DataTable dt = SAPHRConnection.ExecuteReader("Usp_Get_States", Iparam);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        State objst = new State();
                        objst.StateCode = dr["StateCode"].ToString();
                        objst.StateName = dr["StateName"].ToString();
                        lstData.Add(objst);
                    }
                }
            }
            catch (Exception ex)
            {
                _log.RequestId = 0;
                _log.FuntName = "GetAllStates";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                _log.OccureBy = "";
                SezConn.AddErrorLog(_log);
                throw;
            }
            return lstData;
        }

        public List<ClsCurrency> GetAllCurrencies(string CurrencyCode)
        {
            List<ClsCurrency> lstCurrencies = new List<ClsCurrency>();
            try
            {
                List<SqlParameter> Iparam = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@CurrencyCode", SqlDbType =SqlDbType.NVarChar, Value = CurrencyCode }
                };
                DataTable dt = SAPHRConnection.ExecuteReader("Usp_Get_Currencies", Iparam);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        ClsCurrency objst = new ClsCurrency();
                        objst.CurrencyCode = dr["CurrencyCode"].ToString();
                        objst.CurrencyName = dr["CurrencyName"].ToString();
                        lstCurrencies.Add(objst);
                    }
                }
            }
            catch(Exception ex)
            {
                lstCurrencies = null;
            }
            return lstCurrencies;
        }

        public List<CompanyModal> GetAllCompanies(CompanyModal _comp)
        {
            List<CompanyModal> lstComp = new List<CompanyModal>();
            try
            {
                List<SqlParameter> Iparam = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@CompCode", SqlDbType = SqlDbType.BigInt, Value = _comp.CompCode },
                    new SqlParameter() {ParameterName = "@CompanyName", SqlDbType = SqlDbType.NVarChar, Value = _comp.CompName },
                    new SqlParameter() {ParameterName = "@CurrencyCode", SqlDbType = SqlDbType.NVarChar, Value = _comp.Currency },
                    new SqlParameter() {ParameterName = "@CountryName", SqlDbType = SqlDbType.NVarChar, Value = _comp.CountryName }
                };
                DataTable dt = SAPHRConnection.ExecuteReader("Usp_Get_Companies", Iparam);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        CompanyModal objComp = new CompanyModal();
                        objComp.CompCode = Convert.ToInt64(dr["CompCode"]);
                        objComp.CompName = dr["CompName"].ToString()+'(' +Convert.ToInt64(dr["CompCode"])+ ')';
                        objComp.Currency = dr["CurrencyCode"].ToString();
                        objComp.CountryName = dr["CountryName"].ToString();
                        lstComp.Add(objComp);
                    }
                }
            }
            catch(Exception ex)
            {
                lstComp = null;
            }
            return lstComp;
        }
        public List<PurchaseOrg> GetPurchaseOrganisation_ApprovalExp(long CompCode)
        {
            List<PurchaseOrg> lstOrg = new List<PurchaseOrg>();
            try
            {
                List<SqlParameter> Iparam = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@CompCode", SqlDbType = SqlDbType.BigInt, Value = CompCode }
                   
                };
                DataTable dt = SAPHRConnection.ExecuteReader("Usp_Get_PurchaseOrganisation_AppExp", Iparam);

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
        public List<CostCenterModel> GetCostCenter(long PlantCode)
        {
            List<CostCenterModel> lstCostCenter = new List<CostCenterModel>();
            try
            {
                List<SqlParameter> Iparam = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@PlantCode", SqlDbType = SqlDbType.BigInt, Value = PlantCode }
                   
                };
                DataTable dt = SAPHRConnection.ExecuteReader("Usp_Get_CostCenter", Iparam);

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        CostCenterModel objCostCenter = new CostCenterModel();
                        objCostCenter.CostCenterId = Convert.ToInt64(dr["CostCenterId"]);
                        objCostCenter.CostCenterCode = dr["CostCenterCode"].ToString();
                        objCostCenter.CostCenterName = dr["CostCenterName"].ToString();
                        lstCostCenter.Add(objCostCenter);
                    }
                }
            }
            catch (Exception ex)
            {
                lstCostCenter = null;
            }
            return lstCostCenter;
        }

        public void PostAttachmentDocs(long RequestId, string filename, string DomainId)
        {
            List<SqlParameter> Iparam = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= RequestId },
                new SqlParameter() {ParameterName = "@AttachName", SqlDbType = SqlDbType.NVarChar, Value= filename },
                new SqlParameter() {ParameterName = "@RaisedBy", SqlDbType =SqlDbType.NVarChar, Value = DomainId }
            };
            SezConn.ExecuteNonQuery("Usp_Ins_AttachmentDocs", Iparam);
            //ClsResponse msg = new ClsResponse();
            //try
            //{
            //    int count = 0;
            //    string filepath = ConfigurationManager.AppSettings["UploadDocumentPath"].ToString();
            //    var httpRequest = HttpContext.Current.Request;
            //    string RequestId = httpRequest.Form["RequestId"].ToString();
            //    if (httpRequest.Files.Count < 1)
            //    {
            //        msg.IsSuccess = "301";
            //        msg.sMessage = "File Not Found";
            //    }
            //    HttpFileCollection Mfiles = httpRequest.Files;
            //    for (int i = 0; i < Mfiles.Count; i++)
            //    {
            //        HttpPostedFile file = Mfiles[i];
            //        if (file.ContentLength > 0)
            //        {
            //            count++;
            //            var res = Mfiles.GetKey(i);
            //            var filename = string.Empty;
            //            if (res.ToLower() == "file")
            //                filename = RequestId + "_" + Path.GetFileNameWithoutExtension(file.FileName);
            //            else
            //                filename = RequestId + "_" + res + "_" + Path.GetFileNameWithoutExtension(file.FileName);

            //            if (filename.Length > 110)
            //            {
            //                filename = filename.Substring(0, 110);
            //            }
            //            filename = filename + Path.GetExtension(file.FileName);
            //            var Combinefilepath = Path.Combine(filepath, filename);
            //            if (!File.Exists(Combinefilepath))
            //                file.SaveAs(Combinefilepath);

            //            List<SqlParameter> Iparam = new List<SqlParameter>()
            //            {
            //                new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= Convert.ToInt64(RequestId) },
            //                new SqlParameter() {ParameterName = "@AttachName", SqlDbType = SqlDbType.NVarChar, Value= filename },
            //                new SqlParameter() {ParameterName = "@RaisedBy", SqlDbType =SqlDbType.NVarChar, Value = httpRequest.Form["DomainId"].ToString() }
            //            };
            //            SezConn.ExecuteNonQuery("Usp_Ins_AttachmentDocs", Iparam);
            //        }
            //    }
            //    msg.IsSuccess = "success";
            //    msg.sMessage = "File upload successfully!! Upload file count:"+ count;
            //}
            //catch (Exception ex)
            //{
            //    msg.IsSuccess = "error";
            //    msg.sMessage = ex.Message;
            //}
            //return msg;
        }

        public void PostAttachmentDocsVBU(long RequestId, string filename, string DomainId)
        {
            try
            {
                List<SqlParameter> Iparam = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= RequestId },
                new SqlParameter() {ParameterName = "@AttachName", SqlDbType = SqlDbType.NVarChar, Value= filename },
                new SqlParameter() {ParameterName = "@RaisedBy", SqlDbType =SqlDbType.NVarChar, Value = DomainId }
            };
            SezConn.ExecuteNonQuery("Usp_Ins_AttachmentDocsVBU", Iparam);
            }
            catch (Exception ex)
            {               
                throw;
            }
        }

        public List<ClsAttachment> GetAttachmentDocs(long RequestId, long AttachId)
        { 
            List<ClsAttachment> objAttchs = new List<ClsAttachment>();
            try
            {
                string DocDownloadpath = ConfigurationManager.AppSettings["DownloadDocPath"].ToString();
                List<SqlParameter> Iparam = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= RequestId },
                    new SqlParameter() {ParameterName = "@AttchId", SqlDbType = SqlDbType.BigInt, Value = AttachId }
                };
                DataTable dt= SezConn.ExecuteReader("Usp_Get_AttachmentDocs", Iparam);
                if (dt.Rows.Count > 0)
                {
                    foreach(DataRow dr in dt.Rows)
                    {
                        ClsAttachment attach = new ClsAttachment();
                        attach.AttchDocName = dr["AttachName"].ToString();
                        attach.DocPath = DocDownloadpath;
                        attach.AttchId = Convert.ToInt64(dr["AttachId"]);
                        attach.AttchBy = dr["CreatedBy"].ToString();
                        attach.AttchOn = Convert.ToDateTime(dr["CreatedOn"]);
                        objAttchs.Add(attach);
                    }
                }
            }
            catch(Exception ex)
            {
                objAttchs = null;
                throw;
            }
            return objAttchs;
        }     

        public List<ClsAttachment> GetAttachmentDocsVBU(long RequestId, long AttachId)
        {
            List<ClsAttachment> objAttchs = new List<ClsAttachment>();
            try
            {
                string DocDownloadpath = ConfigurationManager.AppSettings["DownloadDocPath"].ToString();
                List<SqlParameter> Iparam = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= RequestId },
                    new SqlParameter() {ParameterName = "@AttchId", SqlDbType = SqlDbType.BigInt, Value = AttachId }
                };
                DataTable dt = SezConn.ExecuteReader("Usp_Get_AttachmentDocsVBU", Iparam);
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        ClsAttachment attach = new ClsAttachment();
                        attach.AttchDocName = dr["AttachName"].ToString();
                        attach.DocPath = DocDownloadpath;
                        attach.AttchId = Convert.ToInt64(dr["AttachId"]);
                        attach.AttchBy = dr["CreatedBy"].ToString();
                        attach.AttchOn = Convert.ToDateTime(dr["CreatedOn"]);
                        objAttchs.Add(attach);
                    }
                }
            }
            catch (Exception ex)
            {
                objAttchs = null;
                throw;
            }
            return objAttchs;
        }

        #region SAP staging data
        public ClsResponse LoadContries(string dest,string source) {
            ClsResponse objRes = new ClsResponse();
            try
            {
                SavvSAPConnector.Country objCon = new SavvSAPConnector.Country(dest,source);
                objCon.Run();
                objRes.IsSuccess = "success";
                objRes.sMessage = "countries reload successfully done!! Affected records in database is " + objCon.affectedrecord.ToString();
            }
            catch (Exception ex) {
                objRes.IsSuccess = "error";
                objRes.sMessage = ex.Message.ToString();
            }
            return objRes;
        }

        public ClsResponse LoadStates(string dest, string source)
        {
            ClsResponse objRes = new ClsResponse();
            try
            {
                SavvSAPConnector.State objCon = new SavvSAPConnector.State(dest, source);
                objCon.Run();
                objRes.IsSuccess = "success";
                objRes.sMessage = "States reload successfully done!! Affected records in database is " + objCon.affectedrecord.ToString();
            }
            catch (Exception ex)
            {
                objRes.IsSuccess = "error";
                objRes.sMessage = ex.Message.ToString();
            }
            return objRes;
        }

        public ClsResponse LoadCompanies(string dest, string source)
        {
            ClsResponse objRes = new ClsResponse();
            try
            {
                SavvSAPConnector.CompanyInfo objCon = new SavvSAPConnector.CompanyInfo(dest, source);
                objCon.Run();
                objRes.IsSuccess = "success";
                objRes.sMessage = "Companies reload successfully done!! Affected records in database is " + objCon.affectedrecord.ToString();
            }
            catch (Exception ex)
            {
                objRes.IsSuccess = "error";
                objRes.sMessage = ex.Message.ToString();
            }
            return objRes;
        }

        public ClsResponse LoadAccountGroups(string dest, string source)
        {
            ClsResponse objRes = new ClsResponse();
            try
            {
                SavvSAPConnector.VendorAccountGroup objCon = new SavvSAPConnector.VendorAccountGroup(dest, source);
                objCon.Run();
                objRes.IsSuccess = "success";
                objRes.sMessage = "Vendor Account group reload successfully done!! Affected records in database is " + objCon.affectedrecord.ToString();
            }
            catch (Exception ex)
            {
                objRes.IsSuccess = "error";
                objRes.sMessage = ex.Message.ToString();
            }
            return objRes;
        }
        public ClsResponse LoadPurchaseOrg(string dest, string source)
        {
            ClsResponse objRes = new ClsResponse();
            try
            {
                SavvSAPConnector.PurchaseOrganization objCon = new SavvSAPConnector.PurchaseOrganization(dest, source);
                objCon.Run();
                objRes.IsSuccess = "success";
                objRes.sMessage = "Purchase organisations reload successfully done!! Affected records in database is " + objCon.affectedrecord.ToString();
            }
            catch (Exception ex)
            {
                objRes.IsSuccess = "error";
                objRes.sMessage = ex.Message.ToString();
            }
            return objRes;
        }
        public ClsResponse LoadPlants(string dest, string source)
        {
            ClsResponse objRes = new ClsResponse();
            try
            {
                SavvSAPConnector.Plants objCon = new SavvSAPConnector.Plants(dest, source);
                objCon.Run();
                objRes.IsSuccess = "success";
                objRes.sMessage = "Plants reload successfully done!! Affected records in database is " + objCon.affectedrecord.ToString();
            }
            catch (Exception ex)
            {
                objRes.IsSuccess = "error";
                objRes.sMessage = ex.Message.ToString();
            }
            return objRes;
        }
        public ClsResponse LoadVendorSchema(string dest, string source)
        {
            ClsResponse objRes = new ClsResponse();
            try
            {
                SavvSAPConnector.VendorSchema objCon = new SavvSAPConnector.VendorSchema(dest, source);
                objCon.Run();
                objRes.IsSuccess = "success";
                objRes.sMessage = "Vendor Schema reload successfully done!! Affected records in database is " + objCon.affectedrecord.ToString();
            }
            catch (Exception ex)
            {
                objRes.IsSuccess = "error";
                objRes.sMessage = ex.Message.ToString();
            }
            return objRes;
        }
        public ClsResponse LoadPaymentTerms(string dest, string source)
        {
            ClsResponse objRes = new ClsResponse();
            try
            {
                SavvSAPConnector.PaymentTerms objCon = new SavvSAPConnector.PaymentTerms(dest, source);
                objCon.Run();
                objRes.IsSuccess = "success";
                objRes.sMessage = "Payment terms reload successfully done!! Affected records in database is " + objCon.affectedrecord.ToString();
            }
            catch (Exception ex)
            {
                objRes.IsSuccess = "error";
                objRes.sMessage = ex.Message.ToString();
            }
            return objRes;
        }
        public ClsResponse LoadCurrency(string dest, string source)
        {
            ClsResponse objRes = new ClsResponse();
            try
            {
                SavvSAPConnector.Currency objCon = new SavvSAPConnector.Currency(dest, source);
                objCon.Run();
                objRes.IsSuccess = "success";
                objRes.sMessage = "Currencies reload successfully done!! Affected records in database is " + objCon.affectedrecord.ToString();
            }
            catch (Exception ex)
            {
                objRes.IsSuccess = "error";
                objRes.sMessage = ex.Message.ToString();
            }
            return objRes;
        }
        public List<DepartmentModel> GetFaciltyindetDepartment()
        {
            List<DepartmentModel> lstData = new List<DepartmentModel>();
            try
            {
                DataTable dt = SAPHRConnection.ExecuteReader("Usp_Get_FacilityIndent_Department");
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        DepartmentModel objdept = new DepartmentModel();
                        objdept.DeptName = dr["DeptName"].ToString();
                        lstData.Add(objdept);
                    }
                }
            }
            catch (Exception ex)
            {
                _log.RequestId = 0;
                _log.FuntName = "GetFaciltyindetDepartment";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                _log.OccureBy = "";
                SezConn.AddErrorLog(_log);
                throw;
            }
            return lstData;
        }
        public List<GradeModel> GetFaciltyindetGrade()
        {
            List<GradeModel> lstData = new List<GradeModel>();
            try
            {
                DataTable dt = SAPHRConnection.ExecuteReader("Usp_Get_FacilityIndent_Grade");
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        GradeModel objgrade = new GradeModel();
                        objgrade.Grade = dr["Grade"].ToString();
                        lstData.Add(objgrade);
                    }
                }
            }
            catch (Exception ex)
            {
                _log.RequestId = 0;
                _log.FuntName = "GetFaciltyindetGrade";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                _log.OccureBy = "";
                SezConn.AddErrorLog(_log);
                throw;
            }
            return lstData;
        }

        #endregion
    }
}