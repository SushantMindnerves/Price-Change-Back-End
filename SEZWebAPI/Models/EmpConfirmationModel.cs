using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class EmpConfirmationModel: ClsResponse
    {
        public long EmpConfId { get; set; }
      
        public string EMPNAME { get; set; }
        public string EMAILID { get; set; }
        public string DESIGNATION { get; set; }
        public string EMPLOYEENUMBER { get; set; }
        public string EMPLOCATION { get; set; }
        public string DEPARTMENT { get; set; }
        public string GRADE { get; set; }
        public string COMPANYNAME { get; set; }
        public DateTime? DATEOFJOINING { get; set; }
        public string DATEOFJOININGRpt { get; set; }
        public string EMPSTATUS { get; set; }
        public string EMPGRADE { get; set; }
        public long? REPORTINGMANAGER { get; set; }
        public string REPORTINGMANAGERNAME { get; set; }
        public string REPORTINGMANAGEREMAILID { get; set; }
        public DateTime? DueDate { get; set; }
        public string  DueDateRpt { get; set; }
        public DateTime? ExtendDate { get; set; }
        public decimal GrossSal { get; set; }
        public string BUHRNAME { get; set; }
        public string BUHR { get; set; }
        public string BUHREMAILID { get; set; }

        public string TotalAverageMarks { get; set; }
         public string AdditionalComments { get; set; }
        public string MarksInGrade { get; set; }
        public string BUHRCode { get; set; }
        public string RecoType { get; set; }
        public string RecoExtension { get; set; }
        public string Status { get; set; }
        public string EmpStatus { get; set; }
        public string ApproverLevel { get; set; }
        public string Remarks { get; set; }
        public string EmpGroup { get; set; }
        public string EmpSubGroup { get; set; }
        public bool IsAccept { get; set; }

        public string CurrentUser { get; set; }
        public string CurrEmpName { get; set; }
        public string CurrEmpEmail { get; set; }
        public string CurrEmpCode { get; set; }
        public string BUHRSignFileName { get; set; }

        public string CommonPDF { get; set; }
        public string OtherPDF { get; set; }

        public List<ApprovalHistory_Ec> lstApprovalHistory { get; set; }
        public List<EvaluationCriteria> lstEvaluationCriteria { get; set; }
    }
    public class ApprovalHistory_Ec : ClsResponse
    {
        public string Status { get; set; }
        public string EmpName { get; set; }
        public string Remarks { get; set; }
        public long ApprovalLevel { get; set; }
        public string CreatedOn { get; set; }
        public string RequestType { get; set; }
        public string Email { get; set; }
    }

    public class EvaluationCriteria:ClsResponse
    {
        public long index { get; set; }
        public string Criterion { get; set; }
        public long Marks { get; set; }
        public string Marks_Desc { get; set; }
    }
}