using Newtonsoft.Json;
using SavvSAPConnector;
using SEZWebAPI.DAL;
using SEZWebAPI.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;

namespace SEZWebAPI.Controllers
{
    public class AppExpensesController : ApiController
    {
        string connection = System.Configuration.ConfigurationManager.ConnectionStrings["SAPHrConn"].ConnectionString;
        AppExpensesDAL ObjAppExp = null;
        string JsonConveyanceReimData = string.Empty;
        string JsonFileUploadList = string.Empty;
        public AppExpensesController()
        {
            ObjAppExp = new AppExpensesDAL();
        }

        [ActionName("CreateAppExpenses")]
        public IHttpActionResult PostCreateAppExpenses(ApprovalExpModel _ApprovalExp)
        {
            if (_ApprovalExp.lstActivityDetail != null && _ApprovalExp.lstActivityDetail.Count > 0)
            {
                JsonConveyanceReimData = JsonConvert.SerializeObject(_ApprovalExp.lstActivityDetail);
            }
            if (_ApprovalExp.lstFileUploadDetails != null && _ApprovalExp.lstFileUploadDetails.Count > 0)
            {
                JsonFileUploadList = JsonConvert.SerializeObject(_ApprovalExp.lstFileUploadDetails);
            }
            return Ok(ObjAppExp.CreateAppExpenses(_ApprovalExp, JsonConveyanceReimData, JsonFileUploadList));
        }
        [ActionName("UpdateApprovedExpensesUser")]
        public IHttpActionResult UpdateApprovedExpenses_NextUser(ApprovalExpModel _ApprovalExp)
        {
            //if (_ApprovalExp.lstActivityDetail != null && _ApprovalExp.lstActivityDetail.Count > 0)
            //{
            //    JsonConveyanceReimData = JsonConvert.SerializeObject(_ApprovalExp.lstActivityDetail);
            //}
            //if (_ApprovalExp.lstFileUploadDetails != null && _ApprovalExp.lstFileUploadDetails.Count > 0)
            //{
            //    JsonFileUploadList = JsonConvert.SerializeObject(_ApprovalExp.lstFileUploadDetails);
            //}
            return Ok(ObjAppExp.ApprovedExpenses_NextUser(_ApprovalExp));
        }
        public List<EmployeeSearchDetail> GetEmployeeDetails([FromUri]EmployeeSearchDetail _Emp)
        {
            List<EmployeeSearchDetail> lstEmployee = new List<EmployeeSearchDetail>();
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@FirstName", SqlDbType =SqlDbType.NVarChar, Value= _Emp.FirstName },
                    new SqlParameter() {ParameterName = "@LastName", SqlDbType = SqlDbType.NVarChar, Value= _Emp.LastName },
                     new SqlParameter() {ParameterName = "@EmailId", SqlDbType = SqlDbType.NVarChar, Value= _Emp.Email },
                    new SqlParameter() {ParameterName = "@DomainId", SqlDbType =SqlDbType.NVarChar, Value= _Emp.DomainId }
                };
                DataTable dt = SAPHRConnection.ExecuteReader("GetEmployees", param);

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        EmployeeSearchDetail objEmp = new EmployeeSearchDetail();
                        objEmp.FirstName = dr["EmpName"].ToString();
                        objEmp.Email = dr["EmailId"].ToString();
                        objEmp.DomainId = dr["DomainId"].ToString();
                        objEmp.EmpGrade = dr["EmpGrade"].ToString();
                        lstEmployee.Add(objEmp);
                    }

                }
            }
            catch (Exception ex)
            {
                lstEmployee = null;
            }
            return lstEmployee;
        }

        public List<MaterialDetails> GetMaterialDetails([FromUri]MaterialDetails _Material)

        {
            List<MaterialDetails> lstEmployee = new List<MaterialDetails>();
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@MaterialCode", SqlDbType =SqlDbType.NVarChar, Value= _Material.MaterialCode },
                    new SqlParameter() {ParameterName = "@MaterialDesc", SqlDbType = SqlDbType.NVarChar, Value= _Material.MaterialDesc }

                };
                DataTable dt = SAPHRConnection.ExecuteReader("Usp_Get_MaterialInformation", param);

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        MaterialDetails objEmp = new MaterialDetails();
                        objEmp.MaterialId = Convert.ToInt32(dr["MaterialId"]);
                        objEmp.MaterialCode = dr["MaterialCode"].ToString();
                        objEmp.MaterialDesc = dr["MaterialName"].ToString();
                        lstEmployee.Add(objEmp);
                    }

                }
            }
            catch (Exception ex)
            {
                lstEmployee = null;
            }
            return lstEmployee;
        }
        [ActionName("UploadFile_AppExpense")]
        public IHttpActionResult PostFileUpload_AppExp(string DomainId)
        {
            return Ok(ObjAppExp.PostAttachmentDocs_AppExp(DomainId));
        }

        [ActionName("Remove11")]
        public IHttpActionResult GetCostCenter_aa(string FileName)
        {
            return Ok(ObjAppExp.RemoveUploadeFile(FileName));
            //return Ok();
        }

        [ActionName("GetApprovedExpenseDeatils")]
        public IHttpActionResult GetApprovedExpenseDeatils(string RequestId)
        {
            ApprovalExpModel lstRequestData = new ApprovalExpModel();
            lstRequestData = ObjAppExp.GetApprovalExpenseJson(RequestId);
            return Ok(lstRequestData);
        }

        //Get Approval History
        public IHttpActionResult GetApprovalHistory(long RequestId)
        {
            return Ok(ObjAppExp.GetApprovalHistory(RequestId));
        }
        //getCost Center Data
        [ActionName("GetCostCenterList")]
        public IHttpActionResult GetCostCenter(string CompanyCode, string PlantCode)
        {
            List<CostCenterModel> lstFSVVersion = new List<CostCenterModel>();
            CostCenter Objcomm_FSVersion = new CostCenter(connection, ConfigurationManager.AppSettings["SAPServer"].ToString(), CompanyCode, PlantCode);
            DataTable dt_FSVVersion = Objcomm_FSVersion.GetCostCenterList();
            if (dt_FSVVersion.Rows.Count > 0)
            {
                foreach (DataRow dr in dt_FSVVersion.Rows)
                {
                    CostCenterModel objFSVVersion = new CostCenterModel();
                    objFSVVersion.CostCenterCode = dr["LTEXT"].ToString() + '(' + dr["KOSTL"].ToString() + ')';
                    objFSVVersion.CostCenterName = dr["LTEXT"].ToString();
                    lstFSVVersion.Add(objFSVVersion);
                }
            }
            return Ok(lstFSVVersion);
        }

        

        //Get State Name PlantWise
        public String GetStateName(string PlantCode)

        {
            string StateName = string.Empty;
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@PlantCode", SqlDbType =SqlDbType.NVarChar, Value= PlantCode },
                };
                DataTable dt = SAPHRConnection.ExecuteReader("GetStatePlantWise", param);

                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    StateName = dr["State"].ToString();
                }
            }
            catch (Exception ex)
            {

            }
            return StateName;

        }

        //Get UOM And Material Price
        [ActionName("GetUOMAndMaterialPrice")]
        public IHttpActionResult GetUOM_MaterialPrice(string MaterialCode,string PlantCode)
        {
            List<MaterialDetails> lstMateialDtl = new List<MaterialDetails>();
            MaterialDesc_UOM Objcomm_UOM = new MaterialDesc_UOM(connection, ConfigurationManager.AppSettings["SAPServer"].ToString(), MaterialCode, PlantCode);
            DataTable dt_UOM = Objcomm_UOM.GetUOMAndPrice();
            if (dt_UOM!=null && dt_UOM.Rows.Count > 0)
            {
                DataRow dr = dt_UOM.Rows[0];
                MaterialDetails objGLAccount = new MaterialDetails();
                objGLAccount.UOM = dr["UOM_PR"].ToString();
                objGLAccount.MaterialPrice =Convert.ToDecimal( dr["VERPR"]);
                lstMateialDtl.Add(objGLAccount);
            }
            return Ok(lstMateialDtl);
        }

        //Get Material_GLCode
        [ActionName("GetMaterial_GLCode")]
        public IHttpActionResult GetMaterialGLCode(string MaterialCode, string PlantCode ,string CompanyCode)
        {
            List<MaterialDetails> lstMateialDtl = new List<MaterialDetails>();
            MaterialDesc_GLCode Objcomm_GL = new MaterialDesc_GLCode(connection, ConfigurationManager.AppSettings["SAPServer"].ToString(), MaterialCode, PlantCode);
            string GLCode = Objcomm_GL.GetMaterial_GLCode(MaterialCode, PlantCode,CompanyCode);
            return Ok(GLCode);
        }

        //Download file App_Exp
        [ActionName("DownloadAttach_AppExp")]
        public HttpResponseMessage GetAttachment(string FileName)
        {
            var myStr = FileName;
            var NewFileName = myStr.Replace("And", "&");

            HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
            var file = NewFileName;
            if (file != null)
            {
                string filepathDoc = ConfigurationManager.AppSettings["UploadDocument_ApprovalExp"].ToString();
                string filepath = filepathDoc+ NewFileName;
                if (!File.Exists(filepath))
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    response.ReasonPhrase = string.Format("File not found: {0} .", file);
                    throw new HttpResponseException(response);
                }
                byte[] bytes = File.ReadAllBytes(filepath);
                response.Content = new ByteArrayContent(bytes);
                response.Content.Headers.ContentType = new MediaTypeHeaderValue(MimeMapping.GetMimeMapping(file));
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = file.ToString()
                };
            }
            return response;
        }

        //AppExp_Report
        public IHttpActionResult GetReqDetails(string RequestId)
        {
            return Ok(ObjAppExp.GetRequestDetails(RequestId));
        }
        

    }
}