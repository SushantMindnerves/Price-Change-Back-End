using SEZWebAPI.DAL;
using SEZWebAPI.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;
using System.Net.Http.Headers;

namespace SEZWebAPI.Controllers
{
    public class FacilityController : ApiController
    {
        FacilityDAL ObjConn = null;

        public FacilityController()
        {
            this.ObjConn = new FacilityDAL();
        }

        [HttpPost]
        [ActionName("Create")]
        public IHttpActionResult PostFacilityCreate(FacilityModal _Facility)
        {
            return Ok(ObjConn.Create(_Facility));
        }

        [HttpGet]
        [ActionName("GetFacilityRequest")]
        public IHttpActionResult GetFacilityReq(long RequestId)
        {
            return Ok(ObjConn.GetFacilityReq(RequestId));
        }

        [HttpPost]
        [ActionName("Approve")]
        public IHttpActionResult PostApproveFacility(FacilityModal _Fac)
        {
            return Ok(ObjConn.UpdateFacility(_Fac, Convert.ToInt32(ClsEnum.Status.Pending_for_approval)));
        }

        [HttpPost]
        [ActionName("Reject")]
        public IHttpActionResult PostRejectFacility(FacilityModal _Fac)
        {
            return Ok(ObjConn.UpdateFacility(_Fac, Convert.ToInt32(ClsEnum.Status.Rejected)));
        }

        [HttpGet]
        [ActionName("GetVPNReport")]
        public HttpResponseMessage GetVPNReport(DateTime startDate,DateTime endDate)
        {
            var res = ObjConn.GetVPNReport(startDate, endDate);

            MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(ClsCommon.ConvertTableToString(res)));
            var result = Request.CreateResponse(HttpStatusCode.OK);
            result.Content = new StreamContent(stream);
            result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = "FIF VPN Report" + DateTime.Now.ToString("dd-MMM-yyyy") + ".xls"
            };
            return result;
        }
        [HttpGet]
        [ActionName("getFIDetailsExportToExcel")]
        public HttpResponseMessage getFIDetailsExportToExcel(string EmailId,string RaisedType, string RequestId)
        {
            var res = ObjConn.GetFIDetails_ExportToExcel(EmailId, RaisedType, RequestId);

            MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(ClsCommon.ConvertTableToString(res)));
            var result = Request.CreateResponse(HttpStatusCode.OK);
            result.Content = new StreamContent(stream);
            result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = "FIF Indenter Details " + DateTime.Now.ToString("dd-MMM-yyyy") + ".xls"
            };
            return result;
        }
    }
}
