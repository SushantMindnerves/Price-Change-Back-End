using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class ClsSearchResponse
    {
        public string fullNameValue { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string department { get; set; }
        public string domainId { get; set; }
        public string email { get; set; }
        public string employeeNumber { get; set; }
    }
}