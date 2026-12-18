using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class BankKeyModel : ClsResponse
    {
        public long BankKeyId { get; set; }
        public string CurrentUser { get; set; }
        public string Country { get; set; }
        public string State { get; set; }
        public string BankKey { get; set; }
        public string BankName { get; set; }
        public string Branch { get; set; }
        public string LocalAddress { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string SwiftCode { get; set; }
        public string Comments { get; set; }
        public string CurrEmpCode { get; set; }
        public string CurrEmpName { get; set; }
        public string CurrEmpEmail { get; set; }
    }
}