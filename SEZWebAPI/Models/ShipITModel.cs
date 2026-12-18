using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class ShipITModel : ClsResponse
    {
        public long ShipId { get; set; }
        public string RequestType { get; set; }
        //SupplierDetails
        public string SupplierCode { get; set; }
        public string SupplierName { get; set; }
        public string Phone { get; set; }
        public string EmailId { get; set; }
        public string FaxId { get; set; }
        public string SupplierAddress { get; set; }

        //DeliveryPlant
        public string DeliveryPlant { get; set; }
        public string DeliveryPlantAddress { get; set; }
        public string ModeOfShipment { get; set; }
        public DateTime CargoReadyDate { get; set; }
        public string ShipmentTerm { get; set; }
        public string GrossWeight { get; set; }
        public string GrossWeight1 { get; set; }
        public string Increaseincost { get; set; }
        public string RequestorRemark { get; set; }
        public string Status { get; set; }
        public long ApproverLevel { get; set; }
        public string NextApprover { get; set; }
        public string ApproverRole { get; set; }
        public string CurrentUser { get; set; }
        public long CurrEmpCode { get; set; }
        public string CurrEmpName { get; set; }
        public string CurrEmpEmail { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public List<MaterialDetailList> lstMaterialDetail { get; set; }
        public List<ApprovalDetailsList> lstApprovalDetails { get; set; }
        public List<FileUploadList_ShipIT> lstFileUploadDetails { get; set; }
        public List<ShipIT_ApprovalHistory> lstShipIt_ApprovalHistory { get; set; }
    }
    public class MaterialDetailList : ClsResponse
    {
        public long MaterialId { get; set; }
        public long ShipId { get; set; }
        public string PONo { get; set; }
        public string MaterialCode { get; set; }
        public string MaterialDesc { get; set; }
        public string POUnit { get; set; }
        public decimal POQTY { get; set; }
        public string LCNo { get; set; }
        public string LCDate { get; set; }
        public decimal Dimension { get; set; }
        public string NoOfPackages { get; set; }
        public decimal NatureOfGood { get; set; }
        public DateTime PODate { get; set; }
        public decimal Availability { get; set; }
    }
    public class ApprovalDetailsList : ClsResponse
    {
        public long ApprovalId { get; set; }
        public long ShipId { get; set; }
        public string ApproverLevel { get; set; }
        public string ApproverName { get; set; }
        public string DomainId { get; set; }
        public string ApproverEmail { get; set; }
    }
    public class FileUploadList_ShipIT : ClsResponse
    {
        public long FileId { get; set; }
        public long ShipId { get; set; }
        public string FileName { get; set; }
        public string Description { get; set; }
        public string KeyWord { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
    }
    public class ShipIT_ApprovalHistory : ClsResponse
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