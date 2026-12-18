using Newtonsoft.Json;
using SavvSAPConnector;
using SEZWebAPI.DAL;
using SEZWebAPI.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;

namespace SEZWebAPI.Controllers
{
    public class EmpConfirmationController : ApiController
    {
        string connection = System.Configuration.ConfigurationManager.ConnectionStrings["SAPHrConn"].ConnectionString;
        EmpConfirmationDAL ObjEmpConfirmation = null;
        string JsonEvaluationCriData = string.Empty;
        public EmpConfirmationController()
        {
            ObjEmpConfirmation = new EmpConfirmationDAL();
        }
        [ActionName("EmployeeInfo")]
        public IHttpActionResult GetEmployeeDetails(long RequestId)
        {
            return Ok(ObjEmpConfirmation.GetEmployeeDetailsByReqestId(RequestId));
        }

        //Submit Emp Confirmation
        [ActionName("CreateEmpConfirmation")]
        public IHttpActionResult PostCreateAppExpenses(EmpConfirmationModel _EmpConfirmationModel)
        {
            if (_EmpConfirmationModel.lstEvaluationCriteria != null && _EmpConfirmationModel.lstEvaluationCriteria.Count > 0)
            {
                JsonEvaluationCriData = JsonConvert.SerializeObject(_EmpConfirmationModel.lstEvaluationCriteria);
            }
            return Ok(ObjEmpConfirmation.CreateEmpConfirmation(_EmpConfirmationModel, JsonEvaluationCriData));
        }

        //get HrList
        //[ActionName("HRList")]
        //public IHttpActionResult GetHRList(string EmpCode)
        //{
        //    return Ok(ObjEmpConfirmation.GetHRList(EmpCode));
        //}

        //getHrList from bapi
        [ActionName("GetHRList")]
        public IHttpActionResult GetHRDetails(string COMPANYCODE, string PersArea, string PersubArea, string BU, string VERT, string SVRT)
        {
            List<HRDetailsModel> lstHR = new List<HRDetailsModel>();
            HRList Objcomm_HrDetails = new HRList(connection, ConfigurationManager.AppSettings["SAPServer"].ToString(), COMPANYCODE, PersArea, PersubArea, BU, VERT, SVRT);
            DataTable dt_HRDetails = Objcomm_HrDetails.GetHRList();
            if (dt_HRDetails != null && dt_HRDetails.Rows.Count > 0)
            {
                //foreach (DataRow dr in dt_HRDetails.Rows)
                //{
                //    HRDetailsModel objempdetails = new HRDetailsModel();
                //    objempdetails.EMPLOYEENUMBER = dr["PERNR"].ToString() ;
                //    objempdetails.EMPNAME = dr["ENAME"].ToString();
                //    lstHR.Add(objempdetails);
                //}


                lstHR = (from DataRow row in dt_HRDetails.Rows
                         select new HRDetailsModel
                         {
                             EMPLOYEENUMBER = row["PERNR"] != null ? Convert.ToString(row["PERNR"]) : "",
                             EMPNAME = row["ENAME"] != null ? Convert.ToString(row["ENAME"]) : "",
                         }).Where(y => (y.EMPLOYEENUMBER != "" && y.EMPNAME != "")).ToList();

            }

            lstHR = lstHR.Distinct().ToList();
            return Ok(lstHR);
        }
        [ActionName("GetEmpAllDeatils")]
        public IHttpActionResult GetEmpAllDeatils(string RequestId)
        {
            EmpConfirmationModel lstRequestData = new EmpConfirmationModel();
            lstRequestData = ObjEmpConfirmation.GetApprovalExpenseJson(RequestId);
            return Ok(lstRequestData);
        }

        //EmpConf_Report
        public IHttpActionResult GetEmpReportDetails([FromUri] EmpConf_Report _EmpDetails)
        {
            return Ok(ObjEmpConfirmation.Get_EmpConfReportDetails(_EmpDetails));
        }

        //Download file Pdf Letter
        [ActionName("DownloadEmpPDFLetter")]
        public HttpResponseMessage GetPDFLetter(string FileName)
        {
            HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
            var file = FileName;
            if (file != null)
            {
                string filepathDoc = ConfigurationManager.AppSettings["EmpCon_Letter"].ToString();
                string filepath = filepathDoc + FileName;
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
        [ActionName("UploadFile_BUHRSign")]
        public IHttpActionResult PostFileUpload_PC(string RequestId)
        {
            return Ok(ObjEmpConfirmation.PostAttachmentDocs_BUHRSign(RequestId));
        }
        [ActionName("RemoveFileBUHRSign")]
        public IHttpActionResult GetRemoveFileBUHR(string FileName)
        {
            return Ok(ObjEmpConfirmation.RemoveUploadeFile_BUHRSign(FileName));
            //return Ok();
        }
        //Download EmpSign
        [ActionName("DownloadEmpSignature")]
        public HttpResponseMessage GetEmpSign(string FileName)
        {
            HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
            var file = FileName;
            if (file != null)
            {
                string filepathDoc = ConfigurationManager.AppSettings["EmpCon_BUHRSign"].ToString();
                string filepath = filepathDoc + FileName;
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

    }
}
