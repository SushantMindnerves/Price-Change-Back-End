using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class ErrorLog
    {
        public long? ErrorId { get; set; }
        public long ProcessId { get; set; }
        public long RequestId { get; set; }
        public string FuntName { get; set; }
        public string Message { get; set; }
        public string StackTrace { get; set; }
        public string OccureBy { get; set; }
        public bool IsResolve { get; set; }
    }
}