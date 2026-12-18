using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
        public class AddMaterialModel
        {
            // Identifiers
            public int? Id { get; set; }
            public string RequestId { get; set; }

            // Names
            public string purchaseOrgName { get; set; }
            public string plantName { get; set; }
            public string vendorDisplay { get; set; }
            public string MaterialName { get; set; }

            // Excel Data
            public string MaterialCode { get; set; }
            public DateTime? ValidFrom { get; set; }
            public string ApplicableForOpenPO { get; set; }
            public string BudgetSOB { get; set; }
            public decimal? PlannedSOB { get; set; }
            public string Model { get; set; }
            public decimal? QntyPerTurbine { get; set; }
            public string COGS { get; set; }
            public string ReasonPriceChange { get; set; }
            public decimal? PlannedPurchaseQuantity { get; set; }
            public decimal? VedorRequested { get; set; }
            public decimal? BPVendorRequested { get; set; }
            public decimal? BPBuyerRecommended { get; set; }
            public string BuyerRecomnded { get; set; }

            public string paymentTerms { get; set; }

            public string FreightTerm { get; set; }

        // SAP Data
            public string Description { get; set; }
            public string UOM { get; set; }
            public string Currency { get; set; }
            public string BPCurrent { get; set; }
            public string PQCurrent { get; set; }
            public string PTCurrent { get; set; }
            public string FTCurrent { get; set; }
            public float ExchangeRate { get; set; }
            public decimal? LYPurchasseQnty { get; set; }
            public decimal? BPForMaterial { get; set; }

            // Defaults
            public int PQVendorRequested { get; set; }
            public int PQBuyerRecommended { get; set; }
            public string PTVendorRequested { get; set; }
            public string PTBuyerRecommended { get; set; }
            public string FTVendorRequested { get; set; }
            public string FTBuyerRecommended { get; set; }
            public DateTime? ValidToStart { get; set; }
            public DateTime? ValidToEnd { get; set; }
            public decimal? ChangeInPrice { get; set; }
            public bool? RBApplicable { get; set; }

            // Calculated
            public decimal? AMDueToRecommendedPrice { get; set; }

            // Commodity
            public string COMMODITY { get; set; }
            public string Commodity_Currency { get; set; }
            public string Commodity_UOM { get; set; }
            public decimal? CommodityOldPrice { get; set; }
            public decimal? CommodityNewPrice { get; set; }
            public decimal? PercentagePriceChange { get; set; }
            public string SelectedPOValues { get; set; }

            // Audit
            public DateTime CreatedOn { get; set; }
            public string CreatedBy { get; set; }

        public AddPriceHistoryModel[] AddPriceHistoryModels { get; set; }
        public AddPriceChangeModel[] AddPriceChangeModels { get; set; }


    }

    public class AddPriceHistoryModel
    {

        public string PriceHistoryCurBasicPrice { get; set; }
        public string PriceHistoryCurQTY { get; set; }
        public string PriceHistoryUOM { get; set; }
        public string PriceHistoryFromDate { get; set; }
        public string PriceHistoryTODate { get; set; }


    }


    public class AddPriceChangeModel
    {
        public string PlantOtherPlant { get; set; }
        public string PlantDescOtherPlant { get; set; }
        public string PurchaseORGOtherPlant { get; set; }
        public string CurrentPriceOtherPlant { get; set; }
        public string CurrencyOtherPlant { get; set; }
        public string PlantQuantity { get; set; }
    }

    public class MaterialBasicModel
    {
        public int Id { get; set; }

        public string PurchaseOrgcode { get; set; }

        public string PlantName { get; set; }

        public string VendorName { get; set; }

        public string MaterialName { get; set; }

        public string MaterialCode { get; set; }
    }




}