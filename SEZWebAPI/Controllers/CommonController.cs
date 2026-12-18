using SEZWebAPI.DAL;
using SEZWebAPI.Models;
using SavvSAPConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Configuration;
using System.Web;
using System.IO;
using System.Data;
using System.Net.Http.Headers;

namespace SEZWebAPI.Controllers
{
    public class CommonController : ApiController
    {
        CommonDAL Objcomm = null;
        string connection = ConfigurationManager.ConnectionStrings["SAPHrConn"].ConnectionString;
        string sapserver = ConfigurationManager.AppSettings["SAPServer"].ToString();

        public CommonController()
        {
            this.Objcomm = new CommonDAL();
        }
        
        [ActionName("Countries")]
        public IHttpActionResult GetAllCountries(string CountryCode=null)
        {
            return Ok(Objcomm.GetAllCountries(CountryCode));
        }

        [ActionName("States")]
        public IHttpActionResult GetAllStates(string CountryCode,string StateCode=null)
        {
            return Ok(Objcomm.GetAllStates(CountryCode,StateCode));
        }

        [ActionName("Currency")]
        public IHttpActionResult GetAllCurrencies(string CurrencyCode=null)
        {
            return Ok(Objcomm.GetAllCurrencies(CurrencyCode));
        }

        [ActionName("Company")]
        public IHttpActionResult GetAllCompanies([FromUri]CompanyModal _comp)
        {
            return Ok(Objcomm.GetAllCompanies(_comp));
        }
        //get Purchase Orgnisation
        [ActionName("PurchaseOrg_ApprovalExp")]
        public IHttpActionResult GetPurchaseOrg(long CompanyCode)
        {
            return Ok(Objcomm.GetPurchaseOrganisation_ApprovalExp(CompanyCode));
        }

        [ActionName("UploadFile")]
        public IHttpActionResult PostFileUpload()
        {
            ClsResponse msg = new ClsResponse();
            try
            {
                int count = 0;
                string filepath = ConfigurationManager.AppSettings["UploadDocumentPath"].ToString();
                var httpRequest = HttpContext.Current.Request;
                string RequestId = httpRequest.Form["RequestId"].ToString();
                if (httpRequest.Files.Count < 1)
                {
                    msg.IsSuccess = "301";
                    msg.sMessage = "File Not Found";
                }
                HttpFileCollection Mfiles = httpRequest.Files;
                for (int i = 0; i < Mfiles.Count; i++)
                {
                    HttpPostedFile file = Mfiles[i];
                    if (file.ContentLength > 0)
                    {
                        count++;
                        var res = Mfiles.GetKey(i);
                        var filename = string.Empty;
                        string filewithoutext = RemoveSpecialChars(Path.GetFileNameWithoutExtension(file.FileName));
                        if (res.ToLower() == "file")
                            filename = RequestId + "_" + filewithoutext;
                        else
                            filename = RequestId + "_" + res + "_" + filewithoutext;

                        if (filename.Length > 110)
                        {
                            filename = filename.Substring(0, 110);
                        }
                        filename = filename + Path.GetExtension(file.FileName);
                        var Combinefilepath = Path.Combine(filepath, filename);
                        if (!File.Exists(Combinefilepath))
                            file.SaveAs(Combinefilepath);

                        Objcomm.PostAttachmentDocs(Convert.ToInt64(RequestId), filename, httpRequest.Form["DomainId"].ToString());
                    }
                }
                msg.IsSuccess = "success";
                msg.sMessage = "File upload successfully!! Upload file count:" + count;
            }
            catch (Exception ex)
            {
                msg.IsSuccess = "error";
                msg.sMessage = ex.Message;
                string body = "<!Doctype><html><head></head><body><span style='font-family:calibri(Body); font-size: 11pt;'>";
                body += ex.Message + " <br/>";
                body += ex.StackTrace;
                body += "</span></body></html>";
                MailConfig objMail = new MailConfig();
                objMail.SendMail("VMC-Exception occured during file upload", body, ConfigurationManager.AppSettings["ErrorMailTo"].ToString(), ConfigurationManager.AppSettings["ErrorMailCC"].ToString(), null, null);
            }
            return Ok(msg);
        }

        [ActionName("UploadFileVBU")]
        public IHttpActionResult PostFileUploadVBU()
        {
            ClsResponse msg = new ClsResponse();
            try
            {
                int count = 0;
                string filepath = ConfigurationManager.AppSettings["UploadDocumentPath"].ToString();
                var httpRequest = HttpContext.Current.Request;
                string RequestId = httpRequest.Form["RequestId"].ToString();
                if (httpRequest.Files.Count < 1)
                {
                    msg.IsSuccess = "301";
                    msg.sMessage = "File Not Found";
                }
                HttpFileCollection Mfiles = httpRequest.Files;
                for (int i = 0; i < Mfiles.Count; i++)
                {
                    HttpPostedFile file = Mfiles[i];
                    if (file.ContentLength > 0)
                    {
                        count++;
                        var res = Mfiles.GetKey(i);
                        var filename = string.Empty;
                        string filewithoutext = RemoveSpecialChars(Path.GetFileNameWithoutExtension(file.FileName));
                        if (res.ToLower() == "file")
                            filename = RequestId + "_" + filewithoutext;
                        else
                            filename = RequestId + "_" + res + "_" + filewithoutext;

                        if (filename.Length > 110)
                        {
                            filename = filename.Substring(0, 110);
                        }
                        filename = filename + Path.GetExtension(file.FileName);
                        var Combinefilepath = Path.Combine(filepath, filename);
                        if (!File.Exists(Combinefilepath))
                            file.SaveAs(Combinefilepath);

                        Objcomm.PostAttachmentDocsVBU(Convert.ToInt64(RequestId), filename, httpRequest.Form["DomainId"].ToString());
                    }
                }
                msg.IsSuccess = "success";
                msg.sMessage = "File upload successfully!! Upload file count:" + count;
            }
            catch (Exception ex)
            {
                msg.IsSuccess = "error";
                msg.sMessage = ex.Message;
                string body = "<!Doctype><html><head></head><body><span style='font-family:calibri(Body); font-size: 11pt;'>";
                body += ex.Message + " <br/>";
                body += ex.StackTrace;
                body += "</span></body></html>";
                MailConfig objMail = new MailConfig();
                objMail.SendMail("VMC-Exception occured during file upload", body, ConfigurationManager.AppSettings["ErrorMailTo"].ToString(), ConfigurationManager.AppSettings["ErrorMailCC"].ToString(), null, null);
            }
            return Ok(msg);
        }

        [ActionName("Attachments")]
        public IHttpActionResult GetAttachments(long RequestId)
        {
            return Ok(Objcomm.GetAttachmentDocs(RequestId,0));
        }
        [ActionName("AttachmentsVBU")]
        public IHttpActionResult GetAttachmentsVBU(long RequestId)
        {
            return Ok(Objcomm.GetAttachmentDocsVBU(RequestId, 0));
        }

        [ActionName("DownloadAttach")]
        public HttpResponseMessage GetAttachment(long AttachId)
        {
            HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
            var file = Objcomm.GetAttachmentDocs(0, AttachId).FirstOrDefault();
            if (file != null)
            {
                string filepath = file.DocPath + file.AttchDocName;
                if (!File.Exists(filepath))
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    response.ReasonPhrase = string.Format("File not found: {0} .", file.AttchDocName);
                    throw new HttpResponseException(response);
                }
                byte[] bytes = File.ReadAllBytes(filepath);
                response.Content = new ByteArrayContent(bytes);
                response.Content.Headers.ContentType = new MediaTypeHeaderValue(MimeMapping.GetMimeMapping(file.AttchDocName));
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = file.AttchDocName.ToString()
                };
            }
            return response;
        }
        [ActionName("DownloadAttachVBU")]
        public HttpResponseMessage GetAttachmentVBU(long AttachId)
        {
            HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
            var file = Objcomm.GetAttachmentDocsVBU(0, AttachId).FirstOrDefault();
            if (file != null)
            {
                string filepath = file.DocPath + file.AttchDocName;
                if (!File.Exists(filepath))
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    response.ReasonPhrase = string.Format("File not found: {0} .", file.AttchDocName);
                    throw new HttpResponseException(response);
                }
                byte[] bytes = File.ReadAllBytes(filepath);
                response.Content = new ByteArrayContent(bytes);
                response.Content.Headers.ContentType = new MediaTypeHeaderValue(MimeMapping.GetMimeMapping(file.AttchDocName));
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = file.AttchDocName.ToString()
                };
            }
            return response;
        }
        [ActionName("CostCenter")]
        public IHttpActionResult GetCostCenter(long PlantCode)
        {
            return Ok(Objcomm.GetCostCenter(PlantCode));
        }



        //[ActionName("HRList")]
        //public IHttpActionResult GetHRList()
        //{
        //    //HRList Objcomm1 = new HRList(connection, ConfigurationManager.AppSettings["SAPServer"].ToString());
        //    //Objcomm1.Run();
        //    //return Ok();
        //}

        [ActionName("States_PlantWise")]
        public IHttpActionResult GetStates_PlantWise()
        {
            State_PlantWise Objcomm1 = new State_PlantWise(connection, ConfigurationManager.AppSettings["SAPServer"].ToString());
            Objcomm1.Run();
            return Ok();
        }

        [ActionName("GenerateDMS")]
        public IHttpActionResult GetGenerateDMS(long RequestId) {
            ClsResponse objres = new ClsResponse();
            ClsFileTransfer.GenerateDMS(RequestId);
            objres.IsSuccess = "success";
            objres.sMessage = "DMS Generate successfully for the request Id: " + RequestId.ToString();
            return Ok(objres);
        }

        #region SAP Staging server data load
        [ActionName("LoadContries")]
        public IHttpActionResult GetLoadContries()
        {
            return Ok(Objcomm.LoadContries(connection,sapserver));
        }
        [ActionName("LoadStates")]
        public IHttpActionResult GetLoadStates()
        {
            return Ok(Objcomm.LoadStates(connection, sapserver));
        }
        [ActionName("LoadCompanies")]
        public IHttpActionResult GetLoadCompanies()
        {
            return Ok(Objcomm.LoadCompanies(connection, sapserver));
        }
        [ActionName("LoadPurchaseOrg")]
        public IHttpActionResult GetLoadPurchaseOrg()
        {
            return Ok(Objcomm.LoadPurchaseOrg(connection, sapserver));
        }
        [ActionName("LoadAccountGroup")]
        public IHttpActionResult GetLoadAccountGroups()
        {
            return Ok(Objcomm.LoadAccountGroups(connection, sapserver));
        }
        [ActionName("LoadPlants")]
        public IHttpActionResult GetLoadPlants()
        {
            return Ok(Objcomm.LoadPlants(connection, sapserver));
        }
        [ActionName("LoadVendorSchema")]
        public IHttpActionResult GetLoadVendorSchema()
        {
            return Ok(Objcomm.LoadVendorSchema(connection, sapserver));
        }
        [ActionName("LoadPaymentTerms")]
        public IHttpActionResult GetLoadPaymentTerms()
        {
            return Ok(Objcomm.LoadPaymentTerms(connection, sapserver));
        }
        [ActionName("LoadCurrency")]
        public IHttpActionResult GetLoadCurrency()
        {
            return Ok(Objcomm.LoadCurrency(connection, sapserver));
        }

        #endregion

        private string RemoveSpecialChars(string str)
        {
            // Create  a string array and add the special characters you want to remove
            string[] chars = new string[] { ",", ".", "/", "!", "@", "#", "$", "%", "^", "&", "*", "'", "\"", ";", "_", "(", ")", ":", "|", "[", "]", " " };
            //Iterate the number of times based on the String array length.
            for (int i = 0; i < chars.Length; i++)
            {
                if (str.Contains(chars[i]))
                {
                    str = str.Replace(chars[i], "");
                }
            }
            return str;
        }
        [ActionName("FIDepartment")]
        public IHttpActionResult GetFIDepartment()
        {
            return Ok(Objcomm.GetFaciltyindetDepartment());
        }
        [ActionName("FIGrade")]
        public IHttpActionResult GetFIGrade()
        {
            return Ok(Objcomm.GetFaciltyindetGrade());
        }
    }
}
