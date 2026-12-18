using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class EmployeeInfo
    {
        public long EMPLOYEENUMBER { get; set; }
        public string EMPNAME { get; set; }
        public string DOMAINID { get; set; }
        public string EMAILID { get; set; }
        public string MOBILENO { get; set; }
        public string GENDER { get; set; }
        public DateTime? DATEOFBIRTH { get; set; }
        public int Age { get; set; }
        public long COMPANYCODE { get; set; }
        public string COMPANYNAME { get; set; }
        public string COSTCENTER { get; set; }
        public string DEPARTMENT { get; set; }
        public long? REPORTINGMANAGER { get; set; }
        public string GRADE { get; set; }
        public string DESIGNATION { get; set; }
        public string EMPLOCATION { get; set; }
        public string COUNTRYNAME { get; set; }
        public string COUNTRYCODE { get; set; }
        public decimal? BasicSal { get; set; }
        public string LocationType { get; set; }
        public string REPORTINGMANAGERNAME { get; set; }
        public string REPORTINGMANAGERDOMAINID { get; set; }
        public string REPORTINGMANAGEREMAILID { get; set; }
        public DateTime? DATEOFJOINING { get; set; }
        public DateTime? DueDate { get; set; }

        public DateTime? DATEOFJOINING1 { get; set; }
        public DateTime? DueDate1 { get; set; }
        public decimal? GrossSal { get; set; }
        public string BUHR { get; set; }
        public string BUHRNAME { get; set; }
        public string BUHREMAILID { get; set; }
        public string EMPSTATUS { get; set; }
        public string PersArea { get; set; }
        public string PersubArea { get; set; }
        public string BU { get; set; }
        public string VERT { get; set; }
        public string SVRT { get; set; }
    }

    public class SAPEmployeeInfo
    {
        public Int32 EMPLOYEENUMBER { get; set; }
        public string FIRSTNAME { get; set; }
        public string LASTNAME { get; set; }
        public string ENAME { get; set; }
        public int POSITION { get; set; }
        public string NAMEOFPOSITION { get; set; }
        public int ORGUNIT { get; set; }
        public string NAMEOFORGUNIT { get; set; }
        public string EMAILID { get; set; }
        public string COMPANYCODE { get; set; }
        public string NAMEOFCOMPANYCODE { get; set; }
        public string PERSSUBAREA { get; set; }
        public string NAMEOFPERSSUBAREA { get; set; }
        public string CONTACT { get; set; }
        public string COSTCENTER { get; set; }
        public string NAMEOFCOSTCENTER { get; set; }
        public string BUSINESSUNIT { get; set; }
        public string VERTICAL { get; set; }
        public string FUNCTION { get; set; }
        public string DEPARTMENT { get; set; }
        public string SUPERVISORFIRSTNAME { get; set; }
        public string SUPERVISORLASTTNAME { get; set; }
        public string SUPERVISOREMAILID { get; set; }
        public string GRADE { get; set; }
        public string GRADETEXT { get; set; }
        public string COSTMAILID { get; set; }
        public int COSTRESPONSNO { get; set; }
        public string COSTRESPONSNAME { get; set; }
        public string DESIGNATION { get; set; }
        public string WA_USRID_LONG { get; set; }
        public string WA_SACHN { get; set; }
        public string WA_SOBID { get; set; }
        public string SHORT_TEXT { get; set; }
        public string OBJECT_TEXT { get; set; }
        public string WA_SOBID1 { get; set; }
        public string SHORT_TEXT1 { get; set; }
        public string OBJECT_TEXT1 { get; set; }
        public string ICNUM { get; set; }
        public string WA_PERSG { get; set; }
        public string WA_PERSK { get; set; }
        public string WA_NOTICE1 { get; set; }
        public string SUPERVISORFIRSTNAME1 { get; set; }
        public string SUPERVISORLASTTNAME1 { get; set; }
        public string SUPERVISOREMAILID1 { get; set; }
        public string DEP_HD { get; set; }
        public string DEP_HD_MAIL { get; set; }
        public string WA_CTEDT { get; set; }
        public string WA_ABKRS { get; set; }
        public string WA_SOBID2 { get; set; }
        public string SHORT_TEXT2 { get; set; }
        public string OBJECT_TEXT2 { get; set; }
        public string WA_SOBID3 { get; set; }
        public string SHORT_TEXT3 { get; set; }
        public string OBJECT_TEXT3 { get; set; }
        public string WA_SOBID4 { get; set; }
        public string SHORT_TEXT4 { get; set; }
        public string OBJECT_TEXT4 { get; set; }
        public string WA_SOBID5 { get; set; }
        public string SHORT_TEXT5 { get; set; }
        public string OBJECT_TEXT5 { get; set; }
        public string WA_SOBID6 { get; set; }
        public string SHORT_TEXT6 { get; set; }
        public string OBJECT_TEXT6 { get; set; }
        public string WA_SOBID7 { get; set; }
        public string SHORT_TEXT7 { get; set; }
        public string OBJECT_TEXT7 { get; set; }
        public string ATEXT { get; set; }
        public string NAME1 { get; set; }
        public string SUPERVISORENUMBER { get; set; }
        public string SUPERVISORENUMBER1 { get; set; }
        public string PERS_AREA { get; set; }
        public string PERS_AREA_TXT { get; set; }
        public string ZBU_KEY { get; set; }
        public string ZVERT_KEY { get; set; }
        public string ZSVRT_KEY { get; set; }
        public int DEP_POS { get; set; }
        public int DEP_EMP { get; set; }
        public string DEP_NAME { get; set; }
        public string DEP_EMAIL { get; set; }
        public string ZLEVEL { get; set; }
        public string WA_SOBID8 { get; set; }
        public string SHORT_TEXT8 { get; set; }
        public string OBJECT_TEXT8 { get; set; }
    }
}