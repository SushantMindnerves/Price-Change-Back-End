using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using SEZWebAPI.Models;
using System.Data;
using CommonLibrary;

namespace SEZWebAPI.DAL
{
    public class ExpenseReimbursementDAL
    {
        //string _EncryptDecryptKey = "sblw-3hn8-sqoy19";
        //sResult = CryptoEngine.Encrypt(sData, _EncryptDecryptKey); 
        //sResult = CryptoEngine.Decrypt(sData, _EncryptDecryptKey);  
        //string strmessage = string.Empty;
        string SQLConString = Convert.ToString(ConfigurationManager.ConnectionStrings["SEZConn"]);
        static string SAPHR_SQLConString = ConfigurationManager.ConnectionStrings["SAPHrConn"].ToString();

        SqlConnection SqlCon = null;
        SqlCommand SqlCmd = null;
        SqlDataReader dr;


        #region  GetEmployeeReportingLine
        public List<ClsEmployeeReportingLine> GetEmployeeReportingLine(string EmpCode)
        {
            List<ClsEmployeeReportingLine> lstData = new List<ClsEmployeeReportingLine>();
            try
            {
                using (SqlCon = new SqlConnection(SAPHR_SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[ExpRemGetEmployeeReportingLine]", SqlCon);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlCmd.Parameters.AddWithValue("@EmpCode", EmpCode);
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            lstData.Add(new ClsEmployeeReportingLine
                            {
                                Id = Convert.ToInt64(dr["Id"]),
                                EmpCode = Convert.ToInt64(dr["EmpCode"]),
                                Level = (dr["Level"] == null) ? 0 : Convert.ToInt32(dr["Level"]),
                                Grade = Convert.ToString(dr["Trfar"]),
                                EmployeeNumber = (dr["Employeenumber"] == null) ? 0 : Convert.ToInt64(dr["Employeenumber"]),
                                Firstname = Convert.ToString(dr["Firstname"]),
                                LastName = Convert.ToString(dr["Lastname"]),
                                Position = (dr["Position"] == null) ? 0 : Convert.ToInt32(dr["Position"]),
                                NameOfPosition = Convert.ToString(dr["Nameofposition"]),
                                Orgunit = Convert.ToString(dr["Orgunit"]),
                                NameOfOrgUnit = Convert.ToString(dr["Nameoforgunit"]),
                                CompanyCode = (dr["Companycode"] == null) ? 0 : Convert.ToInt32(dr["Companycode"]),
                                NameOfCompanyCode = Convert.ToString(dr["Nameofcompanycode"]),
                                Location = Convert.ToString(dr["Location"]),
                                NameOfLocation = Convert.ToString(dr["Nameoflocation"]),
                                CostCenter = (dr["Costcenter"] == null) ? 0 : Convert.ToInt32(dr["Costcenter"]),
                                NameOfCostcenter = Convert.ToString(dr["Nameofcostcenter"]),
                                Contact = Convert.ToString(dr["Contact"]),
                                EmailId = Convert.ToString(dr["Emailid"]),
                                Dar01 = Convert.ToString(dr["Dar01"]),
                                ReportingUsrid = Convert.ToString(dr["Usrid"]),
                                Td = Convert.ToString(dr["Td"]),
                                IsSuccess = "success",
                                sMessage = "success"
                            });
                        }
                    }
                    else
                    {
                        lstData.Add(new ClsEmployeeReportingLine
                        {
                            IsSuccess = "fail",
                            sMessage = "No any Record found"
                        });
                    }
                }
            }
            catch (Exception exp)
            {
                lstData.Add(new ClsEmployeeReportingLine
                {
                    IsSuccess = "fail",
                    sMessage = "Exception Message :-" + Convert.ToString(exp.Message)
                });
            }
            return lstData;
        }
        #endregion GetEmployeeReportingLine


        #region  GetVehicleReimburseType
        public List<ClsVehicleReimburseType> GetVehicleReimburseType()
        {
            List<ClsVehicleReimburseType> lstData = new List<ClsVehicleReimburseType>();
            try
            {
                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[Expr_USP_GetVehicleReimburseType]", SqlCon);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {

                            lstData.Add(new ClsVehicleReimburseType
                            {
                                //Id = DataEncrypterDecrypter.Encrypt(Convert.ToString(dr["VehicleReimTypeId"]), _EncryptDecryptKey),
                                Id = Convert.ToString(dr["VehicleReimTypeId"]),
                                Name = Convert.ToString(dr["VehicleReimTypeName"]),
                                SubType = Convert.ToString(dr["SubType"]),
                                IsSuccess = "success",
                                sMessage = "success"
                            });
                        }
                    }
                    else
                    {
                        lstData.Add(new ClsVehicleReimburseType
                        {
                            IsSuccess = "fail",
                            sMessage = "No any Record found"
                        });
                    }
                }
            }
            catch (Exception exp)
            {
                lstData.Add(new ClsVehicleReimburseType
                {
                    IsSuccess = "fail",
                    sMessage = "Exception Message :-" + Convert.ToString(exp.Message)
                });
            }
            return lstData;
        }
        #endregion

        #region  GetFuelReimbursementRate
        public List<ClsFuelReimbursementRate> GetFuelReimbursementRate()
        {
            List<ClsFuelReimbursementRate> lstData = new List<ClsFuelReimbursementRate>();
            try
            {
                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[Expr_USP_GetFuelReimbursementRate]", SqlCon);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            lstData.Add(new ClsFuelReimbursementRate
                            {
                                FuelReimbursementId = Convert.ToInt32(dr["FuelReimbursementId"]),
                                FuelPrice = Convert.ToDecimal(dr["FuelPrice"]),
                                FuelPriceUpTo = Convert.ToDecimal(dr["FuelPriceUpTo"]),
                                FourWheelerRate = Convert.ToDecimal(dr["FourWheelerRate"]),
                                TwoWheelerRate = Convert.ToDecimal(dr["TwoWheelerRate"]),
                                IsSuccess = "success",
                                sMessage = "success"
                            });
                        }
                    }
                    else
                    {
                        lstData.Add(new ClsFuelReimbursementRate
                        {
                            IsSuccess = "fail",
                            sMessage = "No any Record found"
                        });
                    }
                }
            }
            catch (Exception exp)
            {
                lstData.Add(new ClsFuelReimbursementRate
                {
                    IsSuccess = "fail",
                    sMessage = "Exception Message :-" + Convert.ToString(exp.Message)
                });
            }
            return lstData;
        }
        #endregion



        #region  GetVehicleReimburseType
        public List<ClsExpApproverDetails> GetExprFinalApproverOrCasherDetails()
        {
            List<ClsExpApproverDetails> lstData = new List<ClsExpApproverDetails>();
            try
            {
                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[Expr_USP_GetFinalApproverOrCasherDetails]", SqlCon);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            lstData.Add(new ClsExpApproverDetails
                            {
                                UserId = Convert.ToString(dr["UserId"]),
                                EmpCode = Convert.ToString(dr["EmpCode"]),
                                DomainId = Convert.ToString(dr["DomainId"]),
                                EmailId = Convert.ToString(dr["EmailId"]),
                                EmpName = Convert.ToString(dr["EmpName"]),
                                Role = Convert.ToString(dr["Role"]),
                                Description = Convert.ToString(dr["Description"]),
                                ProcessId = Convert.ToString(dr["ProcessId"]),
                                IsSuccess = "success",
                                sMessage = "success"
                            });
                        }
                    }
                    else
                    {
                        lstData.Add(new ClsExpApproverDetails
                        {
                            IsSuccess = "fail",
                            sMessage = "No any Record found"
                        });
                    }
                }
            }
            catch (Exception exp)
            {
                lstData.Add(new ClsExpApproverDetails
                {
                    IsSuccess = "fail",
                    sMessage = "Exception Message :-" + Convert.ToString(exp.Message)
                });
            }
            return lstData;
        }
        #endregion

        #region  GetConveyanceReimbursement
        public List<ClsExprConveyanceReimbursement> GetConveyanceReimbursement(string RequestId)
        {
            List<ClsExprConveyanceReimbursement> lstData = new List<ClsExprConveyanceReimbursement>();
            try
            {
                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[Expr_USP_GetConveyanceReimbursement]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            lstData.Add(new ClsExprConveyanceReimbursement
                            {
                                ConveyanceReimbursementId = Convert.ToInt64(dr["ConveyanceReimbursementId"]),
                                RequestId = Convert.ToInt64(dr["RequestId"]),
                                JourneyDate = Convert.ToString(dr["JourneyDate"]),
                                BillNumber = Convert.ToString(dr["BillNumber"]),
                                VehicleReimTypeId = Convert.ToString(dr["VehicleReimTypeId"]),
                                VehicleReimTypeName = Convert.ToString(dr["VehicleReimTypeName"]),
                                DistanceInKm = Convert.ToDecimal(dr["DistanceInKm"]),
                                FirstDestination = Convert.ToString(dr["FirstDestination"]),
                                EndDestination = Convert.ToString(dr["EndDestination"]),
                                BillAmount = Convert.ToDecimal(dr["BillAmount"]),
                                FuelPricePerLitre = Convert.ToDecimal(dr["FuelPricePerLitre"]),
                                FuelType = Convert.ToString(dr["FuelType"]),
                                Remarks = Convert.ToString(dr["Remarks"]),
                                ApprovedAmount = Convert.ToDecimal(dr["ApprovedAmount"]),
                                IsAccepted = Convert.ToBoolean(dr["IsAccepted"]),
                                InitiatorEmpCode = Convert.ToString(dr["InitiatorEmpCode"]),
                                CreatedByDomainId = Convert.ToString(dr["CreatedBy"]),
                                ComCode = Convert.ToString(dr["ComCode"]),
                                Glcode = Convert.ToString(dr["Glcode"]),
                                ApproverRemarks = Convert.ToString(dr["ApproverRemarks"]),
                                CreatedOn = Convert.ToString(dr["CreatedOn"]),
                                StatusId = Convert.ToInt64(dr["StatusId"]),
                                IsSuccess = "success",
                                sMessage = "success"
                            });
                        }
                    }
                    else
                    {
                        lstData.Add(new ClsExprConveyanceReimbursement
                        {
                            IsSuccess = "fail",
                            sMessage = "No any Record found"
                        });
                    }
                }
            }
            catch (Exception exp)
            {
                lstData.Add(new ClsExprConveyanceReimbursement
                {
                    IsSuccess = "fail",
                    sMessage = "Exception Message :-" + Convert.ToString(exp.Message)
                });
            }
            return lstData;
        }
        #endregion

        #region  GetOtherReimbursement
        public List<ClsExprOtherReimbursement> GetOtherReimbursement(string RequestId)
        {
            List<ClsExprOtherReimbursement> lstData = new List<ClsExprOtherReimbursement>();
            try
            {
                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[Expr_USP_GetOtherReimbursement]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            lstData.Add(new ClsExprOtherReimbursement
                            {
                                OtherReimbursementId = Convert.ToInt64(dr["OtherReimbursementId"]),
                                RequestId = Convert.ToInt64(dr["RequestId"]),
                                VehicleReimTypeId = Convert.ToString(dr["VehicleReimTypeId"]),
                                VehicleReimTypeName = Convert.ToString(dr["VehicleReimTypeName"]),
                                BillDate = Convert.ToString(dr["BillDate"]),
                                BillNumber = Convert.ToString(dr["BillNumber"]),
                                VendorName = Convert.ToString(dr["VendorName"]),
                                BillAmount = Convert.ToDecimal(dr["BillAmount"]),
                                Remarks = Convert.ToString(dr["Remarks"]),
                                ApprovedAmount = Convert.ToDecimal(dr["ApprovedAmount"]),
                                IsAccepted = Convert.ToBoolean(dr["IsAccepted"]),
                                InitiatorEmpCode = Convert.ToString(dr["InitiatorEmpCode"]),
                                CreatedByDomainId = Convert.ToString(dr["CreatedBy"]),
                                ComCode = Convert.ToString(dr["ComCode"]),
                                Glcode = Convert.ToString(dr["Glcode"]),
                                ApproverRemarks = Convert.ToString(dr["ApproverRemarks"]),
                                CreatedOn = Convert.ToString(dr["CreatedOn"]),
                                StatusId = Convert.ToInt64(dr["StatusId"]),
                                IsSuccess = "success",
                                sMessage = "success"
                            });
                        }
                    }
                    else
                    {
                        lstData.Add(new ClsExprOtherReimbursement
                        {
                            IsSuccess = "fail",
                            sMessage = "No any Record found"
                        });
                    }
                }
            }
            catch (Exception exp)
            {
                lstData.Add(new ClsExprOtherReimbursement
                {
                    IsSuccess = "fail",
                    sMessage = "Exception Message :-" + Convert.ToString(exp.Message)
                });
            }
            return lstData;
        }
        #endregion

        #region  GetMobileReimbursement
        public List<ClsExprMobileReimbursement> GetMobileReimbursement(string RequestId)
        {
            List<ClsExprMobileReimbursement> lstData = new List<ClsExprMobileReimbursement>();
            try
            {
                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[Expr_USP_GetMobileReimbursement]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            lstData.Add(new ClsExprMobileReimbursement
                            {
                                MobileReimbursementId = Convert.ToInt64(dr["MobileReimbursementId"]),
                                RequestId = Convert.ToInt64(dr["RequestId"]),
                                Month = Convert.ToString(dr["Month"]),
                                Year = Convert.ToInt32(dr["Year"]),
                                BillDate = Convert.ToString(dr["BillDate"]),
                                BillNumber = Convert.ToString(dr["BillNumber"]),
                                BillAmount = Convert.ToDecimal(dr["BillAmount"]),
                                IsRequestForExcess = Convert.ToBoolean(dr["IsRequestForExcess"]),
                                Remarks = Convert.ToString(dr["Remarks"]),
                                ApprovedAmount = Convert.ToDecimal(dr["ApprovedAmount"]),
                                AxceedAmount = Convert.ToDecimal(dr["AxceedAmount"]),
                                Rent = Convert.ToDecimal(dr["Rent"]),
                                Usage = Convert.ToDecimal(dr["Usage"]),
                                MobileNo = Convert.ToString(dr["MobileNo"]),
                                ServiceProvider = Convert.ToString(dr["ServiceProvider"]),
                                IsAccepted = Convert.ToBoolean(dr["IsAccepted"]),
                                InitiatorEmpCode = Convert.ToString(dr["InitiatorEmpCode"]),
                                CreatedByDomainId = Convert.ToString(dr["CreatedBy"]),
                                ComCode = Convert.ToString(dr["ComCode"]),
                                Glcode = Convert.ToString(dr["Glcode"]),
                                ApproverRemarks = Convert.ToString(dr["ApproverRemarks"]),
                                CreatedOn = Convert.ToString(dr["CreatedOn"]),
                                StatusId = Convert.ToInt64(dr["StatusId"]),
                                IsSuccess = "success",
                                sMessage = "success"
                            });
                        }
                    }
                    else
                    {
                        lstData.Add(new ClsExprMobileReimbursement
                        {
                            IsSuccess = "fail",
                            sMessage = "No any Record found"
                        });
                    }
                }
            }
            catch (Exception exp)
            {
                lstData.Add(new ClsExprMobileReimbursement
                {
                    IsSuccess = "fail",
                    sMessage = "Exception Message :-" + Convert.ToString(exp.Message)
                });
            }
            return lstData;
        }
        #endregion


        #region  InsertExpenseReimbursement
        public string InsertExpenseReimbursement(
            ref string RequestId,
            string CurrentUser,
            string InitiatorEmpCode,
            string JsonRequestData,
            string JsonRequestDetailsData,
            string JsonConveyanceReimData,
            string JsonOtherReimData,
            string JsonMobileReimData)
        {
            SqlTransaction SqlTran = null;

            string sMessage = "fail";
            try
            {
                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlTran = SqlCon.BeginTransaction();
                    SqlCmd = new SqlCommand();
                    SqlCmd.Connection = SqlCon;
                    SqlCmd.Transaction = SqlTran;
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlCmd.CommandText = "[dbo].[Expr_USP_InsUpd_ManageRequest]";
                    SqlCmd.Parameters.AddWithValue("@JsonRequestData", JsonRequestData);
                    SqlCmd.Parameters.AddWithValue("@JsonRequestDetailsData", JsonRequestDetailsData);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.Parameters.Add("@InsertedIdentity", SqlDbType.BigInt).Direction = ParameterDirection.Output;
                    int RowsAfftedted = SqlCmd.ExecuteNonQuery();
                    RequestId = Convert.ToString(SqlCmd.Parameters["@InsertedIdentity"].Value);

                    if (!string.IsNullOrEmpty(RequestId) && RowsAfftedted > 0)
                    {
                        SqlCmd.Parameters.Clear();
                        SqlCmd.CommandType = CommandType.StoredProcedure;
                        SqlCmd.CommandText = "[dbo].[Expr_USP_InsertExpenseReimbursement]";
                        SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                        SqlCmd.Parameters.AddWithValue("@DomainId", CurrentUser);
                        SqlCmd.Parameters.AddWithValue("@InitiatorEmpCode", InitiatorEmpCode);
                        SqlCmd.Parameters.AddWithValue("@JsonConveyanceReimData", JsonConveyanceReimData);
                        SqlCmd.Parameters.AddWithValue("@JsonOtherReimData", JsonOtherReimData);
                        SqlCmd.Parameters.AddWithValue("@JsonMobileReimData", JsonMobileReimData);
                        int iCount = SqlCmd.ExecuteNonQuery();
                        if (iCount > 0)
                        {
                            SqlTran.Commit();
                            sMessage = "success";
                        }
                    }
                    else
                    {
                        SqlTran.Rollback();
                        sMessage = "fail";
                    }
                }
            }
            catch (Exception exp)
            {
                try
                {
                    SqlTran.Rollback();
                    sMessage = "Exception :-" + Convert.ToString(exp.Message);
                }
                catch (Exception exRollback)
                {
                    Console.WriteLine(exRollback.Message);
                }
            }
            return sMessage;
        }
        #endregion


        #region  GetMobileExpenseLimit
        public ClsMobileExpenseLimitMaster GetMobileExpenseLimit(string EmpCode)
        {
            ClsMobileExpenseLimitMaster lstData = null;
            try
            {
                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[Expr_USP_GetMobileExpenseLimit]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@EmpCode", EmpCode);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            lstData = new ClsMobileExpenseLimitMaster
                            {
                                MobileExpLimitId = Convert.ToInt64(dr["MobileExpLimitId"]),
                                EmpCode = Convert.ToString(dr["EmpCode"]),
                                Grade = Convert.ToString(dr["Grade"]),
                                EmpName = Convert.ToString(dr["EmpName"]),
                                Rent = Convert.ToDecimal(dr["Rent"]),
                                Usage = Convert.ToDecimal(dr["Usage"]),
                                MobileNo = Convert.ToString(dr["MobileNo"]),
                                ServiceProvider = Convert.ToString(dr["ServiceProvider"]),
                                Remarks = Convert.ToString(dr["Remarks"]),
                                ValidFrom = Convert.ToString(dr["ValidFrom"]),
                                ValidTo = Convert.ToString(dr["ValidTo"]),
                                IsSuccess = "success",
                                sMessage = "success"
                            };
                        }
                    }
                    else
                    {
                        lstData = new ClsMobileExpenseLimitMaster
                        {
                            IsSuccess = "fail",
                            sMessage = "No any Record found"
                        };
                    }
                }
            }
            catch (Exception exp)
            {
                lstData = new ClsMobileExpenseLimitMaster
                {
                    IsSuccess = "fail",
                    sMessage = "Exception Message :-" + Convert.ToString(exp.Message)
                };
            }
            return lstData;
        }
        #endregion


        #region  GetConveyanceReimbursement
        public ClsExpenseReimbursementWrapper GetExpenseReimbursementJson(string RequestId)
        {
            ClsExpenseReimbursementWrapper lstData = new ClsExpenseReimbursementWrapper();
            try
            {
                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[Expr_USP_GetExprReimbursementRequestJson]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            //lstData.ComCode = Convert.ToString(dr["ComCode"]);
                            lstData.EmpID = Convert.ToString(dr["EmpID"]);
                            lstData.empItemTxt = Convert.ToString(dr["empItemTxt"]);
                            lstData.HeaderText = Convert.ToString(dr["HeaderText"]);
                            lstData.processInstanceId = Convert.ToString(dr["processInstanceId"]);
                            lstData.processTemplateId = Convert.ToString(dr["processTemplateId"]);
                            lstData.RefDoctext = Convert.ToString(dr["RefDoctext"]);
                            lstData.RequestTotal = Convert.ToString(dr["RequestTotal"]);
                        }
                    }


                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[Expr_USP_GetConveyanceReimbursementJson]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        lstData.convTotal = new List<ConvDetails>();
                        while (dr.Read())
                        {
                            lstData.convTotal.Add(new ConvDetails
                            {
                                Glcode = Convert.ToString(dr["Glcode"]),
                                EmpID = Convert.ToString(dr["EmpID"]),
                                HeaderText = Convert.ToString(dr["HeaderText"]),
                                ConvDesc = Convert.ToString(dr["ConvDesc"]),
                                ComCode = Convert.ToString(dr["ComCode"]),
                                ConvTotal = Convert.ToString(dr["ConvTotal"])
                            });
                            lstData.ComCode = Convert.ToString(dr["ComCode"]);
                        }
                    }


                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[Expr_USP_GetMobileReimbursementJson]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        lstData.telTotal = new List<TelDetails>();
                        while (dr.Read())
                        {
                            lstData.telTotal.Add(new TelDetails
                            {
                                Glcode = Convert.ToString(dr["Glcode"]),
                                EmpID = Convert.ToString(dr["EmpID"]),
                                HeaderText = Convert.ToString(dr["HeaderText"]),
                                TeleDesc = Convert.ToString(dr["TeleDesc"]),
                                ComCode = Convert.ToString(dr["ComCode"]),
                                TeleTotal = Convert.ToString(dr["TeleTotal"])
                            });
                            lstData.ComCode = Convert.ToString(dr["ComCode"]);
                        }
                    }

                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[Expr_USP_GetOtherReimbursementJson]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        lstData.glDetails = new List<GLDetails>();
                        while (dr.Read())
                        {
                            lstData.glDetails.Add(new GLDetails
                            {
                                Glcode = Convert.ToString(dr["Glcode"]),
                                EmpID = Convert.ToString(dr["EmpID"]),
                                HeaderText = Convert.ToString(dr["HeaderText"]),
                                ConvDesc = Convert.ToString(dr["ConvDesc"]),
                                ComCode = Convert.ToString(dr["ComCode"]),
                                ConvTotal = Convert.ToString(dr["ConvTotal"])
                            });
                            lstData.ComCode = Convert.ToString(dr["ComCode"]);
                        }
                    }

                }
            }
            catch (Exception exp)
            {
                //lstData.Add(new ClsExpenseReimbursementWrapper
                //{
                //    IsSuccess = "fail",
                //    sMessage = "Exception Message :-" + Convert.ToString(exp.Message)
                //});
            }
            return lstData;
        }
        #endregion

        #region  GetMobileReimbursement
        public List<ClsManageRequestDetails> GetManageRequestDetails(string RequestId)
        {
            List<ClsManageRequestDetails> lstData = new List<ClsManageRequestDetails>();
            try
            {
                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[Expr_USP_GetManageRequestDetails]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", RequestId);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            lstData.Add(new ClsManageRequestDetails
                            {
                                Name = Convert.ToString(dr["Name"]),
                                EmpCode = Convert.ToInt64(dr["EmpCode"]),
                                DomainId = Convert.ToString(dr["DomainId"]),
                                EmailId = Convert.ToString(dr["EmailId"]),
                                UserType = Convert.ToString(dr["UserType"]),
                                SubmittedDate = Convert.ToString(dr["SubmittedDate"]),
                                IsSuccess = "success",
                                sMessage = "success"
                            });
                        }
                    }
                    else
                    {
                        lstData.Add(new ClsManageRequestDetails
                        {
                            IsSuccess = "fail",
                            sMessage = "No any Record found"
                        });
                    }
                }
            }
            catch (Exception exp)
            {
                lstData.Add(new ClsManageRequestDetails
                {
                    IsSuccess = "fail",
                    sMessage = "Exception Message :-" + Convert.ToString(exp.Message)
                });
            }
            return lstData;
        }
        #endregion


        #region  GetMobileExpenseLimitAllEmployee
        public List<ClsMobileExpenseLimitMaster> GetMobileExpenseLimitAllEmployee()
        {
            List<ClsMobileExpenseLimitMaster> lstData = new List<ClsMobileExpenseLimitMaster>();
            try
            {
                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[Expr_USP_GetMobileExpenseLimitAllEmployee]", SqlCon);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            lstData.Add(new ClsMobileExpenseLimitMaster
                            {
                                SrNo = Convert.ToInt64(dr["SrNo"]),
                                MobileExpLimitId = Convert.ToInt64(dr["MobileExpLimitId"]),
                                EmpCode = Convert.ToString(dr["EmpCode"]),
                                Grade = Convert.ToString(dr["Grade"]),
                                EmpName = Convert.ToString(dr["EmpName"]),
                                Rent = Convert.ToDecimal(dr["Rent"]),
                                Usage = Convert.ToDecimal(dr["Usage"]),
                                MobileNo = Convert.ToString(dr["MobileNo"]),
                                ServiceProvider = Convert.ToString(dr["ServiceProvider"]),
                                Remarks = Convert.ToString(dr["Remarks"]),
                                ValidFrom = Convert.ToString(dr["ValidFrom"]),
                                ValidTo = Convert.ToString(dr["ValidTo"]),
                                //IsActive = ((dr["IsActive"] == null || string.IsNullOrEmpty(Convert.ToString(dr["IsActive"])))? false : true),  
                                IsActive = ((dr["IsActive"] == null || string.IsNullOrEmpty(Convert.ToString(dr["IsActive"]))) ? "0" : Convert.ToString(dr["IsActive"])),
                                IsSuccess = "success",
                                sMessage = "success"
                            });
                        }
                    }
                    else
                    {
                        lstData.Add(new ClsMobileExpenseLimitMaster
                        {
                            IsSuccess = "fail",
                            sMessage = "No any Record found"
                        });
                    }
                }
            }
            catch (Exception exp)
            {
                lstData.Add(new ClsMobileExpenseLimitMaster
                {
                    IsSuccess = "fail",
                    sMessage = "Exception Message :-" + Convert.ToString(exp.Message)
                });
            }
            return lstData;
        }
        #endregion


        #region  InsertMobileExpenseLimit
        public string InsertMobileExpenseLimit(string CurrentUser, string JsonData)
        {
            string sMessage = "fail";
            try
            {
                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand();
                    SqlCmd.Connection = SqlCon;
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlCmd.CommandText = "[dbo].[Expr_USP_InsertMobileExpenseLimitMaster]";
                    SqlCmd.Parameters.AddWithValue("@DomainId", CurrentUser);
                    SqlCmd.Parameters.AddWithValue("@JsonData", JsonData);
                    int RowsAfftedted = SqlCmd.ExecuteNonQuery();
                    sMessage = (RowsAfftedted > 0) ? "success" : "fail";
                }
            }
            catch (Exception exp)
            {
                sMessage = "Exception :-" + Convert.ToString(exp.Message);
            }
            return sMessage;
        }
        #endregion


        public ClsResponse CheckDuplicateBillNumber(string sData, string RType, string EmpCode)
        {
            string duplicateBills = string.Empty;
            ClsResponse sResponse = new ClsResponse();
            try
            {
                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[Expr_USP_CheckDuplicateReimbursementBill]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@EmpCode", EmpCode);
                    SqlCmd.Parameters.AddWithValue("@sData", sData);
                    SqlCmd.Parameters.AddWithValue("@RType", RType);
                    SqlCmd.CommandType = CommandType.StoredProcedure;

                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            //duplicateBills += Convert.ToString(dr["BillNumber"]);
                            if (string.IsNullOrEmpty(sResponse.sMessage))
                            {
                                sResponse.sMessage = "Duplicate Bill Nummber " + Convert.ToString(dr["BillNumber"]);
                            }
                            else
                            {
                                sResponse.sMessage += ", " + Convert.ToString(dr["BillNumber"]);
                            }
                            sResponse.IsSuccess = "duplicate";
                        }
                    }
                    else
                    {
                        sResponse.sMessage = "success";
                        sResponse.IsSuccess = "success";
                    }
                }
            }
            catch (Exception exp)
            {
                sResponse.IsSuccess = "fail";
                sResponse.IsSuccess = "Exception :- " + exp.Message;
            }
            return sResponse;
        }

        public ClsResponse CheckPaidMobileBill(string EmpCode, string MobileNo, string Month, string Year)
        {
            string duplicateBills = string.Empty;
            ClsResponse sResponse = new ClsResponse();
            try
            {
                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[Expr_USP_CheckPaidMobileBill]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@EmpCode", EmpCode);
                    SqlCmd.Parameters.AddWithValue("@MobileNo", MobileNo);
                    SqlCmd.Parameters.AddWithValue("@Month", Month);
                    SqlCmd.Parameters.AddWithValue("@Year", Year);
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            //duplicateBills += Convert.ToString(dr["BillNumber"]);

                            if (string.IsNullOrEmpty(sResponse.sMessage))
                            {
                                sResponse.sMessage = "Already Reimbure for Month " + Convert.ToString(dr["Month"]) + " & Year " + Convert.ToString(dr["Year"]);
                            }


                            sResponse.IsSuccess = "duplicate";
                        }
                    }
                    else
                    {
                        sResponse.sMessage = "success";
                        sResponse.IsSuccess = "success";
                    }
                }
            }
            catch (Exception exp)
            {
                sResponse.IsSuccess = "fail";
                sResponse.IsSuccess = "Exception :- " + exp.Message;
            }
            return sResponse;
        }

        #region  InsertActivityLog
        public string InsertActivityLog(ClsActivityLog logAct)
        {
            string sMessage = "fail";
            try
            {
                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand();
                    SqlCmd.Connection = SqlCon;
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlCmd.CommandText = "[dbo].[Expr_USP_InsertActivityLog]";
                    SqlCmd.Parameters.AddWithValue("@RequestId", logAct.RequestId);
                    SqlCmd.Parameters.AddWithValue("@StatusId", logAct.StatusId);
                    SqlCmd.Parameters.AddWithValue("@ProcessName", logAct.ProcessName);
                    SqlCmd.Parameters.AddWithValue("@LogDescription", logAct.LogDescription);
                    SqlCmd.Parameters.AddWithValue("@Remarks", logAct.Remarks);
                    SqlCmd.Parameters.AddWithValue("@CurrentUser", logAct.CurrentUser);
                    SqlCmd.ExecuteNonQuery();
                    sMessage = "success";
                }
            }
            catch (Exception exp)
            {
                sMessage = "Exception :-" + Convert.ToString(exp.Message);
            }
            return sMessage;
        }
        #endregion



        #region  GetExpenseReports
        public List<ClsExpReports> GetExpenseReports(string RequestId, string EmpCode,
            string InitiateFromDate, string InitiateToDate, string PendingWith, long? StatusId = 0)
        {
            List<ClsExpReports> lstData = new List<ClsExpReports>();
            try
            {
                using (SqlCon = new SqlConnection(SQLConString))
                {
                    SqlCon.Close(); SqlCon.Open();
                    SqlCmd = new SqlCommand("[dbo].[Expr_USP_Get_RPT]", SqlCon);
                    SqlCmd.Parameters.AddWithValue("@RequestId", Convert.ToString(RequestId));
                    SqlCmd.Parameters.AddWithValue("@EmpCode", Convert.ToString(EmpCode));
                    SqlCmd.Parameters.AddWithValue("@InitiateFromDate", Convert.ToString(InitiateFromDate));
                    SqlCmd.Parameters.AddWithValue("@InitiateToDate", Convert.ToString(InitiateToDate));
                    SqlCmd.Parameters.AddWithValue("@StatusId", Convert.ToString(StatusId));
                    SqlCmd.Parameters.AddWithValue("@PendingWith", Convert.ToString(PendingWith));

                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    dr = SqlCmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            lstData.Add(new ClsExpReports
                            {
                                SrNo = Convert.ToString(dr["SrNo"]),
                                Initiator = Convert.ToString(dr["Initiator"]),
                                InitiatorDate = Convert.ToString(dr["InitiatorDate"]),
                                InstanceStatus = Convert.ToString(dr["InstanceStatus"]),
                                NextUser = Convert.ToString(dr["NextUser"]),
                                MobReimRequestedAmt = Convert.ToString(dr["MobReimRequestedAmt"]),
                                MobReimApprovedAmt = Convert.ToString(dr["MobReimApprovedAmt"]),
                                ConReimRequestedAmt = Convert.ToString(dr["ConReimRequestedAmt"]),
                                ConReimApprovedAmt = Convert.ToString(dr["ConReimApprovedAmt"]),
                                OthReimRequestedAmt = Convert.ToString(dr["OthReimRequestedAmt"]),
                                OthReimApprovedAmt = Convert.ToString(dr["OthReimApprovedAmt"]),
                                Approver1 = Convert.ToString(dr["Approver1"]),
                                Approver1Date = Convert.ToString(dr["Approver1Date"]),
                                Approver2 = Convert.ToString(dr["Approver2"]),
                                Approver2Date = Convert.ToString(dr["Approver2Date"]),
                                RequestId = Convert.ToString(dr["RequestId"]),
                                ProcessId = Convert.ToString(dr["ProcessId"]),
                                StatusId = Convert.ToString(dr["StatusId"]),
                                ProcessName = Convert.ToString(dr["ProcessName"]),
                                PostingDate = dr["PostingDate"].ToString(),
                                PostingMsg = dr["PostedMsg"].ToString(),
                                IsSuccess = "success",
                                sMessage = "success"

                            });
                        }
                    }
                    else
                    {
                        lstData.Add(new ClsExpReports
                        {
                            IsSuccess = "fail",
                            sMessage = "No any Record found"
                        });
                    }
                }
            }
            catch (Exception exp)
            {
                lstData.Add(new ClsExpReports
                {
                    IsSuccess = "fail",
                    sMessage = "Exception Message :-" + Convert.ToString(exp.Message)
                });
            }
            return lstData;
        }
        #endregion

        public string GetRequstBill(ClsExpenseReimbursement _ExpRModel)
        {
            string res = string.Empty;
            decimal RejBill = 0;
            List<ClsVehicleReimburseType> lstRemType = this.GetVehicleReimburseType();
            if (_ExpRModel.lstMobileReimbursement != null && _ExpRModel.lstMobileReimbursement.Count > 0)
            {
                var lstMobR = _ExpRModel.lstMobileReimbursement.Where(x => x.IsAccepted == true).ToList();
                decimal TotalBillAmountMobR = _ExpRModel.lstMobileReimbursement.Sum(x => x.BillAmount);

                var i = 0;
                res += "<BR><BR><table  width='100%' border='1' cellspacing='0' cellpadding='0' style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt;'>" +
                                   "<thead><tr align='center' style='background-color:#EEEEEE;'><td colspan='8'><b>Mobile(IOCP) Reimbursement</b></td></tr></thead><thead>" +
                                    "<tr align='center' style='background-color:#EEEEEE;'>" +
                                    "<td style='text-align: center;'>Sr No.</td>" +
                                    "<td style='text-align: center;'>Month</td>" +
                                    "<td style='text-align: center;'>Date</td>" +
                                    "<td style='text-align: center;'>Bill No</td>" +
                                    "<td style='text-align: center;'>Remarks</td>" +
                                    "<td style='text-align: center;'>Bill Amount(Rs.)</td>" +
                                    "<td style='text-align: center;'>Approve Amount(Rs.)</td>" +
                                    "<td style='text-align: center;'>Approver Remarks</td>" +
                                    "</tr></thead><tbody>";

                foreach (var item in _ExpRModel.lstMobileReimbursement)
                {
                    i += 1;
                    res += "<tr>" +
                                "<td style='text-align: center;border : 1px solid;'>" + i + "</td>" +
                                "<td style='text-align: center;border : 1px solid;'>" + item.Month + " - " + item.Year + "</td>" +
                                "<td style='text-align: center;border : 1px solid;'>" + item.BillDate + "</td>" +
                                "<td style='text-align: center;border : 1px solid;'>" + item.BillNumber + "</td>" +
                                "<td style='text-align: center;border : 1px solid;'>" + item.Remarks + "</td>" +
                                "<td style='text-align: right;border : 1px solid;'>" + item.BillAmount.ToString("#,##0.00") + "</td>" +
                                "<td style='text-align: right;border : 1px solid;'>" + item.ApprovedAmount.ToString("#,##0.00") + "</td>" +
                                "<td style='text-align: center;border : 1px solid;'>" + item.ApproverRemarks + "</td>" +
                                "</tr>";

                    // MobileReimbusementTotal += item.ApprovedAmount;
                }
                res += "<tr><td  colspan='3' style='text-align: left; border:none;padding-right:5px;'><b>Mobile Requested Bills Total : " + TotalBillAmountMobR.ToString("#,##0.00") + "</b></td>" +
                                "<td colspan='3' style='text-align: right; border:none;padding-right:5px;'><b>Mobile Rejected Bills Total : " + RejBill.ToString("#,##0.00") + "</b></td>" +
                                "<td  colspan='3' style='text-align: right; border:none;padding-right:5px;'><b>Mobile Approved Bills Total: " + _ExpRModel.AmountTotalMobR.ToString("#,##0.00") + "</b></td></tr></tbody></table>";
            }

            if (_ExpRModel.lstConveyanceReimbursement != null && _ExpRModel.lstConveyanceReimbursement.Count > 0)
            {
                var lstConR = _ExpRModel.lstConveyanceReimbursement.Where(x => x.IsAccepted == true).ToList();
                decimal TotalBillAmountConR = _ExpRModel.lstConveyanceReimbursement.Sum(x => x.BillAmount);

                if (_ExpRModel.lstConveyanceReimbursement != null && _ExpRModel.lstConveyanceReimbursement.Count > 0)
                {
                    var i = 0;
                    res += "<BR><BR> <table  width='100%' border='1' cellspacing='0' cellpadding='0' style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt;'>" +
                            "<thead><tr align='center' style='background-color:#EEEEEE;'><td colspan='10'><b>Conveyance Reimbursement</b></td></tr></thead><thead>" +
                            "<tr align='center' style='background-color:#EEEEEE;'>" +
                                "<td style='text-align: center;'>Sr No.</td>" +
                                "<td style='text-align: center;'>Date</td>" +
                                "<td style='text-align: center;'>Bill No</td>" +
                                "<td style='text-align: center;'>Vehicle Type</td>" +
                                "<td style='text-align: center;'>Distance In Kms</td>" +
                                "<td style='text-align: center;'>Remarks</td>" +
                                "<td style='text-align: center;'>Bill Amount(Rs.)</td>" +
                                "<td style='text-align: center;'>Approve Amount(Rs.)</td>" +
                                "<td style='text-align: center;'>Approver Remarks</td>" +
                                "</tr></thead><tbody>";

                    foreach (var item in _ExpRModel.lstConveyanceReimbursement)
                    {
                        item.VehicleReimTypeName = lstRemType.Where(x => x.Id == item.VehicleReimTypeId).SingleOrDefault().Name;
                        i += 1;
                        res += "<tr>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + i + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.JourneyDate + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.BillNumber + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.VehicleReimTypeName + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.DistanceInKm + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.Remarks + "</td>" +
                                    "<td style='text-align: right;border : 1px solid;'>" + item.BillAmount.ToString("#,##0.00") + "</td>" +
                                    "<td style='text-align: right;border : 1px solid;'>" + item.ApprovedAmount.ToString("#,##0.00") + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.ApproverRemarks + "</td>" +
                                    "</tr>";
                    }
                    res += "<tr><td colspan='3' style='text-align: left; border:none;padding-right:5px;'><b>Conveyance Requested Bills Total : " + TotalBillAmountConR.ToString("#,##0.00") + "</b></td>" +
                        "<td colspan='3' style='text-align: right; border:none;padding-right:5px;'><b>Conveyance Rejected Bills Total : " + RejBill.ToString("#,##0.00") + "</b></td>" +
                        "<td colspan='3' style='text-align: right; border:none;padding-right:5px;'><b>Conveyance Approved Bills Total : " + _ExpRModel.AmountTotalConR.ToString("#,##0.00") + "</b></td></tr></tbody></table>";

                }
            }

            if (_ExpRModel.lstOtherReimbursement != null && _ExpRModel.lstOtherReimbursement.Count > 0)
            {
                var lstOthR = _ExpRModel.lstOtherReimbursement.Where(x => x.IsAccepted == true).ToList();
                decimal TotalBillAmountOthR = _ExpRModel.lstOtherReimbursement.Sum(x => x.BillAmount);

                if (_ExpRModel.lstOtherReimbursement != null && _ExpRModel.lstOtherReimbursement.Count > 0)
                {
                    var i = 0;
                    res += "<BR><BR><table  width='100%' border='1' cellspacing='0' cellpadding='0' style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt;'>" +
                                        "<thead><tr align='center' style='background-color:#EEEEEE;'><td colspan='8'><b>Other Reimbursement</b></td></tr></thead><thead>" +
                                        "<tr align='center' style='background-color:#EEEEEE;'>" +
                                            "<td style='text-align: center;'>Sr No.</td>" +
                                            "<td style='text-align: center;'>Reimburse Type</td>" +
                                            "<td style='text-align: center;'>Date</td>" +
                                            "<td style='text-align: center;'>Bill No</td>" +
                                            "<td style='text-align: center;'>Remarks</td>" +
                                            "<td style='text-align: center;'>Bill Amount(Rs.)</td>" +
                                            "<td style='text-align: center;'>Approve Amount(Rs.)</td>" +
                                            "<td style='text-align: center;'>Approver Remarks</td>" +
                                            "</tr></thead><tbody>";

                    foreach (var item in _ExpRModel.lstOtherReimbursement)
                    {
                        item.VehicleReimTypeName = lstRemType.Where(x => x.Id == item.VehicleReimTypeId).SingleOrDefault().Name;
                        i += 1;
                        res += "<tr>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + i + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.VehicleReimTypeName + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.BillDate + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.BillNumber + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.Remarks + "</td>" +
                                    "<td style='text-align: right;border : 1px solid;'>" + item.BillAmount.ToString("#,##0.00") + "</td>" +
                                    "<td style='text-align: right;border : 1px solid;'>" + item.ApprovedAmount.ToString("#,##0.00") + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.ApproverRemarks + "</td>" +
                                    "</tr>";
                    }

                    res += "<tr><td colspan = '3' style='text-align: left; border:none;padding-right:5px;'><b>Other Requested Bills Total : " + TotalBillAmountOthR.ToString("#,##0.00") + "</b></td>" +
                                    "<td colspan = '3' style='text-align: right; border:none;padding-right:5px;'><b>Other Rejected Bills Total : " + RejBill.ToString("#,##0.00") + " </b></td>" +
                                    "<td colspan = '3' style='text-align: right; border:none;padding-right:5px;'><b>Other Approved Bills Total : " + _ExpRModel.AmountTotalOthR.ToString("#,##0.00") + "</b></td></tr></tbody></table>";
                }
            }
            return res;
        }

        public bool checkIsExistForSelfApprove(string DomainId)
        {
            bool res = false;
            try
            {
                DBConnection SezConn = new DBConnection();
                List<SqlParameter> lstparam = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@DomainId", SqlDbType =SqlDbType.NVarChar, Value= DomainId.ToLower() }
                };
                DataTable dt = SezConn.ExecuteReader("Usp_Get_Expr_SelfApprovers", lstparam);
                if (dt.Rows.Count > 0)
                {
                    res = true;
                }
            }
            catch (Exception ex)
            {

            }
            return res;
        }


        public List<ClsExpReports> GetOtherExpenseReport(string RequestId, string EmpCode, string InitiateFromDate, string InitiateToDate, long? StatusId)
        {
            List<ClsExpReports> lstData = new List<ClsExpReports>();
            {
                try
                {
                    using (SqlCon = new SqlConnection(SQLConString))
                    {
                        SqlCon.Close(); SqlCon.Open();
                        SqlCmd = new SqlCommand("[dbo].[Expr_USP_Get_Other_RPT]", SqlCon);
                        SqlCmd.Parameters.AddWithValue("@RequestId", Convert.ToString(RequestId));
                        SqlCmd.Parameters.AddWithValue("@EmpCode", Convert.ToString(EmpCode));
                        SqlCmd.Parameters.AddWithValue("@InitiateFromDate", Convert.ToString(InitiateFromDate));
                        SqlCmd.Parameters.AddWithValue("@InitiateToDate", Convert.ToString(InitiateToDate));
                        SqlCmd.Parameters.AddWithValue("@StatusId", Convert.ToString(StatusId));
                        SqlCmd.CommandType = CommandType.StoredProcedure;
                        dr = SqlCmd.ExecuteReader();
                        if (dr.HasRows)
                        {
                            while (dr.Read())
                            {
                                lstData.Add(new ClsExpReports
                                {
                                    SrNo = Convert.ToString(dr["SrNo"]),
                                    RequestId = Convert.ToString(dr["RequestId"]),
                                    Initiator = Convert.ToString(dr["Initiator"]),
                                    EmpCode = Convert.ToString(dr["EmpCode"]),
                                    InitiatorDate = Convert.ToString(dr["InitiatorDate"]),
                                    InstanceStatus = Convert.ToString(dr["InstanceStatus"]),
                                    NextUser = ((dr["NextUser"] != null) ? Convert.ToString(dr["NextUser"]) : ""),
                                    VehicleReimTypeName = ((dr["VehicleReimTypeName"] != null) ? Convert.ToString(dr["VehicleReimTypeName"]) : ""),
                                    BillDate = ((dr["BillDate"] != null) ? Convert.ToString(dr["BillDate"]) : ""),
                                    BillNumber = ((dr["BillNumber"] != null) ? Convert.ToString(dr["BillNumber"]) : ""),
                                    VendorName = ((dr["VendorName"] != null) ? Convert.ToString(dr["VendorName"]) : ""),
                                    BillAmount = ((dr["VendorName"] != null) ? Convert.ToString(dr["VendorName"]) : ""),
                                    Remarks = ((dr["Remarks"] != null) ? Convert.ToString(dr["Remarks"]) : ""),
                                    ApprovedAmount = ((dr["ApprovedAmount"] != null) ? Convert.ToString(dr["ApprovedAmount"]) : ""),
                                    ApproverRemarks = ((dr["ApproverRemarks"] != null) ? Convert.ToString(dr["ApproverRemarks"]) : ""),
                                    CompanyCode = ((dr["ComCode"] != null) ? Convert.ToString(dr["ComCode"]) : ""),
                                    OthReimRequestedAmt = ((dr["OthReimRequestedAmt"] != null) ? Convert.ToString(dr["OthReimRequestedAmt"]) : ""),
                                    OthReimApprovedAmt = ((dr["OthReimApprovedAmt"] != null) ? Convert.ToString(dr["OthReimApprovedAmt"]) : ""),
                                    Approver1 = ((dr["Approver1"] != null) ? Convert.ToString(dr["Approver1"]) : ""),
                                    Approver1Date = ((dr["Approver1Date"] != null) ? Convert.ToString(dr["Approver1Date"]) : ""),
                                    Approver2 = ((dr["Approver2"] != null) ? Convert.ToString(dr["Approver2"]) : ""),
                                    Approver2Date = ((dr["Approver2Date"] != null) ? Convert.ToString(dr["Approver2Date"]) : ""),
                                    ProcessId = ((dr["ProcessId"] != null) ? Convert.ToString(dr["ProcessId"]) : ""),
                                    StatusId = ((dr["StatusId"] != null) ? Convert.ToString(dr["StatusId"]) : ""),
                                    ProcessName = ((dr["ProcessName"] != null) ? Convert.ToString(dr["ProcessName"]) : ""),
                                    PostingDate = ((dr["PostingDate"] != null) ? Convert.ToString(dr["PostingDate"]) : ""),
                                    PostingMsg = ((dr["PostedMsg"] != null) ? Convert.ToString(dr["PostedMsg"]) : ""),
                                    IsSuccess = "success",
                                    sMessage = "success"
                                });
                            }
                        }
                        else
                        {
                            lstData.Add(new ClsExpReports
                            {
                                IsSuccess = "fail",
                                sMessage = "No any Record found"

                            });
                        }
                    }
                }

                catch (Exception exp)
                {
                    lstData.Add(new ClsExpReports
                    {
                        IsSuccess = "fail",
                        sMessage = "Exception Message :-" + Convert.ToString(exp.Message)
                    });
                }
                return lstData;
            }
        }
    }
}