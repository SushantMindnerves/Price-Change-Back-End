using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class Vertical
    {
        public long VerticalId { get; set; }
        public string VerticalName { get; set; }
    }

    public class Status
    {
        public int StatusId { get; set; }
        public string Name { get; set; }
    }

    public class VerticalMatrix : Vertical
    {
        public int SequenceNo { get; set; }
        public string ApprDesiganation { get; set; }
        public string ApproverId { get; set; }
        public string ApproverName { get; set; }
        public string ApproverEmail { get; set; }
        public string VerPurApprId { get; set; }
        public string VerPurAppr { get; set; }
        public string VerPurApprEmail { get; set; }
        public string QualityApprId { get; set; }
        public string QualityApprName { get; set; }
        public string QualityApprEmail { get; set; }
        public string MEApprId { get; set; }
        public string MEApprName { get; set; }
        public string MEApprEmail { get; set; }
        public string FinanceApprId { get; set; }
        public string FinanceApprName { get; set; }
        public string FinanceApprEmail { get; set; }
        public string CentralPurApprId { get; set; }
        public string CentralPurApprName { get; set; }
        public string CentralPurApprEmail { get; set; }
    }
}