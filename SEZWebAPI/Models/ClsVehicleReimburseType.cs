using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class ClsVehicleReimburseType: ClsResponse
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string SubType { get; set; }
        public string Glcode { get; set; }
    }
}