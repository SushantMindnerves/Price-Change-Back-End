using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class ClsFuelReimbursementRate:ClsResponse
    {
        public int FuelReimbursementId { get; set; }
        public decimal FuelPrice { get; set; }
        public decimal FuelPriceUpTo { get; set; }
        public decimal FourWheelerRate { get; set; }
        public decimal TwoWheelerRate { get; set; }

    }
}