using SEZWebAPI.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.IO;
using SEZWebAPI.Models;
using System.Text;
using System.Net.Http.Headers;
using System.Data;
using Newtonsoft.Json;

namespace SEZWebAPI.Controllers
{
    public class VendorBlockUnblockController : ApiController
    {
        VendorBlockUnblockDAL Objconn = null;
        string JsonVendorBUDetails = string.Empty;
        string JsonVendorBUApproversDetails = string.Empty;
        string JsonVendorBUPurOrgCodeDetails = string.Empty;

        public VendorBlockUnblockController()
        {
            this.Objconn = new VendorBlockUnblockDAL();
        }

        [ActionName("GetBUVerticals")]
        public IHttpActionResult GetBUVerticalsDetails(string DomainId, string RType)
        {
            return Ok(Objconn.GetBUVerticals(DomainId, RType));
        }
        [ActionName("GetBUReasons")]
        public IHttpActionResult GetBUReasonsDetails()
        {
            return Ok(Objconn.GetBUReasons());
        }
        [ActionName("GetBUSubVerticals")]
        public IHttpActionResult GetBUSubVerticalsDetails(string DomainId, string RType)
        {
            return Ok(Objconn.GetBUSubVerticals(DomainId,RType));
        }
        [ActionName("GetBUApprovarsByVerticals")]
        public IHttpActionResult GetBUApprovarsByVerticalsDetails(string VerticalId)
        {
            return Ok(Objconn.GetBUApprovarsByVerticals(VerticalId));
        }        

        [ActionName("AllVendorDetails")]         
        public IHttpActionResult AllVendorDetails(SearchVendor _VBUModelSearch)
        {
            return Ok(Objconn.GetAllVendorDetails(_VBUModelSearch));
        }
      
        [ActionName("AllVendorDetailsByReason")]
        public IHttpActionResult AllVendorDetailsByReason(SearchVendor _VBUModelSearch)
        {
            return Ok(Objconn.GetAllVendorDetailsByReason(_VBUModelSearch));
        }

        [ActionName("getAllApproversDetails")]
        public IHttpActionResult GetAllApproversDetails([FromUri]SearchApprovers _group)
        {
            return Ok(Objconn.GetAllApproversDetails(_group));
        }
        [ActionName("getAllApproversDetailsForBlock")]
        public IHttpActionResult GetAllApproversDetailsForBlock([FromUri]SearchApprovers _group)
        {
            return Ok(Objconn.GetAllApproversDetailsForBlock(_group));
        }
        [ActionName("CreateVBURequest")]
        public IHttpActionResult CreateVBURequest(VendorBUDetailsModel _VBUModel)
        {
            if (_VBUModel.lstVendorBUDetails != null && _VBUModel.lstVendorBUDetails.Count>0)
            {               
                JsonVendorBUDetails = JsonConvert.SerializeObject(_VBUModel.lstVendorBUDetails.Where(x=>x.IsSelected==true));
            }
            if (_VBUModel.lstVendorBUApproversDetails != null && _VBUModel.lstVendorBUApproversDetails.Count > 0)
            {
                JsonVendorBUApproversDetails = JsonConvert.SerializeObject(_VBUModel.lstVendorBUApproversDetails);
            }
            if (_VBUModel.lstVendorBUPurOrgCodeDetails != null && _VBUModel.lstVendorBUPurOrgCodeDetails.Count > 0)
            {                          
                var joinedList = (from ord in _VBUModel.lstVendorBUPurOrgCodeDetails
                                  join detail in (_VBUModel.lstVendorBUDetails.Where(x => x.IsSelected == true)) on ord.VendorCode equals detail.VendorCode
                                  select new { ord.PurOrgCode, ord.CompCode,  detail.VendorCode});

                JsonVendorBUPurOrgCodeDetails = JsonConvert.SerializeObject(joinedList);
            }
            return Ok(Objconn.CreateVBURequest(_VBUModel, JsonVendorBUDetails, JsonVendorBUApproversDetails, JsonVendorBUPurOrgCodeDetails));
        }
        [ActionName("NeedCorrectionVBURequest")]
        public IHttpActionResult NeedCorrectionVBURequest(VendorBUDetailsModel _VBUModel)
        {
            if (_VBUModel.lstVendorBUDetails != null && _VBUModel.lstVendorBUDetails.Count > 0)
            {
                JsonVendorBUDetails = JsonConvert.SerializeObject(_VBUModel.lstVendorBUDetails.Where(x => x.IsSelected == true));
            }
            if (_VBUModel.lstVendorBUApproversDetails != null && _VBUModel.lstVendorBUApproversDetails.Count > 0)
            {
                JsonVendorBUApproversDetails = JsonConvert.SerializeObject(_VBUModel.lstVendorBUApproversDetails);
            }
            if (_VBUModel.lstVendorBUPurOrgCodeDetails != null && _VBUModel.lstVendorBUPurOrgCodeDetails.Count > 0)
            {
                var joinedList = (from ord in _VBUModel.lstVendorBUPurOrgCodeDetails
                                  join detail in (_VBUModel.lstVendorBUDetails.Where(x => x.IsSelected == true)) on ord.VendorCode equals detail.VendorCode
                                  select new { ord.PurOrgCode, ord.CompCode, detail.VendorCode });

                JsonVendorBUPurOrgCodeDetails = JsonConvert.SerializeObject(joinedList);
            }
            return Ok(Objconn.NeedCorrectionVBURequest(_VBUModel, JsonVendorBUDetails, JsonVendorBUApproversDetails, JsonVendorBUPurOrgCodeDetails));
        }
        [HttpGet]
        [ActionName("GetVendorBURequest")]
        public IHttpActionResult GetVendorMasterRequest(long RequestId)
        {
            return Ok(Objconn.GetVendorBURequest(RequestId));
        }        
        [HttpGet]
        [ActionName("GetWorkFlowHistory")]
        public IHttpActionResult GetWorkFlowHistory(long RequestId)
        {
            return Ok(Objconn.GetWorkFlowHistory(RequestId));
        }
        [HttpPost]
        [ActionName("UpdateVenBU")]
        public IHttpActionResult PostUpdateVendor(VendorBUDetailsModel _vendor)
        {            
            ClsResponse _ClsRsp = new ClsResponse();                         
           _ClsRsp = Objconn.UpdateVendor(_vendor, Convert.ToInt32(ClsEnum.Status.Pending_for_approval));            

            return Ok(_ClsRsp);
        }
        [HttpPost]
        [ActionName("SentBack")]
        public IHttpActionResult PostSentBackVendor(VendorBUDetailsModel _vendor)
        {
            return Ok(Objconn.UpdateVendor(_vendor, Convert.ToInt32(ClsEnum.Status.Sent_Back)));
        }
        [HttpPost]
        [ActionName("RejectVendor")]
        public IHttpActionResult PostRejectVendor(VendorBUDetailsModel _vendor)
        {
            return Ok(Objconn.UpdateVendor(_vendor, Convert.ToInt32(ClsEnum.Status.Rejected)));
        }
        public String GetCurrentStatus(string RequestId)
        {
            string CurrentStatus = "";
            CurrentStatus = Objconn.CurrentStatus(RequestId);
            return CurrentStatus;
        }
        [ActionName("TransferVBURequest")]
        public IHttpActionResult TransferVBURequest(TransferBU _VBUModel)
        {            
            return Ok(Objconn.TransferVBURequest(_VBUModel));
        }
        [ActionName("GetVenBlockUnblockReports")]
        public IHttpActionResult GetVenBlockUnblockReports(string RequestId = null, string VenCode = null, string InitiateFromDate = null, string InitiateToDate = null, string PendingWith = null, long? StatusId = 0)
        {
            return Ok(GetReportData(RequestId, VenCode, InitiateFromDate, InitiateToDate, PendingWith, StatusId));
        }
        private List<ClsVBUReports> GetReportData(string RequestId = null, string VenCode = null, string InitiateFromDate = null, string InitiateToDate = null, string PendingWith = null, long? StatusId = 0)
        {
            RequestId = ((RequestId == null) || (string.IsNullOrEmpty(RequestId)) ? "" : Convert.ToString(RequestId));
            VenCode = ((VenCode == null) || (string.IsNullOrEmpty(VenCode)) ? "" : Convert.ToString(VenCode));
            InitiateFromDate = ((InitiateFromDate == null) || (string.IsNullOrEmpty(InitiateFromDate)) ? "" : Convert.ToString(InitiateFromDate));
            InitiateToDate = ((InitiateToDate == null) || (string.IsNullOrEmpty(InitiateToDate)) ? "" : Convert.ToString(InitiateToDate));
            PendingWith = ((PendingWith == null) || (string.IsNullOrEmpty(PendingWith)) ? "" : Convert.ToString(PendingWith));
            return Objconn.GetVendorBlockUnblockReports(RequestId, VenCode, InitiateFromDate, InitiateToDate, PendingWith, StatusId);
        }
        [ActionName("ExportExcel")]
        public HttpResponseMessage GetExportToExcel(string RequestId = null, string VenCode = null, string InitiateFromDate = null, string InitiateToDate = null, string PendingWith = null, long? StatusId = 0)
        {

            var res = GetReportData(RequestId, VenCode, InitiateFromDate, InitiateToDate, PendingWith, StatusId);
            MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(GetVenBlockUnblockTable(res)));
            var result = Request.CreateResponse(HttpStatusCode.OK);
            result.Content = new StreamContent(stream);
            result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = "VendorBlockUnblockReport_" + DateTime.Now.ToString("dd-MMM-yyyy") + ".xls"
            };
            return result;
        }
        private string GetVenBlockUnblockTable(List<ClsVBUReports> lstReport)
        {
            string result = "";            
            if (lstReport != null && lstReport.Count > 0 && lstReport[0].IsSuccess == "success")
            {
                result += "<table border=`" + "1px" + "`b>";
                result += "<tr>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>S.NO.</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Request Id</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Created By</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Created Date</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Status</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Next User</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Request Catergory</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Vertical Name</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Sub Vertical Name</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Reason</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Comments</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Company Code</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Vendor Name</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>State</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Gstn</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>PAN</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Block For All</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2>Block For Payment</font></b></td>";
              
                result += "</tr>";

                string customerList = string.Empty;                

                var lst_strings = (from item in lstReport
                                   select
                    @"<tr><td><font face=Arial Narrow size=" + "14px" + ">" + item.SrNo.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.RequestId.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.CreatedBy.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.CreatedDate.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.InstanceStatus.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.NextUser.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.RequestCatergory.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.VerticalName.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.SubVerticalName.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.Reason.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.Comments.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.CompanyCode.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.Name.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.State.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.Gstn.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.PAN.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.BlockForAll.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "14px" + ">" + item.BlockForPayment.ToString() + "</font></td></tr>"

                 ).ToList();

                string strings_html = string.Empty;
                if (lst_strings != null && lst_strings.Count > 0)
                {
                    strings_html = string.Join("", lst_strings.ToArray());
                    if (!string.IsNullOrEmpty(strings_html))
                    {
                        result += strings_html;
                    }
                }                            
                result += "</table>";
            }
            return result;
        }
    }
}
