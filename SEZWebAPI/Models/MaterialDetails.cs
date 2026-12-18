using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class MaterialDetails
    {
        public long MaterialId { get; set; }
        public string MaterialCode { get; set; }
        public string MaterialDesc { get; set; }
        public string PlantCode { get; set; }
        public string UOM { get; set; }
        public decimal MaterialPrice { get; set; }
        public string GLCode { get; set; }

        //ShipIT
        public decimal POQTY { get; set; }
        public string POUnit { get; set; }
        public string PODate { get; set; }
    }
}