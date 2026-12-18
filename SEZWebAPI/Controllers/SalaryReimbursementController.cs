using SEZWebAPI.DAL;
using SEZWebAPI.Models;
using System;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web.Http;

namespace SEZWebAPI.Controllers
{
    public class SalaryReimbursementController : ApiController
    {
        SalaryReimbursementDAL ObjDALSalRem = null;
        public SalaryReimbursementController()
        {
            this.ObjDALSalRem = new SalaryReimbursementDAL();
        }

        [ActionName("GetReimbuse")]
        public IHttpActionResult GetReimbuseInfo(long RequestId)
        {
            return Ok(ObjDALSalRem.GetRequestInfo(RequestId));
        }

        [ActionName("CreateClaim")]
        public IHttpActionResult PostSubmitClaim(ReimbursementClaim _reimbursement)
        {
            return Ok(ObjDALSalRem.CreateClaim(_reimbursement));
        }

        [ActionName("ApproveClaim")]
        public IHttpActionResult PostApproveClaim(ReimbursementClaim _reimbursement)
        {
            return Ok(ObjDALSalRem.ApprovedClaim(_reimbursement));
        }

        [ActionName("CheckTelMonth")]
        public IHttpActionResult GetPresentCount(DateTime BillDate, long Empcode,string SubType)
        {
            return Ok(ObjDALSalRem.IsTelBillPresentForMonth(BillDate, Empcode, SubType));
        }

        [ActionName("GetReport")]
        public IHttpActionResult GetReimbuseReport([FromUri]SRFilters _filters)
        {
            return Ok(ObjDALSalRem.GetReport(_filters));
        }

        [ActionName("ExportExcel")]
        public HttpResponseMessage GetExportToExcel([FromUri]SRFilters _filters)
        {
            var res = ObjDALSalRem.GetReport(_filters);

            MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(GetReimburseTable(res)));
            var result = Request.CreateResponse(HttpStatusCode.OK);
            result.Content = new StreamContent(stream);
            result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = "SalaryReimbursement_" + DateTime.Now.ToString("dd-MMM-yyyy") + ".xls"
            };
            return result;
        }

        [ActionName("ExportPDF")]
        public HttpResponseMessage GetExportToPDF([FromUri]SRFilters _filters)
        {
            var res = ObjDALSalRem.GetReport(_filters);
            GeneratePDF objPdf = new GeneratePDF();
            var result = Request.CreateResponse(HttpStatusCode.OK);
            result.Content = new ByteArrayContent(objPdf.GetSRReportPDF(GetReimburseTable(res)));
            result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = "SalaryReimbursement_" + DateTime.Now.ToString("dd-MMM-yyyy") + ".pdf"
            };
            return result;
        }

        [ActionName("IsActive")]
        public IHttpActionResult GetStatus()
        {
            return Ok(ObjDALSalRem.IsPortalActive());
        }

        [ActionName("GeneratePDF")]
        public HttpResponseMessage GETGeneratedPDF(long RequestId)
        {
            GeneratePDF objPdf = new GeneratePDF();
            var result = Request.CreateResponse(HttpStatusCode.OK);
            var remClaim = ObjDALSalRem.GetRequestInfo(RequestId);
            remClaim.RequestId = RequestId;
            result.Content = new ByteArrayContent(objPdf.SalaryReimbursement(remClaim));
            result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = "ReimbursementForm-" + RequestId.ToString() + ".pdf"
            };
            return result;
        }

        [ActionName("ChangeStatus")]
        public IHttpActionResult GetChangeStatus(bool IsActive)
        {
            return Ok(ObjDALSalRem.ChangePortalStatus(IsActive));
        }

        #region Common Function
        private string GetReimburseTable(DataTable dt)
        {
            string result = "";
            if (dt.Rows.Count > 0) {
                result += "<table border='1' borderColor='#aaaaaa' cellSpacing='0' cellPadding='0' width='100%' style='font-size:10.0pt; font-family:Calibri;'><tr>";
                //Get DataTable Column's Header
                foreach (DataColumn column in dt.Columns)
                {
                    //Write in new column
                    result += "<td border='1' borderColor='#aaaaaa' cellSpacing='0' cellPadding='0' align='center' valign='middle' style='font-size:11.0pt; font-family:Calibri; background:#806000; color:white;'>";
                    //Get column headers  and make it as bold in excel columns
                    result += "<b>";
                    result += column;
                    result += "</b>";
                    result += "</td>";
                }
                result += "</tr>";
                foreach (DataRow dtRow in dt.Rows)
                {
                    result += "<tr>";
                    for (int i = 0; i <= dt.Columns.Count-1; i++)
                    {
                           result += "<td>"+ dtRow[i].ToString() +"</td>";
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
