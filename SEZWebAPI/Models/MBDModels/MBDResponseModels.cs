using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models.MBDModels
{
    public class MBDResponseModels
    {
        public string statusCode { get; set; }
        public string responseMessage { get; set; }
        public string failureMessage { get; set; }
    }
}