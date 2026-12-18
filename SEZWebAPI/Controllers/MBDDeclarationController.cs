using Newtonsoft.Json;
using SEZWebAPI.DAL;
using SEZWebAPI.Models.MBDModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;

namespace SEZWebAPI.Controllers
{
    [RoutePrefix("api/MBDDeclaration")]
    public class MBDDeclarationController : ApiController
    {
        public MBDDAL mbdobj = null;
        public MBDDeclarationController()
        {
            mbdobj = new MBDDAL();
        }

        [Route("InsertMBDDeclaration")]
        [HttpPost]
        //  public IHttpActionResult InsertMBDDeclaration(MBDDeclarationModels _MBDDeclModel)
        public IHttpActionResult InsertMBDDeclaration()
        {
            var MBDDeclarationDetails = HttpContext.Current.Request.Form["MBDDeclarationDetails"];
            MBDDeclarationModels _MBDDeclModel = JsonConvert.DeserializeObject<MBDDeclarationModels>(MBDDeclarationDetails);
            if (_MBDDeclModel != null)
            {
                string filefolderpath= "MBD_" + _MBDDeclModel.functionalLocation + "_" + _MBDDeclModel.ComponentType + "_" + DateTime.Now.ToString("ddMMyyyyHHmmss");
                string path = @"" + System.Configuration.ConfigurationManager.AppSettings["MBDFilePath"] + filefolderpath; // HttpContext.Current.Server.MapPath("~/Uploads/");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                //Save the Files.
                List<MBDAttachedfileModel> mbdattachedlist = new List<MBDAttachedfileModel>();
                foreach (string key in HttpContext.Current.Request.Files)
                {
                    HttpPostedFile postedFile = HttpContext.Current.Request.Files[key];
                    postedFile.SaveAs(path +"//"+ postedFile.FileName);
                    MBDAttachedfileModel objattachedfilr = new MBDAttachedfileModel();
                    objattachedfilr.FileName = postedFile.FileName;
                    objattachedfilr.MBD_ATTACHED_FOLDER_NAME = filefolderpath;
                    mbdattachedlist.Add(objattachedfilr);
                }
                _MBDDeclModel.MBDAttachedfile = mbdattachedlist;
            }
            return Ok(mbdobj.InsertMBDDeclaration(_MBDDeclModel));
        }

        [Route("InsertFormMBDeclaration")]
        [HttpPost]
        public HttpResponseMessage UploadFiles()
        {

            var filelist = HttpContext.Current.Request.Files.Keys;
            var MBDDeclarationDetails = HttpContext.Current.Request.Form["MBDDeclarationDetails"];
            MBDDeclarationModels bsObj = JsonConvert.DeserializeObject<MBDDeclarationModels>(MBDDeclarationDetails);
            //using (var ms = new MemoryStream(Encoding.Unicode.GetBytes(json)))
            //{
            //    // Deserialization from JSON  
            //    DataContractJsonSerializer deserializer = new DataContractJsonSerializer(typeof(BlogSite));
            //    BlogSite bsObj2 = (BlogSite)deserializer.ReadObject(ms);
            //    Response.Write("Name: " + bsObj2.Name); // Name: C-sharpcorner
            //    Response.Write("Description: " + bsObj2.Description); // Description: Share Knowledge  
            //}
            //Create the Directory.
            string path = HttpContext.Current.Server.MapPath("~/Uploads/");
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            //Save the Files.
            foreach (string key in HttpContext.Current.Request.Files)
            {
                HttpPostedFile postedFile = HttpContext.Current.Request.Files[key];
                postedFile.SaveAs(path + postedFile.FileName);
            }

            return Request.CreateResponse(HttpStatusCode.OK);
        }

        [Route("InsertHOENGMBDDeclaration")]
        [HttpPost]
        public IHttpActionResult InsertHOMBDDeclaration(MBDDeclarationModels _MBDDeclModel)
        {
            return Ok(mbdobj.InsertHOMBDDeclaration(_MBDDeclModel));
        }
        
        [Route("InsertNeedmoreinfo")]
        [HttpPost]
        public IHttpActionResult InsertNeedmoreinfo(MBDDeclarationModels _MBDDeclModel)
        {
            return Ok(mbdobj.InsertNeedmoreinfo(_MBDDeclModel));
        }


        [Route("InsertSMBDHDeclaration")]
        [HttpPost]
        public IHttpActionResult InsertSMBDHDeclaration(MBDDeclarationModels _MBDDeclModel)
        {
            return Ok(mbdobj.InsertSMBDHDeclaration(_MBDDeclModel));
        }

        [Route("InsertMBDApproval")]
        [HttpPost]
        public IHttpActionResult InsertMBDApproval(MBDApprovalModel _MBDDeclModel)
        {
            return Ok(mbdobj.InsertMBDApproval(_MBDDeclModel));
        }
             

        [Route("InsertSFCMBDApproval")]
        [HttpPost]
        public IHttpActionResult InsertSFCMBDApproval(MBDApprovalModel _MBDDeclModel)
        {
            return Ok(mbdobj.InsertSFCMBDApproval(_MBDDeclModel));
        }

        [Route("InsertHOFINANCEMBDApproval")]
        [HttpPost]
        public IHttpActionResult InsertHOFINANCEMBDApproval(MBDApprovalModel _MBDDeclModel)
        {
            return Ok(mbdobj.InsertHOFINANCEMBDApproval(_MBDDeclModel));
        }

        [Route("InsertHEADENGMBDApproval")]
        [HttpPost]
        public IHttpActionResult InsertHEADENGMBDApproval(MBDApprovalModel _MBDDeclModel)
        {
            return Ok(mbdobj.InsertHEADENGMBDApproval(_MBDDeclModel));
        }

        [Route("InsertHEADFINANCEApproval")]
        [HttpPost]
        public IHttpActionResult InsertHEADFINANCEApproval(MBDApprovalModel _MBDDeclModel)
        {
            return Ok(mbdobj.InsertHEADFINANCEApproval(_MBDDeclModel));
        }

        [Route("InsertHEADOPERATIONApproval")]
        [HttpPost]
        public IHttpActionResult InsertHEADOPERATIONApproval(MBDApprovalModel _MBDDeclModel)
        {
            return Ok(mbdobj.InsertHEADOPERATIONApproval(_MBDDeclModel));
        }

        [Route("InsertCEOGOMSApproval")]
        [HttpPost]
        public IHttpActionResult InsertCEOGOMSApproval(MBDApprovalModel _MBDDeclModel)
        {
            return Ok(mbdobj.InsertCEOGOMSApproval(_MBDDeclModel));
        }

        [Route("InsertMBDCraneOffer")]
        [HttpPost]
        public IHttpActionResult InsertMBDCraneOffer(MBDDeclarationModels _MBDDeclModel)
        {
            return Ok(mbdobj.InsertMBDCraneOffer(_MBDDeclModel));
        }

        [Route("InsertSSCMMBDCraneOffer")]
        [HttpPost]
        public IHttpActionResult InsertSSCMMBDCraneOffer(MBDDeclarationModels _MBDDeclModel)
        {
            return Ok(mbdobj.InsertSSCMMBDCraneOffer(_MBDDeclModel));
        }


        [Route("InsertUserData")]
        [HttpPost]
        public IHttpActionResult InsertUserData(MBDUSERModels _MBDUSERModels)
        {
            return Ok(mbdobj.InsertUserData(_MBDUSERModels));
        }

        [Route("RemoveFile/{mbdattachedFileID}/{MBDID}")]
        [HttpGet]
        public IHttpActionResult RemoveFile(string mbdattachedFileID,string MBDID)
        {
            return Ok(mbdobj.RemoveFile(mbdattachedFileID, MBDID));
        }


        [Route("downloadAttachedMBD/{mbdattachedFileID}")]
        [HttpGet]
        public HttpResponseMessage downloadFile(string mbdattachedFileID)
        {
            HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
            MBDFileRespnse fileresponse = mbdobj.GetfileName(mbdattachedFileID);
            string inputpath = @"" + System.Configuration.ConfigurationManager.AppSettings["MBDFilePath"] + fileresponse.MBD_ATTACHED_FOLDER_NAME+'\\'+fileresponse.FileName;
            FileInfo file = new FileInfo(inputpath);
            if (file.Exists)
            {
                byte[] bytes = File.ReadAllBytes(inputpath);
                response.Content = new ByteArrayContent(bytes);
                response.Content.Headers.ContentType = new MediaTypeHeaderValue(MimeMapping.GetMimeMapping(fileresponse.FileName));
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = file.ToString()
                };
            }
            return response;
        }
    }
}
