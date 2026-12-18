using Newtonsoft.Json;
using SEZWebAPI.Models.MBDModels;
using SEZWebAPI.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using SavvSAPConnector;
using static Hangfire.Storage.JobStorageFeatures;
using SEZWebAPI.DAL;

namespace SEZWebAPI.Services
{
    public class SAPDetailsBackgroundJob
    {
        PriceChangeDAL Objconn = null;

        public SAPDetailsBackgroundJob()
        {
            this.Objconn = new PriceChangeDAL();
        }
        public void Execute()
     {

            PriceChangeModel lstPriceChangeALLInfo = new PriceChangeModel();
            AddMaterialModel addMaterialModel = new AddMaterialModel();
            try
            {
                var MaterialList = Objconn.GetMaterialDetails();
                string BaseURL = Convert.ToString(ConfigurationManager.AppSettings["SAPAPIBaseUrl"]);
                string username = Convert.ToString(ConfigurationManager.AppSettings["SAP_Username"]);

                string password = Convert.ToString(ConfigurationManager.AppSettings["SAP_Password"]);

                string API = BaseURL + "/Pinfo/AllDetails";// Encode "username:password" in Base64 for Basic Authentication
                string authString = Convert.ToBase64String(Encoding.ASCII.GetBytes(username + ":" + password));
                // Create JSON body with Request parameter need to pass the API


                foreach (var item in MaterialList)
                {
                    var requestBody = new
                    {
                        vendor = item.VendorName?.Split('(')[0].Trim(),
                        Material = item.MaterialCode,
                        Purchase_Org = item.PurchaseOrgcode?.Split('(')[0].Trim(),
                        Plant = item.PlantName?.Split('(')[0].Trim(),
                        Company_code = ""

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
                        var vendorArray2 = jsonObj["Plants_list"].ToString();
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

                            addMaterialModel.UOM = lstPriceChangeALLInfo.UOM;
                            addMaterialModel.Currency = lstPriceChangeALLInfo.Currency;
                            addMaterialModel.BPCurrent = lstPriceChangeALLInfo.CurBasicPrice;
                            addMaterialModel.PQCurrent = lstPriceChangeALLInfo.CurQTY;
                            addMaterialModel.PTCurrent = lstPriceChangeALLInfo.CurPaymentTerm;
                            addMaterialModel.FTCurrent = lstPriceChangeALLInfo.CurFreightTerm;
                            addMaterialModel.ExchangeRate = lstPriceChangeALLInfo.ExchangeRate;
                            var priceHistoryList = new List<AddPriceHistoryModel>();

                            var priceHistoryLists = new List<AddPriceHistoryModel>();

                            foreach (var pricehistoryitem in lstPriceChangeALLInfo.PriceHistoryList)
                            {
                                priceHistoryList.Add(new AddPriceHistoryModel
                                {
                                    PriceHistoryCurBasicPrice = pricehistoryitem.PriceHistoryCurBasicPrice,
                                    PriceHistoryCurQTY = pricehistoryitem.PriceHistoryCurQTY,
                                    PriceHistoryUOM = pricehistoryitem.PriceHistoryUOM,
                                    PriceHistoryFromDate = pricehistoryitem.PriceHistoryFromDate,
                                    PriceHistoryTODate = pricehistoryitem.PriceHistoryTODate
                                });
                            }

                            addMaterialModel.AddPriceHistoryModels = priceHistoryList.ToArray();

                            var PriceOtherPlantList = new List<AddPriceChangeModel>();

                            foreach (var priceOtherPlantitem in lstPriceChangeALLInfo.PriceChangeList)
                            {
                                PriceOtherPlantList.Add(new AddPriceChangeModel
                                {
                                    PlantOtherPlant = priceOtherPlantitem.PlantOtherPlant,
                                    PlantDescOtherPlant = priceOtherPlantitem.PlantDescOtherPlant,
                                    PurchaseORGOtherPlant = priceOtherPlantitem.PurchaseORGOtherPlant,
                                    CurrentPriceOtherPlant = priceOtherPlantitem.CurrentPriceOtherPlant,
                                    CurrencyOtherPlant = priceOtherPlantitem.CurrencyOtherPlant,
                                    PlantQuantity = priceOtherPlantitem.PlantQuantity,
                                });
                            }

                            addMaterialModel.AddPriceChangeModels = PriceOtherPlantList.ToArray();
                            addMaterialModel.Id = item.Id;
                            Objconn.SaveMaterialDetailsChange(new List<AddMaterialModel> { addMaterialModel });

                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

        }
    }

}