using SEZWebAPI.DAL;
using SEZWebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace SEZWebAPI.Controllers
{
    [RoutePrefix("api/CAMS")]
    public class CAMSController : ApiController
    {
        public CAMSDAL camsobj = null;
        public CAMSController()
        {
            camsobj = new CAMSDAL();
        }

        [Route("GetAttendance/{MobileNo}")]
        [HttpGet]
        public IHttpActionResult GetAttendance(string MobileNo)
        {
            return Ok(camsobj.GetAttendance(MobileNo));
        }

        [Route("AttendanceApproval")]
        [HttpPost]
        public IHttpActionResult InsertAttendanceApproval(AttendanceModel _attendanceModel)
        {
            return Ok(camsobj.InsertAttendanceApproval(_attendanceModel));
        }

    }
}
