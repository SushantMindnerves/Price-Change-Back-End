using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class ClsResponse
    {
        public string IsSuccess { get; set; }
        public string sMessage { get; set; }
        public long RequestId { get; set; }
        public bool? Is_DMS { get; set; } = false;
        public dynamic sData { get; set; }

    }

    public class ClsAPIResponse
    {
        public dynamic StatusCode { get; set; }
        public string sMessage { get; set; }             
        public dynamic sData { get; set; }

    }

    public class SapPostingResponse
    {
        public bool IsSuccess { get; set; }
        public string StatusCode { get; set; }
        public string sMessage { get; set; }

    }
}