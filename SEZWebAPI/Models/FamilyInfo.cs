using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class FamilyInfo
    {
        public long MemberId { get; set; }
        public string Relation { get; set; }
        public string MemberName { get; set; }
        public int? Age { get; set; }
        public string Gender { get; set; }
        public bool isSelected { get; set; }
        public bool IsApproved { get; set; }
        public string Remark { get; set; }
    }
}