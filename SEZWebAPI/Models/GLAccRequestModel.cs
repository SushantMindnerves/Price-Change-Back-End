using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class GLAccRequestModel : ClsResponse
    {
        public long GLAccount_Id { get; set; }
        public string CompanyInformation { get; set; }
        public string GLAccountDesc { get; set; }
        public string GLAccountDescShort { get; set; }
        public string ReferenceGLAccount { get; set; }
        public string AccountGroup { get; set; }
        public string AccountType { get; set; }
        public string TaxCategory { get; set; }
        public string FinancialStatementVersion { get; set; }
        public string FinancialStatementVersionNode { get; set; }
        //ControlData
        public bool OnlyBalancesInLocalCurrency { get; set; }
        public bool PostingWOTaxAllowed { get; set; }
        public bool LineItemDisplay { get; set; }
        public bool OpenItemManagement { get; set; }
        public string RequestorRemark { get; set; }
        public string Status { get; set; }

        public string CurrentUser { get; set; }
        public long CurrEmpCode { get; set; }
        public string CurrEmpName { get; set; }
        public string CurrEmpEmail { get; set; }
        public string NextApproverEmail { get; set; }
        public string NextApproverName { get; set; }
        public string NextGroup { get; set; }
        public string RequestType { get; set; }

        public string RequestedBy { get; set; }
        public DateTime RequestedTime { get; set; }
        public List<GL_ApprovalHistory> lstGLAccountHistory { get; set; }
    }
    public class GL_ApprovalHistory : ClsResponse
    {
        public string Status { get; set; }
        public string EmpName { get; set; }
        public string Remarks { get; set; }
        public long ApprovalLevel { get; set; }
        public string CreatedOn { get; set; }
        public string RequestType { get; set; }
    }
}