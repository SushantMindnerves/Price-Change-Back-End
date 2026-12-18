using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models.MBDModels
{
    public class StateModels
    {
        public string stateCode { get; set; }
        public string stateName { get; set; }
    }

    public class AreaModels
    {
        public string stateCode { get; set; }
        public string areaCode { get; set; }
        public string areaName { get; set; }
    }

    public class SiteModels
    {
        public string areaCode { get; set; }
        public string siteCode { get; set; }
        public string siteName { get; set; }
    }

    public class FunctionalLocationModels
    {
        public string siteCode { get; set; }
        public string functionalLocation { get; set; }
    }

    public class FunctionalLocationInfoModels
    {
        public string wtgModel { get; set; }
        public string wtgMake { get; set; }
        public string wtgCapacity { get; set; }
        public string wtgCustomerName { get; set; }
        public string wtgTypeofTower { get; set; }
        public string wtgDOC { get; set; }
    }

    public class MBDDeclarationModels
    {
        public int mbd_ID { get; set; }
        public string stateName { get; set; }
        public string stateCode { get; set; }
        public string areaName { get; set; }
        public string areaCode { get; set; }
        public string siteName { get; set; }
        public string siteCode { get; set; }
        public string functionalLocation { get; set; }
        public string wtgModel { get; set; }
        public string wtgMake { get; set; }
        public string wtgCapacity { get; set; }
        public string wtgCustomerName { get; set; }
        public string wtgTypeofTower { get; set; }
        public string wtgDOC { get; set; }
        public string dateofbreakdown { get; set; }
        public string ComponentType { get; set; }
        public string ComponentFail { get; set; }
        public string ClassificationType { get; set; }
        public string failureReason { get; set; }
        public string RestorationType { get; set; }
        public string planneddateofrestart { get; set; }
        public string actualdateofrestart { get; set; }
        public string confirmationType { get; set; }
        public string Major_A_Confirmation_Date { get; set; }
        public string mbdRemark { get; set; }
        public string HOENGComment { get; set; }
        public string SMBDHComment { get; set; }
        public string buttonType { get; set; }
        public string createdBy { get; set; }
        public string MBDSTATUS { get; set; }
        public string MBDESTIMETSTATUS { get; set; }
        public string mailType { get; set; }

        //MBD Estimet Start
        public string CustomerContractvalidDate { get; set; }
        public double Amountoutstanding { get; set; }
        public string DateofIncident { get; set; }
        public string WarrantyType { get; set; }
        public string DateofRestoration { get; set; }
        public string IsComponentReplaced { get; set; }
        public string StructureMovement { get; set; }
        public string Timeofstructurereachingsite { get; set; }
        public string Reasonofreplacement { get; set; }
        public string IscomponentAvailable { get; set; }
        public string NoofdaysreachingComponent { get; set; }
        public string DatecomponentReach { get; set; }
        public string issueofROWapproachRoad { get; set; }
        public string recoverablefromInsurance { get; set; }
        public double CostofComponent { get; set; }
        public double CostofcraneCraneless { get; set; }
        public string VendorCode { get; set; }
        public string VendorName { get; set; }
        public double Costoflabour { get; set; }
        public double AnyotherCost { get; set; }
        public double TotalCost { get; set; }
        public string insuranceType { get; set; }

        //MBD Estimet End

        public string MBDPONO { get; set; }

        public List<CraneRequisition> CraneRequisition { get; set; }
        public List<MBDApprovalModel> MBDApproval { get; set; }
        public List<MBDCraneOfferModel> MBDCraneOffer { get; set; }
        public List<MBDAttachedfileModel> MBDAttachedfile { get; set; }
        public List<MasterialListModel> MaterialList { get; set; }
        public List<MBDApprovalModel> MBDEstimateApproval { get; set; }
        public List<AnnexureModel> AnnexureFirstList { get; set; }
        public List<AnnexureModel> AnnexureSecondList { get; set; }
        public List<AnnexureRemoveModel> AnnexureRemoveList { get; set; }
    }

    public class AnnexureModel
    {
        public int AID { get; set; }
        public int AnnexureID { get; set; }
        public string ItemDescription { get; set; }
        public double AQty { get; set; }
        public double ARate { get; set; }
        public double AAmount { get; set; }
        public string AFRemark { get; set; }
        public string AType { get; set; }
        public string AVendorCode { get; set; }
        public string AVendorName { get; set; }

    }

    public class AnnexureRemoveModel
    {
        public int AnnexureID { get; set; }
    }



    public class MasterialListModel
    {
        public int MBD_Material_ID { get; set; }
        public int MID { get; set; }
        public int MBD_ID { get; set; }
        public string MaterialCode { get; set; }
        public string MaterialDesc { get; set; }
        public string UOM { get; set; }
        public string MNewRepaired { get; set; }
        public double MQty { get; set; }
        public double MCost { get; set; }
        public double MTotalCost { get; set; }
    }


    public class MBDAttachedfileModel
    {
        public int attachedRowid { get; set; }
        public string FileName { get; set; }
        public int MBDID { get; set; }
        public int mbdattachedFileID { get; set; }
        public string MBD_ATTACHED_FOLDER_NAME { get; set; }
    }

    public class MBDFileRespnse
    {
     public string FileName { get; set; }
    public string MBD_ATTACHED_FOLDER_NAME { get; set; }
}

    public class CraneRequisition
    {
        public string CRID { get; set; }
        public string Crane { get; set; }
        public string CraneType { get; set; }
        public string CraneCapacity { get; set; }
        public string Maxweight { get; set; }
        public string MaxHeight { get; set; }
        public string BoomLength { get; set; }
        public string RequiredDay { get; set; }
        public string MaxRadius { get; set; }
        public string JobDetails { get; set; }
        public string CraneRemark { get; set; }
    }

    public class MBDApprovalModel
    {
        public int mbd_ID { get; set; }
        public string insuranceType { get; set; }
        public string approvalDomainID { get; set; }
        public string approvalName { get; set; }
        public string approvalStatus { get; set; }
        public string approvalDate { get; set; }
        public string approvalComment { get; set; }
        public string ApprovalActionTaken { get; set; }
        public string MBDSTATUS { get; set; }
        public string MBDESTIMETSTATUS { get; set; }
        public string mailType { get; set; }

        // Start for MBD Estimate
        public string CustomerContractvalidDate { get; set; }
        public double Amountoutstanding { get; set; }
        public string DateofIncident { get; set; }
        public string WarrantyType { get; set; }
        public string DateofRestoration { get; set; }
        public string IsComponentReplaced { get; set; }
        public string StructureMovement { get; set; }
        public string Timeofstructurereachingsite { get; set; }
        public string Reasonofreplacement { get; set; }
        public string IscomponentAvailable { get; set; }
        public string NoofdaysreachingComponent { get; set; }
        public string DatecomponentReach { get; set; }
        public string issueofROWapproachRoad { get; set; }
        public string recoverablefromInsurance { get; set; }
        // End


        public double CostofComponent { get; set; }
        public double CostofcraneCraneless { get; set; }
        public string VendorCode { get; set; }
        public double Costoflabour { get; set; }
        public double AnyotherCost { get; set; }
        public double TotalCost { get; set; }

        public List<MasterialListModel> MaterialList { get; set; }

        public List<AnnexureModel> AnnexureFirstList { get; set; }
        public List<AnnexureModel> AnnexureSecondList { get; set; }
        public List<AnnexureRemoveModel> AnnexureRemoveList { get; set; }

    }



    public class MBDCraneOfferModel
    {
        public int CROID { get; set; }
        public string CraneOffer_ID { get; set; }
        public string PONO { get; set; }
        public string Equipment { get; set; }
        public string VendorName { get; set; }
        public string craneofferCapacity { get; set; }
        public string CraneSpecifications { get; set; }
        public string MobilizationScope { get; set; }
        public string MobilizationRate { get; set; }
        public string OfferType { get; set; }
        public string noofdaysavailable { get; set; }
        public string craneavailabledate { get; set; }
        public string PaymentTerms { get; set; }
        public string contactperson { get; set; }
        public string CraneofferRemark { get; set; }  
        public string CommentsSSCM { get; set; }
    }

    public class MaterialCodeModel
    {
        public string label { get; set; }
        public string val { get; set; }
    }

    public class MaterialModel
    {
        public string materialCode { get; set; }
        public string materialName { get; set; }
        public string materialUOM { get; set; }
        public double materialCost { get; set; }
    }

}