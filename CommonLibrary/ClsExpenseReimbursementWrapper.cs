using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace CommonLibrary
{
    public class ClsExpenseReimbursementWrapper
    {
        public string processTemplateId { get; set; }
        public string processInstanceId { get; set; }
        public string EmpID { get; set; }
        public string ComCode { get; set; }
        public string HeaderText { get; set; }
        public string RefDoctext { get; set; }
        public string empItemTxt { get; set; }
        public string RequestTotal { get; set; }
        public List<ConvDetails> convTotal { get; set; }
        public List<TelDetails> telTotal { get; set; }
        public List<GLDetails> glDetails { get; set; }
    }

    public class ConvDetails
    {
        public string Glcode { get; set; }
        public string EmpID { get; set; }
        public string HeaderText { get; set; }
        public string ConvDesc { get; set; }
        public string ComCode { get; set; }
        public string ConvTotal { get; set; }
    }

    public class TelDetails
    {
        public string Glcode { get; set; }
        public string EmpID { get; set; }
        public string HeaderText { get; set; }
        public string TeleDesc { get; set; }
        public string ComCode { get; set; }
        public string TeleTotal { get; set; }
    }

    public class GLDetails
    {
        public string Glcode { get; set; }
        public string EmpID { get; set; }
        public string HeaderText { get; set; }
        public string ConvDesc { get; set; }
        public string ComCode { get; set; }
        public string ConvTotal { get; set; }
    }
}
