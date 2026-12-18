using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models.MBDModels
{
    public class MBD
    {
       public List<MBDModels> mbdPending { get; set; }
        public List<MBDModels> mbdComplated { get; set; }
    }


    public class MBDModels
    {
        public int mbd_ID { get; set; }
        public string stateName { get; set; }
        public string siteName { get; set; }
        public string funcationalLocation { get; set; }
        public string dateofBreakdown { get; set; }
        public string ComponentType { get; set; }
        public string restorationMethod { get; set; }
        public string mbdStatus { get; set; }
    }


    public class MBDUSERModels
    {
        public string mbduserID { get; set; }
        public string mbduserDomainId { get; set; }
        public string mbduserfullName { get; set; }
        public string mbduserEmailID { get; set; }
        public string mbduserRoleName { get; set; }
        public string mbduserStateName { get; set; }
        public Int32 mbduserIsActive { get; set; }
    }

    public class MBDMASTER
    {
        public List<MBDRoleModels> _rolelist { get; set; }
        public List<StateModels> _statelist { get; set; }
    }


    public class MBDRoleModels
    {
        public Int32 mbdroleID { get; set; }
        public string mbdRoleName { get; set; }
    }

}