using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class VendorModel:ClsResponse
    {
        public long VenRefId { get; set; }
        public string Category { get; set; }
        public string AccGroup { get; set; }
        public string Company { get; set; }
        public long VerticalId { get; set; }
        public string PurchaseOrg { get; set; }
        public string VenType { get; set; }
        public Boolean IsPanApplicable { get; set; }
        public string PanNo { get; set; }
        public string PanReason { get; set; }
        public string DuplicatePanReason { get; set; }
        public Boolean IsBankReq { get; set; }
        public string BankReason { get; set; }
        public string CurrencyCode { get; set; }
        public string BankKey { get; set; }
        public string BankCountry { get; set; }
        public string BankName { get; set; }
        public string BankAddress { get; set; }
        public string ReconAccNo { get; set; }
        public string SearchTerm { get; set; }
        public string ProposedNature { get; set; }
        public string VenName { get; set; }
        public string BankRecVenName { get; set; }
        public string Title { get; set; }
        public string VenSchema { get; set; }
        public string Plant { get; set; }
        public string SubCategory { get; set; }
        public string ReasonForNewVen { get; set; }
        public string ExistingVenName { get; set; }
        public string CompCIN { get; set; }
        public string DirectorName { get; set; }
        public string Minority { get; set; }
        public string MinorityNo { get; set; }
        public string GstClassification { get; set; }
        public string GstNo { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string AddressLine3 { get; set; }
        public string AddressLine4 { get; set; }
        public string Country { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string PinCode { get; set; }
        public string TelNo { get; set; }
        public string MobNo { get; set; }
        public string FaxNo { get; set; }
        public string Email { get; set; }
        public string LocalRepresentative { get; set; }
        public string ManLocAddress { get; set; }
        public string SuzlonEmail { get; set; }
        public string PayeeAccNo { get; set; }
        public string PayeeAccType { get; set; }
        public string PayeeNameBankRec { get; set; }
        public string PayeeAddress { get; set; }
        public string PaymentTerm { get; set; }
        public string Comments { get; set; }
        public string ActionBy { get; set; }
        public string CurrentUser { get; set; }
        public string CurrentUserEmail { get; set; }
        public string ReconAcc { get; set; }
        public string SwiftCode { get; set; }
        public string RequesterId { get; set; }
        public string duplicatepanUsers { get; set; }
        public int StatusId { get; set; }
        public int ITRStatus { get; set; }
        public List<VerticalMatrix> Approvals { get; set; }

        public string VerticalName { get; set; }
        public string requestorEmailId { get; set; }

        public string IsIRNApplicable { get; set; }
        public string IndustryType { get; set; }
        public string VendorNo { get; set; }
        public string IsFAndADTTeam { get; set; }
        public string VerifiedPanName { get; set; }
        public string TDSComplience { get; set; }
        public string NameAtBank { get; set; }
        public string GstTradeName { get; set; }
        public string EInvoiceStatus { get; set; }
        public string EFillingStatus { get; set; }
        public string DateOfLastAgm { get; set; }
        public string DateOfBalancesheet { get; set; }
        public string NameOfTheCompany { get; set; }
        public Boolean IntPanVal { get; set; }
        public Boolean IntIndTypeVal { get; set; }
        public Boolean IntCINVal { get; set; }
        public Boolean IntGstVal { get; set; }
        public Boolean IntIRNVal { get; set; }
        public Boolean IntAccVal { get; set; }
        
    }
}