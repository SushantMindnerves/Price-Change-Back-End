using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class PriceChangeModel
    {
        public long RequestId { get; set; }
        public string TYPE { get; set; }
        public string PurchaseOrg { get; set; }
        public string PurchaseOrgCode { get; set; }
        public int CompanyCode { get; set; }
        public string CompName { get; set; }
        public string PlantCode { get; set; }
        public string Plant { get; set; }
        public string PlantName { get; set; }
        public int VendorCode { get; set; }
        public string VendorName { get; set; }
        public string MaterialCode { get; set; }
        public string MaterialName { get; set; }
        public string rbRequestFor { get; set; }




        public int VerticalID { get; set; }
        public string VerticalName { get; set; }
        public string FinalVerifierID { get; set; }
        public string FinalVerifierName { get; set; }
        public string FinalVerifierEmail { get; set; }




        public string CurrentUserId { get; set; }
        public string UserName { get; set; }
        public string CurrentUserEmailId { get; set; }
        public string Status { get; set; }
        public long PCDetailId { get; set; }
        public long PCMaterialID { get; set; }


        public long PCPriceHistoryId { get; set; }

        public long PCCostBreakupId { get; set; }
        public long CPRawMaterialCost { get; set; }
        public long NRPRawMaterialCost { get; set; }
        public long CPManufacturingCost { get; set; }
        public long NRPManufacturingCost { get; set; }
        public long CPLogisticsCost { get; set; }
        public long NRPLogisticsCost { get; set; }
        public long CPPackagingCost { get; set; }
        public long NRPPackagingCost { get; set; }
        public long CPOverhead { get; set; }
        public long NRPOverhead { get; set; }
        public long CPTotal { get; set; }
        public long NRPTotal { get; set; }

        public long PCAprrovalDetailsId { get; set; }
        public int ApproverId { get; set; }
        public string ApproverName { get; set; }
        public string ApproverEmail { get; set; }
        public string NextApproverEmail { get; set; }
        public string NextApproverName { get; set; }
        //new 
        public string Description { get; set; }
        public string UOM { get; set; }
        public string Currency { get; set; }
        public string CurBasicPrice { get; set; }
        public string CurQTY { get; set; }
        public string CurPaymentTerm { get; set; }
        public string CurFreightTerm { get; set; }
        public float ExchangeRate { get; set; }

        public int LYPurchasseQnty { get; set; }

        public List<ApprovalList> Approvals { get; set; }

        public long PCVerticalDocumentId { get; set; }
        public string AttchDocName { get; set; }
        public string AttchDocPathName { get; set; }

        public string Remarks { get; set; }

        public string TermName { get; set; }
        public string FreightTermCode { get; set; }
        public string FreightTermName { get; set; }
        public int ApproverLevel { get; set; }
        public long PCOtherPlantDeatilsID { get; set; }
        public List<PriceHistoryList> PriceHistoryList { get; set; }
        public List<PriceChangeList> PriceChangeList { get; set; }
        public List<ApprovalHistory_PriceChange> lstApprovalHistory_PriceChange { get; set; }
        public List<FileUploadList_PC> lstFileUploadDetails_PC { get; set; }
        public List<MaterialList> MaterialDetails { get; set; }
        public List<PriceChangeForOtherPlants> PriceChangeForOtherPlant { get; set; }

        public string PercentagePriceChangeReport { get; set; }
        public string ValidTo { get; set; }
        public string ValidFrom { get; set; }

        public string NewPrice { get; set; }
        public string NewPriceQuantity { get; set; }
        public string AlternatePlants { get; set; }
        public string Requestor { get; set; }
        public string FirstApproverName { get; set; }
        public string FirstApproverDate { get; set; }
        public string SecondApproverName { get; set; }
        public string SecondApproverDate { get; set; }
        public string ThirdApproverName { get; set; }
        public string ThirdApproverDate { get; set; }
        public string FourthApproverName { get; set; }
        public string FourthApproverDate { get; set; }
        public string DateDiff { get; set; }
        public string RequestStatus { get; set; }
        public string AnnualImpact { get; set; }
        public string RequestedOn { get; set; }
        public string PaymentTerm { get; set; }

        public string FrightTerm { get; set; }
        public string ExchangeRatePDF { get; set; }
        public string RemarkForOpenPO { get; set; }
        public string ReasonForPriceChange { get; set; }
        public string DocumentName { get; set; }
        public string LastYearPurQty { get; set; }
        public string PlannedPurQty { get; set; }
        public string BudgetSOB { get; set; }
        public string PlannedSOB { get; set; }
        public string Model { get; set; }
        public string COGS { get; set; }
        public string QtyPerTurbine { get; set; }
        public string COGSPercentage { get; set; }
        public decimal TotalAnnualImpactPrice { get; set; }
    }


    public class ApprovalList : ClsResponse
    {
        public int ApproverId { get; set; }


        public string ApproverName { get; set; }
        public string ApproverEmail { get; set; }
        public string ApproverDomainId { get; set; }
        public string ApproverLevel { get; set; }

        public string CreatedOn { get; set; }

        public string ApprvarStatus { get; set; }
        public string Remarks { get; set; }
    }

    public class MaterialList : ClsResponse
    {
        public long MaterialId { get; set; }
        public string PurchageOrgName { get; set; }
        public string PlantName { get; set; }
        public string VendorName { get; set; }


        public string MaterialName { get; set; }
        public string Description { get; set; }
        public string UOM { get; set; }
        public string Currency { get; set; }

        public string CurBasicPrice { get; set; }
        public string CurQTY { get; set; }
        public string CurPaymentTerm { get; set; }
        public string CurFreightTerm { get; set; }

        public double BPCurrent { get; set; }
        public double BPVendorRequested { get; set; }
        public double BPBuyerRecommended { get; set; }

        public int PQCurrent { get; set; }
        public int PQVendorRequested { get; set; }
        public int PQBuyerRecommended { get; set; }

        public string PTCurrent { get; set; }
        public string PTVendorRequested { get; set; }
        public string PTBuyerRecommended { get; set; }

        public string FTCurrent { get; set; }
        public string FTVendorRequested { get; set; }
        public string FTBuyerRecommended { get; set; }

        //public DateTime ValidFromStart { get; set; }
        //public DateTime ValidFromEnd { get; set; }
        //public DateTime ValidToStart { get; set; }
        //public DateTime ValidToEnd { get; set; }
        public string ValidFromStart { get; set; }
        public string ValidFromEnd { get; set; }
        public string ValidToStart { get; set; }
        public string ValidToEnd { get; set; }
        public float ChangeInPrice { get; set; }

        public string RBApplicable { get; set; }
        public string ApplicableForOpenPODesc { get; set; }



        public int BudgetSOB { get; set; }
        public int PlannedSOB { get; set; }
        public string Model { get; set; }
        public int QntyPerTurbine { get; set; }
        public int COGS { get; set; }
        public decimal COGSContribution { get; set; }

        //RightSide-panel
        public string ReasonPriceChange { get; set; }
        public int LYPurchasseQnty { get; set; }
        public float BPForMaterial { get; set; }
        public int PPQntyForFnYR { get; set; }
        public float ExchangeRate { get; set; }
        public float AMDueToRecommendedPrice { get; set; }

        public int COMMODITY { get; set; }
        public string Commodity_Currency { get; set; }
        public string Commodity_UOM { get; set; }
        public float CommodityOldPrice { get; set; }
        public float CommodityNewPrice { get; set; }
        public float PercentagePriceChange { get; set; }
        public string SelectedPOValues { get; set; }

        public List<PriceChangeForOtherPlants> PriceChangeForOtherPlant { get; set; }



    }
    public class PriceHistoryList : ClsResponse
    {
        public string PriceHistoryDescription { get; set; }
        public string PriceHistoryUOM { get; set; }
        public string PriceHistoryCurrency { get; set; }
        public string PriceHistoryCurBasicPrice { get; set; }
        public string PriceHistoryCurQTY { get; set; }
        public string PriceHistoryFromDate { get; set; }
        public string PriceHistoryTODate { get; set; }
    }
    public class PriceChangeList : ClsResponse
    {
        public string PlantOtherPlant { get; set; }
        public string PlantDescOtherPlant { get; set; }
        public string PurchaseORGOtherPlant { get; set; }
        public string CurrentPriceOtherPlant { get; set; }
        public string CurrencyOtherPlant { get; set; }
        public string PlantQuantity { get; set; }
    }
    public class ApprovalHistory_PriceChange : ClsResponse
    {
        public string Status { get; set; }
        public string EmpName { get; set; }
        public string Remarks { get; set; }
        public string DomainId { get; set; }

        public long ApprovalLevel { get; set; }
        public string CreatedOn { get; set; }
        public string RequestType { get; set; }
        public string Email { get; set; }
    }

    public class FileUploadList_PC : ClsResponse
    {
        public long FileId { get; set; }
        public long PC_Details_Id { get; set; }
        public string FileName { get; set; }
        public string Description { get; set; }
        public string KeyWord { get; set; }
        public string CreatedBy { get; set; }
        public string VerticalID { get; set; }
        public string VerifierID { get; set; }
    }

    public class PriceChangeForOtherPlants : ClsResponse
    {
        public string PCFOPPlant { get; set; }
        public string PCFOPPurchaseOrg { get; set; }
        public string PCFOPMaterial { get; set; }
        public string PlantQuantity { get; set; }

    }
}