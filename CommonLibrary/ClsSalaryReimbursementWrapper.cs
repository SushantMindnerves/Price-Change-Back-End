using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace CommonLibrary
{
    public class ClsSalaryReimbursementWrapper
    {
        public string EmpID { get; set; }
        public string BILL_4MONTH { get; set; }
        public string VENDOR_NM { get; set; }
        public string REIMBURSE_TYP { get; set; }
        public string REFERENCE_ID { get; set; }
        public string BILL_NO { get; set; }
        public string BILL_DATE { get; set; }
        public string DEC_AMT { get; set; }
        public string REJEC_BILL_AMT { get; set; }
        public string REJEC_DET { get; set; }
        public string SUB_DATE { get; set; }
        public string SYS_TM { get; set; }

        public string FIELD1 { get; set; }
        public string FIELD2 { get; set; }
        public string JOURNEY_END_DATE { get; set; }
        public string JOURNEY_START_DATE { get; set; }
        public string AMOUNT { get; set; }
        public string DESTINATION { get; set; }
        public string TRIP_EXEM_COUNT { get; set; }
        public string SELF_TRAVELLED { get; set; }
        public string MODE_OF_TRAVEL { get; set; }

        public bool IsLtaReimbursementType()
        {
            return REIMBURSE_TYP == "L";
        }
    }




  
}
