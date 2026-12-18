using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class VendorBUDetailsModel : ClsResponse
    {       
        public string RequestCatergory { get; set; }
        public int Vertical { get; set; }
        public int SubVertical { get; set; }
        public string ActionBy { get; set; }
        public bool ReasonO { get; set; }
        public bool ReasonT { get; set; }
        public bool ReasonTh { get; set; }
        public bool ReasonF { get; set; }
        public bool ReasonFi { get; set; }
        public string VendorCode { get; set; }
        public string PanNo { get; set; }
        public string GSTN { get; set; }
        public string CompanyCode { get; set; }
        public string ReasonOne { get; set; }
        public string ReasonTwo { get; set; }
        public string ReasonThree { get; set; }
        public string ReasonFour { get; set; }
        public string ReasonFive { get; set; }
        public string Comments { get; set; }
        public int StatusId { get; set; }
        public string CurrentUser { get; set; }
        public string CurrentUserEmail { get; set; }
        public string VerticalName { get; set; }
        public string SubVerticalName { get; set; }
        public string CreatedBy { get; set; }        
        public List<VendorBUDetails> lstVendorBUDetails { get; set; }
        public List<VendorBUFiltDetails> lstVendorBUFiltDetails { get; set; }
        public List<VendorBUApprovers> lstVendorBUApproversDetails { get; set; }
        public List<VendorBUPurOrgCode> lstVendorBUPurOrgCodeDetails { get; set; }

    }
    public class VendorBUDetails
    {
        public bool IsSelected { get; set; }
        public string VendorCode { get; set; }
        public string VendorName { get; set; }
        public string CompanyCode { get; set; }
        public string State { get; set; }
        public string GSTN { get; set; }
        public string PAN { get; set; }
        public bool BlockForAll { get; set; }
        public bool BlockForPayment { get; set; }
        public bool BlockForAllO { get; set; }                       
        public bool BlockForPaymentO { get; set; }              
    }
    public class VendorBUFiltDetails
    {
        public string VendorCode { get; set; }
        public string CompanyCode { get; set; }
        public string BlockForAll { get; set; }
        public string VendorName { get; set; }
        public string State { get; set; }
        public string GSTN { get; set; }
        public string PAN { get; set; }
        public string BlockForPayment { get; set; }
    }
    public class VendorBUApprovers
    {
        public string Name { get; set; }
        public string Domain { get; set; }
        public string Email { get; set; }
    }
    public class VendorBUPurOrgCode
    {
        public string CompCode { get; set; }
        public string PurOrgCode { get; set; }
        public string VendorCode { get; set; }
    }

}