using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class GLAccountDetailsModel
    {
         public String GLAccountNo { get; set; }
        public String ChartsOfAccount_GLDetails { get; set; }
        public String FieldStatusGroup { get; set; }
        public String ComapnyCode { get; set; }
        public String AccountGroup_GLDetails { get; set; }
        public String ShortText { get; set; }
        public String LongText { get; set; }
        public String PlStatusAccType { get; set; }
        public String TaxCategory_GLDetails { get; set; }
        public String TradingPartner { get; set; }
        public String AccountType_GLDetails { get; set; }
        public String TolleranceGroup { get; set; }
        public String SortKey { get; set; }
        public String AlternativeAccountNo { get; set; }
        public String HouseBank { get; set; }
        public String AccountId { get; set; }
        public String AuthorisationGroup { get; set; }
        public String PlanningLevel { get; set; }
        public String PostAutomaticallyOnly { get; set; }
        public String ReconcilationAccReadyforIP { get; set; }
        public String SupplementAutoPosting { get; set; }
        public String PostWOTaxAllowed { get; set; }
        public String AccManagedinExtSystem { get; set; }
        public String OpenItemMgnt { get; set; }
        public String LineItemDisplay { get; set; }
        public String ReleventToCashFlow { get; set; }
        public String ReconcilationAccforAccType { get; set; }
        public String Currency { get; set; }
        public String OnlyBalancesinLocalCrncy { get; set; }
        public String FunctionalArea { get; set; }
        public String GroupAccountNo { get; set; }
    }
}