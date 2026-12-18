using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using SEZWebAPI.DAL;
using System.Data;
using SavvSAPConnector;
using System.Configuration;
using SEZWebAPI.Models;
using System.Net.Http;
using System.Net;
using System.IO;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using System.Security.Policy;
using System.Web.Helpers;

namespace SEZWebAPI.Controllers
{
    public class PriceChangeController : ApiController
    {
        string connection = System.Configuration.ConfigurationManager.ConnectionStrings["SAPHrConn"].ConnectionString;
        PriceChangeDAL Objconn = null;

        public PriceChangeController()
        {
            this.Objconn = new PriceChangeDAL();
        }

        [ActionName("PurchaseOrg")]
        public IHttpActionResult GetPurchaseOrg()
        {
            add(1);
            // add(1,"1");
            return Ok(Objconn.GetPurchaseOrganisation(0, ""));
        }

        [ActionName("ComapnyName")]
        public IHttpActionResult GetComanyName(string PurchaseGCode)
        {
            List<PriceChangeModel> lstPriceChange = new List<PriceChangeModel>();
            //CompanyDetails_PurOrg ObjCmpnyDetails_PurOrg = new CompanyDetails_PurOrg(connection, ConfigurationManager.AppSettings["SAPServer"].ToString(), PurchaseGCode);
            //DataSet dsCompanyDetails = ObjCmpnyDetails_PurOrg.GetComanyName();
            //List<VendorListPC> lstVendorDetails = new List<VendorListPC>();
            try
            {
                string BaseURL = Convert.ToString(ConfigurationManager.AppSettings["SAPAPIBaseUrl"]);
                string username = Convert.ToString(ConfigurationManager.AppSettings["SAP_Username"]);

                string password = Convert.ToString(ConfigurationManager.AppSettings["SAP_Password"]);

                string API = BaseURL + "/Pinfo/GetCompCode";// Encode "username:password" in Base64 for Basic Authentication
                string authString = Convert.ToBase64String(Encoding.ASCII.GetBytes(username + ":" + password));
                // Create JSON body with Request parameter need to pass the API            
                var requestBody = new
                {
                    EKORG = PurchaseGCode
                };

                //Serialize request data into JSON body
                string jsonPayload = JsonConvert.SerializeObject(requestBody);
                // Ensure TLS 1.2 is used (C# 5 may not default to this)
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

                using (WebClient wc = new WebClient())
                {
                    // Set Headers
                    wc.Headers[HttpRequestHeader.ContentType] = "application/json";
                    wc.Headers[HttpRequestHeader.Authorization] = "Basic " + authString;

                    // Send POST request – Use request type as per your API
                    string jsonResponse = wc.UploadString(API, "POST", jsonPayload);

                    // Deserialize and return result – Create an model class as per API response for getting result 
                    //return JsonConvert.DeserializeObject<POList>(jsonResponse);
                    var jsonObj = Newtonsoft.Json.Linq.JObject.Parse(jsonResponse);
                    var vendorArray = "[" + jsonObj["PURCH_ORG"].ToString() + "]";
                    DataTable dsCompanyDetails = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(vendorArray);
                    //DataTable dtVentorDetails = JsonConvert.DeserializeObject<DataTable>(jsonResponse);
                    if (dsCompanyDetails != null && dsCompanyDetails.Rows.Count > 0)
                    {
                        PriceChangeModel objPriceChangeModel = new PriceChangeModel();
                        objPriceChangeModel.CompanyCode = Convert.ToInt32(dsCompanyDetails.Rows[0]["BUKRS"].ToString());
                        objPriceChangeModel.CompName = dsCompanyDetails.Rows[0]["NAME1"].ToString();
                        lstPriceChange.Add(objPriceChangeModel);
                        return Ok(lstPriceChange);
                    }
                    else
                    {
                        return Ok("");
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

        }

        [ActionName("PlantDetails")]
        public IHttpActionResult GetPlantDetails(int CompanyCode, string Type)
        {
            return Ok(Objconn.GetPlantDetails(CompanyCode, Type));
        }

        [ActionName("VendorDetails")]
        public IHttpActionResult GetVendorDetails(string PurchaseOrgCode, string PlantCode, string VendorCode , string VendorName)
        {
            //List<VendorListPC> lstVendorDetails = new List<VendorListPC>();
            //PriceChange_Vendor ObjPriceChange_Vendor = new PriceChange_Vendor(connection, ConfigurationManager.AppSettings["SAPServer"].ToString(), PurchaseOrgCode, PlantCode, VendorCode, VendorName);
            //DataSet dsVendorDetails = ObjPriceChange_Vendor.GetVendorDetails();
            //DataTable dtVentorDetails = dsVendorDetails.Tables[0];

            //if (dtVentorDetails.Rows.Count > 0)
            //{
            //    foreach (DataRow dr in dtVentorDetails.Rows)
            //    {
            //        VendorListPC objVendorListModelPC = new VendorListPC();
            //        objVendorListModelPC.VendorCode = Convert.ToInt32(dr["LIFNR"].ToString());
            //        objVendorListModelPC.VendorName = dr["NAME1"].ToString();
            //        lstVendorDetails.Add(objVendorListModelPC);
            //    }

            //}
            ////lstVendorDetails = lstVendorDetails.Distinct().ToList();
            //lstVendorDetails = lstVendorDetails.GroupBy(p => new { p.VendorCode, p.VendorName })
            //                   .Select(g => g.First()).ToList();

            //return Ok(lstVendorDetails);
            List<VendorListPC> lstVendorDetails = new List<VendorListPC>();
            try
            {
                string BaseURL = Convert.ToString(ConfigurationManager.AppSettings["SAPAPIBaseUrl"]);
                string username = Convert.ToString(ConfigurationManager.AppSettings["SAP_Username"]);

                string password = Convert.ToString(ConfigurationManager.AppSettings["SAP_Password"]);

                string API = BaseURL + "/Pinfo/VendorDetails";// Encode "username:password" in Base64 for Basic Authentication
                string authString = Convert.ToBase64String(Encoding.ASCII.GetBytes(username + ":" + password));
                // Create JSON body with Request parameter need to pass the API            
                string WERKS = (PlantCode == null || PlantCode == "undefined") ? "" : PlantCode;
                var requestBody = new
                {
                    //EKORG = PurchaseOrgCode ?? "",
                    //WERKS = PlantCode ?? "",
                    //VENDOR = VendorCode ?? "",
                    //VENDOR_NAME = VendorName ?? "",
                    //LIFNR = "",
                    //NAME1 = "",
                    //EKORG = "",
                    //WERKS = "",
                    //VENDOR = "",
                    //VENDOR_NAME = "",
                    //LIFNR = "",
                    //NAME1 = "",
                    //LIFNR = "1000000646",
                    //NAME1 = "Suzlon Global Services Limited",
                    //EKORG = "1000",
                    //WERKS = "C003",
                    //VENDOR = "",
                    //VENDOR_NAME = ""
                    LIFNR = VendorCode ?? "",
                    NAME1 = "",
                    EKORG = PurchaseOrgCode,
                    WERKS = WERKS,
                    VENDOR = "",
                    VENDOR_NAME = ""
                };


                //Serialize request data into JSON body
                string jsonPayload = JsonConvert.SerializeObject(requestBody);
                // Ensure TLS 1.2 is used (C# 5 may not default to this)
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

                using (WebClient wc = new WebClient())
                {
                    // Set Headers
                    wc.Headers[HttpRequestHeader.ContentType] = "application/json";
                    wc.Headers[HttpRequestHeader.Authorization] = "Basic " + authString;

                    // Send POST request – Use request type as per your API
                    string jsonResponse = wc.UploadString(API, "POST", jsonPayload);

                    // Deserialize and return result – Create an model class as per API response for getting result 
                    //return JsonConvert.DeserializeObject<POList>(jsonResponse);
                    var jsonObj = Newtonsoft.Json.Linq.JObject.Parse(jsonResponse);
                    var vendorArray = jsonObj["VENDOR"].ToString();
                    DataTable dtVentorDetails = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(vendorArray);
                    //DataTable dtVentorDetails = JsonConvert.DeserializeObject<DataTable>(jsonResponse);

                    if (dtVentorDetails.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtVentorDetails.Rows)
                        {
                            VendorListPC objVendorListModelPC = new VendorListPC();
                            objVendorListModelPC.VendorCode = Convert.ToInt32(dr["LIFNR"].ToString());
                            objVendorListModelPC.VendorName = dr["NAME1"].ToString();
                            lstVendorDetails.Add(objVendorListModelPC);
                        }

                    }
                    //lstVendorDetails = lstVendorDetails.Distinct().ToList();
                    lstVendorDetails = lstVendorDetails.GroupBy(p => new { p.VendorCode, p.VendorName })
                                       .Select(g => g.First()).ToList();
                    return Ok(lstVendorDetails);
                }
            }
            catch (Exception)
            {
                throw;
            }

        }

        [ActionName("MaterialDetails")]
        public IHttpActionResult GetMaterialDetails(string PurchaseOrgCode, string PlantCode, string VendorCode)
        {
            List<PriceChangeModel> lstMaterialDetails = new List<PriceChangeModel>();
            //PriceChange_Material ObjPriceChange_Material = new PriceChange_Material(connection, ConfigurationManager.AppSettings["SAPServer"].ToString(), PurchaseOrgCode, PlantCode, VendorCode);
            //DataSet dsMaterailDetails = ObjPriceChange_Material.GetMaterialDetails();
            //DataTable dtMaterailDetails = dsMaterailDetails.Tables[0];

            List<VendorListPC> lstVendorDetails = new List<VendorListPC>();
            try
            {
                string BaseURL = Convert.ToString(ConfigurationManager.AppSettings["SAPAPIBaseUrl"]);
                string username = Convert.ToString(ConfigurationManager.AppSettings["SAP_Username"]);

                string password = Convert.ToString(ConfigurationManager.AppSettings["SAP_Password"]);

                string API = BaseURL + "/Pinfo/MaterialDetails";// Encode "username:password" in Base64 for Basic Authentication
                string authString = Convert.ToBase64String(Encoding.ASCII.GetBytes(username + ":" + password));
                // Create JSON body with Request parameter need to pass the API
                string WERKS = (PlantCode == null || PlantCode == "undefined") ? "" : PlantCode;
                var requestBody = new
                {
                    NAME1 = "",
                    LIFNR = VendorCode,
                    EKORG = PurchaseOrgCode,
                    WERKS = WERKS,
                    VENDOR = "",
                    VENDOR_NAME = ""
                };

                //Serialize request data into JSON body
                string jsonPayload = JsonConvert.SerializeObject(requestBody);
                // Ensure TLS 1.2 is used (C# 5 may not default to this)
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

                using (WebClient wc = new WebClient())
                {
                    // Set Headers
                    wc.Headers[HttpRequestHeader.ContentType] = "application/json";
                    wc.Headers[HttpRequestHeader.Authorization] = "Basic " + authString;

                    // Send POST request – Use request type as per your API
                    string jsonResponse = wc.UploadString(API, "POST", jsonPayload);

                    // Deserialize and return result – Create an model class as per API response for getting result 
                    //return JsonConvert.DeserializeObject<POList>(jsonResponse);
                    var jsonObj = Newtonsoft.Json.Linq.JObject.Parse(jsonResponse);
                    var vendorArray = jsonObj["VENDOR"].ToString();
                    DataTable dtMaterailDetails = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(vendorArray);
                    //DataTable dtVentorDetails = JsonConvert.DeserializeObject<DataTable>(jsonResponse);

                    if (dtMaterailDetails.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtMaterailDetails.Rows)
                        {
                            PriceChangeModel objPriceChangeModel = new PriceChangeModel();
                            objPriceChangeModel.MaterialCode = dr["MATNR"].ToString();
                            //objPriceChangeModel.MaterialCode = "51028446";

                            objPriceChangeModel.MaterialName = dr["MATNR"].ToString() + ' ' + '(' + dr["MAKTX"].ToString() + ')';
                            //objPriceChangeModel.MaterialName = "51028446 (OIL MOBILGEAR XMP 320)";
                            //objPriceChangeModel.MaterialName = dr["MAKTX"].ToString();
                            lstMaterialDetails.Add(objPriceChangeModel);
                        }

                    }
                    return Ok(lstMaterialDetails);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        [ActionName("GetAllPriceInfo")]
        public IHttpActionResult GetPriceChangeALLInfo(string MaterialCode, string PurchaseOrgCode, string PlantCode, string VendorCode, string CompanyCode)
        {
            PriceChangeModel lstPriceChangeALLInfo = new PriceChangeModel();
            PriceChange_ALLInfo ObjPriceChange_ALLInfo = new PriceChange_ALLInfo(connection, ConfigurationManager.AppSettings["SAPServer"].ToString(), MaterialCode, PurchaseOrgCode, PlantCode, VendorCode, CompanyCode);
            //DataSet dsPriceChangeALLInfo = ObjPriceChange_ALLInfo.GetPriceChangeALlInfo();
            //DataSet dsPriceChangeALLInfoStructure = ObjPriceChange_ALLInfo.GetPriceChangeALlInfoStructure();
            //DataSet dsLastYearPurchaseQty = GetLastYearPurchaseQuantity(MaterialCode, PlantCode, VendorCode);
            //try
            //{
            //    if (dsPriceChangeALLInfoStructure != null && dsPriceChangeALLInfoStructure.Tables[0].Rows.Count > 0)
            //    {
            //        lstPriceChangeALLInfo.Description = dsPriceChangeALLInfoStructure.Tables[0].Rows[0]["FIELD MAKTX"].ToString();
            //        lstPriceChangeALLInfo.UOM = dsPriceChangeALLInfoStructure.Tables[0].Rows[0]["FIELD UOM"].ToString();
            //        lstPriceChangeALLInfo.Currency = dsPriceChangeALLInfoStructure.Tables[0].Rows[0]["FIELD CURRENCY"].ToString();
            //        lstPriceChangeALLInfo.CurBasicPrice = dsPriceChangeALLInfoStructure.Tables[0].Rows[0]["FIELD NET_PRICE"].ToString();
            //        lstPriceChangeALLInfo.CurQTY = dsPriceChangeALLInfoStructure.Tables[0].Rows[0]["FIELD PRICE_UNIT"].ToString();
            //        lstPriceChangeALLInfo.CurPaymentTerm = dsPriceChangeALLInfoStructure.Tables[0].Rows[0]["FIELD ZTERM"].ToString() + "(" + dsPriceChangeALLInfoStructure.Tables[0].Rows[0]["FIELD TEXT1"].ToString() + ")";
            //        lstPriceChangeALLInfo.CurFreightTerm = dsPriceChangeALLInfoStructure.Tables[0].Rows[0]["FIELD INCOTERMS1"].ToString() + "(" + dsPriceChangeALLInfoStructure.Tables[0].Rows[0]["FIELD BEZEI"].ToString() + ")";
            //        lstPriceChangeALLInfo.ExchangeRate = float.Parse(dsPriceChangeALLInfoStructure.Tables[0].Rows[0]["FIELD EXCH_RATE"].ToString());


            //        if (dsPriceChangeALLInfo != null && dsPriceChangeALLInfo.Tables[0].Rows.Count > 0)
            //        {
            //            lstPriceChangeALLInfo.PriceHistoryList = new List<PriceHistoryList>();
            //            for (int i = 0; i < dsPriceChangeALLInfo.Tables[0].Rows.Count; i++)
            //            {
            //                lstPriceChangeALLInfo.PriceHistoryList.Add(new PriceHistoryList
            //                {
            //                    PriceHistoryCurBasicPrice = dsPriceChangeALLInfo.Tables[0].Rows[i]["KBETR"].ToString(),
            //                    PriceHistoryCurQTY = dsPriceChangeALLInfo.Tables[0].Rows[i]["QTY"].ToString(),
            //                    PriceHistoryUOM = dsPriceChangeALLInfo.Tables[0].Rows[i]["UOM"].ToString(),
            //                    PriceHistoryFromDate = dsPriceChangeALLInfo.Tables[0].Rows[i]["DATAB"].ToString(),
            //                    PriceHistoryTODate = dsPriceChangeALLInfo.Tables[0].Rows[i]["DATBI"].ToString(),
            //                });
            //            }
            //        }

            //        if (dsPriceChangeALLInfo != null && dsPriceChangeALLInfo.Tables[1].Rows.Count > 0)
            //        {
            //            lstPriceChangeALLInfo.PriceChangeList = new List<PriceChangeList>();
            //            for (int i = 0; i < dsPriceChangeALLInfo.Tables[1].Rows.Count; i++)
            //            {
            //                lstPriceChangeALLInfo.PriceChangeList.Add(new PriceChangeList
            //                {
            //                    PlantOtherPlant = dsPriceChangeALLInfo.Tables[1].Rows[i]["WERKS"].ToString(),
            //                    PlantDescOtherPlant = dsPriceChangeALLInfo.Tables[1].Rows[i]["NAME1"].ToString(),
            //                    PurchaseORGOtherPlant = dsPriceChangeALLInfo.Tables[1].Rows[i]["EKORG"].ToString(),
            //                    CurrentPriceOtherPlant = dsPriceChangeALLInfo.Tables[1].Rows[i]["NET_PRICE"].ToString(),
            //                    CurrencyOtherPlant = dsPriceChangeALLInfo.Tables[1].Rows[i]["CURRENCY"].ToString(),
            //                });
            //            }
            //        }

            //        if (dsLastYearPurchaseQty != null && dsLastYearPurchaseQty.Tables[0].Rows.Count > 0)
            //        {
            //            lstPriceChangeALLInfo.LYPurchasseQnty = Convert.ToInt32(dsLastYearPurchaseQty.Tables[0].Rows[0]["GR_QTY"].ToString());
            //        }
            //        else
            //        {
            //            lstPriceChangeALLInfo.LYPurchasseQnty = 0;
            //        }
            //    }

            //    else
            //    {
            //        return Ok("");
            //    }

            //}
            //catch (Exception ex)
            //{
            //}
            try
            {
                string BaseURL = Convert.ToString(ConfigurationManager.AppSettings["SAPAPIBaseUrl"]);
                string username = Convert.ToString(ConfigurationManager.AppSettings["SAP_Username"]);

                string password = Convert.ToString(ConfigurationManager.AppSettings["SAP_Password"]);

                string API = BaseURL + "/Pinfo/AllDetails";// Encode "username:password" in Base64 for Basic Authentication
                string authString = Convert.ToBase64String(Encoding.ASCII.GetBytes(username + ":" + password));
                // Create JSON body with Request parameter need to pass the API            
                var requestBody = new
                {
                    //vendor = "10000015",
                    //Material = "4002108",
                    //Purchase_Org = "",
                    //Plant = "C003",
                    //Company_code = ""                    
                    vendor = VendorCode,
                    Material = MaterialCode,
                    Purchase_Org = PurchaseOrgCode,
                    Plant = PlantCode,
                    Company_code = CompanyCode

                };

                //Serialize request data into JSON body
                string jsonPayload = JsonConvert.SerializeObject(requestBody);
                // Ensure TLS 1.2 is used (C# 5 may not default to this)
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

                using (WebClient wc = new WebClient())
                {
                    // Set Headers
                    wc.Headers[HttpRequestHeader.ContentType] = "application/json";
                    wc.Headers[HttpRequestHeader.Authorization] = "Basic " + authString;

                    // Send POST request – Use request type as per your API
                    string jsonResponse = wc.UploadString(API, "POST", jsonPayload);

                    // Deserialize and return result – Create an model class as per API response for getting result 
                    //return JsonConvert.DeserializeObject<POList>(jsonResponse);
                    var jsonObj = Newtonsoft.Json.Linq.JObject.Parse(jsonResponse);
                    var vendorArray = "[" + jsonObj["INFO_DETAILS"].ToString() + "]";
                    var vendorArray1 = jsonObj["Material_price_list"].ToString();
                    var vendorArray2 =  jsonObj["Plants_list"].ToString() ;
                    DataTable dsPriceChangeALLInfoStructure = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(vendorArray);
                    DataTable dsPriceChangeALLInfo = JsonConvert.DeserializeObject<DataTable>(vendorArray1);
                    DataTable dsPriceChangeListInfo = JsonConvert.DeserializeObject<DataTable>(vendorArray2);
                    if (dsPriceChangeALLInfoStructure != null && dsPriceChangeALLInfoStructure.Rows.Count > 0)
                    {
                        lstPriceChangeALLInfo.Description = dsPriceChangeALLInfoStructure.Rows[0]["maktx"].ToString();
                        lstPriceChangeALLInfo.UOM = dsPriceChangeALLInfoStructure.Rows[0]["uom"].ToString();
                        lstPriceChangeALLInfo.Currency = dsPriceChangeALLInfoStructure.Rows[0]["currency"].ToString();
                        lstPriceChangeALLInfo.CurBasicPrice = dsPriceChangeALLInfoStructure.Rows[0]["net_price"].ToString();
                        lstPriceChangeALLInfo.CurQTY = dsPriceChangeALLInfoStructure.Rows[0]["price_unit"].ToString();
                        lstPriceChangeALLInfo.CurPaymentTerm = dsPriceChangeALLInfoStructure.Rows[0]["zterm"].ToString() + "(" + dsPriceChangeALLInfoStructure.Rows[0]["text1"].ToString() + ")";
                        lstPriceChangeALLInfo.CurFreightTerm = dsPriceChangeALLInfoStructure.Rows[0]["incoterms1"].ToString() + "(" + dsPriceChangeALLInfoStructure.Rows[0]["bezei"].ToString() + ")";
                        lstPriceChangeALLInfo.ExchangeRate = float.Parse(dsPriceChangeALLInfoStructure.Rows[0]["exch_rate"].ToString());


                        if (dsPriceChangeALLInfo != null && dsPriceChangeALLInfo.Rows.Count > 0)
                        {
                            lstPriceChangeALLInfo.PriceHistoryList = new List<PriceHistoryList>();
                            for (int i = 0; i < dsPriceChangeALLInfo.Rows.Count; i++)
                            {
                                lstPriceChangeALLInfo.PriceHistoryList.Add(new PriceHistoryList
                                {
                                    PriceHistoryCurBasicPrice = dsPriceChangeALLInfo.Rows[i]["KBETR"].ToString(),
                                    PriceHistoryCurQTY = dsPriceChangeALLInfo.Rows[i]["QTY"].ToString(),
                                    PriceHistoryUOM = dsPriceChangeALLInfo.Rows[i]["UOM"].ToString(),
                                    PriceHistoryFromDate = dsPriceChangeALLInfo.Rows[i]["datab"].ToString(),
                                    PriceHistoryTODate = dsPriceChangeALLInfo.Rows[i]["DATBI"].ToString(),
                                });
                            }
                        }

                        if (dsPriceChangeListInfo != null && dsPriceChangeListInfo.Rows.Count > 0)
                        {
                            lstPriceChangeALLInfo.PriceChangeList = new List<PriceChangeList>();
                            for (int i = 0; i < dsPriceChangeListInfo.Rows.Count; i++)
                            {
                                lstPriceChangeALLInfo.PriceChangeList.Add(new PriceChangeList
                                {
                                    PlantOtherPlant = dsPriceChangeListInfo.Rows[i]["WERKS"].ToString(),
                                    PlantDescOtherPlant = dsPriceChangeListInfo.Rows[i]["NAME1"].ToString(),
                                    PurchaseORGOtherPlant = dsPriceChangeListInfo.Rows[i]["EKORG"].ToString(),
                                    CurrentPriceOtherPlant = dsPriceChangeListInfo.Rows[i]["NET_PRICE"].ToString(),
                                    CurrencyOtherPlant = dsPriceChangeListInfo.Rows[i]["CURRENCY"].ToString(),
                                    PlantQuantity = "100",
                                });
                            }
                        }

                        lstPriceChangeALLInfo.LYPurchasseQnty = 0;

                        //if (dsLastYearPurchaseQty != null && dsLastYearPurchaseQty.Tables[0].Rows.Count > 0)
                        //{
                        //    lstPriceChangeALLInfo.LYPurchasseQnty = Convert.ToInt32(dsLastYearPurchaseQty.Tables[0].Rows[0]["GR_QTY"].ToString());
                        //}
                        //else
                        //{
                        //    lstPriceChangeALLInfo.LYPurchasseQnty = 0;
                        //}
                    }

                    else
                    {
                        return Ok("");
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            return Ok(lstPriceChangeALLInfo);

        }

        [ActionName("VerticalDetails")]
        public IHttpActionResult GetVerticalDetails()
        {
            return Ok(Objconn.GetVerticalDetails());
        }

        [ActionName("FinalVerifier")]
        public IHttpActionResult GetFinalVerifier(string VerticalID)
        {
            return Ok(Objconn.GetFinalVerifier(VerticalID));
        }

        [HttpPost]
        [ActionName("SubmitPriceChangeDetails")]
        public IHttpActionResult PostPriceChangeDetails(PriceChangeModel _priceChange)
        {
            return Ok(Objconn.SubmitPriceChange(_priceChange));
        }


        [HttpPost]
        [ActionName("SaveMatrialDetails")]
        public IHttpActionResult SaveMaterialDetails([FromBody] List<AddMaterialModel> _priceChange)
        {
            return Ok(Objconn.SaveMaterialDetailsChange(_priceChange));
        }

        [HttpPost]
        [ActionName("NeedAmendment_SubmitPriceChangeDetails")]
        public IHttpActionResult PostNeedAmendmentPriceChangeDetails(PriceChangeModel _priceChange)
        {
            return Ok(Objconn.SubmitNeedAmedmentPriceChange(_priceChange));
        }

        [ActionName("PriceDetails")]
        public IHttpActionResult GetPriceDetails(string RequestId)
        {
            return Ok(Objconn.GetPriceDetails(RequestId));
        }

        [ActionName("PaymentTerm")]
        public IHttpActionResult GetPaymentTerms(string TermCode = null)
        {
            return Ok(Objconn.GetPaymentTerm(TermCode));
        }

        [ActionName("FreightTerm")]
        public IHttpActionResult GetFreightTerm()
        {
            List<PriceChangeModel> lstFreightTerm = new List<PriceChangeModel>();
            //PriceChange_FreightTerm ObjPriceChange_FreightTerm = new PriceChange_FreightTerm(connection, ConfigurationManager.AppSettings["SAPServer"].ToString());
            //DataSet dsFreightTerm = ObjPriceChange_FreightTerm.GetFreightTermDetails();
            //DataTable dtFreightTerm = dsFreightTerm.Tables[0];

            try
            {
                string BaseURL = Convert.ToString(ConfigurationManager.AppSettings["SAPAPIBaseUrl"]);
                string username = Convert.ToString(ConfigurationManager.AppSettings["SAP_Username"]);

                string password = Convert.ToString(ConfigurationManager.AppSettings["SAP_Password"]);

                string API = BaseURL + "/Pinfo/BPMIncoterms";// Encode "username:password" in Base64 for Basic Authentication
                string authString = Convert.ToBase64String(Encoding.ASCII.GetBytes(username + ":" + password));
                // Create JSON body with Request parameter need to pass the API            
                var requestBody = new
                {
                    INCO1= "",
                    BEZEI= ""

                 };

                //Serialize request data into JSON body
                string jsonPayload = JsonConvert.SerializeObject(requestBody);
                // Ensure TLS 1.2 is used (C# 5 may not default to this)
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

                using (WebClient wc = new WebClient())
                {
                    // Set Headers
                    wc.Headers[HttpRequestHeader.ContentType] = "application/json";
                    wc.Headers[HttpRequestHeader.Authorization] = "Basic " + authString;

                    // Send POST request – Use request type as per your API
                    string jsonResponse = wc.UploadString(API, "POST", jsonPayload);

                    // Deserialize and return result – Create an model class as per API response for getting result 
                    //return JsonConvert.DeserializeObject<POList>(jsonResponse);
                    var jsonObj = Newtonsoft.Json.Linq.JObject.Parse(jsonResponse);
                    var vendorArray =  jsonObj["IT_INCOTERMS"].ToString();
                    DataTable dtFreightTerm = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(vendorArray);
                    //DataTable dtVentorDetails = JsonConvert.DeserializeObject<DataTable>(jsonResponse);
                    if (dtFreightTerm.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtFreightTerm.Rows)
                        {
                            PriceChangeModel objPriceChangeModel = new PriceChangeModel();
                            objPriceChangeModel.FreightTermCode = dr["INCO1"].ToString();
                            objPriceChangeModel.FreightTermName = dr["INCO1"].ToString() + '(' + dr["BEZEI"].ToString() + ')';
                            //objPriceChangeModel.FreightTermName = dr["BEZEI"].ToString();
                            lstFreightTerm.Add(objPriceChangeModel);
                        }

                    }
                    return Ok(lstFreightTerm);

                }
            }
            catch (Exception)
            {
                throw;
            }


        }

        public String GetCheckUserAuthentication(string DomainId, string SelectType)
        {
            string IsAuthneticate = "0";
            IsAuthneticate = Objconn.CheckUserAuthentication(DomainId, SelectType);
            return IsAuthneticate;
        }

        public DataSet GetLastYearPurchaseQuantity(string MaterialCode, string PlantCode, string VendorCode)
        {
            List<PriceChangeModel> lstMaterialDetails = new List<PriceChangeModel>();
            PriceChange_Quantity ObjPriceChange_Quantity = new PriceChange_Quantity(connection, ConfigurationManager.AppSettings["SAPServer"].ToString(), MaterialCode, PlantCode, VendorCode);
            DataSet dsQuantityDetails = ObjPriceChange_Quantity.GetQuantityDetails();
            return dsQuantityDetails;
        }



        [HttpPost]
        [ActionName("UpdatePriceChangeDetails")]
        public IHttpActionResult UPD_PriceChangeDetails(PriceChangeModel _priceChange)
        {
            return Ok(Objconn.UpdatePriceChange(_priceChange));
        }

        [ActionName("MaterialDetailsMcodewiseUpdated")]
        public IHttpActionResult GetMaterialDtl_Mcodewise(int MaterialId)
        {
            return Ok(Objconn.GetMaterialDetails_MTCodeWise(MaterialId));
        }
        [ActionName("PriceHistoryDetailsMcodewise")]
        public IHttpActionResult GetPriceHistoryDtl_Mcodewise(int MaterialId)
        {
            return Ok(Objconn.GetPriceHistory_MTCodeWise(MaterialId));
        }
        [ActionName("UploadFile_PC")]
        public IHttpActionResult PostFileUpload_PC(string DomainId)
        {
            return Ok(Objconn.PostAttachmentDocs_PC(DomainId));
        }

        [ActionName("UploadExclFile_PC")]
        public IHttpActionResult PostExcelFileUpload_PC(string DomainId)
        {
            return Ok(Objconn.PostExcelUpload_PC(DomainId));
        }

        [ActionName("RemoveFilePC")]
        public IHttpActionResult GetRemoveFile(string FileName)
        {
            return Ok(Objconn.RemoveUploadeFile(FileName));
            //return Ok();
        }
        public String GetCurrentStatus(string RequestId)
        {
            string CurrentStatus = "";
            CurrentStatus = Objconn.CurrentStatus(RequestId);
            return CurrentStatus;
        }


        public IHttpActionResult GetPCReportDetails([FromUri] PriceChangeReportModel _priceChangeReport)
        {
            return Ok(Objconn.GetPCChange_ReportDetails(_priceChangeReport));
        }

        private List<PriceChangeModel> GetOtherReportData(string RequestId = null, string TYPE = null, string Plant = null, string Requestor = null, string Status = null, string Approver = null, string To = null, string From = null, string FromDate = null, string ToDate = null, string RequestType = null)
        {

            return Objconn.ExportToExcel(RequestId, TYPE, Plant, Requestor, Status, Approver, To, From, FromDate, ToDate, RequestType);

        }

        [ActionName("ExportToExcel")]
        public HttpResponseMessage GetExportToExcel(string RequestId = null, string TYPE = null, string Plant = null, string Requestor = null, string Status = null, string Approver = null, string To = null, string From = null, string FromDate = null, string toDate = null, string RequestType = null)
        {

            var res = GetOtherReportData(RequestId, TYPE, Plant, Requestor, Status, Approver, To, From, FromDate, toDate, RequestType);
            MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(GetPCTableTable(res)));
            var result = Request.CreateResponse(HttpStatusCode.OK);
            result.Content = new StreamContent(stream);
            result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = "PriceChangeReport" + DateTime.Now.ToString("dd-MMM-yyyy") + ".xls"
            };
            return result;
        }
        private string GetPCTableTable(List<PriceChangeModel> lstReport)
        {
            string result = "";
            //StringBuilder str = new StringBuilder();
            if (lstReport != null && lstReport.Count > 0)
            {
                result += "<table border=`" + "1px" + "`b>";
                result += "<tr>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Instance Id	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Request Type</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Purchase Org	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Vendor Code	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Plant	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Material Code	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Material Description	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Old Price	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Old Price Quantity	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> New Price	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> New Price Quantity	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> % Change	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Valid From	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Valid To	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Currency	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Alternate Plants	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Requestor	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Created On	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Closed On	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> DateDiff	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> First Approver Name	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> First Approver Date	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Second Approver Name	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Second Approver Date	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Third Approver Name	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Third Approver Date	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Fourth Approver Name	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Fourth Approver Date	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Status	</font></b></td>";
                result += "<td style='background:#806000; color:white;'><b><font face=Arial Narrow size=2> Total Impact (In INR)</font></b></td>";

                result += "</tr>";

                string customerList = string.Empty;
                // result += "<tr>";

                var lst_strings = (from item in lstReport
                                   select
                    @"<tr><td><font face=Arial Narrow size=" + "12px" + ">" + item.RequestId.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.TYPE.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.PurchaseOrg.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.VendorCode.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.PlantName.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.MaterialCode.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.MaterialName.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.CurBasicPrice.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.CurQTY.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.NewPrice.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.NewPriceQuantity.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.PercentagePriceChangeReport.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.ValidFrom.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.ValidTo.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.Currency.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.AlternatePlants.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.Requestor.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.RequestedOn.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.FourthApproverDate.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.DateDiff.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.FirstApproverName.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.FirstApproverDate.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.SecondApproverName.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.SecondApproverDate.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.ThirdApproverName.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.ThirdApproverDate.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.FourthApproverName.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.FourthApproverDate.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.RequestStatus.ToString() + "</font></td>" +
                     "<td><font face=Arial Narrow size=" + "12px" + ">" + item.AnnualImpact.ToString() + "</font></td></tr>"


                 ).ToList();

                string strings_html = string.Empty;
                if (lst_strings != null && lst_strings.Count > 0)
                {
                    strings_html = string.Join("", lst_strings.ToArray());
                    if (!string.IsNullOrEmpty(strings_html))
                    {
                        result += strings_html;
                    }
                }



                result += "</table>";
            }
            return result;
        }



        //Download file Price Change
        [ActionName("DownloadFilePriceChange")]
        public HttpResponseMessage GetAttachment(string FileName)
        {
            var myStr = FileName;
            var NewFileName = myStr.Replace("REPLACEAND", "&");
            //NewFileName = myStr.Replace("REPLACEPLUS", "+");

            HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
            var file = NewFileName;
            if (file != null)
            {
                string filepathDoc = ConfigurationManager.AppSettings["UploadDocument_PC"].ToString();
                string filepath = filepathDoc + NewFileName;
                if (!File.Exists(filepath))
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    response.ReasonPhrase = string.Format("File not found: {0} .", file);
                    throw new HttpResponseException(response);
                }
                byte[] bytes = File.ReadAllBytes(filepath);
                response.Content = new ByteArrayContent(bytes);
                response.Content.Headers.ContentType = new MediaTypeHeaderValue(MimeMapping.GetMimeMapping(file));
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = file.ToString()
                };
            }
            return response;
        }

        //View file Price Change
        [ActionName("ViewFilePriceChange")]
        public string GetViewAttachment(string FileName)
        {
            string filepath = string.Empty;
            var myStr = FileName;
            var NewFileName = myStr.Replace("REPLACEAND", "&");
            NewFileName = myStr.Replace("REPLACEPLUS", "+");

            HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
            var file = NewFileName;
            if (file != null)
            {
                string filepathDoc = ConfigurationManager.AppSettings["UploadDocument_PC"].ToString();
                filepath = filepathDoc + NewFileName;
                //if (!File.Exists(filepath))
                //{
                //    response.StatusCode = HttpStatusCode.NotFound;
                //    response.ReasonPhrase = string.Format("File not found: {0} .", file);
                //    throw new HttpResponseException(response);
                //}
                //byte[] bytes = File.ReadAllBytes(filepath);
                //response.Content = new ByteArrayContent(bytes);
                //response.Content.Headers.ContentType = new MediaTypeHeaderValue(MimeMapping.GetMimeMapping(file));
                //response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                //{
                //    FileName = file.ToString()
                //};
            }
            return filepath.ToString();
        }


        [ActionName("GetPCDocumentDetails")]
        public IHttpActionResult GetPCDocumentDetail(string RequestId)
        {
            return Ok(Objconn.GetPCDocumentDetail(RequestId));
        }

        public IHttpActionResult add(int a, string b = "")
        {

            return Ok("ok");
        }
        public IHttpActionResult add(int a)
        {
            try
            {
                DataSet dsabc = new DataSet();
                string abc = "abc";
                //return Ok(Objconn.GetPriceHistory_MTCodeWise(Convert.ToInt16(abc)));
                try
                {
                    return Ok(Objconn.GetPriceHistory_MTCodeWise(Convert.ToInt16(abc)));
                }
                catch (Exception e)
                {

                    string afdfd = e.Message;
                }

            }
            catch (Exception ex)
            {

                throw ex;
            }
            return Ok("ok");
        }

        [ActionName("ApproverList_OMSDept")]
        public IHttpActionResult GetApproverDetails_OMSDept(string TotalPrice)
        {
            return Ok(Objconn.GetApproverDetails_OMSDept(TotalPrice));
        }

        [ActionName("GetPOListMaterialWise")]
        public IHttpActionResult GetPOList_MaterialWise(string MaterialCode, string PurchaseOrgCode, string PlantCode, string VendorCode)
        {
            List<PriceChange_POListModel> lstPriceChangePOInfo = new List<PriceChange_POListModel>();
            //PriceChange_POMaterialWise ObjPriceChange_POInfo = new PriceChange_POMaterialWise(connection, ConfigurationManager.AppSettings["SAPServer"].ToString(), MaterialCode, PurchaseOrgCode, PlantCode, VendorCode);
            //DataSet dsPriceChangePOInfo = ObjPriceChange_POInfo.GetPOList();

            //try
            //{

            //    if (dsPriceChangePOInfo != null && dsPriceChangePOInfo.Tables[0].Rows.Count > 0)
            //    {
            //        for (int i = 0; i < dsPriceChangePOInfo.Tables[0].Rows.Count; i++)
            //        {
            //            PriceChange_POListModel objPlant = new PriceChange_POListModel();
            //            objPlant.Id = dsPriceChangePOInfo.Tables[0].Rows[i]["EBELN"].ToString();
            //            objPlant.POName = dsPriceChangePOInfo.Tables[0].Rows[i]["EBELN"].ToString();
            //            lstPriceChangePOInfo.Add(objPlant);
            //        }
            //    }
            //    else
            //    {
            //        return Ok("");
            //    }

            //}
            //catch (Exception ex)
            //{
            //}
            //return Ok(lstPriceChangePOInfo);

            try
            {
                string BaseURL = Convert.ToString(ConfigurationManager.AppSettings["SAPAPIBaseUrl"]);
                string username = Convert.ToString(ConfigurationManager.AppSettings["SAP_Username"]);

                string password = Convert.ToString(ConfigurationManager.AppSettings["SAP_Password"]);

                string API = BaseURL + "/Pinfo/PendingPO";// Encode "username:password" in Base64 for Basic Authentication
                string authString = Convert.ToBase64String(Encoding.ASCII.GetBytes(username + ":" + password));
                // Create JSON body with Request parameter need to pass the API            
                var requestBody = new
                {
                    VENDOR = VendorCode,
                    MATERIAL = MaterialCode,
                    PUR_ORG = PurchaseOrgCode,
                    PLANT = PlantCode,

                };

            //Serialize request data into JSON body
            string jsonPayload = JsonConvert.SerializeObject(requestBody);
            // Ensure TLS 1.2 is used (C# 5 may not default to this)
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

                using (WebClient wc = new WebClient())
                {
                    // Set Headers
                    wc.Headers[HttpRequestHeader.ContentType] = "application/json";
                    wc.Headers[HttpRequestHeader.Authorization] = "Basic " + authString;

                    // Send POST request – Use request type as per your API
                    string jsonResponse = wc.UploadString(API, "POST", jsonPayload);

                    // Deserialize and return result – Create an model class as per API response for getting result 
                    //return JsonConvert.DeserializeObject<POList>(jsonResponse);
                    var jsonObj = Newtonsoft.Json.Linq.JObject.Parse(jsonResponse);
                    var vendorArray =  jsonObj["IT_PO"].ToString();
                    DataTable dsPriceChangePOInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(vendorArray);
                    if (dsPriceChangePOInfo != null && dsPriceChangePOInfo.Rows.Count > 0)
                    {
                        for (int i = 0; i < dsPriceChangePOInfo.Rows.Count; i++)
                        {
                            PriceChange_POListModel objPlant = new PriceChange_POListModel();
                            objPlant.Id = dsPriceChangePOInfo.Rows[i]["EBELN"].ToString();
                            objPlant.POName = dsPriceChangePOInfo.Rows[i]["EBELN"].ToString();
                            lstPriceChangePOInfo.Add(objPlant);
                        }
                    }
                    else
                    {
                        return Ok("");
                    }
                }
             }
            catch (Exception ex)
            {
                throw;
            }
            return Ok(lstPriceChangePOInfo);

}
    }
}