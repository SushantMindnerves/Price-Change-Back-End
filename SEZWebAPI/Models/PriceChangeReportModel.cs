using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class PriceChangeReportModel
    {
        public long RequestId { get; set; }
        public string TYPE { get; set; }
        public string RequestType { get; set; }
        public string Plant { get; set; }
        public string Requestor { get; set; }
        public string Status { get; set; }
        public string Approver { get; set; }
        public string To { get; set; }
        public string From { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    
    }
}