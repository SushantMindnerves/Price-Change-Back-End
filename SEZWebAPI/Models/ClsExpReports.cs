using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class ClsExpReports:ClsResponse
    {
        public string SrNo { get; set; }
        public string Initiator { get; set; }
        public string InitiatorDate { get; set; }
        public string EmpCode { get; set; }
        public string InstanceStatus { get; set; }
        public string NextUser { get; set; }
        public string MobReimRequestedAmt { get; set; }
        public string MobReimApprovedAmt { get; set; }
        public string ConReimRequestedAmt { get; set; }
        public string ConReimApprovedAmt { get; set; }
        public string OthReimRequestedAmt { get; set; }
        public string OthReimApprovedAmt { get; set; }
        public string Approver1 { get; set; }
        public string Approver1Date { get; set; }
        public string Approver2 { get; set; }
        public string Approver2Date { get; set; }
        public string RequestId { get; set; }
        public string ProcessId { get; set; }
        public string StatusId { get; set; }
        public string ProcessName { get; set; }
        public string PostingDate { get; set; }
        public string PostingMsg { get; set; }
        public string VehicleReimTypeName { get; set; }
        public string BillAmount { get; set; }
        public string VendorName { get; set; }
        public string BillNumber { get; set; }
        public string BillDate { get; set; }
        public string Remarks { get; set; }
        public string ApprovedAmount { get; set; }
        public string ApproverRemarks { get; set; }
        public string CompanyCode { get; set; }
        public string Glcode { get; set; }
        public string Pendingwith { get; set; }
        public string status { get; set; }
    }
}