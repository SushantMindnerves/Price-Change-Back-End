using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace CommonLibrary
{
    public class ClsVendorCreationWrapper
    {
        public string reconAccount { get; set; }
        public string minorityIndicatorsID { get; set; }
        public string bankEmailId { get; set; }
        public string serviceTaxNo { get; set; }
        public string address1 { get; set; }
        public string address2 { get; set; }
        public string city { get; set; }
        public string bankNo { get; set; }
        public string emailId { get; set; }
        public string postalCode { get; set; }
        public string bankKeyReq { get; set; }
        public string swiftCode { get; set; }
        public string MSMEDRegNo { get; set; }
        public string purchaseORG { get; set; }
        public string telephoneNo { get; set; }
        public string vendorAccGroup { get; set; }
        public string bankAccNumber { get; set; }
        public string requestorEmailId { get; set; }
        public string accountNo { get; set; }
        public string paymentKey { get; set; }
        public string cstNo { get; set; }
        public string divisionNo { get; set; }
        public string vendorSchema { get; set; }
        public string accHolderName { get; set; }
        public string paymentTermsNo { get; set; }
        public string PANNo { get; set; }
        public string faxNo { get; set; }
        public string language { get; set; }
        public string GSTNo { get; set; }
        public string region { get; set; }
        public string minorityIndicators { get; set; }
        public string countryKey { get; set; }
        public string GSTVenClasi { get; set; }
        public string currency { get; set; }
        public string exciseRegNo { get; set; }
        public string title { get; set; }
        public string rangeNo { get; set; }
        public string district { get; set; }
        public string eccNo { get; set; }
        public string shortBankKey { get; set; }
        public string PIID { get; set; }
        public string vatNo { get; set; }
        public string companyCode { get; set; }
        public string bankCountryKey { get; set; }
        public string bankKey { get; set; }
        public string processname { get; set; }
        public string trainStation { get; set; }
        public string address4 { get; set; }
        public string searchTerm { get; set; }
        public string name1 { get; set; }
        public string name2 { get; set; }
        public string mobileNo { get; set; }

        public string ECCN { get; set; }//Company CIN No. 
        public string LTEXT { get; set; }//IRN applicable 
        public string MINORITY_INDIC { get; set; }//Minority Indicators
        public string J_1KFTIND { get; set; }//Industry Type

        public void CheckNAValues()
        {
            var props = this.GetType().GetProperties();
            foreach (var property in props)
            {
                if (property.PropertyType == typeof(string))
                {
                    var value = property.GetValue(this) != null ? property.GetValue(this).ToString() : string.Empty;
                    if (value.Equals("NA", StringComparison.InvariantCultureIgnoreCase))
                        property.SetValue(this, string.Empty);
                }
            }
        }

        public void checkBankKeyRequired()
        {
            if (bankKeyReq.Equals("NO", StringComparison.InvariantCultureIgnoreCase))
            {
                if (string.IsNullOrEmpty(bankCountryKey))
                    bankCountryKey = "IN";

                if (string.IsNullOrEmpty(bankKey))
                    bankKey = "0000000";
            }
        }

        public bool isBankKeyRequired()
        {
            return !bankKeyReq.Equals("NO", StringComparison.InvariantCultureIgnoreCase);
        }
    }
}
