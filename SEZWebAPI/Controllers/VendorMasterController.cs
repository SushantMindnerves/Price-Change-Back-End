using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using SEZWebAPI.Models;
using SEZWebAPI.DAL;
using System.IO;
using System.Text;
using System.Net.Http.Headers;
using System.Data;
using System.Threading.Tasks;

namespace SEZWebAPI.Controllers
{
    public class VendorMasterController : ApiController
    {
        VendorMasterDAL Objconn = null;

        public VendorMasterController()
        {
            this.Objconn = new VendorMasterDAL();
        }

        [ActionName("VenGroup")]
        public IHttpActionResult GetVendorAccountGroup([FromUri]VendorAccountGroup _group)
        {
            return Ok(Objconn.GetVendorAccountGroup(_group));
        }

        [ActionName("PurchaseOrg")]
        public IHttpActionResult GetPurchaseOrg(long compCode,string OrgCode=null)
        {
            return Ok(Objconn.GetPurchaseOrganisation(compCode,OrgCode));
        }

        [ActionName("Plant")]
        public IHttpActionResult GetPlants(long compCode,string PlantCode=null)
        {
            return Ok(Objconn.GetPlants(compCode,PlantCode));
        }

        [ActionName("Verticals")]
        public IHttpActionResult GetVertical()
        {
            return Ok(Objconn.GetVerticals());
        }

        [ActionName("Approvals")]
        public IHttpActionResult GetVerticalMatrix(long VerticalId, int CategoryType = 1)
        {
            return Ok(Objconn.GetVerticalMatrix(VerticalId, CategoryType));
        }

        [ActionName("ValidatePAN")]
        public IHttpActionResult GetValidatePanDetails(string PanNo)
        {
                return Ok(Objconn.ValidatePAN(PanNo));
        }
        //Kiran 

        [ActionName("ValidateGst")]
        public IHttpActionResult GetValidateGstDetails(string GstNo)
        {
            return Ok(Objconn.ValidateGst(GstNo));
        }


        [ActionName("BankKeys")]
        public IHttpActionResult GetBankKeys(string Bankkey)
        {
            return Ok(Objconn.GetBankKeys(Bankkey));
        }

        [ActionName("ReconAcc")]
        public IHttpActionResult GetReconAcc(string VenAccGrp)
        {
            return Ok(Objconn.GetReconAcc(VenAccGrp));
        }

        [ActionName("PaymentTerm")]
        public IHttpActionResult GetPaymentTerms(string TermCode=null)
        {
            return Ok(Objconn.GetPaymentTerm(TermCode));
        }

        [ActionName("VenSchema")]
        public IHttpActionResult GetVendorSchema(string PurchaseGroup)
        {
            return Ok(Objconn.GetVendorSchema(PurchaseGroup));
        }

        [HttpPost]
        [ActionName("CreateVen")]
        public IHttpActionResult PostVendorCreate(VendorModel _vendor)
        {
            return Ok(Objconn.CreateVendor(_vendor));
        }

        [HttpPost]
        [ActionName("SaveVendor")]
        public IHttpActionResult PostSaveVendor(VendorModel _vendor)
        {
            return Ok(Objconn.SaveVendor(_vendor));
        }

        [HttpPost]
        [ActionName("UpdateVen")]
        public IHttpActionResult PostUpdateVendor(VendorModel _vendor)
        {
            //return Ok(Objconn.UpdateVendor(_vendor, Convert.ToInt32(ClsEnum.Status.Pending_for_approval)));
            ClsResponse _ClsRsp = new ClsResponse();
            string Is_Direct_Post = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["Is_VMC_DirectPost_Enabled"]);
            if (Is_Direct_Post.ToUpper() == "YES")
            {
                VendorMasterDAL_DirectPosting Objconn_Dir = new VendorMasterDAL_DirectPosting();
                _ClsRsp = Objconn_Dir.UpdateVendor(_vendor, Convert.ToInt32(ClsEnum.Status.Pending_for_approval));
            }
            else
            {
                _ClsRsp = Objconn.UpdateVendor(_vendor, Convert.ToInt32(ClsEnum.Status.Pending_for_approval));
            }

            return Ok(_ClsRsp);
        }

        [HttpPost]
        [ActionName("SentBack")]
        public IHttpActionResult PostSentBackVendor(VendorModel _vendor)
        {
            return Ok(Objconn.UpdateVendor(_vendor, Convert.ToInt32(ClsEnum.Status.Sent_Back)));
        }

        [HttpPost]
        [ActionName("RejectVendor")]
        public IHttpActionResult PostRejectVendor(VendorModel _vendor)
        {
            return Ok(Objconn.UpdateVendor(_vendor, Convert.ToInt32(ClsEnum.Status.Rejected)));
        }

        [HttpGet]
        [ActionName("GetVendorRequest")]
        public IHttpActionResult GetVendorMasterRequest(long RequestId)
        {
            return Ok(Objconn.GetVendorRequest(RequestId));
        }
        [HttpPost]
        [ActionName("UpdAmendmentReq")]
        public IHttpActionResult PostAmendmentRequest(VendorModel _vendor)
        {
            return Ok(Objconn.PostAmendmentRequest(_vendor));
        }

        [ActionName("GetReport")]
        public IHttpActionResult GetReimbuseReport([FromUri]VMCFilter _filters)
        {
            return Ok(Objconn.GetReport(_filters));
        }

        [ActionName("ExportExcel")]
        public HttpResponseMessage GetExportToExcel([FromUri]VMCFilter _filters)
        {
            var res = Objconn.GetReport(_filters);

            MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(GetReimburseTable(res)));
            var result = Request.CreateResponse(HttpStatusCode.OK);
            result.Content = new StreamContent(stream);
            result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = "VendorMasterCreation_" + DateTime.Now.ToString("dd-MMM-yyyy") + ".xls"
            };
            return result;
        }

        [ActionName("ExportPDF")]
        public HttpResponseMessage GetExportToPDF([FromUri]VMCFilter _filters)
        {
            var res = Objconn.GetReport(_filters);
            GeneratePDF objPdf = new GeneratePDF();
            var result = Request.CreateResponse(HttpStatusCode.OK);
            result.Content = new ByteArrayContent(objPdf.GetSRReportPDF(GetReimburseTable(res)));
            result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");            
            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = "VendorMasterCreation_" + DateTime.Now.ToString("dd-MMM-yyyy") + ".pdf"
            };
            return result;
        }

        [ActionName("ITRStatus")]
        public IHttpActionResult GetITRStatus()
        {
            return Ok(Objconn.GetITRStatus());
        }
        [ActionName("TestApi")]
        public async Task<ClsResponse> GetTestApi()
        { 
            return await Objconn.GetTestApi();
        }
        [ActionName("GetPanVerificationAdvanceApi")]
        public async Task<ClsResponse> GetPanVerificationAdvanceApi(string PanNo)
        {
            return await Objconn.GetPanVerificationAdvanceApi(PanNo);
        }
        [ActionName("GetTdsComplianceApi")]
        public async Task<ClsResponse> GetTdsComplianceApi(string PanNo)
        {
            return await Objconn.GetTdsComplianceApi(PanNo);
        }
        [ActionName("GetBankVerificationApi")]
        public async Task<ClsResponse> GetBankVerificationApi(string PayeeAccNo,string BankKey)
        {
            return await Objconn.GetBankVerificationApi(PayeeAccNo, BankKey);
        }
        
        [ActionName("GetGSTINVerificationApi")]
        public async Task<ClsResponse> GetGSTINVerificationApi(string GstNo)
        {
            return await Objconn.GetGSTINVerificationApi(GstNo);
        }
        [ActionName("GetCompanyMasterDataApi")]
        public async Task<ClsResponse> GetCompanyMasterDataApi(string CINNo)
        {
            return await Objconn.GetCompanyMasterDataApi(CINNo);
        }

        #region Common Function
        private string GetReimburseTable(DataTable dt)
        {
            string result = "";
            if (dt.Rows.Count > 0)
            {
                result += "<table border='1' borderColor='#aaaaaa' cellSpacing='0' cellPadding='0' width='100%' style='font-size:10.0pt; font-family:Calibri;'><tr>";
                //Get DataTable Column's Header
                foreach (DataColumn column in dt.Columns)
                {
                    //Write in new column
                    result += "<td border='1' borderColor='#aaaaaa' cellSpacing='0' cellPadding='0' align='center' valign='middle' style='font-size:11.0pt; font-family:Calibri; background:#806000; color:white;'>";
                    //Get column headers  and make it as bold in excel columns
                    result += "<b>";
                    result += column.ToString().Replace("&", "&amp;");
                    result += "</b>";
                    result += "</td>";
                }
                result += "</tr>";
                foreach (DataRow dtRow in dt.Rows)
                {
                    result += "<tr>";
                    for (int i = 0; i <= dt.Columns.Count - 1; i++)
                    {
                        result += "<td>" + dtRow[i].ToString() + "</td>";
                    }
                    result += "</tr>";
                }
                result += "</table>";
            }
            return result;
        }
        #endregion
    }
}
