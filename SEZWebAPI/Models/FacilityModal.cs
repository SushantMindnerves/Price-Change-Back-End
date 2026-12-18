using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class FacilityModal:ClsResponse
    {
        public long Id { get; set; }
        public bool IsSelf { get; set; }
        public string SelfContact { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string EmpCode { get; set; }
        public string EmailId { get; set; }
        public string BehalfContact { get; set; }
        public string Department { get; set; }
        public string Grade { get; set; }
        public string Designation { get; set; }
        public string Company { get; set; }
        public string BehalfManger { get; set; }
        public string BehalfMangerEmail { get; set; }
        public string Location { get; set; }
        public string BasicFacility { get; set; }
        public string FtpInfo { get; set; }
        public string OptionalFacility { get; set; }
        public string StdDialing { get; set; }
        public string IsdDialing { get; set; }
        public string Lync { get; set; }
        public string PstnAudioConference { get; set; }
        public string SharepointAccess { get; set; }
        public string Vpn { get; set; }
        public string InternetAccessChange { get; set; }
        public string ActionBy { get; set; }
        public string CurrentUser { get; set; }
        public string CurrentUserEmail { get; set; }
        public string Comments { get; set; }
        public bool? IsPermanent { get; set; }
        public DateTime? EndDate { get; set; }
        public List<ApproverInfo> approvals { get; set; }
    }

    public class ApproverInfo
    {
        public string ApproverId { get; set; }
        public string ApproverName { get; set; }
        public string ApproverEmail { get; set; }
        public string Grade { get; set; }
    }
}