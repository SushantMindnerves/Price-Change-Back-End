using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class ApprovalExpModel : ClsResponse
    {
        public long AppNote_Id { get; set; }
        public string Company { get; set; }
        public string Plant { get; set; }
        public string CostCenter { get; set; }
        public string PurchaseOrganisation { get; set; }
        public string BusinessVertical { get; set; }
        public string WTGModel { get; set; }
        public string ReasonCode { get; set; }
        public string MentionReasoncode { get; set; }
        public string Area { get; set; }
        public string Type { get; set; }
        public string Location { get; set; }
        public string State { get; set; }
        public DateTime Date1 { get; set; }
        public DateTime ExpectedStartDate { get; set; }
        public DateTime ExpectedCompletionDate { get; set; }
        public long AppDetail_Id { get; set; }
        public string PaymentMode { get; set; }
        public string PaymentInterval { get; set; }
        public string SiteIncharge { get; set; }
        public string StateHead { get; set; }
        public string IBFA { get; set; }
        public string SiteFA { get; set; }
        public string StateFA { get; set; }
        public string IBCFO { get; set; }
        public string VerticalHOD { get; set; }
        public string IBVericalHOD { get; set; }
        public string Status { get; set; }
        public string RequestorRemark { get; set; }
        public string CurrentUser { get; set; }
        public long CurrEmpCode { get; set; }
        public string CurrEmpName { get; set; }
        public string CurrEmpEmail { get; set; }
        public string CurrApproverEmail { get; set; }
        public string CurrApproverName { get; set; }
        public string CurrApproverRole { get; set; }
        public string NextApproverRole { get; set; }
        public long LastApproverLevel { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public List<ActivityDetailList> lstActivityDetail { get; set; }
        public List<FileUploadList> lstFileUploadDetails { get; set; }
        public List<ApprovalHistory> lstApprovalHistory { get; set; }
    }
    public class ActivityDetailList : ClsResponse
    {
        public long ActivityId { get; set; }
        public long AppNote_Id { get; set; }
        public string Category { get; set; }
        public string MaterialCode { get; set; }
        public string MaterialDesc { get; set; }
        public string GlCode { get; set; }
        public string UOM { get; set; }
        public string MaterialPrice { get; set; }
        public decimal RequestedQty { get; set; }
        public string OtherLogistics { get; set; }
        public decimal TotalBaseAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string Remarks { get; set; }

    }
    public  class FileUploadList: ClsResponse
    {
        public long FileId { get; set; }
        public long AppNote_Id { get; set; }
        public string FileName { get; set; }
        public string Description { get; set; }
        public string KeyWord { get; set; }
        public string CreatedBy { get; set; }
    }

    public class ApprovalHistory : ClsResponse
    {
        public string Status { get; set; }
        public string EmpName { get; set; }
        public string Remarks { get; set; }
        public long ApprovalLevel { get; set; }
        public string CreatedOn { get; set; }
        public string RequestType { get; set; }
        public string Email { get; set; }
    }
}