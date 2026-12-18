using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class SRMontly
    {
        public int EMPLOYEE { get; set; }
        public string REIMBURSE_TYP { get; set; }
        public int REIM_MONTH { get; set; }
        public int FY_YEAR { get; set; }
        public string ELIGIBLE { get; set; }
        public string DEC_AMT { get; set; }
        public string CUMULATIVE_DECLARED { get; set; }
        public string BILLS_AMOUNT_TILL_DATE { get; set; }
        public string BILLS_FOR_THIS_MONTH { get; set; }
        public string REIM_CLAIMED_TILL_DATE { get; set; }
        public string REIM_CLAIMED_CURR_MONTH { get; set; }
        public string BAL_DEC_TILL_PRE { get; set; }
        public string EXCESS_BILLS_AMT_TILL_PRE { get; set; }
    }

    public class SalaryInfo {
        public List<SRMontly> MontlyRemInfo { get; set; }
        public List<FamilyInfo> FamilyMember { get; set; }
        public DateTime LTAFromDate { get; set; }
        public DateTime LTAToDate { get; set; }
        public int LTAApplyCount { get; set; }
        public int CurrentFYCount { get; set; }
    }
}