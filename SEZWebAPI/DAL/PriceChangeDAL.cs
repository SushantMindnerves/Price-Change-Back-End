using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SAP.Middleware.Connector;
using SavvSAPConnector;
using SEZWebAPI.Models;
using SEZWebAPI.Models.MBDModels;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Http;
using System.Web.Services.Description;
using static iTextSharp.text.pdf.AcroFields;

namespace SEZWebAPI.DAL
{
    public class PriceChangeDAL
    {
        DBConnection SezConn = null;
        ErrorLog _log = null;
        private string SAPConnStr;
        SqlConnection SqlCon = null;
        SqlCommand SqlCmd = null;
        SqlDataReader dr;
        string SQLConString = Convert.ToString(ConfigurationManager.ConnectionStrings["SEZConn"]);


        public PriceChangeDAL()
        {
            SezConn = new DBConnection();
            _log = new Models.ErrorLog();
            _log.ProcessId = 4;
            SAPConnStr = ConfigurationManager.AppSettings["SAPServer"].ToString();
        }

        public List<PurchaseOrg> GetPurchaseOrganisation(long CompanyCode, string OrgCode)
        {
            List<PurchaseOrg> lstOrg = new List<PurchaseOrg>();
            try
            {
                List<SqlParameter> Iparam = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@CompCode", SqlDbType = SqlDbType.BigInt, Value = CompanyCode },
                    new SqlParameter() {ParameterName = "@OrgName", SqlDbType = SqlDbType.NVarChar, Value = DBNull.Value },
                    new SqlParameter() {ParameterName = "@OrgCode", SqlDbType = SqlDbType.NVarChar, Value = OrgCode }
                };
                DataTable dt = SAPHRConnection.ExecuteReader("Usp_Get_PurchaseOrganisation", Iparam);

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        PurchaseOrg objOrg = new PurchaseOrg();
                        objOrg.CompCode = Convert.ToInt64(dr["CompCode"]);
                        objOrg.OrgCode = dr["OrgCode"].ToString();
                        //objOrg.OrgName = dr["OrgName"].ToString();
                        objOrg.OrgName = dr["OrgCode"].ToString() + ' ' + '(' + dr["OrgName"].ToString() + ')';
                        lstOrg.Add(objOrg);
                    }
                }
            }
            catch (Exception ex)
            {
                lstOrg = null;
            }
            return lstOrg;
        }

        public CompanyModal GetComanyName(string PurchaseGroup)
        {
            CompanyModal objCompanyModel = new CompanyModal();
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter { ParameterName="@PurchaseGroup", SqlDbType=SqlDbType.BigInt, Value= PurchaseGroup }
                };
                var dt = SezConn.ExecuteReader("Usp_Get_VMC_VendorInfo", param);
                if (dt.Rows.Count > 0)
                {
                    #region parameter

                    #endregion
                }
            }
            catch (Exception ex)
            {
                objCompanyModel.CompCode = 0;
            }
            return objCompanyModel;
        }

        public List<PlantModal> GetPlantDetails(long CompanyCode, string Type)
        {
            //CompanyCode = 1001;
            List<PlantModal> lstPlant = new List<PlantModal>();
            try
            {
                List<SqlParameter> Iparam = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@CompCode", SqlDbType = SqlDbType.BigInt, Value = CompanyCode },
                    new SqlParameter() {ParameterName = "@Type", SqlDbType = SqlDbType.NVarChar, Value =Type }
                };
                DataTable dt = SAPHRConnection.ExecuteReader("Usp_Get_Plants_CompanyWise_PC", Iparam);

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        PlantModal objPlant = new PlantModal();
                        objPlant.PlantCode = dr["PlantCode"].ToString();
                        objPlant.PlantName = dr["PlantName"].ToString();
                        lstPlant.Add(objPlant);
                    }
                }
            }
            catch (Exception ex)
            {
                lstPlant = null;
            }
            return lstPlant;
        }

        public List<PriceChangeModel> GetVerticalDetails()
        {
            List<PriceChangeModel> lstVertical = new List<PriceChangeModel>();
            try
            {
                DataTable dt = SezConn.ExecuteReader("Usp_Get_VerticalDetails_PC");

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        PriceChangeModel objVertical = new PriceChangeModel();
                        objVertical.VerticalID = Convert.ToInt32(dr["Vertical_ID"]);
                        objVertical.VerticalName = dr["Vertical_Code"].ToString();

                        lstVertical.Add(objVertical);
                    }
                }
            }
            catch (Exception ex)
            {
                lstVertical = null;
            }
            return lstVertical;
        }

        public List<PriceChangeModel> GetFinalVerifier(string VerticalID)
        {
            List<PriceChangeModel> lstFinalVerifier = new List<PriceChangeModel>();
            try
            {
                List<SqlParameter> Iparam = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@VerticalID", SqlDbType = SqlDbType.BigInt, Value = @VerticalID }
                };
                DataTable dt = SezConn.ExecuteReader("Usp_Get_FinalVerifier_PC", Iparam);

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        PriceChangeModel objFinalVerifier = new PriceChangeModel();
                        objFinalVerifier.FinalVerifierID = dr["Verifier_Id"].ToString();
                        objFinalVerifier.FinalVerifierName = dr["Verifier_Name"].ToString();
                        objFinalVerifier.FinalVerifierEmail = dr["Verifier_Email"].ToString();
                        lstFinalVerifier.Add(objFinalVerifier);
                    }
                }
            }
            catch (Exception ex)
            {
                lstFinalVerifier = null;
            }
            return lstFinalVerifier;
        }

        public ClsResponse SubmitPriceChange(PriceChangeModel _priceChange)
        {
            ClsResponse res = new ClsResponse();
            SqlConnection conn = SezConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();
            _priceChange.Status = "9";
            try
            {
                //if (__priceChangevendor.Approvals.Count > 0)
                //{
                List<SqlParameter> lstManageRequest = new List<SqlParameter>()
                    {
                       new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.RequestId },
                        new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.Int, Value= ClsEnum.Process.Price_Change },
                        new SqlParameter() {ParameterName = "@Status", SqlDbType = SqlDbType.Int , Value= _priceChange.Status },
                        new SqlParameter() {ParameterName= "@CurrUserId", SqlDbType= SqlDbType.NVarChar, Value = _priceChange.CurrentUserId },
                        new SqlParameter() {ParameterName= "@CurrUserName", SqlDbType= SqlDbType.NVarChar, Value = _priceChange.UserName },
                        new SqlParameter() {ParameterName= "@CurrUserEmail", SqlDbType= SqlDbType.NVarChar, Value = _priceChange.CurrentUserEmailId },
                        new SqlParameter() {ParameterName= "@NextUser", SqlDbType= SqlDbType.NVarChar, Value = _priceChange.Approvals[0].ApproverDomainId },
                         new SqlParameter() { ParameterName = "@ApproverLevel", SqlDbType = SqlDbType.NVarChar, Value =  0 },
                         new SqlParameter() { ParameterName = "@NextApproverLevel", SqlDbType = SqlDbType.BigInt, Value =  1 },
                         new SqlParameter() {ParameterName= "@Remarks", SqlDbType= SqlDbType.NVarChar, Value = _priceChange.Remarks },
                    };
                _priceChange.RequestId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_ManageRequest_PC", lstManageRequest);

                this.addUpdatePriceDetail(_priceChange, conn, sqlTrans);

                res.IsSuccess = "success";
                sqlTrans.Commit();

                MailConfig objmail = new MailConfig();
                objmail.SendMailForPriceChange(_priceChange);



            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                res.IsSuccess = "error";
                res.sMessage = ex.Message;
            }
            return res;
        }

        private void addUpdatePriceDetail(PriceChangeModel _priceChange, SqlConnection conn, SqlTransaction sqlTrans)
        {
            #region PC Details

            // _ShipITModel.NextApprover = _ShipITModel.lstApprovalDetails[0].DomainId; //Set Next Approver

            for (int i = 0; i < _priceChange.Approvals.Count; i++) //Set Approver Level
            {
                var ApproverLevel = i + 1;
                _priceChange.Approvals[i].ApproverLevel = ApproverLevel.ToString();

            }

            List<SqlParameter> lstPriceDetails = new List<SqlParameter>() {
                new SqlParameter() {ParameterName = "@PCDetailId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.PCDetailId },
                new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.RequestId },
                new SqlParameter() {ParameterName = "@TYPE", SqlDbType =SqlDbType.NVarChar, Value= _priceChange.TYPE },
                new SqlParameter() {ParameterName = "@UserName", SqlDbType = SqlDbType.NVarChar, Value= _priceChange.UserName },
                new SqlParameter() {ParameterName = "@PurchaseOrg", SqlDbType =SqlDbType.NVarChar, Value= _priceChange.PurchaseOrg },//change parameter add int value
                new SqlParameter() {ParameterName = "@CompanyCode", SqlDbType =SqlDbType.Int, Value= _priceChange.CompanyCode },
                new SqlParameter() {ParameterName = "@PlantCode", SqlDbType =SqlDbType.NVarChar, Value= _priceChange.Plant },
                new SqlParameter() {ParameterName = "@RequestFor", SqlDbType =SqlDbType.NVarChar, Value= _priceChange.rbRequestFor },
                new SqlParameter() {ParameterName = "@VendorCode", SqlDbType =SqlDbType.Int, Value= _priceChange.VendorCode },
                new SqlParameter() {ParameterName = "@VendorName", SqlDbType =SqlDbType.NVarChar, Value= _priceChange.VendorName },
                new SqlParameter() {ParameterName= "@CreatedBy", SqlDbType= SqlDbType.NVarChar, Value = _priceChange.CurrentUserId },
            };
            _priceChange.PCDetailId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_PCDetail_PC", lstPriceDetails);
            #endregion

            #region PC Material Details
            if (_priceChange.PCDetailId > 0)
            {
                foreach (var item in _priceChange.MaterialDetails)
                {
                    _priceChange.PCMaterialID = 0;
                    string ImpactPerWTG = item.AMDueToRecommendedPrice.ToString();

                    if (ImpactPerWTG == "NaN")
                    {
                        item.AMDueToRecommendedPrice = 0;
                    }

                    List<SqlParameter> lstMaterialDetails = new List<SqlParameter>() {
                new SqlParameter() {ParameterName = "@PCMaterialID", SqlDbType =SqlDbType.BigInt, Value= _priceChange.PCMaterialID },
                new SqlParameter() {ParameterName = "@PCDetailId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.PCDetailId },
                new SqlParameter() {ParameterName = "@MaterialCode", SqlDbType =SqlDbType.NVarChar, Value= item.MaterialName?.Split('(')[0].Trim()},
                new SqlParameter() {ParameterName = "@MaterialName", SqlDbType = SqlDbType.NVarChar, Value= item.MaterialName },
                new SqlParameter() {ParameterName = "@Description", SqlDbType =SqlDbType.NVarChar, Value= item.Description },
                new SqlParameter() {ParameterName = "@UOM", SqlDbType =SqlDbType.NVarChar,Value= item.UOM },
                new SqlParameter() {ParameterName = "@Currency", SqlDbType =SqlDbType.NVarChar, Value= item.Currency },
                new SqlParameter() {ParameterName = "@ReasonPriceChange", SqlDbType =SqlDbType.NVarChar, Value= item.ReasonPriceChange },
                new SqlParameter() {ParameterName = "@BPCurrent", SqlDbType =SqlDbType.Float, Value= item.BPCurrent },
                new SqlParameter() {ParameterName = "@BPVendorRequested", SqlDbType= SqlDbType.Float, Value = item.BPVendorRequested },
                new SqlParameter() {ParameterName = "@BPBuyerRecommended", SqlDbType= SqlDbType.Float, Value = item.BPBuyerRecommended },
                new SqlParameter() {ParameterName = "@PQCurrent", SqlDbType= SqlDbType.Int, Value = item.PQCurrent },
                new SqlParameter() {ParameterName = "@PQVendorRequested", SqlDbType= SqlDbType.Int, Value = item.PQVendorRequested },
                new SqlParameter() {ParameterName = "@PQBuyerRecommended", SqlDbType= SqlDbType.Int, Value = item.PQBuyerRecommended },
                new SqlParameter() {ParameterName = "@PTCurrent", SqlDbType= SqlDbType.NVarChar, Value = item.PTCurrent },
                new SqlParameter() {ParameterName = "@PTVendorRequested", SqlDbType= SqlDbType.NVarChar, Value = item.PTVendorRequested },
                new SqlParameter() {ParameterName = "@PTBuyerRecommended", SqlDbType= SqlDbType.NVarChar, Value = item.PTBuyerRecommended },
                new SqlParameter() {ParameterName = "@FTCurrent", SqlDbType= SqlDbType.NVarChar, Value = item.FTCurrent },
                new SqlParameter() {ParameterName = "@FTVendorRequested", SqlDbType= SqlDbType.NVarChar, Value = item.FTVendorRequested },
                new SqlParameter() {ParameterName = "@FTBuyerRecommended", SqlDbType= SqlDbType.NVarChar, Value = item.FTBuyerRecommended },
                new SqlParameter() {ParameterName = "@ValidFromStart", SqlDbType= SqlDbType.NVarChar, Value = item.ValidFromStart},
                new SqlParameter() {ParameterName = "@ValidFromEnd", SqlDbType= SqlDbType.NVarChar, Value = item.ValidFromEnd },
                new SqlParameter() {ParameterName = "@ValidToStart", SqlDbType= SqlDbType.NVarChar, Value = item.ValidToStart },
                new SqlParameter() {ParameterName = "@ValidToEnd", SqlDbType= SqlDbType.NVarChar, Value = item.ValidToEnd },
                new SqlParameter() {ParameterName = "@ChangeInPrice", SqlDbType= SqlDbType.Float, Value = item.ChangeInPrice },
                new SqlParameter() {ParameterName = "@RBApplicable", SqlDbType= SqlDbType.NVarChar, Value = item.RBApplicable },
                new SqlParameter() {ParameterName = "@ApplicableForOpenPODesc", SqlDbType= SqlDbType.NVarChar, Value = item.ApplicableForOpenPODesc },
                new SqlParameter() {ParameterName = "@BudgetSOB", SqlDbType= SqlDbType.Int, Value = item.BudgetSOB },
                new SqlParameter() {ParameterName = "@PlannedSOB", SqlDbType= SqlDbType.Int, Value = item.PlannedSOB },
                new SqlParameter() {ParameterName = "@Model", SqlDbType= SqlDbType.NVarChar, Value = item.Model },
                new SqlParameter() {ParameterName = "@QntyPerTurbine", SqlDbType= SqlDbType.Int, Value = item.QntyPerTurbine },
                new SqlParameter() {ParameterName = "@COGS", SqlDbType= SqlDbType.Int, Value = item.COGS },
                new SqlParameter() {ParameterName = "@COGSContribution", SqlDbType= SqlDbType.Float, Value = item.COGSContribution },
                new SqlParameter() {ParameterName = "@LYPurchasseQnty", SqlDbType= SqlDbType.Int, Value = item.LYPurchasseQnty },
                new SqlParameter() {ParameterName = "@BPForMaterial", SqlDbType= SqlDbType.Float, Value = item.BPForMaterial },
                new SqlParameter() {ParameterName = "@PPQntyForFnYR", SqlDbType= SqlDbType.Int, Value = item.PPQntyForFnYR },
                new SqlParameter() {ParameterName = "@ExchangeRate", SqlDbType= SqlDbType.Float, Value = item.ExchangeRate },
                new SqlParameter() {ParameterName = "@AMDueToRecommendedPrice", SqlDbType= SqlDbType.Float, Value = item.AMDueToRecommendedPrice },
                new SqlParameter() {ParameterName = "@COMMODITY", SqlDbType= SqlDbType.NVarChar, Value = item.COMMODITY },
                new SqlParameter() {ParameterName = "@Commodity_Currency", SqlDbType= SqlDbType.NVarChar, Value = item.Commodity_Currency },
                new SqlParameter() {ParameterName = "@Commodity_UOM", SqlDbType= SqlDbType.NVarChar, Value = item.Commodity_UOM },
                new SqlParameter() {ParameterName = "@CommodityOldPrice", SqlDbType= SqlDbType.Float, Value = item.CommodityOldPrice },
                new SqlParameter() {ParameterName = "@CommodityNewPrice", SqlDbType= SqlDbType.Float, Value = item.CommodityNewPrice },
                new SqlParameter() {ParameterName = "@PercentageChange", SqlDbType= SqlDbType.Float, Value = item.PercentagePriceChange },
                new SqlParameter() {ParameterName = "@SelectedPOValues", SqlDbType= SqlDbType.VarChar, Value = item.SelectedPOValues },
                new SqlParameter() {ParameterName = "@CreatedBy", SqlDbType= SqlDbType.NVarChar, Value = _priceChange.CurrentUserId },
                };
                    _priceChange.PCMaterialID = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_MaterialDetails_PC", lstMaterialDetails);
                }


            }
            #endregion

            #region PC Price History Details
            if (_priceChange.PCMaterialID > 0)
            {
                foreach (var PriceHistory in _priceChange.PriceHistoryList)
                {
                    List<SqlParameter> lstPriceHistoryDetails = new List<SqlParameter>() {
                new SqlParameter() {ParameterName = "@PCPriceHistoryId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.PCPriceHistoryId },
                new SqlParameter() {ParameterName = "@PCDetailId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.PCDetailId },

                new SqlParameter() {ParameterName = "@BPCurrent", SqlDbType =SqlDbType.Float, Value= PriceHistory.PriceHistoryCurBasicPrice },
                new SqlParameter() {ParameterName = "@PQCurrent", SqlDbType = SqlDbType.Int, Value= PriceHistory.PriceHistoryCurQTY },
                new SqlParameter() {ParameterName = "@UOM", SqlDbType =SqlDbType.NVarChar, Value= PriceHistory.PriceHistoryUOM },
                new SqlParameter() {ParameterName = "@PriceHistoryFromDate", SqlDbType =SqlDbType.NVarChar,Value= PriceHistory.PriceHistoryFromDate },
                new SqlParameter() {ParameterName = "@CurrPriceHistoryTODate", SqlDbType =SqlDbType.NVarChar, Value= PriceHistory.PriceHistoryTODate },
                new SqlParameter() {ParameterName = "@CreatedBy", SqlDbType =SqlDbType.NVarChar, Value= _priceChange.CurrentUserId },
                };
                    _priceChange.PCPriceHistoryId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_PriceHistoryDetails_PC", lstPriceHistoryDetails);
                }

            }
            #endregion

            #region PC Cost Breakup
            if (_priceChange.PCPriceHistoryId > 0)
            {
                //if (_priceChange.CPTotal > 0 || _priceChange.CPTotal > 0)// If there is no Cost Break up then no need to add blank entry
                //{
                List<SqlParameter> lstPriceCostBreakup = new List<SqlParameter>() {
                        new SqlParameter() {ParameterName = "@PCCostBreakupId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.PCCostBreakupId },
                        new SqlParameter() {ParameterName = "@PCDetailId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.PCDetailId },
                        new SqlParameter() {ParameterName = "@CPRawMaterialCost", SqlDbType =SqlDbType.Float, Value= _priceChange.CPRawMaterialCost },
                        new SqlParameter() {ParameterName = "@NRPRawMaterialCost", SqlDbType =SqlDbType.Float, Value= _priceChange.NRPRawMaterialCost },
                        new SqlParameter() {ParameterName = "@CPManufacturingCost", SqlDbType =SqlDbType.Float, Value= _priceChange.CPManufacturingCost },
                        new SqlParameter() {ParameterName = "@NRPManufacturingCost", SqlDbType =SqlDbType.Float, Value= _priceChange.NRPManufacturingCost },
                        new SqlParameter() {ParameterName = "@CPLogisticsCost", SqlDbType =SqlDbType.Float, Value= _priceChange.CPLogisticsCost },
                        new SqlParameter() {ParameterName = "@NRPLogisticsCost", SqlDbType =SqlDbType.Float, Value= _priceChange.NRPLogisticsCost },
                        new SqlParameter() {ParameterName = "@CPPackagingCost", SqlDbType =SqlDbType.Float, Value= _priceChange.CPPackagingCost },
                        new SqlParameter() {ParameterName = "@NRPPackagingCost", SqlDbType =SqlDbType.Float, Value= _priceChange.NRPPackagingCost },
                        new SqlParameter() {ParameterName = "@CPOverhead", SqlDbType =SqlDbType.Float, Value= _priceChange.CPOverhead },
                        new SqlParameter() {ParameterName = "@NRPOverhead", SqlDbType =SqlDbType.Float, Value= _priceChange.NRPOverhead },
                        new SqlParameter() {ParameterName = "@CPTotal", SqlDbType =SqlDbType.Float, Value= _priceChange.CPTotal },
                        new SqlParameter() {ParameterName = "@NRPTotal", SqlDbType =SqlDbType.Float, Value= _priceChange.CPTotal },
                        new SqlParameter() {ParameterName = "@CreatedBy", SqlDbType =SqlDbType.NVarChar, Value= _priceChange.CurrentUserId },
                    };
                _priceChange.PCCostBreakupId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_CostBreakup_PC", lstPriceCostBreakup);
                //}
                //else {
                //    _priceChange.PCCostBreakupId = 1;
                //}

            }
            #endregion

            #region PC Approval Details
            if (_priceChange.PCCostBreakupId > 0)
            {
                foreach (var item in _priceChange.Approvals)
                {

                    List<SqlParameter> lstApprovalDetails = new List<SqlParameter>()
                    {
                new SqlParameter() {ParameterName = "@PCAprrovalDetailsId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.PCAprrovalDetailsId },
                new SqlParameter() {ParameterName = "@PCDetailId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.PCDetailId },
                new SqlParameter() {ParameterName = "@ApproverId", SqlDbType =SqlDbType.BigInt, Value= item.ApproverId },
                 new SqlParameter() {ParameterName = "@ApproverLevel", SqlDbType =SqlDbType.BigInt, Value= item.ApproverLevel },
                new SqlParameter() {ParameterName = "@ApproverName", SqlDbType =SqlDbType.NVarChar, Value= item.ApproverName },
                new SqlParameter() {ParameterName = "@ApproverEmail", SqlDbType =SqlDbType.NVarChar, Value= item.ApproverEmail },
                new SqlParameter() {ParameterName = "@ApproverDomainId", SqlDbType =SqlDbType.NVarChar, Value= item.ApproverDomainId },
                new SqlParameter() {ParameterName = "@CreatedBy", SqlDbType =SqlDbType.NVarChar, Value= _priceChange.CurrentUserId },
                };
                    _priceChange.PCAprrovalDetailsId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_AprrovalDetails_PC", lstApprovalDetails);


                }
            }
            #endregion

            #region PC Vertical Document Details
            if (_priceChange.PCAprrovalDetailsId > 0)
            {
                foreach (var item in _priceChange.lstFileUploadDetails_PC)
                {
                    List<SqlParameter> lstVerticalDocumentsDetails = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@PCVerticalDocumentId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.PCVerticalDocumentId },
                    new SqlParameter() {ParameterName = "@PCDetailId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.PCDetailId },
                    new SqlParameter() {ParameterName = "@VerticalID", SqlDbType =SqlDbType.Float, Value= _priceChange.VerticalID },
                    new SqlParameter() {ParameterName = "@FinalVerifierID", SqlDbType = SqlDbType.NVarChar, Value= _priceChange.FinalVerifierID },
                    new SqlParameter() {ParameterName = "@AttchDocName", SqlDbType =SqlDbType.NVarChar, Value= item.FileName },
                    new SqlParameter() {ParameterName = "@Desc", SqlDbType =SqlDbType.NVarChar, Value= item.Description },
                    new SqlParameter() {ParameterName = "@Keyword", SqlDbType =SqlDbType.NVarChar, Value= item.KeyWord },
                    new SqlParameter() {ParameterName = "@AttchDocPathName", SqlDbType =SqlDbType.NVarChar,Value= _priceChange.AttchDocPathName },
                    new SqlParameter() {ParameterName = "@Remarks", SqlDbType =SqlDbType.NVarChar, Value= _priceChange.Remarks },
                    new SqlParameter() {ParameterName = "@CreatedBy", SqlDbType =SqlDbType.NVarChar, Value= _priceChange.CurrentUserId },
                    };
                    _priceChange.PCVerticalDocumentId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_VerticalDocumentDetails_PC", lstVerticalDocumentsDetails);
                }

            }
            #endregion

            #region PC For Other Plant Details
            if (_priceChange.PCVerticalDocumentId > 0)
            {

                foreach (var item in _priceChange.PriceChangeForOtherPlant)
                {

                    List<SqlParameter> lstPCOtherPlantDeatils = new List<SqlParameter>() {
                        new SqlParameter() {ParameterName = "@PCOtherPlantDeatilsID", SqlDbType =SqlDbType.BigInt, Value= _priceChange.PCOtherPlantDeatilsID },
                        new SqlParameter() {ParameterName = "@PCDetailId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.PCDetailId },
                        new SqlParameter() {ParameterName = "@PlantOtherPlant", SqlDbType =SqlDbType.NVarChar, Value= item.PCFOPPlant},
                        new SqlParameter() {ParameterName = "@PurchaseORGOtherPlant", SqlDbType =SqlDbType.NVarChar, Value= item.PCFOPPurchaseOrg },
                        new SqlParameter() {ParameterName = "@MaterialCodeOtherPlant", SqlDbType =SqlDbType.NVarChar, Value= item.PCFOPMaterial },
                        new SqlParameter() {ParameterName = "@OtherPlant_Quantity", SqlDbType =SqlDbType.NVarChar, Value= item.PlantQuantity }
                };
                    _priceChange.PCOtherPlantDeatilsID = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_OtherPlantDetails_PC", lstPCOtherPlantDeatils);


                }
            }
            #endregion

        }

        public ClsResponse UpdatePriceChange(PriceChangeModel _priceChange)
        {
            ClsResponse res = new ClsResponse();
            SapPostingResponse PriceSAPPostingresponse = new SapPostingResponse();
            SqlConnection conn = SezConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();
            try
            {
                string NxtApprlevel = string.Empty;
                string NextApproverDomain = string.Empty;
                string ApproverRole = string.Empty;
                long NextApproverLevel = 0;
                //bool PriceSAPPostingresponse=false;

                if (_priceChange.Status == "5") //Approve Case
                {
                    NextApproverLevel = _priceChange.ApproverLevel + 1;
                    NxtApprlevel = NextApproverLevel.ToString();
                    var NextApprover = _priceChange.Approvals.Find(x => x.ApproverLevel == NxtApprlevel);
                    if (NextApprover != null)
                    {
                        NextApproverDomain = NextApprover.ApproverDomainId;
                        _priceChange.NextApproverEmail = NextApprover.ApproverEmail;
                        _priceChange.NextApproverName = NextApprover.ApproverName;
                        ApproverRole = "Approver";
                    }
                    else
                    {
                        _priceChange.Status = "7";  //Close Case
                        NextApproverDomain = "";
                        NextApproverLevel = 0;
                        ApproverRole = "Close Case";
                    }
                }
                else if (_priceChange.Status == "4") //Reject Case
                {
                    NextApproverDomain = "";
                    ApproverRole = "Reject Case";
                }
                else if (_priceChange.Status == "13") //Need Amendent
                {
                    int CreatedUser = _priceChange.lstApprovalHistory_PriceChange.Count - 1;
                    NextApproverDomain = _priceChange.lstApprovalHistory_PriceChange[CreatedUser].DomainId;
                    ApproverRole = "Need Amendent";
                }

                if (_priceChange.Status == "7")
                {
                    //SAP Posting
                    PriceSAPPostingresponse = this.PriceChange_SapPosting(_priceChange);

                }

                if ((_priceChange.Status != "7") || (_priceChange.Status == "7" && PriceSAPPostingresponse.IsSuccess))
                {
                    List<SqlParameter> lstManageRequest = new List<SqlParameter>()
                    {
                        new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.RequestId },
                        new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.Int, Value= ClsEnum.Process.Price_Change },
                        new SqlParameter() {ParameterName = "@Status", SqlDbType = SqlDbType.BigInt ,Value= _priceChange.Status },
                        new SqlParameter() {ParameterName= "@CurrUserId", SqlDbType= SqlDbType.NVarChar, Value = _priceChange.CurrentUserId },
                        new SqlParameter() {ParameterName= "@CurrUserName", SqlDbType= SqlDbType.NVarChar, Value = _priceChange.UserName },
                        new SqlParameter() {ParameterName= "@CurrUserEmail", SqlDbType= SqlDbType.NVarChar, Value = _priceChange.CurrentUserEmailId },
                        new SqlParameter() {ParameterName= "@NextUser", SqlDbType= SqlDbType.NVarChar, Value = NextApproverDomain},
                        new SqlParameter() { ParameterName = "@ApproverLevel", SqlDbType = SqlDbType.NVarChar, Value = _priceChange.ApproverLevel},
                        new SqlParameter() { ParameterName = "@NextApproverLevel", SqlDbType = SqlDbType.BigInt, Value =  NextApproverLevel },
                        new SqlParameter() {ParameterName= "@Remarks", SqlDbType= SqlDbType.NVarChar, Value = _priceChange.Remarks },
                    };
                    _priceChange.RequestId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_ManageRequest_PC", lstManageRequest);

                    #region PC Vertical Document Details
                    if (_priceChange.lstFileUploadDetails_PC.Count > 0)
                    {
                        foreach (var item in _priceChange.lstFileUploadDetails_PC)
                        {
                            List<SqlParameter> lstFileUplodDetails = new List<SqlParameter>() {
                    new SqlParameter() {ParameterName = "@PCVerticalDocumentId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.PCVerticalDocumentId },
                    new SqlParameter() {ParameterName = "@PCDetailId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.PCDetailId },
                    new SqlParameter() {ParameterName = "@VerticalID", SqlDbType =SqlDbType.Float, Value= _priceChange.VerticalID },
                    new SqlParameter() {ParameterName = "@FinalVerifierID", SqlDbType = SqlDbType.NVarChar, Value= _priceChange.FinalVerifierID },
                    new SqlParameter() {ParameterName = "@AttchDocName", SqlDbType =SqlDbType.NVarChar, Value= item.FileName },
                    new SqlParameter() {ParameterName = "@Desc", SqlDbType =SqlDbType.NVarChar, Value= item.Description },
                    new SqlParameter() {ParameterName = "@Keyword", SqlDbType =SqlDbType.NVarChar, Value= item.KeyWord },
                    //new SqlParameter() {ParameterName = "@AttchDocPathName", SqlDbType =SqlDbType.NVarChar,Value= _priceChange.lstFileUploadDetails_PC },
                    new SqlParameter() {ParameterName = "@AttchDocPathName", SqlDbType =SqlDbType.NVarChar,Value= "" },
                    new SqlParameter() {ParameterName = "@Remarks", SqlDbType =SqlDbType.NVarChar, Value= _priceChange.Remarks },
                    new SqlParameter() {ParameterName = "@CreatedBy", SqlDbType =SqlDbType.NVarChar, Value= _priceChange.CurrentUserId },
                    };
                            _priceChange.PCVerticalDocumentId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_VerticalDocumentDetails_App_PC", lstFileUplodDetails);
                        }

                    }
                    #endregion

                    res.IsSuccess = "success";
                    sqlTrans.Commit();

                    MailConfig objmail = new MailConfig();
                    objmail.SendMailForPriceChange(_priceChange);
                }
                else
                {
                    res.IsSuccess = "error";
                    res.sMessage = PriceSAPPostingresponse.sMessage;
                }

                //if (_priceChange.Status == "7")
                //{
                //    //SAP Posting
                //    this.PriceChange_SapPosting(_priceChange);
                //}

            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                res.IsSuccess = "error";
                res.sMessage = ex.Message;
            }
            return res;
        }
        //Need Amedment
        public ClsResponse SubmitNeedAmedmentPriceChange(PriceChangeModel _priceChange)
        {
            ClsResponse res = new ClsResponse();
            SqlConnection conn = SezConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();
            _priceChange.Status = "9";
            try
            {

                List<SqlParameter> lstManageRequest = new List<SqlParameter>()
                    {
                       new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.RequestId },
                        new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.Int, Value= ClsEnum.Process.Price_Change },
                        new SqlParameter() {ParameterName = "@Status", SqlDbType = SqlDbType.Int , Value= _priceChange.Status },
                        new SqlParameter() {ParameterName= "@CurrUserId", SqlDbType= SqlDbType.NVarChar, Value = _priceChange.CurrentUserId },
                        new SqlParameter() {ParameterName= "@CurrUserName", SqlDbType= SqlDbType.NVarChar, Value = _priceChange.UserName },
                        new SqlParameter() {ParameterName= "@CurrUserEmail", SqlDbType= SqlDbType.NVarChar, Value = _priceChange.CurrentUserEmailId },
                        new SqlParameter() {ParameterName= "@NextUser", SqlDbType= SqlDbType.NVarChar, Value = _priceChange.Approvals[0].ApproverDomainId },
                         new SqlParameter() { ParameterName = "@ApproverLevel", SqlDbType = SqlDbType.NVarChar, Value =  0 },
                         new SqlParameter() { ParameterName = "@NextApproverLevel", SqlDbType = SqlDbType.BigInt, Value =  1 },
                         new SqlParameter() {ParameterName= "@Remarks", SqlDbType= SqlDbType.NVarChar, Value = _priceChange.Remarks },
                    };
                _priceChange.RequestId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_ManageRequest_PC", lstManageRequest);

                this.addUpdateNeedAmedmentPriceDetail(_priceChange, conn, sqlTrans);

                res.IsSuccess = "success";
                sqlTrans.Commit();

                MailConfig objmail = new MailConfig();
                objmail.SendMailForPriceChange(_priceChange);

            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                res.IsSuccess = "error";
                res.sMessage = ex.Message;
            }
            return res;
        }

        private void addUpdateNeedAmedmentPriceDetail(PriceChangeModel _priceChange, SqlConnection conn, SqlTransaction sqlTrans)
        {
            string JsonFileUploadList = string.Empty;
            string JsonApprovalList = string.Empty;
            for (int i = 0; i < _priceChange.Approvals.Count; i++) //Set Approver Level
            {
                var ApproverLevel = i + 1;
                _priceChange.Approvals[i].ApproverLevel = ApproverLevel.ToString();

            }
            //#region PC Details
            //List<SqlParameter> lstPriceDetails = new List<SqlParameter>() {
            //    new SqlParameter() {ParameterName = "@PCDetailId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.PCDetailId },
            //    new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.RequestId },
            //    new SqlParameter() {ParameterName = "@TYPE", SqlDbType =SqlDbType.NVarChar, Value= _priceChange.TYPE },
            //    new SqlParameter() {ParameterName = "@UserName", SqlDbType = SqlDbType.NVarChar, Value= _priceChange.UserName },
            //    new SqlParameter() {ParameterName = "@PurchaseOrg", SqlDbType =SqlDbType.Int, Value= _priceChange.PurchaseOrg },//change parameter add int value
            //    new SqlParameter() {ParameterName = "@CompanyCode", SqlDbType =SqlDbType.Int, Value= _priceChange.CompanyCode },
            //    new SqlParameter() {ParameterName = "@PlantCode", SqlDbType =SqlDbType.Int, Value= _priceChange.Plant },
            //    new SqlParameter() {ParameterName = "@RequestFor", SqlDbType =SqlDbType.NVarChar, Value= _priceChange.rbRequestFor },
            //    new SqlParameter() {ParameterName = "@VendorCode", SqlDbType =SqlDbType.Int, Value= _priceChange.VendorCode },
            //    new SqlParameter() {ParameterName = "@VendorName", SqlDbType =SqlDbType.NVarChar, Value= _priceChange.VendorName },
            //    new SqlParameter() {ParameterName= "@CreatedBy", SqlDbType= SqlDbType.NVarChar, Value = _priceChange.CurrentUserId },
            //};
            //_priceChange.PCDetailId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_PCDetail_PC", lstPriceDetails);
            //#endregion

            #region PC Material Details
            if (_priceChange.PCDetailId > 0)
            {
                if (_priceChange.MaterialDetails != null)
                {
                    foreach (var item in _priceChange.MaterialDetails)
                    {
                        List<SqlParameter> lstMaterialDetails = new List<SqlParameter>() {
                new SqlParameter() {ParameterName = "@PCMaterialID", SqlDbType =SqlDbType.BigInt, Value= item.MaterialId },
                new SqlParameter() {ParameterName = "@PCDetailId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.PCDetailId },
                new SqlParameter() {ParameterName = "@MaterialCode", SqlDbType =SqlDbType.NVarChar, Value= item.MaterialName },
                new SqlParameter() {ParameterName = "@MaterialName", SqlDbType = SqlDbType.NVarChar, Value= item.MaterialName },
                new SqlParameter() {ParameterName = "@Description", SqlDbType =SqlDbType.NVarChar, Value= item.Description },
                new SqlParameter() {ParameterName = "@UOM", SqlDbType =SqlDbType.NVarChar,Value= item.UOM },
                new SqlParameter() {ParameterName = "@Currency", SqlDbType =SqlDbType.NVarChar, Value= item.Currency },
                new SqlParameter() {ParameterName = "@ReasonPriceChange", SqlDbType =SqlDbType.NVarChar, Value= item.ReasonPriceChange },
                new SqlParameter() {ParameterName = "@BPCurrent", SqlDbType =SqlDbType.Float, Value= item.BPCurrent },
                new SqlParameter() {ParameterName = "@BPVendorRequested", SqlDbType= SqlDbType.Float, Value = item.BPVendorRequested },
                new SqlParameter() {ParameterName = "@BPBuyerRecommended", SqlDbType= SqlDbType.Float, Value = item.BPBuyerRecommended },
                new SqlParameter() {ParameterName = "@PQCurrent", SqlDbType= SqlDbType.Int, Value = item.PQCurrent },
                new SqlParameter() {ParameterName = "@PQVendorRequested", SqlDbType= SqlDbType.Int, Value = item.PQVendorRequested },
                new SqlParameter() {ParameterName = "@PQBuyerRecommended", SqlDbType= SqlDbType.Int, Value = item.PQBuyerRecommended },
                new SqlParameter() {ParameterName = "@PTCurrent", SqlDbType= SqlDbType.NVarChar, Value = item.PTCurrent },
                new SqlParameter() {ParameterName = "@PTVendorRequested", SqlDbType= SqlDbType.NVarChar, Value = item.PTVendorRequested },
                new SqlParameter() {ParameterName = "@PTBuyerRecommended", SqlDbType= SqlDbType.NVarChar, Value = item.PTBuyerRecommended },
                new SqlParameter() {ParameterName = "@FTCurrent", SqlDbType= SqlDbType.NVarChar, Value = item.FTCurrent },
                new SqlParameter() {ParameterName = "@FTVendorRequested", SqlDbType= SqlDbType.NVarChar, Value = item.FTVendorRequested },
                new SqlParameter() {ParameterName = "@FTBuyerRecommended", SqlDbType= SqlDbType.NVarChar, Value = item.FTBuyerRecommended },
                new SqlParameter() {ParameterName = "@ValidFromStart", SqlDbType= SqlDbType.NVarChar, Value = item.ValidFromStart },
                new SqlParameter() {ParameterName = "@ValidFromEnd", SqlDbType= SqlDbType.NVarChar, Value = item.ValidFromEnd },
                new SqlParameter() {ParameterName = "@ValidToStart", SqlDbType= SqlDbType.NVarChar, Value = item.ValidToStart },
                new SqlParameter() {ParameterName = "@ValidToEnd", SqlDbType= SqlDbType.NVarChar, Value = item.ValidToEnd },
                new SqlParameter() {ParameterName = "@ChangeInPrice", SqlDbType= SqlDbType.Float, Value = item.ChangeInPrice },
                new SqlParameter() {ParameterName = "@RBApplicable", SqlDbType= SqlDbType.NVarChar, Value = item.RBApplicable },
                new SqlParameter() {ParameterName = "@ApplicableForOpenPODesc", SqlDbType= SqlDbType.NVarChar, Value = item.ApplicableForOpenPODesc },
                new SqlParameter() {ParameterName = "@BudgetSOB", SqlDbType= SqlDbType.Int, Value = item.BudgetSOB },
                new SqlParameter() {ParameterName = "@PlannedSOB", SqlDbType= SqlDbType.Int, Value = item.PlannedSOB },
                new SqlParameter() {ParameterName = "@Model", SqlDbType= SqlDbType.NVarChar, Value = item.Model },
                new SqlParameter() {ParameterName = "@QntyPerTurbine", SqlDbType= SqlDbType.Int, Value = item.QntyPerTurbine },
                new SqlParameter() {ParameterName = "@COGS", SqlDbType= SqlDbType.Int, Value = item.COGS },
                new SqlParameter() {ParameterName = "@COGSContribution", SqlDbType= SqlDbType.Float, Value = item.COGSContribution },
                new SqlParameter() {ParameterName = "@LYPurchasseQnty", SqlDbType= SqlDbType.Int, Value = item.LYPurchasseQnty },
                new SqlParameter() {ParameterName = "@BPForMaterial", SqlDbType= SqlDbType.Float, Value = item.BPForMaterial },
                new SqlParameter() {ParameterName = "@PPQntyForFnYR", SqlDbType= SqlDbType.Int, Value = item.PPQntyForFnYR },
                new SqlParameter() {ParameterName = "@ExchangeRate", SqlDbType= SqlDbType.Float, Value = item.ExchangeRate },
                new SqlParameter() {ParameterName = "@AMDueToRecommendedPrice", SqlDbType= SqlDbType.Float, Value = item.AMDueToRecommendedPrice },
                new SqlParameter() {ParameterName = "@COMMODITY", SqlDbType= SqlDbType.NVarChar, Value = item.COMMODITY },
                new SqlParameter() {ParameterName = "@Commodity_Currency", SqlDbType= SqlDbType.NVarChar, Value = item.Commodity_Currency },
                new SqlParameter() {ParameterName = "@Commodity_UOM", SqlDbType= SqlDbType.NVarChar, Value = item.Commodity_UOM },
                new SqlParameter() {ParameterName = "@CommodityOldPrice", SqlDbType= SqlDbType.Float, Value = item.CommodityOldPrice },
                new SqlParameter() {ParameterName = "@CommodityNewPrice", SqlDbType= SqlDbType.Float, Value = item.CommodityNewPrice },
                new SqlParameter() {ParameterName = "@PercentageChange", SqlDbType= SqlDbType.Float, Value = item.PercentagePriceChange },
                new SqlParameter() {ParameterName = "@SelectedPOValues", SqlDbType= SqlDbType.VarChar, Value = item.SelectedPOValues },
                new SqlParameter() {ParameterName = "@CreatedBy", SqlDbType= SqlDbType.NVarChar, Value = _priceChange.CurrentUserId },
                };
                        _priceChange.PCMaterialID = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_MaterialDetails_PC", lstMaterialDetails);
                    }

                }
            }
            #endregion

            #region PC Price History Details
            //if (_priceChange.PCMaterialID > 0)
            //{
            //    foreach (var PriceHistory in _priceChange.PriceHistoryList)
            //    {
            //        List<SqlParameter> lstPriceHistoryDetails = new List<SqlParameter>() {
            //    new SqlParameter() {ParameterName = "@PCPriceHistoryId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.PCPriceHistoryId },
            //    new SqlParameter() {ParameterName = "@PCDetailId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.PCDetailId },

            //    new SqlParameter() {ParameterName = "@BPCurrent", SqlDbType =SqlDbType.Float, Value= PriceHistory.PriceHistoryCurBasicPrice },
            //    new SqlParameter() {ParameterName = "@PQCurrent", SqlDbType = SqlDbType.Int, Value= PriceHistory.PriceHistoryCurQTY },
            //    new SqlParameter() {ParameterName = "@UOM", SqlDbType =SqlDbType.NVarChar, Value= PriceHistory.PriceHistoryUOM },
            //    new SqlParameter() {ParameterName = "@PriceHistoryFromDate", SqlDbType =SqlDbType.NVarChar,Value= PriceHistory.PriceHistoryFromDate },
            //    new SqlParameter() {ParameterName = "@CurrPriceHistoryTODate", SqlDbType =SqlDbType.NVarChar, Value= PriceHistory.PriceHistoryTODate },
            //    new SqlParameter() {ParameterName = "@CreatedBy", SqlDbType =SqlDbType.NVarChar, Value= _priceChange.CurrentUserId },
            //    };
            //        _priceChange.PCPriceHistoryId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_PriceHistoryDetails_PC", lstPriceHistoryDetails);
            //    }

            //}
            #endregion



            #region PC Cost Breakup
            if (_priceChange.PCDetailId > 0)
            {
                List<SqlParameter> lstPriceCostBreakup = new List<SqlParameter>() {
                new SqlParameter() {ParameterName = "@PCCostBreakupId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.PCCostBreakupId },
                new SqlParameter() {ParameterName = "@PCDetailId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.PCDetailId },
                new SqlParameter() {ParameterName = "@CPRawMaterialCost", SqlDbType =SqlDbType.Float, Value= _priceChange.CPRawMaterialCost },
                new SqlParameter() {ParameterName = "@NRPRawMaterialCost", SqlDbType =SqlDbType.Float, Value= _priceChange.NRPRawMaterialCost },
                new SqlParameter() {ParameterName = "@CPManufacturingCost", SqlDbType =SqlDbType.Float, Value= _priceChange.CPManufacturingCost },
                new SqlParameter() {ParameterName = "@NRPManufacturingCost", SqlDbType =SqlDbType.Float, Value= _priceChange.NRPManufacturingCost },
                new SqlParameter() {ParameterName = "@CPLogisticsCost", SqlDbType =SqlDbType.Float, Value= _priceChange.CPLogisticsCost },
                new SqlParameter() {ParameterName = "@NRPLogisticsCost", SqlDbType =SqlDbType.Float, Value= _priceChange.NRPLogisticsCost },
                new SqlParameter() {ParameterName = "@CPPackagingCost", SqlDbType =SqlDbType.Float, Value= _priceChange.CPPackagingCost },
                new SqlParameter() {ParameterName = "@NRPPackagingCost", SqlDbType =SqlDbType.Float, Value= _priceChange.NRPPackagingCost },
                new SqlParameter() {ParameterName = "@CPOverhead", SqlDbType =SqlDbType.Float, Value= _priceChange.CPOverhead },
                new SqlParameter() {ParameterName = "@NRPOverhead", SqlDbType =SqlDbType.Float, Value= _priceChange.NRPOverhead },
                new SqlParameter() {ParameterName = "@CPTotal", SqlDbType =SqlDbType.Float, Value= _priceChange.CPTotal },
                new SqlParameter() {ParameterName = "@NRPTotal", SqlDbType =SqlDbType.Float, Value= _priceChange.NRPTotal },
                new SqlParameter() {ParameterName = "@CreatedBy", SqlDbType =SqlDbType.NVarChar, Value= _priceChange.CurrentUserId },
              };
                _priceChange.PCCostBreakupId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_CostBreakup_PC", lstPriceCostBreakup);
            }
            #endregion

            #region PC Approval Details
            if (_priceChange.PCCostBreakupId > 0)
            {
                //Insert File Attachment

                if (_priceChange.Approvals != null && _priceChange.Approvals.Count > 0)
                {
                    JsonApprovalList = JsonConvert.SerializeObject(_priceChange.Approvals);
                }
                if (JsonApprovalList != "")
                {
                    List<SqlParameter> remparam_File = new List<SqlParameter>()
                    {
                    new SqlParameter() {ParameterName = "@PCDetailId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.PCDetailId },
                    new SqlParameter() {ParameterName = "@JsonApprovalList", SqlDbType =SqlDbType.NVarChar, Value= JsonApprovalList},
                    };
                    int icount = Convert.ToInt32(SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_PC_NeedAmendment_ApprovalDetails", remparam_File));
                }
            }
            #endregion

            #region PC Vertical Document Details
            if (_priceChange.PCCostBreakupId > 0)
            {
                //Insert File Attachment

                if (_priceChange.lstFileUploadDetails_PC != null && _priceChange.lstFileUploadDetails_PC.Count > 0)
                {
                    JsonFileUploadList = JsonConvert.SerializeObject(_priceChange.lstFileUploadDetails_PC);
                }
                if (JsonFileUploadList != "")
                {
                    List<SqlParameter> remparam_File = new List<SqlParameter>()
                    {
                    new SqlParameter() {ParameterName = "@PCDetailId", SqlDbType =SqlDbType.BigInt, Value= _priceChange.PCDetailId },
                    new SqlParameter() {ParameterName = "@JsonFileUploadList", SqlDbType =SqlDbType.NVarChar, Value= JsonFileUploadList},
                    };
                    int icount = Convert.ToInt32(SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_PC_NeedAmendment_FileAttachment", remparam_File));
                }

            }
            #endregion

        }

        public List<PaymentTermModel> GetPaymentTerm(string TermCode)
        {
            List<PaymentTermModel> lstTerms = new List<PaymentTermModel>();
            List<SqlParameter> Iparam = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@TermCode", SqlDbType = SqlDbType.NVarChar, Value = TermCode }
            };
            var dt = SAPHRConnection.ExecuteReader("Usp_Get_PaymentTerms_PC", Iparam);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    PaymentTermModel objbank = new PaymentTermModel();
                    objbank.TermCode = dr["TermCode"].ToString();
                    //objbank.TermName = dr["TermName"].ToString();
                    objbank.TermName = dr["TermCode"].ToString() + '(' + dr["TermName"] + ')';
                    lstTerms.Add(objbank);
                }
            }
            return lstTerms;
        }

        public List<ApprovalHistory_PriceChange> GetApprovalHistory_PriceChange(long RequestId)
        {
            List<ApprovalHistory_PriceChange> lstAppHistory = new List<ApprovalHistory_PriceChange>();
            try
            {

                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[USP_Get_PC_HistoryDetails]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        lstAppHistory = new List<ApprovalHistory_PriceChange>();
                        while (dr.Read())
                        {
                            lstAppHistory.Add(new ApprovalHistory_PriceChange
                            {
                                Status = Convert.ToString(dr["Status"]),
                                EmpName = Convert.ToString(dr["EmpName"]),
                                Remarks = Convert.ToString(dr["Remarks"]),
                                DomainId = Convert.ToString(dr["DomainId"]),
                                CreatedOn = Convert.ToString(dr["CreatedOn"]),
                                Email = Convert.ToString(dr["Email"]),
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lstAppHistory = null;
            }
            return lstAppHistory;
        }

        public string CheckUserAuthentication(string DomainId, string SelectType)
        {
            string IsAuthenticate = "0";
            try
            {
                List<SqlParameter> Iparam = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@DomainId", SqlDbType =SqlDbType.NVarChar, Value= DomainId },
                    new SqlParameter() {ParameterName = "@SelectType", SqlDbType =SqlDbType.NVarChar, Value= SelectType },
                };
                DataTable dt = SezConn.ExecuteReader("Usp_CheckUserAuthentication_PC", Iparam);

                if (dt.Rows.Count > 0)
                {
                    //IsAuthenticate = Convert.ToInt16(dt.Rows[0]["IsAutheticate"].ToString());
                    IsAuthenticate = dt.Rows[0]["IsAutheticate"].ToString();
                }
            }
            catch (Exception ex)
            {

            }
            return IsAuthenticate;
        }


        public MaterialList GetMaterialDetails_MTCodeWise(int MaterialId)
        {
            MaterialList MaterialDtl = new MaterialList();
            try
            {

                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[Usp_Get_MaterialDetails_MTCodeWise_PC]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@MaterialId", MaterialId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {

                        while (dr.Read())
                        {
                            //RequestFor
                            MaterialDtl.MaterialId = Convert.ToInt32(dr["PC_Material_Id"]);
                            MaterialDtl.MaterialName = dr["Material_Name"].ToString();
                            MaterialDtl.Description = dr["Material_Desc"].ToString();
                            MaterialDtl.UOM = dr["Material_UOM"].ToString();
                            MaterialDtl.Currency = dr["Material_Currency"].ToString();
                            MaterialDtl.ReasonPriceChange = dr["Material_ReasonForPriceChange"].ToString();

                            //BP
                            MaterialDtl.BPCurrent = Convert.ToDouble(dr["BasicPrice_Current"]);
                            MaterialDtl.BPVendorRequested = Convert.ToDouble(dr["BasicPrice_VendorRequested"]);
                            MaterialDtl.BPBuyerRecommended = Convert.ToDouble(dr["BasicPrice_BuyerRecommended"]);


                            MaterialDtl.PQCurrent = Convert.ToInt32(dr["PerQuantity_Current"]);
                            MaterialDtl.PQVendorRequested = Convert.ToInt32(dr["PerQuantity_VendorRequested"]);
                            MaterialDtl.PQBuyerRecommended = Convert.ToInt32(dr["PerQuantity_BuyerRecommended"]);

                            MaterialDtl.PTCurrent = dr["PaymentTerm_Current"].ToString();
                            MaterialDtl.PTVendorRequested = dr["PaymentTerm_VendorRequested"].ToString();
                            MaterialDtl.PTBuyerRecommended = dr["PaymentTerm_BuyerRecommended"].ToString();

                            MaterialDtl.FTCurrent = dr["FrightTerm_Current"].ToString();
                            MaterialDtl.FTVendorRequested = dr["FrightTerm_VendorRequested"].ToString();
                            MaterialDtl.FTBuyerRecommended = dr["FrightTerm_BuyerRecommended"].ToString();

                            //MaterialDtl.ValidFromStart = Convert.ToDateTime(dr["ValidFrom_Start"]);
                            //MaterialDtl.ValidFromEnd = Convert.ToDateTime(dr["ValidFrom_End"]);
                            //MaterialDtl.ValidToStart = Convert.ToDateTime(dr["ValidTo_Start"]);
                            //MaterialDtl.ValidToEnd = Convert.ToDateTime(dr["ValidTo_End"]);

                            MaterialDtl.ValidFromStart = dr["ValidFrom_Start"].ToString();
                            MaterialDtl.ValidFromEnd = dr["ValidFrom_End"].ToString();
                            MaterialDtl.ValidToStart = dr["ValidTo_Start"].ToString();
                            MaterialDtl.ValidToEnd = dr["ValidTo_End"].ToString();


                            MaterialDtl.ChangeInPrice = Convert.ToInt64(dr["PerChange_In_Price"]);
                            MaterialDtl.RBApplicable = dr["Applicable_For_Open_PO"].ToString();
                            MaterialDtl.ApplicableForOpenPODesc = Convert.ToString(dr["Applicable_For_Open_PO_Desc"]);
                            MaterialDtl.BudgetSOB = Convert.ToInt32(dr["Budget_SOB"]);
                            MaterialDtl.PlannedSOB = Convert.ToInt32(dr["Planned_SOB"]);
                            MaterialDtl.Model = dr["Model"].ToString();
                            MaterialDtl.QntyPerTurbine = Convert.ToInt32(dr["Qty_Per_Turbine"]);
                            MaterialDtl.COGS = Convert.ToInt32(dr["COGS"]);
                            MaterialDtl.COGSContribution = Convert.ToDecimal(dr["COGS_Percentage"]);

                            MaterialDtl.LYPurchasseQnty = Convert.ToInt32(dr["LastYear_Pur_Qty"]);
                            MaterialDtl.BPForMaterial = Convert.ToInt32(dr["Budget_Price"]);

                            MaterialDtl.PPQntyForFnYR = Convert.ToInt32(dr["Planned_Pur_Qty"]);
                            MaterialDtl.ExchangeRate = Convert.ToInt32(dr["Excahge_Rate"]);
                            MaterialDtl.AMDueToRecommendedPrice = Convert.ToInt32(dr["Annual_Impact"]);

                            MaterialDtl.COMMODITY = Convert.ToInt32(dr["COMMODITY"]);
                            MaterialDtl.Commodity_Currency = dr["Commodity_Currency"].ToString();
                            MaterialDtl.Commodity_UOM = dr["Commodity_UOM"].ToString();

                            MaterialDtl.CommodityOldPrice = Convert.ToInt32(dr["Commodity_OldPrice"]);
                            MaterialDtl.CommodityNewPrice = Convert.ToInt32(dr["Commodity_NewPrice"]);
                            MaterialDtl.PercentagePriceChange = Convert.ToInt32(dr["Commodity_PriceChange"]);
                            MaterialDtl.SelectedPOValues = dr["SelectedPOValues"].ToString();
                        }
                    }

                    string[] MaterialName = MaterialDtl.MaterialName.Split('(');
                    string MaterialCode = MaterialName[0].ToString().Trim();

                    //Get Other Plant Details
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[Usp_Get_MaterialDetails_OtherPlantDetails_PC]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@MaterialCode", MaterialCode);
                    SqlCmd.Parameters.AddWithValue("@MaterialId", MaterialId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {

                        MaterialDtl.PriceChangeForOtherPlant = new List<PriceChangeForOtherPlants>();
                        while (dr.Read())
                        {
                            MaterialDtl.PriceChangeForOtherPlant.Add(new PriceChangeForOtherPlants
                            {
                                PCFOPPlant = Convert.ToString(dr["Plant_OtherPlant"]),
                                PCFOPPurchaseOrg = Convert.ToString(dr["PurchaseORG_OtherPlant"]),
                                PCFOPMaterial = Convert.ToString(dr["PC_Material_Id"]),
                                PlantQuantity = Convert.ToString(dr["OtherPlant_Quantity"]),

                            });
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                MaterialDtl = null;
            }
            return MaterialDtl;
        }

        public PriceChangeModel GetPriceDetails(string RequestId)
        {
            PriceChangeModel lstPriceDetails = new PriceChangeModel();
            try
            {
                //new

                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[Usp_Get_PriceDetails_PC]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequetID", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            lstPriceDetails.PCDetailId = Convert.ToInt32(dr["PCDetailId"]);
                            lstPriceDetails.ApproverLevel = Convert.ToInt32(dr["ApproverLevel"]);
                            lstPriceDetails.CompanyCode = Convert.ToInt32(dr["CompCode"].ToString());
                            lstPriceDetails.CompName = dr["CompName"].ToString();
                            lstPriceDetails.TYPE = dr["PC_Type"].ToString();
                            lstPriceDetails.UserName = dr["Requestor"].ToString();
                            lstPriceDetails.PurchaseOrgCode = dr["OrgCode"].ToString();
                            lstPriceDetails.PurchaseOrg = dr["OrgName"].ToString();
                            lstPriceDetails.PlantCode = dr["Plant_Code"].ToString();
                            lstPriceDetails.PlantName = dr["PlantName"].ToString();
                            lstPriceDetails.rbRequestFor = dr["Request_For"].ToString();
                            lstPriceDetails.VendorName = dr["Vendor_Name"].ToString();
                            lstPriceDetails.VendorCode = Convert.ToInt32(dr["Vendor_Code"]);
                            //CostBreakup

                            lstPriceDetails.PCCostBreakupId = Convert.ToInt64(dr["PC_CostBrkUp_Id"]);
                            lstPriceDetails.CPRawMaterialCost = Convert.ToInt64(dr["RowMaterial_CurrentPrice"]);
                            lstPriceDetails.NRPRawMaterialCost = Convert.ToInt64(dr["RowMaterial_NewPrice"]);

                            lstPriceDetails.CPManufacturingCost = Convert.ToInt64(dr["Manufacturing_CurrentPrice"]);
                            lstPriceDetails.NRPManufacturingCost = Convert.ToInt64(dr["Manufacturing_NewPrice"]);

                            lstPriceDetails.CPLogisticsCost = Convert.ToInt64(dr["Logistic_CurrentPrice"]);
                            lstPriceDetails.NRPLogisticsCost = Convert.ToInt64(dr["Logistic_NewPrice"]);

                            lstPriceDetails.CPPackagingCost = Convert.ToInt64(dr["Packaging_CurrentPrice"]);
                            lstPriceDetails.NRPPackagingCost = Convert.ToInt64(dr["Packaging_NewPrice"]);

                            lstPriceDetails.CPOverhead = Convert.ToInt64(dr["OverHead_CurrentPrice"]);
                            lstPriceDetails.NRPOverhead = Convert.ToInt64(dr["OverHead_NewPrice"]);


                        }

                        dr.NextResult();
                        while (dr.Read())
                        {
                            lstPriceDetails.TotalAnnualImpactPrice = Convert.ToDecimal((dr["TotalAnnualImpactPrice"]));
                        }


                    }

                    //Material Details
                    SqlCon.Close(); SqlCon.Open();

                    SqlCmd = new SqlCommand("[dbo].[Usp_Get_MaterialDetails_PC]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequetID", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        lstPriceDetails.MaterialDetails = new List<MaterialList>();
                        while (dr.Read())
                        {
                            lstPriceDetails.MaterialDetails.Add(new MaterialList
                            {
                                MaterialId = Convert.ToInt32(dr["PC_Material_Id"]),
                                PurchageOrgName = Convert.ToString(dr["PurOrg_Code"]) + ' ' + '(' + Convert.ToString(dr["OrgName"]) + ')',
                                PlantName = Convert.ToString(dr["Plant_Code"]) + ' ' + '(' + Convert.ToString(dr["PlantName"]) + ')',
                                MaterialName = Convert.ToString(dr["Material_Name"]),
                                VendorName = Convert.ToString(dr["Vendor_Code"]) + ' ' + '(' + Convert.ToString(dr["Vendor_Name"]) + ')',
                                //ValidFromStart = Convert.ToDateTime(dr["ValidFrom_Start"]),
                                //ValidFromEnd = Convert.ToDateTime(dr["ValidFrom_End"]),
                                //ValidToStart = Convert.ToDateTime(dr["ValidTo_Start"]),
                                //ValidToEnd = Convert.ToDateTime(dr["ValidTo_End"]),
                                ValidFromStart = dr["ValidFrom_Start"].ToString(),
                                ValidFromEnd = dr["ValidFrom_End"].ToString(),
                                ValidToStart = dr["ValidTo_Start"].ToString(),
                                ValidToEnd = dr["ValidTo_End"].ToString(),

                                BPCurrent = Convert.ToDouble(dr["BasicPrice_Current"]),
                                BPVendorRequested = Convert.ToDouble(dr["BasicPrice_VendorRequested"]),
                                BPBuyerRecommended = Convert.ToDouble(dr["BasicPrice_BuyerRecommended"]),
                                QntyPerTurbine = Convert.ToInt32(dr["PerQuantity_Current"]),
                                PPQntyForFnYR = Convert.ToInt32(dr["Planned_Pur_Qty"]),
                                //objOrg.OrgName = dr["OrgCode"].ToString() + ' ' + '(' + dr["OrgName"].ToString() + ')';


                            });

                        }
                    }
                    //Close

                    SqlCon.Close(); SqlCon.Open();

                    SqlCmd = new SqlCommand("[dbo].[Usp_Get_ApproverDetails_PC]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequetID", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        lstPriceDetails.Approvals = new List<ApprovalList>();
                        while (dr.Read())
                        {
                            lstPriceDetails.Approvals.Add(new ApprovalList
                            {
                                ApproverLevel = Convert.ToString(dr["Approval_Level"]),
                                ApproverName = Convert.ToString(dr["Approval_Name"]),
                                ApproverEmail = Convert.ToString(dr["Approval_Email_Id"]),
                                ApproverDomainId = Convert.ToString(dr["Approval_Domain_Id"]),

                            });

                        }
                    }


                    //History
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[USP_Get_PC_HistoryDetails]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        lstPriceDetails.lstApprovalHistory_PriceChange = new List<ApprovalHistory_PriceChange>();
                        while (dr.Read())
                        {
                            lstPriceDetails.lstApprovalHistory_PriceChange.Add(new ApprovalHistory_PriceChange
                            {
                                Status = Convert.ToString(dr["Status"]),
                                EmpName = Convert.ToString(dr["EmpName"]),
                                Remarks = Convert.ToString(dr["Remarks"]),
                                DomainId = Convert.ToString(dr["DomainId"]),
                                CreatedOn = Convert.ToString(dr["CreatedOn"]),
                                Email = Convert.ToString(dr["Email"]),


                            });

                        }
                    }

                    //File Attachment
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[USP_Get_PC_FileAttachment]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        lstPriceDetails.lstFileUploadDetails_PC = new List<FileUploadList_PC>();
                        while (dr.Read())
                        {
                            lstPriceDetails.lstFileUploadDetails_PC.Add(new FileUploadList_PC
                            {
                                FileName = Convert.ToString(dr["FileName"]),
                                KeyWord = Convert.ToString(dr["KeyWord"]),
                                Description = Convert.ToString(dr["Description"]),
                                CreatedBy = Convert.ToString(dr["CreatedBy"]),
                                VerticalID = Convert.ToString(dr["Verticle"]),
                                VerifierID = Convert.ToString(dr["Final_Verifier"]),
                            });
                        }
                    }

                    //Other Plant
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[USP_Get_PC_OtherPlant]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        lstPriceDetails.PriceChangeForOtherPlant = new List<PriceChangeForOtherPlants>();
                        while (dr.Read())
                        {
                            lstPriceDetails.PriceChangeForOtherPlant.Add(new PriceChangeForOtherPlants
                            {
                                PCFOPPlant = Convert.ToString(dr["Plant_OtherPlant"]),
                                PCFOPPurchaseOrg = Convert.ToString(dr["PurchaseORG_OtherPlant"]),
                                PCFOPMaterial = Convert.ToString(dr["PC_Material_Id"]),
                                //PlantQuantity = Convert.ToString(dr["OtherPlant_Quantity"]),

                            });
                        }
                    }

                }
                // close new

            }
            catch (Exception ex)
            {
                lstPriceDetails = null;
            }
            return lstPriceDetails;
        }


        public List<PriceHistoryList> GetPriceHistory_MTCodeWise(long MaterialId)
        {
            List<PriceHistoryList> PriceHistryDetails = new List<PriceHistoryList>();
            try
            {

                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[Usp_Get_PriceHistory_MTCodeWise_PC]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@MaterialId", MaterialId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        PriceHistryDetails = new List<PriceHistoryList>();
                        while (dr.Read())
                        {
                            PriceHistryDetails.Add(new PriceHistoryList
                            {
                                PriceHistoryDescription = dr["Price"].ToString(),
                                PriceHistoryCurQTY = dr["Per_Qty"].ToString(),
                                PriceHistoryUOM = dr["UOM"].ToString(),
                                PriceHistoryFromDate = dr["Validity_From"].ToString(),
                                PriceHistoryTODate = dr["Validity_To"].ToString(),
                            });
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                PriceHistryDetails = null;
            }
            return PriceHistryDetails;
        }


        public ClsResponse PostAttachmentDocs_PC(string DomainId)
        {
            ClsResponse msg = new ClsResponse();
            string FileCount = string.Empty;
            try
            {
                string filepath = ConfigurationManager.AppSettings["UploadDocument_PC"].ToString();
                var httpRequest = HttpContext.Current.Request;
                if (httpRequest.Files.Count < 1)
                {
                    msg.IsSuccess = "301";
                    msg.sMessage = "File Not Found";
                }
                HttpFileCollection Mfiles = httpRequest.Files;
                for (int i = 0; i < Mfiles.Count; i++)
                {
                    HttpPostedFile file = Mfiles[i];
                    if (file.ContentLength > 0)
                    {
                        var filename = Path.GetFileNameWithoutExtension(file.FileName);
                        //if (filename.Length > 110)
                        //{
                        //    filename = filename.Substring(0, 110);
                        //}
                        filename = filename + Path.GetExtension(file.FileName);
                        var Combinefilepath = Path.Combine(filepath, filename);
                        if (!File.Exists(Combinefilepath))
                        {
                            file.SaveAs(Combinefilepath);
                            msg.IsSuccess = filename;
                            msg.sMessage = "File upload successfully";
                        }
                        else
                        {
                            var filename1 = Path.GetFileNameWithoutExtension(file.FileName);
                            filename1 = filename1 + "_" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss").Replace(':', '-') + "_" + DomainId + Path.GetExtension(file.FileName);
                            var Combinefilepath1 = Path.Combine(filepath, filename1);
                            file.SaveAs(Combinefilepath1);
                            msg.IsSuccess = filename1;
                            msg.sMessage = "File upload successfully";

                        }
                    }
                }

            }
            catch (Exception ex)
            {
                msg.IsSuccess = "error";
                msg.sMessage = ex.Message;
            }
            return msg;
        }

        //16-03-2026SushantMurumkar
        public ClsResponse PostExcelUpload_PC(string DomainId)
        {
            ClsResponse msg = new ClsResponse();

            try
            {
                string uploadPath = ConfigurationManager.AppSettings["UploadDocument_PC"];

                if (string.IsNullOrEmpty(uploadPath))
                {
                    msg.IsSuccess = "error";
                    msg.sMessage = "Upload path not configured";
                    return msg;
                }
                HttpPostedFile file = HttpContext.Current.Request.Files["file"];
                HttpRequest httpRequest = HttpContext.Current.Request;
                //HttpPostedFile file = httpRequest.Files[0];

                if (httpRequest.Files == null || httpRequest.Files.Count == 0)
                {
                    msg.IsSuccess = "301";
                    msg.sMessage = "File Not Found";
                    return msg;
                }

                if (file == null || file.ContentLength <= 0)
                {
                    msg.IsSuccess = "302";
                    msg.sMessage = "Invalid file";
                    return msg;
                }

                // Ensure directory exists
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                string originalFileName = Path.GetFileNameWithoutExtension(file.FileName);
                string extension = Path.GetExtension(file.FileName);
                string finalFileName = originalFileName + extension;

                string fullPath = Path.Combine(uploadPath, finalFileName);

                // If file already exists, append datetime and DomainId
                if (File.Exists(fullPath))
                {
                    string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                    finalFileName = $"{originalFileName}_{timestamp}_{DomainId}{extension}";
                    fullPath = Path.Combine(uploadPath, finalFileName);
                }

                file.SaveAs(fullPath);

                // Save file metadata if needed
                FileUploadModel fileData = new FileUploadModel
                {
                    FileName = file.FileName,
                    CreatedBy = DomainId
                };

                this.SavePriceChangeFile(fileData);

                msg.IsSuccess = finalFileName;
                msg.sMessage = "File uploaded successfully";
            }
            catch (Exception ex)
            {
                msg.IsSuccess = "error";
                msg.sMessage = ex.Message;
            }

            return msg;
        }

        //16-03-2026SushantMurumkar
        public ClsResponse SavePriceChangeFile(FileUploadModel fileModel)
        {
            ClsResponse res = new ClsResponse();
            SqlConnection conn = SezConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();

            try
            {
                List<SqlParameter> lstParams = new List<SqlParameter>()
            {
            new SqlParameter()
            {
                ParameterName = "@ExcelFileName",
                SqlDbType = SqlDbType.NVarChar,
                Value = fileModel.FileName
            },
            new SqlParameter()
            {
                ParameterName = "@CreatedBy",
                SqlDbType = SqlDbType.NVarChar,
                Value = fileModel.CreatedBy
            }
        };

                long fileId = Convert.ToInt64(
                    SezConn.ExecuteScalar(
                        conn,
                        sqlTrans,
                        "USP_SavePCExcelUpload",
                        lstParams
                    )
                );

                sqlTrans.Commit();
                res.IsSuccess = "success";
                res.sMessage = "File saved successfully";
            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                res.IsSuccess = "error";
                res.sMessage = ex.Message;
            }
            finally
            {
                conn.Close();
            }

            return res;
        }

        public ClsResponse RemoveUploadeFile(string FileName)
        {
            ClsResponse msg = new ClsResponse();
            try
            {
                string filepath = ConfigurationManager.AppSettings["UploadDocument_PC"].ToString();
                var httpRequest = HttpContext.Current.Request;
                var Combinefilepath = Path.Combine(filepath, FileName);
                if (File.Exists(Combinefilepath))
                {
                    File.Delete(Path.Combine(Combinefilepath));
                }
                msg.IsSuccess = "success";
                msg.sMessage = "File Deleted Sucessfully";
            }
            catch (Exception ex)
            {
                msg.IsSuccess = "error";
                msg.sMessage = ex.Message;
            }
            return msg;
        }


        private SapPostingResponse PriceChange_SapPosting(PriceChangeModel _priceChange)
        {
            //try
            //{
            //    int dtViewMaterialCount = 0;
            //    int dtViewPlantCount = 0;


            //    string strGetDestination = ConfigurationManager.AppSettings["SAPServer"].ToString();
            //    string strCreateFunction = "YMMF_BPM_INFORECORD_COND_CRE";
            //    RfcDestination SapRfcDestination = RfcDestinationManager.GetDestination(strGetDestination);
            //    //Get SAP Repository
            //    RfcRepository SapRfcRepository = SapRfcDestination.Repository;
            //    //Set function
            //    IRfcFunction BapiGetViewList = SapRfcRepository.CreateFunction(strCreateFunction);
            //    BapiGetViewList.SetValue("LIFNR", Convert.ToString(_priceChange.VendorCode));

            //    //Get reference to table object

            //    IRfcTable dtnacellePriceChangeTable = BapiGetViewList.GetTable("IT_MAT_MULTI");

            //    IRfcTable dtViewMaterials;
            //    // IRfcTable dtViewPlants;

            //    for (int i = 0; i < _priceChange.MaterialDetails.Count; i++)
            //    {
            //        dtnacellePriceChangeTable.Append();
            //        IRfcTable dtnacellePricePlant = dtnacellePriceChangeTable.GetTable("PLANT");

            //        string[] MaterialName = _priceChange.MaterialDetails[i].MaterialName.Split('(');
            //        string MaterialCode = MaterialName[0].ToString().Trim();
            //        if (_priceChange.PriceChangeForOtherPlant != null)
            //        {
            //            foreach (PriceChangeForOtherPlants item in _priceChange.PriceChangeForOtherPlant.Where(w => w.PCFOPMaterial == MaterialCode).ToList())
            //            {
            //                dtnacellePricePlant.Append();
            //                dtnacellePricePlant.SetValue("PLANT", Convert.ToString(item.PCFOPPlant));
            //                dtnacellePricePlant.SetValue("EKORG", item.PCFOPPurchaseOrg);
            //            }
            //        }

            //        dtnacellePricePlant.Append();
            //        dtnacellePricePlant.SetValue("PLANT", _priceChange.PlantCode);
            //        dtnacellePricePlant.SetValue("EKORG", _priceChange.PurchaseOrgCode);
            //        dtnacellePriceChangeTable.SetValue("MATNR", MaterialCode);
            //        dtnacellePriceChangeTable.SetValue("KBETR", _priceChange.MaterialDetails[i].BPBuyerRecommended);
            //        dtnacellePriceChangeTable.SetValue("KPEIN", _priceChange.MaterialDetails[i].QntyPerTurbine);
            //        string[] dtValidFromEnd = _priceChange.MaterialDetails[i].ValidFromEnd.Split('/');
            //        string ValidFromEnd = string.Empty;
            //        if (dtValidFromEnd.Length > 2)
            //        {
            //            ValidFromEnd = dtValidFromEnd[2].ToString() + dtValidFromEnd[1].ToString() + dtValidFromEnd[0].ToString();
            //        }

            //        string[] dtValidToEnd = _priceChange.MaterialDetails[i].ValidToEnd.Split('/');
            //        string ValidToEnd = string.Empty;
            //        if (dtValidToEnd.Length > 2)
            //        {
            //            ValidToEnd = dtValidToEnd[2].ToString() + dtValidToEnd[1].ToString() + dtValidToEnd[0].ToString();
            //        }

            //        dtnacellePriceChangeTable.SetValue("START_DATE", ValidFromEnd.ToString());//Keep this format
            //        dtnacellePriceChangeTable.SetValue("END_DATE", ValidToEnd.ToString());
            //    }
            //    BapiGetViewList.Invoke(SapRfcDestination);

            //    MailConfig objmail = new MailConfig();

            //    IRfcTable result = InvokeBAPIReturnTable(BapiGetViewList, "RETURN");
            //    string SapPostingMessage = string.Empty;
            //    if (result != null)
            //    {
            //        for (int i = 0; i < result.Count; i++)
            //        {
            //            int SrNo = i + 1;
            //            SapPostingMessage += SrNo + "." + result[i]["MESSAGE"].ToString().Replace("FIELD MESSAGE=", "") + "<br>";

            //        }
            //        objmail.SendMailForPriceChange_SapPosting(_priceChange, SapPostingMessage);
            //    }

            //}
            //catch (Exception ex)
            //{

            //    MailConfig objmail = new MailConfig();
            //    objmail.SendErrorMail("Message " + ex.ToString() + ", stack Trace " + ex.StackTrace.ToString(), "PriceChange_SapPosting");
            //}
            try
            {
                SapPostingResponse msg = new SapPostingResponse();
                string BaseURL = Convert.ToString(ConfigurationManager.AppSettings["SAPAPIBaseUrl"]);
                string username = Convert.ToString(ConfigurationManager.AppSettings["SAP_Username"]);

                string password = Convert.ToString(ConfigurationManager.AppSettings["SAP_Password"]);

                string API = BaseURL + "/Pinfo/BPMInfo";// Encode "username:password" in Base64 for Basic Authentication
                string authString = Convert.ToBase64String(Encoding.ASCII.GetBytes(username + ":" + password));
                // Create JSON body with Request parameter need to pass the API            

                var requestBody = new
                {
                    LIFNR = Convert.ToString(_priceChange.VendorCode),
                    IT_MAT_MULTI = _priceChange.MaterialDetails.Select(materialDetail =>
                    {
                        var materialCode = materialDetail.MaterialName.Split('(')[0].Trim();
                        var plants = new List<object>();

                        if (_priceChange.PriceChangeForOtherPlant != null)
                        {
                            plants.AddRange(_priceChange.PriceChangeForOtherPlant
                                .Where(item => item.PCFOPMaterial == materialCode)
                                .Select(item => new
                                {
                                    EKORG = Convert.ToString(item.PCFOPPurchaseOrg),
                                    PLANT = Convert.ToString(item.PCFOPPlant)
                                }));
                        }

                        plants.Add(new
                        {
                            EKORG = _priceChange.PurchaseOrgCode,
                            PLANT = _priceChange.PlantCode
                        });

                        var validFromEnd = materialDetail.ValidFromEnd.Split('/');
                        var validToEnd = materialDetail.ValidToEnd.Split('/');

                        return new
                        {
                            MATNR = materialCode,
                            PLANT = plants,
                            KBETR = materialDetail.BPBuyerRecommended,
                            KPEIN = materialDetail.QntyPerTurbine,
                            START_DATE = validFromEnd.Length > 2 ? validFromEnd[2] + validFromEnd[1] + validFromEnd[0] : string.Empty,
                            END_DATE = validToEnd.Length > 2 ? validToEnd[2] + validToEnd[1] + validToEnd[0] : string.Empty
                        };
                    }).ToArray()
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
                    // Parse the JSON response
                    var jsonObj = Newtonsoft.Json.Linq.JObject.Parse(jsonResponse);
                    string SapPostingMessage = string.Empty;
                    MailConfig objmail = new MailConfig();
                    string advisory = "Please change the inforecord date 31.12.9999 manually in SAP";

                    if (jsonObj != null)
                    {
                        var returnArray = jsonObj["RETURN"];
                        if (returnArray != null && returnArray.Type == JTokenType.Array && returnArray.HasValues)
                        {
                            int count = 1;
                            foreach (var item in returnArray)
                            {
                                string message = item["MESSAGE"]?.ToString();
                                string Type = item["TYPE"]?.ToString();
                                //if (Type == "E")
                                //{
                                //    if (msg.sMessage.Contains("Info Record With Date 31.12.9999 not allowe"))
                                //    {
                                //        msg.sMessage = message.Replace("&5&6&7&8", $" {advisory}").Trim();
                                //    }
                                //    else
                                //    {
                                //        msg.sMessage = message;
                                //    }
                                //    msg.StatusCode = Type;
                                //    msg.IsSuccess = false;
                                //    return msg;
                                //}
                                if (!string.IsNullOrEmpty(message))
                                {
                                    SapPostingMessage += $"{count}. {message.Replace("FIELD MESSAGE=", "")}<br>";
                                    msg.sMessage = message;
                                    msg.StatusCode = Type;
                                    msg.IsSuccess = true;
                                    count++;
                                }
                            }

                            objmail.SendMailForPriceChange_SapPosting(_priceChange, SapPostingMessage);
                        }
                    }


                }

                return msg;
            }
            catch (Exception ex)
            {
                //throw;

                Console.WriteLine($"WebException Status: {ex.StackTrace.ToString()}");
                MailConfig objmail = new MailConfig();
                SapPostingResponse msg = new SapPostingResponse();
                objmail.SendErrorMail("Message " + ex.ToString() + ", stack Trace " + ex.StackTrace.ToString(), "PriceChange_SapPosting", _priceChange.RequestId);
                msg.sMessage = ex.ToString();
                msg.StatusCode = "E";
                msg.IsSuccess = false;
                return msg;
            }
        }

        //Get State Name PlantWise
        public string CurrentStatus(string RequestId)
        {
            string CurrentStatus = string.Empty;
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequetID", SqlDbType =SqlDbType.NVarChar, Value= RequestId },
                };
                DataTable dt = SezConn.ExecuteReader("Usp_Get_PC_CurrentStatus", param);

                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    CurrentStatus = dr["StatusId"].ToString();
                }
            }
            catch (Exception ex)
            {

            }
            return CurrentStatus;

        }

        //Price Change Report
        public List<PriceChangeModel> GetPCChange_ReportDetails(PriceChangeReportModel _priceChangeReport)
        {
            List<PriceChangeModel> lstPCReportDetails = new List<PriceChangeModel>();
            DataSet dsPSReportDetails = new DataSet();
            try
            {

                using (SqlCon = new SqlConnection(SQLConString))
                {
                    dsPSReportDetails.Clear();
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[Usp_Get_Report_PC]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", _priceChangeReport.RequestId);
                    SqlCmd.Parameters.AddWithValue("@TYPE", _priceChangeReport.TYPE);
                    SqlCmd.Parameters.AddWithValue("@Plant", _priceChangeReport.Plant);
                    SqlCmd.Parameters.AddWithValue("@Requestor", _priceChangeReport.Requestor);
                    SqlCmd.Parameters.AddWithValue("@Status", _priceChangeReport.Status);
                    SqlCmd.Parameters.AddWithValue("@Approver", _priceChangeReport.Approver);
                    SqlCmd.Parameters.AddWithValue("@To", _priceChangeReport.To);
                    SqlCmd.Parameters.AddWithValue("@From", _priceChangeReport.From);
                    SqlCmd.Parameters.AddWithValue("@FromDate", _priceChangeReport.FromDate);
                    SqlCmd.Parameters.AddWithValue("@ToDate", _priceChangeReport.ToDate);
                    SqlCmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter sqlDaAd = new SqlDataAdapter(SqlCmd);
                    sqlDaAd.Fill(dsPSReportDetails);


                    lstPCReportDetails = new List<PriceChangeModel>();
                    if (dsPSReportDetails.Tables.Count > 0)
                    {
                        for (int i = 0; i < dsPSReportDetails.Tables[0].Rows.Count; i++)
                        {
                            string FAN = "NA";
                            string FAD = "NA";
                            string SAN = "NA";
                            string SAD = "NA";
                            string TAN = "NA";
                            string TAD = "NA";
                            string FOAN = "NA";
                            string FOAD = "NA";
                            int Date_Diff = 0;
                            DateTime CreDate = new DateTime();
                            DateTime CloDate = new DateTime();

                            #region Approver Level
                            if (dsPSReportDetails.Tables[0].Rows[i]["ApproverName"].ToString() != "")
                            {
                                string[] All_ApproverNameandDate = dsPSReportDetails.Tables[0].Rows[i]["ApproverName"].ToString().Split(',');
                                if (All_ApproverNameandDate.Length > 1)
                                {
                                    string[] First_ApproverNameandDate = All_ApproverNameandDate[1].ToString().Split('_');
                                    FAN = First_ApproverNameandDate[1].ToString();
                                    FAD = First_ApproverNameandDate[2].ToString();
                                }
                                else
                                {
                                    FAN = "NA";
                                    FAD = "NA";
                                }
                                if (All_ApproverNameandDate.Length > 2)
                                {
                                    string[] Second_ApproverNameandDate = All_ApproverNameandDate[2].ToString().Split('_');
                                    SAN = Second_ApproverNameandDate[1].ToString();
                                    SAD = Second_ApproverNameandDate[2].ToString();
                                }
                                else
                                {
                                    SAN = "NA";
                                    SAD = "NA";
                                }
                                if (All_ApproverNameandDate.Length > 3)
                                {
                                    string[] Third_ApproverNameandDate = All_ApproverNameandDate[3].ToString().Split('_');
                                    TAN = Third_ApproverNameandDate[1].ToString();
                                    TAD = Third_ApproverNameandDate[2].ToString();
                                }
                                else
                                {
                                    TAN = "NA";
                                    TAD = "NA";
                                }
                                if (All_ApproverNameandDate.Length > 4)
                                {
                                    string[] FOURTH_ApproverNameandDate = All_ApproverNameandDate[4].ToString().Split('_');
                                    FOAN = FOURTH_ApproverNameandDate[1].ToString();
                                    FOAD = FOURTH_ApproverNameandDate[2].ToString();
                                }
                                else
                                {
                                    FOAN = "NA";
                                    FOAD = "NA";
                                }
                            }
                            #endregion


                            #region DateDiff-CreateandClose
                            if (dsPSReportDetails.Tables[0].Rows[i]["Status"].ToString() == "Closed")
                            {
                                CreDate = Convert.ToDateTime(dsPSReportDetails.Tables[0].Rows[i]["Requested_On"]);
                                if (FOAD != null && FOAD != "NA")
                                {
                                    CloDate = Convert.ToDateTime(FOAD);
                                    Date_Diff = Convert.ToInt32((CloDate - CreDate).Days.ToString());
                                }

                            }


                            #endregion


                            lstPCReportDetails.Add(new PriceChangeModel
                            {
                                RequestId = Convert.ToInt32(dsPSReportDetails.Tables[0].Rows[i]["RequestId"].ToString()),
                                TYPE = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Request_For"].ToString()),
                                PurchaseOrg = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["OrgName"].ToString()),
                                VendorCode = Convert.ToInt32(dsPSReportDetails.Tables[0].Rows[i]["Vendor_Code"].ToString()),
                                VendorName = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Vendor_Name"].ToString()),
                                PlantName = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["PlantName"].ToString()),
                                MaterialCode = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Material_Code"].ToString()),
                                UOM = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Material_UOM"].ToString()),
                                MaterialName = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Material_Desc"].ToString()),
                                CurBasicPrice = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["BasicPrice_Current"].ToString()),
                                CurQTY = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["PerQuantity_Current"].ToString()),
                                NewPrice = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["BasicPrice_BuyerRecommended"].ToString()),
                                NewPriceQuantity = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["PerQuantity_BuyerRecommended"].ToString()),
                                PercentagePriceChangeReport = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["PerChange_In_Price"].ToString()),
                                ValidFrom = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["ValidFrom_Start"].ToString()),
                                ValidTo = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["ValidTo_Start"].ToString()),
                                Currency = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Material_Currency"].ToString()),
                                AlternatePlants = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["AlternatePlants"].ToString()),
                                Requestor = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Requestor"].ToString()),


                                FirstApproverName = FAN.ToString(),
                                FirstApproverDate = FAD.ToString(),
                                SecondApproverName = SAN.ToString(),
                                SecondApproverDate = SAD.ToString(),
                                ThirdApproverName = TAN.ToString(),
                                ThirdApproverDate = TAD.ToString(),
                                FourthApproverName = FOAN.ToString(),
                                FourthApproverDate = FOAD.ToString(),
                                DateDiff = Date_Diff.ToString(),

                                RequestStatus = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Status"].ToString()),
                                AnnualImpact = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Annual_Impact"].ToString()),
                                RequestedOn = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Requested_On"].ToString()),
                                PaymentTerm = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Payment_Term"].ToString()),
                                FrightTerm = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Fright_Term"].ToString()),
                                ExchangeRatePDF = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Excahge_Rate"].ToString()),
                                RemarkForOpenPO = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["RemarkForOpenPO"].ToString()),
                                ReasonForPriceChange = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Material_ReasonForPriceChange"].ToString()),

                                LastYearPurQty = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["LastYear_Pur_Qty"].ToString()),
                                PlannedPurQty = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Planned_Pur_Qty"].ToString()),
                                BudgetSOB = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Budget_SOB"].ToString()),
                                PlannedSOB = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Planned_SOB"].ToString()),
                                Model = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Model"].ToString()),
                                COGS = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["COGS"].ToString()),
                                QtyPerTurbine = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Qty_Per_Turbine"].ToString()),
                                COGSPercentage = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["COGS_Percentage"].ToString()),
                                CompName = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["CompName"].ToString()),
                            });
                        }


                        List<ApprovalList> objApprovalList = new List<ApprovalList>();
                        if (dsPSReportDetails.Tables[1].Rows.Count > 0)
                        {
                            for (int i = 0; i < dsPSReportDetails.Tables[1].Rows.Count; i++)
                            {
                                objApprovalList.Add(new ApprovalList
                                {
                                    ApprvarStatus = Convert.ToString(dsPSReportDetails.Tables[1].Rows[i]["Status"].ToString()),
                                    ApproverName = Convert.ToString(dsPSReportDetails.Tables[1].Rows[i]["EmpName"].ToString()),
                                    CreatedOn = Convert.ToString(dsPSReportDetails.Tables[1].Rows[i]["CreatedOn"].ToString()),
                                    Remarks = Convert.ToString(dsPSReportDetails.Tables[1].Rows[i]["Remarks"].ToString()),
                                });
                            }
                        }

                        if (dsPSReportDetails.Tables[2].Rows.Count > 0)
                        {
                            //for (int i = 0; i < dsPSReportDetails.Tables[2].Rows.Count; i++)
                            //{
                            lstPCReportDetails[0].DocumentName = dsPSReportDetails.Tables[2].Rows[0]["DocumentName"].ToString();
                            //}
                        }
                        if (dsPSReportDetails.Tables[3].Rows.Count > 0)
                        {

                            lstPCReportDetails[0].TotalAnnualImpactPrice = Convert.ToDecimal(dsPSReportDetails.Tables[3].Rows[0]["TotalAnnualImpactPrice"].ToString());
                        }
                        lstPCReportDetails[0].Approvals = objApprovalList;

                    }
                }

            }
            catch (Exception ex)
            {
                lstPCReportDetails = null;
            }
            return lstPCReportDetails;
        }

        public PriceChangeModel GetPCDocumentDetail(string RequestId)
        {
            PriceChangeModel lstPriceDetails = new PriceChangeModel();
            using (SqlCon = new SqlConnection(SQLConString))
            {
                SqlCon.Close(); SqlCon.Open();
                SqlCmd = new SqlCommand("[dbo].[USP_Get_PC_FileAttachment]", SqlCon);
                SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                SqlCmd.CommandType = CommandType.StoredProcedure;
                dr = SqlCmd.ExecuteReader();
                if (dr.HasRows)
                {
                    lstPriceDetails.lstFileUploadDetails_PC = new List<FileUploadList_PC>();
                    while (dr.Read())
                    {
                        lstPriceDetails.lstFileUploadDetails_PC.Add(new FileUploadList_PC
                        {
                            FileName = Convert.ToString(dr["FileName"]),
                            KeyWord = Convert.ToString(dr["KeyWord"]),
                            Description = Convert.ToString(dr["Description"]),
                            CreatedBy = Convert.ToString(dr["CreatedBy"]),
                        });
                    }
                }
            }
            return lstPriceDetails;

        }

        public IRfcTable InvokeBAPIReturnTable(IRfcFunction function, string returnTableName)
        {
            string strGetDestination = ConfigurationManager.AppSettings["SAPServer"].ToString();
            string strCreateFunction = "YMMF_BPM_INFORECORD_COND_CRE";
            RfcDestination SapRfcDestination = RfcDestinationManager.GetDestination(strGetDestination);
            //Get SAP Repository
            RfcRepository SapRfcRepository = SapRfcDestination.Repository;
            //Set function
            IRfcFunction BapiGetViewList = SapRfcRepository.CreateFunction(strCreateFunction);

            function.Invoke(SapRfcDestination);
            var returnTable = function.GetTable(returnTableName);

            return returnTable;
        }

        public List<PriceChangeApproverOMSModel> GetApproverDetails_OMSDept(string TotalPrice)
        {
            List<PriceChangeApproverOMSModel> lstPCApproverOMS = new List<PriceChangeApproverOMSModel>();
            try
            {

                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[USP_Get_PC_ApproverOMSDept]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@TotalPrice", TotalPrice);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        lstPCApproverOMS = new List<PriceChangeApproverOMSModel>();
                        while (dr.Read())
                        {
                            lstPCApproverOMS.Add(new PriceChangeApproverOMSModel
                            {
                                ApproverName = dr["ApproverName"].ToString(),
                                Email = dr["Email"].ToString(),
                                DomainId = dr["DomainId"].ToString(),
                                Type = dr["Type"].ToString(),
                            });
                        }
                    }



                }
            }
            catch (Exception ex)
            {
                lstPCApproverOMS = null;
            }
            return lstPCApproverOMS;
        }

        public List<PriceChangeModel> ExportToExcel(string RequestId = null, string TYPE = null, string Plant = null, string Requestor = null, string Status = null, string Approver = null, string To = null, string From = null, string FromDate = null, string ToDate = null, string RequestType = null)
        {
            List<PriceChangeModel> lstPCReportDetails = new List<PriceChangeModel>();



            DataSet dsPSReportDetails = new DataSet();
            try
            {

                using (SqlCon = new SqlConnection(SQLConString))
                {
                    dsPSReportDetails.Clear();
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[Usp_Get_Report_PC]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.Parameters.AddWithValue("@TYPE", TYPE);
                    SqlCmd.Parameters.AddWithValue("@Plant", Plant);
                    SqlCmd.Parameters.AddWithValue("@Requestor", Requestor);
                    SqlCmd.Parameters.AddWithValue("@Status", Status);
                    SqlCmd.Parameters.AddWithValue("@Approver", Approver);
                    SqlCmd.Parameters.AddWithValue("@To", To);
                    SqlCmd.Parameters.AddWithValue("@From", From);
                    SqlCmd.Parameters.AddWithValue("@FromDate", Convert.ToString(FromDate));
                    SqlCmd.Parameters.AddWithValue("@ToDate", Convert.ToString(ToDate));
                    SqlCmd.Parameters.AddWithValue("@RequestType", Convert.ToString(RequestType));
                    SqlCmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter sqlDaAd = new SqlDataAdapter(SqlCmd);
                    sqlDaAd.Fill(dsPSReportDetails);


                    lstPCReportDetails = new List<PriceChangeModel>();
                    if (dsPSReportDetails.Tables.Count > 0)
                    {
                        for (int i = 0; i < dsPSReportDetails.Tables[0].Rows.Count; i++)
                        {
                            string FAN = "NA";
                            string FAD = "NA";
                            string SAN = "NA";
                            string SAD = "NA";
                            string TAN = "NA";
                            string TAD = "NA";
                            string FOAN = "NA";
                            string FOAD = "NA";
                            int Date_Diff1 = 0;
                            DateTime CreDate1 = new DateTime();
                            DateTime CloDate1 = new DateTime();

                            #region Approver Level
                            if (dsPSReportDetails.Tables[0].Rows[i]["ApproverName"].ToString() != "")
                            {
                                string[] All_ApproverNameandDate = dsPSReportDetails.Tables[0].Rows[i]["ApproverName"].ToString().Split(',');
                                if (All_ApproverNameandDate.Length > 1)
                                {
                                    string[] First_ApproverNameandDate = All_ApproverNameandDate[1].ToString().Split('_');
                                    FAN = First_ApproverNameandDate[1].ToString();
                                    FAD = First_ApproverNameandDate[2].ToString();
                                }
                                else
                                {
                                    FAN = "NA";
                                    FAD = "NA";
                                }
                                if (All_ApproverNameandDate.Length > 2)
                                {
                                    string[] Second_ApproverNameandDate = All_ApproverNameandDate[2].ToString().Split('_');
                                    SAN = Second_ApproverNameandDate[1].ToString();
                                    SAD = Second_ApproverNameandDate[2].ToString();
                                }
                                else
                                {
                                    SAN = "NA";
                                    SAD = "NA";
                                }
                                if (All_ApproverNameandDate.Length > 3)
                                {
                                    string[] Third_ApproverNameandDate = All_ApproverNameandDate[3].ToString().Split('_');
                                    TAN = Third_ApproverNameandDate[1].ToString();
                                    TAD = Third_ApproverNameandDate[2].ToString();
                                }
                                else
                                {
                                    TAN = "NA";
                                    TAD = "NA";
                                }
                                if (All_ApproverNameandDate.Length > 4)
                                {
                                    string[] FOURTH_ApproverNameandDate = All_ApproverNameandDate[4].ToString().Split('_');
                                    FOAN = FOURTH_ApproverNameandDate[1].ToString();
                                    FOAD = FOURTH_ApproverNameandDate[2].ToString();
                                }
                                else
                                {
                                    FOAN = "NA";
                                    FOAD = "NA";
                                }
                            }
                            #endregion

                            #region DateDiff-CreateandClose
                            if (dsPSReportDetails.Tables[0].Rows[i]["Status"].ToString() == "Closed")
                            {
                                CreDate1 = Convert.ToDateTime(dsPSReportDetails.Tables[0].Rows[i]["Requested_On"]);
                                if (FOAD != null && FOAD != "NA")
                                {
                                    CloDate1 = Convert.ToDateTime(FOAD);
                                    Date_Diff1 = Convert.ToInt32((CloDate1 - CreDate1).Days.ToString());
                                }

                            }
                            #endregion


                            lstPCReportDetails.Add(new PriceChangeModel
                            {
                                RequestId = Convert.ToInt32(dsPSReportDetails.Tables[0].Rows[i]["RequestId"].ToString()),
                                TYPE = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Request_For"].ToString()),
                                PurchaseOrg = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["OrgName"].ToString()),
                                VendorCode = Convert.ToInt32(dsPSReportDetails.Tables[0].Rows[i]["Vendor_Code"].ToString()),
                                VendorName = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Vendor_Name"].ToString()),
                                PlantName = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["PlantName"].ToString()),
                                MaterialCode = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Material_Code"].ToString()),
                                UOM = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Material_UOM"].ToString()),
                                MaterialName = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Material_Desc"].ToString()),
                                CurBasicPrice = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["BasicPrice_Current"].ToString()),
                                CurQTY = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["PerQuantity_Current"].ToString()),
                                NewPrice = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["BasicPrice_BuyerRecommended"].ToString()),
                                NewPriceQuantity = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["PerQuantity_BuyerRecommended"].ToString()),
                                PercentagePriceChangeReport = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["PerChange_In_Price"].ToString()),
                                ValidFrom = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["ValidFrom_Start"].ToString()),
                                ValidTo = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["ValidTo_Start"].ToString()),
                                Currency = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Material_Currency"].ToString()),
                                AlternatePlants = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["AlternatePlants"].ToString()),
                                Requestor = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Requestor"].ToString()),


                                FirstApproverName = FAN.ToString(),
                                FirstApproverDate = FAD.ToString(),
                                SecondApproverName = SAN.ToString(),
                                SecondApproverDate = SAD.ToString(),
                                ThirdApproverName = TAN.ToString(),
                                ThirdApproverDate = TAD.ToString(),
                                FourthApproverName = FOAN.ToString(),
                                FourthApproverDate = FOAD.ToString(),
                                DateDiff = Date_Diff1.ToString(),

                                RequestStatus = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Status"].ToString()),
                                AnnualImpact = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Annual_Impact"].ToString()),
                                RequestedOn = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Requested_On"].ToString()),
                                PaymentTerm = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Payment_Term"].ToString()),
                                FrightTerm = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Fright_Term"].ToString()),
                                ExchangeRatePDF = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Excahge_Rate"].ToString()),
                                RemarkForOpenPO = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["RemarkForOpenPO"].ToString()),
                                ReasonForPriceChange = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Material_ReasonForPriceChange"].ToString()),

                                LastYearPurQty = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["LastYear_Pur_Qty"].ToString()),
                                PlannedPurQty = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Planned_Pur_Qty"].ToString()),
                                BudgetSOB = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Budget_SOB"].ToString()),
                                PlannedSOB = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Planned_SOB"].ToString()),
                                Model = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Model"].ToString()),
                                COGS = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["COGS"].ToString()),
                                QtyPerTurbine = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["Qty_Per_Turbine"].ToString()),
                                COGSPercentage = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["COGS_Percentage"].ToString()),
                                CompName = Convert.ToString(dsPSReportDetails.Tables[0].Rows[i]["CompName"].ToString()),
                            });
                        }


                        //List<ApprovalList> objApprovalList = new List<ApprovalList>();
                        //if (dsPSReportDetails.Tables[1].Rows.Count > 0)
                        //{
                        //    for (int i = 0; i < dsPSReportDetails.Tables[1].Rows.Count; i++)
                        //    {
                        //        objApprovalList.Add(new ApprovalList
                        //        {
                        //            ApprvarStatus = Convert.ToString(dsPSReportDetails.Tables[1].Rows[i]["Status"].ToString()),
                        //            ApproverName = Convert.ToString(dsPSReportDetails.Tables[1].Rows[i]["EmpName"].ToString()),
                        //            CreatedOn = Convert.ToString(dsPSReportDetails.Tables[1].Rows[i]["CreatedOn"].ToString()),
                        //            Remarks = Convert.ToString(dsPSReportDetails.Tables[1].Rows[i]["Remarks"].ToString()),
                        //        });
                        //    }
                        //}

                        //if (dsPSReportDetails.Tables[2].Rows.Count > 0)
                        //{
                        //    //for (int i = 0; i < dsPSReportDetails.Tables[2].Rows.Count; i++)
                        //    //{
                        //    lstPCReportDetails[0].DocumentName = dsPSReportDetails.Tables[2].Rows[0]["DocumentName"].ToString();
                        //    //}
                        //}
                        //if (dsPSReportDetails.Tables[3].Rows.Count > 0)
                        //{

                        //    lstPCReportDetails[0].TotalAnnualImpactPrice = Convert.ToDecimal(dsPSReportDetails.Tables[3].Rows[0]["TotalAnnualImpactPrice"].ToString());
                        //}





                        //lstPCReportDetails[0].Approvals = objApprovalList;

                    }
                }

            }
            catch (Exception ex)
            {
                lstPCReportDetails = null;
            }
            return lstPCReportDetails;
        }

        public ClsResponse SaveMaterialDetailsChange([FromBody] List<AddMaterialModel> model)
        {
            ClsResponse res = new ClsResponse();

            if (model == null || model.Count == 0)
            {
                res.IsSuccess = "error";
                res.sMessage = "No data received";
                return res;
            }

            using (SqlConnection conn = SezConn.GetConnection())
            {
                conn.Open();
                SqlTransaction sqlTrans = conn.BeginTransaction();

                try
                {
                    foreach (var item in model)
                    {
                        using (SqlCommand cmd = new SqlCommand("[dbo].[USP_SaveAddMaterialDetails]", conn, sqlTrans))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddRange(new[]
                            {
                        // ======================
                        // Identifiers
                        // ======================
                        new SqlParameter("@Id", SqlDbType.Int) { Value = item.Id ?? (object)DBNull.Value},
                        new SqlParameter("@RequestId", SqlDbType.VarChar, 50) { Value = (object)item.RequestId ?? DBNull.Value },

                        // ======================
                        // Names
                        // ======================
                        new SqlParameter("@PurchageOrgName", SqlDbType.VarChar, 100) { Value = (object)item.purchaseOrgName ?? DBNull.Value },
                        new SqlParameter("@PlantName", SqlDbType.VarChar, 100) { Value = (object)item.plantName ?? DBNull.Value },
                        new SqlParameter("@VendorName", SqlDbType.VarChar, 150) { Value = (object)item.vendorDisplay ?? DBNull.Value },
                        new SqlParameter("@MaterialName", SqlDbType.VarChar, 200) { Value = (object)item.MaterialName ?? DBNull.Value },

                        // ======================
                        // Excel Data
                        // ======================
                        new SqlParameter("@MaterialCode", SqlDbType.VarChar, 50) { Value = (object)item.MaterialCode ?? DBNull.Value },
                        new SqlParameter("@ValidFromStart", SqlDbType.Date) { Value = (object)item.ValidFrom ?? DBNull.Value },
                        new SqlParameter("@ValidFromEnd", SqlDbType.Date) { Value = (object)item.ValidToEnd ?? DBNull.Value },

                        new SqlParameter("@ApplicableForOpenPODesc", SqlDbType.VarChar, 255) { Value = (object)item.ApplicableForOpenPO ?? DBNull.Value },
                        new SqlParameter("@BudgetSOB", SqlDbType.Decimal) { Value = (object)item.BudgetSOB ?? DBNull.Value },
                        new SqlParameter("@PlannedSOB", SqlDbType.Decimal) { Value = (object)item.PlannedSOB ?? DBNull.Value },
                        new SqlParameter("@Model", SqlDbType.VarChar, 100) { Value = (object)item.Model ?? DBNull.Value },
                        new SqlParameter("@QntyPerTurbine", SqlDbType.Decimal) { Value = (object)item.QntyPerTurbine ?? DBNull.Value },
                        new SqlParameter("@COGS", SqlDbType.Decimal) { Value = (object)item.COGS ?? DBNull.Value },
                        new SqlParameter("@ReasonPriceChange", SqlDbType.VarChar, 255) { Value = (object)item.ReasonPriceChange ?? DBNull.Value },
                        new SqlParameter("@PPQntyForFnYR", SqlDbType.Decimal) { Value = (object)item.PlannedPurchaseQuantity ?? DBNull.Value },

                        new SqlParameter("@VedorRequested", SqlDbType.Decimal) { Value = (object)item.VedorRequested ?? DBNull.Value },
                        new SqlParameter("@BPVendorRequested", SqlDbType.Decimal) { Value = (object)item.BPVendorRequested ?? DBNull.Value },
                        new SqlParameter("@BPBuyerRecommended", SqlDbType.Decimal) { Value = (object)item.BPBuyerRecommended ?? DBNull.Value },
                        new SqlParameter("@BuyerRecomnded", SqlDbType.Decimal) { Value = (object)item.BuyerRecomnded ?? DBNull.Value },

                        // ======================
                        // SAP Data
                        // ======================
                        new SqlParameter("@Description", SqlDbType.VarChar, 255) { Value = (object)item.Description ?? DBNull.Value },
                        new SqlParameter("@UOM", SqlDbType.VarChar, 20) { Value = (object)item.UOM ?? DBNull.Value },
                        new SqlParameter("@Currency", SqlDbType.VarChar, 10) { Value = (object)item.Currency ?? DBNull.Value },
                        new SqlParameter("@BPCurrent", SqlDbType.Decimal) { Value = (object)item.BPCurrent ?? DBNull.Value },
                        new SqlParameter("@PQCurrent", SqlDbType.Decimal) { Value = (object)item.PQCurrent ?? DBNull.Value },
                        new SqlParameter("@PTCurrent", SqlDbType.VarChar, 50) { Value = (object)item.PTCurrent ?? DBNull.Value },
                        new SqlParameter("@FTCurrent", SqlDbType.VarChar, 50) { Value = (object)item.FTCurrent ?? DBNull.Value },
                        new SqlParameter("@ExchangeRate", SqlDbType.Decimal) { Value = (object)item.ExchangeRate ?? DBNull.Value },
                        new SqlParameter("@LYPurchasseQnty", SqlDbType.Decimal) { Value = (object)item.LYPurchasseQnty ?? DBNull.Value },
                        new SqlParameter("@BPForMaterial", SqlDbType.Decimal) { Value = (object)item.BPForMaterial ?? DBNull.Value },

                        // ======================
                        // Defaults
                        // ======================
                        new SqlParameter("@PQVendorRequested", SqlDbType.Int) { Value = item.PQVendorRequested },
                        new SqlParameter("@PQBuyerRecommended", SqlDbType.Int) { Value = item.PQBuyerRecommended },
                        new SqlParameter("@PTVendorRequested", SqlDbType.VarChar, 50) { Value = (object)item.PTVendorRequested ?? DBNull.Value },
                        new SqlParameter("@PTBuyerRecommended", SqlDbType.VarChar, 50) { Value = (object)item.PTBuyerRecommended ?? DBNull.Value },
                        new SqlParameter("@FTVendorRequested", SqlDbType.VarChar, 50) { Value = (object)item.FTVendorRequested ?? DBNull.Value },
                        new SqlParameter("@FTBuyerRecommended", SqlDbType.VarChar, 50) { Value = (object)item.FTBuyerRecommended ?? DBNull.Value },

                        new SqlParameter("@ValidToStart", SqlDbType.Date) { Value = (object)item.ValidToStart ?? DBNull.Value },
                        new SqlParameter("@ValidToEnd", SqlDbType.Date) { Value = (object)item.ValidToEnd ?? DBNull.Value },
                        new SqlParameter("@ChangeInPrice", SqlDbType.Decimal) { Value = (object)item.ChangeInPrice ?? DBNull.Value },
                        new SqlParameter("@RBApplicable", SqlDbType.Bit) { Value = (object)item.RBApplicable ?? DBNull.Value },

                        // ======================
                        // Calculated
                        // ======================
                        new SqlParameter("@AMDueToRecommendedPrice", SqlDbType.Decimal) { Value = (object)item.AMDueToRecommendedPrice ?? DBNull.Value },

                        // ======================
                        // Commodity
                        // ======================
                        new SqlParameter("@COMMODITY", SqlDbType.VarChar, 100) { Value = (object)item.COMMODITY ?? DBNull.Value },
                        new SqlParameter("@Commodity_Currency", SqlDbType.VarChar, 10) { Value = (object)item.Commodity_Currency ?? DBNull.Value },
                        new SqlParameter("@Commodity_UOM", SqlDbType.VarChar, 20) { Value = (object)item.Commodity_UOM ?? DBNull.Value },
                        new SqlParameter("@CommodityOldPrice", SqlDbType.Decimal) { Value = (object)item.CommodityOldPrice ?? DBNull.Value },
                        new SqlParameter("@CommodityNewPrice", SqlDbType.Decimal) { Value = (object)item.CommodityNewPrice ?? DBNull.Value },
                        new SqlParameter("@PercentagePriceChange", SqlDbType.Decimal) { Value = (object)item.PercentagePriceChange ?? DBNull.Value },
                        new SqlParameter("@SelectedPOValues", SqlDbType.VarChar, 255) { Value = (object)item.SelectedPOValues ?? DBNull.Value },

                        // ======================
                        // Audit
                        // ======================
                        new SqlParameter("@CreatedBy", SqlDbType.VarChar, 100) { Value = (object)item.CreatedBy ?? DBNull.Value }
                    });

                            cmd.ExecuteNonQuery();
                        }
                    }

                    sqlTrans.Commit();
                    res.IsSuccess = "success";
                    res.sMessage = "Material(s) saved successfully";
                }
                catch (Exception ex)
                {
                    sqlTrans.Rollback();
                    res.IsSuccess = "error";
                    res.sMessage = ex.Message;
                }
            }

            return res;
        }

        //Changed b sushant 17/03/2026
        public List<MaterialBasicModel> GetMaterialDetails()
        {
            List<MaterialBasicModel> materialList = new List<MaterialBasicModel>();

            try
            {

                DataTable dt = SezConn.ExecuteReader(
                    "USP_Get_AllMaterialDetailsByRequestId"
                );

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        MaterialBasicModel model = new MaterialBasicModel
                        {
                            Id = dr["Id"] != DBNull.Value ? Convert.ToInt32(dr["Id"]) : 0,
                            PurchaseOrgcode = dr["PurchageOrgName"]?.ToString(),
                            PlantName = dr["PlantName"]?.ToString(),
                            VendorName = dr["VendorName"]?.ToString(),
                            MaterialName = dr["MaterialName"]?.ToString(),
                            MaterialCode = dr["MaterialCode"]?.ToString(),
                        };

                        materialList.Add(model);
                    }
                }
            }
            catch (Exception ex)
            {
                // ✅ Log exception here
                materialList = null;
            }

            return materialList;
        }
    }
}

