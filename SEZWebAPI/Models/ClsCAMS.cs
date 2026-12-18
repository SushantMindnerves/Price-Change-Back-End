using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class ClsCAMS
    {
    }

    public class AttendanceModel
    {
        public string EmpCode { get; set; }
        public string EmpName { get; set; }
        public string EmpMobNo { get; set; }
        public string MgrCode { get; set; }
        public string MgrName { get; set; }
        public string MgrMobNo { get; set; }
        public string Date { get; set; }
        public string InTime { get; set; }
        public string OutTime { get; set; }
        public string MgrAction { get; set; }
    }
}