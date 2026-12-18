using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class ReimbursementClaim
    {
        public List<OtherReimburse> CommonBills { get; set; }
        public List<OthThanTravelBill> OtherLTA { get; set; }
        public List<FamilyInfo> TravelMemberDetails { get; set; }
        public List<TravelBill> TravelReimburse { get; set; }
        public EmployeeInfo UserInfo { get; set; }
        public long RequestId { get; set; }
        public string NextApproval { get; set; }
        public string PrevApproval { get; set; }
        public string CurrentUser { get; set; }
        public string InitiatorUser { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }

    }
    public class OtherReimburse {
        public long ReimbuseId { get; set; }
        [DisplayName("Emp No")]
        public long EmpNo { get; set; }
        public string CompanyCode { get; set; }
        [DisplayName("Reimbuse Type")]
        public string ReimburseType { get; set; }
        public string BillNumber { get; set; }
        public DateTime BillDate { get; set; }
        [DisplayName("Bill Amount")]
        public decimal BillAmount { get; set; }
        public decimal DecAmount { get; set; }
        public decimal CumulativeDeclared { get; set; }
        public string VendorName { get; set; }
        public string SubType { get; set; }
        public string TelephoneNo { get; set; }
        public string VehicleNo { get; set; }
        [DisplayName("Approved Amount")]
        public decimal? ApprovedAmount { get; set; }
        [DisplayName("Remarks")]
        public string Remarks { get; set; }
        public string CreatedBy { get; set; }
        public string ModifiedBy { get; set; }
    }

    public class TravelMember
    {
        public decimal TravelMemberID { get; set; }
        public long TaskId { get; set; }
        public string Name { get; set; }
        public string RelationShip { get; set; }
        public string Age { get; set; }
        public string Traveling { get; set; }
    }

    public class TravelBill
    {
        public decimal ReimbuseId { get; set; }
        public long EmpNo { get; set; }
        public string CompanyCode { get; set; }
        public string PlaceFrom { get; set; }
        public string PlaceTo { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string TravelClass { get; set; }
        public string TravelMode { get; set; }
        public DateTime TripStartDate { get; set; }
        public DateTime TripEndDate { get; set; }
        public decimal BillAmount { get; set; }
        public decimal? ApprovedAmount { get; set; }
        public string DocDetails { get; set; }
        public decimal DecAmount { get; set; }
        public decimal CumulativeDeclared { get; set; }
        public string Remarks { get; set; }
    }

    public class OthThanTravelBill
    {
        public long ReimbuseId { get; set; }
        public long EmpNo { get; set; }
        public string CompanyCode { get; set; }
        public string InvoiceNo { get; set; }
        public string VendorName { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal BaseAmount { get; set; }
        public decimal GstAmount { get; set; }
        public decimal TotalInvAmt { get; set; }
        public decimal GstPercentage { get; set; }
        public string PaymentMode { get; set; }
        public decimal BillAmount { get; set; }
        public bool IsApproved { get; set; }
        public decimal? ApprovedAmount { get; set; }
        public decimal DecAmount { get; set; }
        public decimal CumulativeDeclared { get; set; }
        public string Remark { get; set; }
    }
}