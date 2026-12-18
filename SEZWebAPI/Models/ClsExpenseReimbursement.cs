using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class ClsExpenseReimbursement
    {
        public List<ClsExprConveyanceReimbursement> lstConveyanceReimbursement { get; set; }
        public List<ClsExprOtherReimbursement> lstOtherReimbursement { get; set; }
        public List<ClsExprMobileReimbursement> lstMobileReimbursement { get; set; }
       // public List<ClsEmployeeReportingLine> lstEmployeeReportingLine { get; set; }

        public string RequestId { get; set; }
        public string ProcessId { get; set; }
        public string StatusId { get; set; }
        public string InitiatorName { get; set; }
        public string InitiatorEmpCode { get; set; }
        public string InitiatorDomainId { get; set; }
        public string InitiatorEmailId { get; set; }
        public string InitiatorPlace { get; set; }
        public string CostCenterCode { get; set; }
        public string CompanyName { get; set; }
        public string CurrentUserName { get; set; }
        public string CurrentUserEmpCode { get; set; }
        public string CurrentUserDomainId { get; set; }
        public string CurrentUserEmailId { get; set; }
        public string NextUser { get; set; }
        public string NextUserName { get; set; }
        public string NextUserEmailId { get; set; }
        public string CreatedOn { get; set; }
        public decimal GrandTotalAmount { get; set; }
        public decimal AmountTotalMobR { get; set; }
        public decimal AmountTotalOthR { get; set; }
        public decimal AmountTotalConR { get; set; }
        //public string LastApproverNotCashierName { get; set; }
        public bool IsGeneratePdf { get; set; }
    }

    public class ClsExprConveyanceReimbursement : ClsResponse
    {
        public Int64 ConveyanceReimbursementId { get; set; }
        public Int64 RequestId { get; set; }
        public string JourneyDate { get; set; }
        public string BillNumber { get; set; }
        public string VehicleReimTypeId { get; set; }
        public string VehicleReimTypeName { get; set; }
        public string FuelType { get; set; }
        public decimal DistanceInKm { get; set; }
        public string FirstDestination { get; set; }
        public string EndDestination { get; set; }
        public decimal BillAmount { get; set; }
        public decimal FuelPricePerLitre { get; set; }
        public string Remarks { get; set; }
        public decimal ApprovedAmount { get; set; }
        public bool IsAccepted { get; set; }
        public string Glcode { get; set; }
        public string ComCode { get; set; }
        public string ApproverRemarks { get; set; }
        public string InitiatorEmpCode { get; set; }
        public string CreatedByDomainId { get; set; }
        public string CreatedOn { get; set; }

        public Int64 StatusId { get; set; }
    }

    public class ClsExprOtherReimbursement : ClsResponse
    {
        public Int64 OtherReimbursementId { get; set; }
        public Int64 RequestId { get; set; }
        public string VehicleReimTypeId { get; set; }
        public string VehicleReimTypeName { get; set; }
        public string BillDate { get; set; }
        public string BillNumber { get; set; }
        public string VendorName { get; set; }
        public decimal BillAmount { get; set; }
        public string Remarks { get; set; }
        public decimal ApprovedAmount { get; set; }
        public bool IsAccepted { get; set; }
        public string Glcode { get; set; }
        public string ComCode { get; set; }
        public string ApproverRemarks { get; set; }
        public string InitiatorEmpCode { get; set; }
        public string CreatedByDomainId { get; set; }
        public string CreatedOn { get; set; }
        public Int64 StatusId { get; set; }
        
    }
   

    public class ClsExprMobileReimbursement : ClsResponse
    {
        public Int64 MobileReimbursementId { get; set; }
        public Int64 RequestId { get; set; }
        public string VehicleReimTypeId { get; set; }
        public string Month { get; set; }
        public int Year { get; set; }
        public string BillDate { get; set; }
        public string BillNumber { get; set; }
        public decimal BillAmount { get; set; }
        public bool IsRequestForExcess { get; set; }
        public string Remarks { get; set; }
        public decimal ApprovedAmount { get; set; }
        public decimal AxceedAmount { get; set; }
        
        public decimal Rent { get; set; }
        public decimal Usage { get; set; }
        public string MobileNo { get; set; }
        public string ServiceProvider { get; set; }
        public bool IsAccepted { get; set; }
        public string Glcode { get; set; }
        public string ComCode { get; set; }
        public string ApproverRemarks { get; set; }
        public string InitiatorEmpCode { get; set; }
        public string CreatedByDomainId { get; set; }
        public string CreatedOn { get; set; }

        public Int64 StatusId { get; set; }
    }
}