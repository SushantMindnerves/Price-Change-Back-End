using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using SavvSAPConnector;
using SEZWebAPI.Models;

namespace SEZWebAPI.DAL
{
    public class ShipITDAL
    {
        DBConnection SezConn = null;
        ErrorLog _log = null;
        private string SAPConnStr;
        string SQLConString = Convert.ToString(ConfigurationManager.ConnectionStrings["SEZConn"]);
        SqlConnection SqlCon = null;
        SqlCommand SqlCmd = null;
        SqlDataReader dr;
        public ShipITDAL()
        {
            SezConn = new DBConnection();
            _log = new Models.ErrorLog();
            _log.ProcessId = 11;
            SAPConnStr = ConfigurationManager.AppSettings["SAPServer"].ToString();
        }

        public List<ShipITCommonUse> GetModeOfShipment()
        {

            List<ShipITCommonUse> Objmodeofshipment = new List<ShipITCommonUse>();
            try
            {
                ShipIT objEmpShipIT = new ShipIT("", SAPConnStr);
                objEmpShipIT.FetchModeOfShipment();
                var data = objEmpShipIT.resultsTable;
                if (data.Rows.Count > 0)
                {

                    
                    foreach (DataRow dr in data.Rows)
                    {
                        ShipITCommonUse ObjDataShipofmode = new ShipITCommonUse();
                        ObjDataShipofmode.Code = dr["EVERS"].ToString();
                        ObjDataShipofmode.Name = dr["EVTXT"].ToString();
                        Objmodeofshipment.Add(ObjDataShipofmode);
                    }

                }
               
            }catch(Exception ex)
            {
                return Objmodeofshipment = null;
            }
            return Objmodeofshipment;
        }
        public List<ShipITCommonUse> GetShipmentTerm()
        {
            List<ShipITCommonUse> ObjShipmentTerm = new List<ShipITCommonUse>();
            try { 
            ShipIT objEmpShipIT = new ShipIT("", SAPConnStr);
            objEmpShipIT.FetchShipmentTerm();
            var data = objEmpShipIT.resultsTable;
            if (data.Rows.Count > 0)
            {
                
                foreach (DataRow dr in data.Rows)
                {
                    ShipITCommonUse ObjDataShipmentTerm = new ShipITCommonUse();
                        ObjDataShipmentTerm.Code = dr["INCO1"].ToString();
                        ObjDataShipmentTerm.Name = dr["BEZEI"].ToString();
                        ObjShipmentTerm.Add(ObjDataShipmentTerm);
                    }

                }
                
            }
            catch (Exception ex)
            {
                return ObjShipmentTerm = null;
            }
            return ObjShipmentTerm;
        }
        public List<ShipITCommonUse> GetGrossWeight()
        {
            List<ShipITCommonUse> ObjDataGrossWeightList = new List<ShipITCommonUse>();
            try { 
            ShipIT objEmpShipIT = new ShipIT("", SAPConnStr);
            objEmpShipIT.FetchGrossWeight();
            var data = objEmpShipIT.resultsTable;
            if (data.Rows.Count > 0)
            {
                
                foreach (DataRow dr in data.Rows)
                {
                        ShipITCommonUse ObjDataGrossWeight = new ShipITCommonUse();
                        ObjDataGrossWeight.Code = dr["DIMID"].ToString();
                        ObjDataGrossWeight.Name = dr["MSEHI"].ToString();
                        ObjDataGrossWeightList.Add(ObjDataGrossWeight);
                    }

                }
                
            }
            catch (Exception ex)
            {
                return ObjDataGrossWeightList = null;
            }
            return ObjDataGrossWeightList;
        }
       
        public List<ShipITCommonUse> GetSearchSupplierDetails(ShipITCommonUse ObjSupplier)
        {
            List<ShipITCommonUse> ObjSupplierList = new List<ShipITCommonUse>();
            try
            {
                DataTable tblData = new DataTable();
                ShipIT objEmpShipIT = new ShipIT("", SAPConnStr);
                objEmpShipIT.FetchsearchVendorDetails(ObjSupplier.Code, ObjSupplier.Name);
                var data = objEmpShipIT.resultsTable;
                if (data.Rows.Count > 0)
                {

                    foreach (DataRow dr in data.Rows)
                    {
                        ShipITCommonUse ObjData = new ShipITCommonUse();
                        ObjData.Code = dr["LIFNR"].ToString();
                        ObjData.Name = dr["NAME1"].ToString();
                        ObjSupplierList.Add(ObjData);
                    }

                }

            }
            catch (Exception ex)
            {
                return ObjSupplierList = null;
            }
            return ObjSupplierList;
        }
        public List<ShipITCommonUse> GetSearchDeliveryPlantDetails(ShipITCommonUse ObjDeliPLant)
        {
            List<ShipITCommonUse> ObjDeliveryPlantList = new List<ShipITCommonUse>();
            try
            {
                DataTable tblData = new DataTable();
                ShipIT objEmpShipIT = new ShipIT("", SAPConnStr);
                objEmpShipIT.FetchDileveryPlantDetails(ObjDeliPLant.Code, ObjDeliPLant.Name);
                var data = objEmpShipIT.resultsTable;
                if (data.Rows.Count > 0)
                {

                    foreach (DataRow dr in data.Rows)
                    {
                        ShipITCommonUse ObjData = new ShipITCommonUse();
                        ObjData.Code = dr["WERKS"].ToString();
                        ObjData.Name = dr["NAME2"].ToString();
                        ObjData.Address = dr["NAME"].ToString()+ dr["STR_SUPPL1"].ToString() + dr["STR_SUPPL2"].ToString() + dr["CITY1"].ToString() + dr["POST_CODE1"].ToString();
                        ObjDeliveryPlantList.Add(ObjData);
                    }

                }

            }
            catch (Exception ex)
            {
                return ObjDeliveryPlantList = null;
            }
            return ObjDeliveryPlantList;
        }
       
        public List<MaterialDetails> GetSearchMaterialDetails(ShipITCommonUse ObjDeliPLant)
        {
            List<MaterialDetails> ObjMaterialDetails = new List<MaterialDetails>();
            try
            {
                DataTable tblData = new DataTable();
                ShipIT objEmpShipIT = new ShipIT("", SAPConnStr);
                objEmpShipIT.FetchMaterialDetails(ObjDeliPLant.Code);
                var data = objEmpShipIT.resultsTable;
                if (data.Rows.Count > 0)
                {

                    foreach (DataRow dr in data.Rows)
                    {
                        MaterialDetails ObjData = new MaterialDetails();
                        ObjData.MaterialDesc = dr["SHORT_TEXT"].ToString();
                        ObjData.MaterialCode = dr["MATERIAL"].ToString();
                        ObjData.PlantCode = dr["PLANT"].ToString() ;
                        ObjData.POQTY =Convert.ToDecimal(dr["QUANTITY"]);
                        ObjData.POUnit = dr["PO_UNIT"].ToString();
                        ObjData.PODate = dr["PRICE_DATE"].ToString();
                        ObjMaterialDetails.Add(ObjData);
                    }

                }

            }
            catch (Exception ex)
            {
                return ObjMaterialDetails = null;
            }
            return ObjMaterialDetails;
        }
        public ClsResponse CreateShipIT(ShipITModel _ShipITModel, string JsonMaterialList, string JsonApproverList, string JsonFileUploadList)
        {
            ClsResponse msg = new ClsResponse();
            try
            {
                this.InsertShipIT(_ShipITModel, JsonMaterialList, JsonApproverList, JsonFileUploadList);
                if (_ShipITModel.ShipId > 0)
                {
                    msg.RequestId = _ShipITModel.ShipId;
                    msg.IsSuccess = "success";
                    msg.sMessage = "Ship IT  Create Successfully!!";

                    //Email Sendo
                    //MailConfig objMail = new MailConfig();
                    //objMail.SendMailForApprovalExpenses(_ShipITModel);
                }
            }
            catch (Exception ex)
            {
                msg.IsSuccess = "error";
                msg.sMessage = ex.Message;
            }
            return msg;
        }
        private void InsertShipIT(ShipITModel _ShipITModel, string JsonMaterialList, string JsonApproverList, string JsonFileUploadList)
        {
            SqlConnection conn = SezConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();
            try
            {

                //Insert ManageRequest
                List<SqlParameter> param_ManageRequest = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _ShipITModel.RequestId },
                    new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.Int, Value= _log.ProcessId },
                     new SqlParameter() {ParameterName = "@Status", SqlDbType =SqlDbType.Int, Value = _ShipITModel.Status="9"},
                    new SqlParameter() {ParameterName = "@CurrentUser", SqlDbType =SqlDbType.NVarChar, Value = _ShipITModel.CurrentUser },
                    new SqlParameter() {ParameterName = "@CurrUserName", SqlDbType =SqlDbType.NVarChar, Value = _ShipITModel.CurrEmpName },
                    new SqlParameter() {ParameterName = "@CurrUserEmail", SqlDbType =SqlDbType.NVarChar, Value = _ShipITModel.CurrEmpEmail },
                    new SqlParameter() {ParameterName = "@CurrUserEmpCode", SqlDbType =SqlDbType.BigInt, Value = _ShipITModel.CurrEmpCode },
                     new SqlParameter() {ParameterName = "@NextUserDomainId", SqlDbType =SqlDbType.NVarChar, Value =_ShipITModel.NextApprover},
                      new SqlParameter() { ParameterName = "@ApproverLevel", SqlDbType = SqlDbType.NVarChar, Value =  0 },
                       new SqlParameter() { ParameterName = "@NextApproverLevel", SqlDbType = SqlDbType.BigInt, Value =  1 },
                    new SqlParameter() {ParameterName = "@Remarks", SqlDbType =SqlDbType.NVarChar, Value = _ShipITModel.RequestorRemark },
                    new SqlParameter() {ParameterName = "@ApproverRole", SqlDbType =SqlDbType.NVarChar, Value = "Creator"}
                };
                _ShipITModel.RequestId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_ShipIT_ManageRequest", param_ManageRequest);

                //Insert Shipment Details
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@ShipId", SqlDbType =SqlDbType.BigInt, Value= _ShipITModel.ShipId },
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType = SqlDbType.BigInt, Value= _ShipITModel.RequestId },
                    new SqlParameter() {ParameterName = "@RequestType", SqlDbType =SqlDbType.NVarChar, Value = _ShipITModel.RequestType ??(object)DBNull.Value},
                    new SqlParameter() {ParameterName = "@SupplierCode", SqlDbType =SqlDbType.NVarChar, Value = _ShipITModel.SupplierCode },
                    new SqlParameter() {ParameterName = "@SupplierName", SqlDbType =SqlDbType.NVarChar, Value = _ShipITModel.SupplierName },
                    new SqlParameter() {ParameterName = "@Phone", SqlDbType =SqlDbType.NVarChar, Value = _ShipITModel.Phone ??(object)DBNull.Value},
                    new SqlParameter() {ParameterName = "@EmailId", SqlDbType =SqlDbType.NVarChar, Value = _ShipITModel.EmailId },
                    new SqlParameter() {ParameterName = "@FaxId", SqlDbType =SqlDbType.NVarChar, Value = _ShipITModel.FaxId ??(object)DBNull.Value},
                    new SqlParameter() {ParameterName = "@SupplierAddress", SqlDbType =SqlDbType.NVarChar, Value = _ShipITModel.SupplierAddress },
                    new SqlParameter() {ParameterName = "@DeliveryPlant", SqlDbType =SqlDbType.NVarChar, Value = _ShipITModel.DeliveryPlant??(object)DBNull.Value },
                    new SqlParameter() {ParameterName = "@DeliveryPlantAddress", SqlDbType =SqlDbType.NVarChar, Value = _ShipITModel.DeliveryPlantAddress },
                    new SqlParameter() {ParameterName = "@ModeOfShipment", SqlDbType =SqlDbType.NVarChar, Value = _ShipITModel.ModeOfShipment },
                    new SqlParameter() {ParameterName = "@CargoReadyDate", SqlDbType =SqlDbType.DateTime, Value = _ShipITModel.CargoReadyDate },
                    new SqlParameter() {ParameterName = "@ShipmentTerm", SqlDbType =SqlDbType.NVarChar, Value = _ShipITModel.ShipmentTerm ??(object)DBNull.Value},
                    new SqlParameter() {ParameterName = "@GrossWeight", SqlDbType =SqlDbType.NVarChar, Value =_ShipITModel.GrossWeight},
                    new SqlParameter() {ParameterName = "@GrossWeight1", SqlDbType =SqlDbType.NVarChar, Value = _ShipITModel.GrossWeight1 },
                    new SqlParameter() {ParameterName = "@Increaseincost", SqlDbType =SqlDbType.NVarChar, Value = _ShipITModel.Increaseincost },
                    new SqlParameter() {ParameterName = "@RequestorRemark", SqlDbType =SqlDbType.NVarChar, Value = _ShipITModel.RequestorRemark },
                    new SqlParameter() {ParameterName = "@CreatedBy", SqlDbType =SqlDbType.NVarChar, Value = _ShipITModel.CurrEmpName +'('+ _ShipITModel.CurrentUser+')' }

                };
                _ShipITModel.ShipId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_ShipIT_ShipmentDetails", param);


                if (_ShipITModel.ShipId > 0)
                {
                    //Insert Material Details
                    if (JsonMaterialList != "")
                    {
                        List<SqlParameter> remparam_Material = new List<SqlParameter>()
                            {
                            new SqlParameter() {ParameterName = "@ShipId", SqlDbType =SqlDbType.BigInt, Value= _ShipITModel.ShipId },
                            new SqlParameter() {ParameterName = "@JsonMaterialList", SqlDbType =SqlDbType.NVarChar, Value= JsonMaterialList},
                                };
                        int icount = Convert.ToInt32(SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_ShipIT_MaterialDetails", remparam_Material));

                    }

                    //Insert Approval Details
                    if (JsonApproverList != "")
                    {
                        List<SqlParameter> remparam_Approval = new List<SqlParameter>()
                            {
                            new SqlParameter() {ParameterName = "@ShipId", SqlDbType =SqlDbType.BigInt, Value= _ShipITModel.ShipId },
                            new SqlParameter() {ParameterName = "@JsonApproverList", SqlDbType =SqlDbType.NVarChar, Value= JsonApproverList},
                                };
                        int icount = Convert.ToInt32(SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_ShipIT_ApprovalDetails", remparam_Approval));

                    }

                    //Insert File Attachment
                    if (JsonFileUploadList != "")
                    {
                        List<SqlParameter> remparam_File = new List<SqlParameter>()
                        {
                        new SqlParameter() {ParameterName = "@ShipId", SqlDbType =SqlDbType.BigInt, Value= _ShipITModel.ShipId },
                        new SqlParameter() {ParameterName = "@JsonFileUploadList", SqlDbType =SqlDbType.NVarChar, Value= JsonFileUploadList},
                        };
                        int icount = Convert.ToInt32(SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_ShipIT_FileAttachment", remparam_File));
                    }
                }
                sqlTrans.Commit();
                
            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                // print error log
                _log.OccureBy = "";
                _log.RequestId = _ShipITModel.RequestId;
                _log.FuntName = "InsertShipIT";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                SezConn.AddErrorLog(_log);
            }
        }

        //Approval by Approver
        public ClsResponse ApprovedShipIT(ShipITModel _ShipITModel, string JsonMaterialList, string JsonApproverList, string JsonFileUploadList)
        {
            ClsResponse msg = new ClsResponse();
            try
            {
                this.UpdateApproverShipIT(_ShipITModel, JsonMaterialList, JsonApproverList, JsonFileUploadList);
                if (_ShipITModel.ShipId > 0)
                {
                    msg.RequestId = _ShipITModel.ShipId;
                    msg.IsSuccess = "success";
                    msg.sMessage = "Ship IT  Create Successfully!!";

                    //Email Sendo
                    //MailConfig objMail = new MailConfig();
                    //objMail.SendMailForApprovalExpenses(_ShipITModel);
                }
            }
            catch (Exception ex)
            {
                msg.IsSuccess = "error";
                msg.sMessage = ex.Message;
            }
            return msg;
        }
        private void UpdateApproverShipIT(ShipITModel _ShipITModel, string JsonMaterialList, string JsonApproverList, string JsonFileUploadList)
        {
            SqlConnection conn = SezConn.GetConnection();
            conn.Open();
            SqlTransaction sqlTrans = conn.BeginTransaction();
            try
            {
                string NxtApprlevel = string.Empty;
                string NextApproverDomain = string.Empty;
                string ApproverRole = string.Empty;

                long NextApproverLevel = _ShipITModel.ApproverLevel + 1;
                 NxtApprlevel = NextApproverLevel.ToString();
                var NextApprover = _ShipITModel.lstApprovalDetails.Find(x => x.ApproverLevel == NxtApprlevel);
                if (NextApprover != null)
                {
                    NextApproverDomain = NextApprover.DomainId;
                    ApproverRole = "Approver";
                }
                else
                {
                    NextApproverDomain = "ForeignTrade";
                    ApproverRole = "ForeignTrade";
                }

                //update ManageRequest
                List<SqlParameter> param_ManageRequest = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@RequestId", SqlDbType =SqlDbType.BigInt, Value= _ShipITModel.RequestId },
                    new SqlParameter() {ParameterName = "@ProcessId", SqlDbType = SqlDbType.Int, Value= _log.ProcessId },
                     new SqlParameter() {ParameterName = "@Status", SqlDbType =SqlDbType.Int, Value = _ShipITModel.Status},
                    new SqlParameter() {ParameterName = "@CurrentUser", SqlDbType =SqlDbType.NVarChar, Value = _ShipITModel.CurrentUser },
                    new SqlParameter() {ParameterName = "@CurrUserName", SqlDbType =SqlDbType.NVarChar, Value = _ShipITModel.CurrEmpName },
                    new SqlParameter() {ParameterName = "@CurrUserEmail", SqlDbType =SqlDbType.NVarChar, Value = _ShipITModel.CurrEmpEmail },
                    new SqlParameter() {ParameterName = "@CurrUserEmpCode", SqlDbType =SqlDbType.BigInt, Value = _ShipITModel.CurrEmpCode },
                     new SqlParameter() {ParameterName = "@NextUserDomainId", SqlDbType =SqlDbType.NVarChar, Value =NextApproverDomain},
                      new SqlParameter() { ParameterName = "@ApproverLevel", SqlDbType = SqlDbType.NVarChar, Value =  _ShipITModel.ApproverLevel },
                      new SqlParameter() { ParameterName = "@NextApproverLevel", SqlDbType = SqlDbType.NVarChar, Value =  NextApproverLevel },
                    new SqlParameter() {ParameterName = "@Remarks", SqlDbType =SqlDbType.NVarChar, Value = _ShipITModel.RequestorRemark },
                    new SqlParameter() {ParameterName = "@ApproverRole", SqlDbType =SqlDbType.NVarChar, Value = ApproverRole}
                };
                _ShipITModel.RequestId = SezConn.ExecuteScalar(conn, sqlTrans, "Usp_InsUpd_ShipIT_ManageRequest", param_ManageRequest);

                
                sqlTrans.Commit();

            }
            catch (Exception ex)
            {
                sqlTrans.Rollback();
                // print error log
                _log.OccureBy = "";
                _log.RequestId = _ShipITModel.RequestId;
                _log.FuntName = "InsertShipIT";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                SezConn.AddErrorLog(_log);
            }
        }
        public ShipITModel GetShipDetailsJson(string RequestId)
        {
            ShipITModel lstData = new ShipITModel();
            try
            {
                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[USP_Get_ShipIT_ShipmentDetails]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            lstData.RequestType = Convert.ToString(dr["RequestType"]);
                            lstData.SupplierCode = Convert.ToString(dr["SupplierCode"]);
                            lstData.SupplierName = Convert.ToString(dr["SupplierName"]);
                            lstData.Phone = Convert.ToString(dr["Phone"]);
                            lstData.EmailId = Convert.ToString(dr["EmailId"]);
                            lstData.FaxId = Convert.ToString(dr["FaxId"]);
                            lstData.SupplierAddress = Convert.ToString(dr["SupplierAddress"]);
                            lstData.DeliveryPlant = Convert.ToString(dr["DeliveryPlant"]);
                            lstData.DeliveryPlantAddress = Convert.ToString(dr["DeliveryPlantAddress"]);
                            lstData.ModeOfShipment = Convert.ToString(dr["ModeOfShipment"]);
                            lstData.CargoReadyDate = Convert.ToDateTime(dr["CargoReadyDate"]);
                            lstData.ShipmentTerm = Convert.ToString(dr["ShipmentTerm"]);
                            lstData.GrossWeight = Convert.ToString(dr["GrossWeight"]);
                            lstData.GrossWeight1 = Convert.ToString(dr["GrossWeight1"]);
                            lstData.Increaseincost = Convert.ToString(dr["Increaseincost"]);
                            lstData.RequestorRemark = Convert.ToString(dr["RequestorRemark"]);
                            lstData.ApproverLevel = Convert.ToInt32(dr["ApproverLevel"]);
                            lstData.CreatedBy = Convert.ToString(dr["CreatedBy"]);
                            lstData.CreatedOn = Convert.ToString(dr["CreatedOn"]);
                            lstData.RequestId = Convert.ToInt32(dr["RequestId"]);


                        }
                    }


                    //Material Details
                     SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[USP_Get_ShipIT_MaterialDetails]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        lstData.lstMaterialDetail = new List<MaterialDetailList>();
                        while (dr.Read())
                        {
                            lstData.lstMaterialDetail.Add(new MaterialDetailList
                            {
                                PONo = Convert.ToString(dr["PONo"]),
                                MaterialCode = Convert.ToString(dr["MaterialCode"]),
                                MaterialDesc = Convert.ToString(dr["MaterialDesc"]),
                                POUnit = Convert.ToString(dr["POUnit"]),
                                POQTY = Convert.ToDecimal(dr["POQTY"]),
                                LCNo = Convert.ToString(dr["LCNo"]),
                                LCDate = Convert.ToString(dr["LCDate"]),
                                Dimension = Convert.ToDecimal(dr["Dimension"]),
                                NoOfPackages = Convert.ToString(dr["NoOfPackages"]),
                                NatureOfGood = Convert.ToDecimal(dr["NatureOfGood"]),
                                PODate = Convert.ToDateTime(dr["PODate"]),
                                Availability = Convert.ToDecimal(dr["Availability"]),
                            });

                        }
                    }

                    //Approver Level
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[USP_Get_ShipIT_ApproverDetails]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        lstData.lstApprovalDetails = new List<ApprovalDetailsList>();
                        while (dr.Read())
                        {
                            lstData.lstApprovalDetails.Add(new ApprovalDetailsList
                            {
                                ApproverLevel = Convert.ToString(dr["ApproverLevel"]),
                                ApproverName = Convert.ToString(dr["ApproverName"]),
                                ApproverEmail = Convert.ToString(dr["ApproverEmail"]),
                                DomainId = Convert.ToString(dr["DomainId"])
                            });
                        }
                    }

                    //Approver History
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[USP_Get_AE_ApprovalHistory]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        lstData.lstShipIt_ApprovalHistory = new List<ShipIT_ApprovalHistory>();
                        while (dr.Read())
                        {
                            lstData.lstShipIt_ApprovalHistory.Add(new ShipIT_ApprovalHistory
                            {
                                Status = Convert.ToString(dr["Status"]),
                                EmpName = Convert.ToString(dr["EmpName"]),
                                Remarks = Convert.ToString(dr["Remarks"]),
                                ApprovalLevel = Convert.ToInt32(dr["ApproverLevel"]),
                                CreatedOn = Convert.ToString(dr["CreatedOn"])
                            });
                        }
                    }

                    //File Attachment
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[USP_Get_ShipIT_FileAttachment]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        lstData.lstFileUploadDetails = new List<FileUploadList_ShipIT>();
                        while (dr.Read())
                        {
                            lstData.lstFileUploadDetails.Add(new FileUploadList_ShipIT
                            {
                                FileName = Convert.ToString(dr["FileName"]),
                                KeyWord = Convert.ToString(dr["KeyWord"]),
                                Description = Convert.ToString(dr["Description"]),
                                CreatedBy = Convert.ToString(dr["CreatedBy"]),
                                CreatedOn = Convert.ToString(dr["CreatedOn"]),
                            });
                        }
                    }


                }
            }
            catch (Exception exp)
            {
                //lstData.Add(new ApprovalExpModel
                //{
                //    IsSuccess = "fail",
                //    sMessage = "Exception Message :-" + Convert.ToString(exp.Message)
                //});
            }
            return lstData;
        }
    }
}