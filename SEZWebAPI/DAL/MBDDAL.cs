using NSAPConnector;
using SEZWebAPI.Models;
using SEZWebAPI.Models.MBDModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace SEZWebAPI.DAL
{
    public class MBDDAL
    {

        public MailConfig mlconfig=null;
        public MBDDAL()
        {
            mlconfig = new MailConfig();
        }

        public List<StateModels> GetStateList(string DomainId)
        {
            List<StateModels> statelist = new List<StateModels>();
            using (SqlConnection conn=new SqlConnection (System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()) )
            {
                conn.Close();conn.Open();
                SqlCommand cmd = new SqlCommand("USP_GETSATELIST", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DomainId", DomainId);
                    SqlDataReader dr;
                    dr = cmd.ExecuteReader();
                    if(dr.HasRows)
                    {
                        while(dr.Read())
                        {
                            StateModels stateobj = new StateModels();
                            stateobj.stateCode = dr["STATE_CODE"].ToString();
                            stateobj.stateName = dr["STATE"].ToString();
                            statelist.Add(stateobj);
                        }
                    }
                }
            }

           return statelist;
        }

        public List<AreaModels> GetAreaList(string stateCode)
        {
            List<AreaModels> arealist = new List<AreaModels>();
            using (SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                conn.Close(); conn.Open();
                SqlCommand cmd = new SqlCommand("USP_GETAREALIST", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@STATE_CODE", stateCode);
                    SqlDataReader dr;
                    dr = cmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            AreaModels areaobj = new AreaModels();
                            areaobj.stateCode = dr["STATE_CODE"].ToString();
                            areaobj.areaCode = dr["AREA_CODE"].ToString();
                            areaobj.areaName = dr["AREA"].ToString();
                            arealist.Add(areaobj);
                        }
                    }
                }
            }
            return arealist;
        }

        public MaterialModel FillMaterialInformation(string materialCode)
        {
            MaterialModel objMaterialModel = new MaterialModel();
            try
            {
                DataTable dtMaterial = new DataTable();
                dtMaterial.Clear();
                using (SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
                {
                    con.Close(); con.Open();
                    SqlCommand cmd = new SqlCommand("GET_MATERIAL_DATA", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@materialCode", materialCode);
                    SqlDataAdapter adpt = new SqlDataAdapter(cmd);
                    adpt.Fill(dtMaterial);
                    if (dtMaterial.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtMaterial.Rows)
                        {
                            objMaterialModel.materialCode = dr["MaterialCode"].ToString();
                            objMaterialModel.materialName = dr["MaterialDesciption"].ToString();
                            objMaterialModel.materialUOM = dr["UnitOfMeasurement"].ToString();
                            objMaterialModel.materialCost = Convert.ToDouble(dr["MaterialCost"].ToString());
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                
            }
            return objMaterialModel;
        }
       
        public List<MaterialCodeModel> GetMasterialCode(string materialCodedesc,string Matrialtype)
        {
            List<MaterialCodeModel> objMaterialModel = new List<MaterialCodeModel>();
            DataTable dtMaterial = new DataTable();
            dtMaterial.Clear();
            using (SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                con.Close(); con.Open();
                SqlCommand cmd = new SqlCommand("GET_MATERIALCODE_DATA", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@prefix", materialCodedesc);
                cmd.Parameters.AddWithValue("@Matrialtype", Matrialtype);
                SqlDataAdapter adpt = new SqlDataAdapter(cmd);
                adpt.Fill(dtMaterial);
                if (dtMaterial.Rows.Count > 0)
                {
                    foreach (DataRow dr in dtMaterial.Rows)
                    {
                        MaterialCodeModel objloc = new MaterialCodeModel();
                        objloc.val = dr["MaterialCode"].ToString();
                        objloc.label = dr["MaterialDesciption"].ToString();

                        objMaterialModel.Add(objloc);
                    }
                }
            }
            return objMaterialModel;
        }

     

        public MBDResponseModels InsertSFCMBDApproval(MBDApprovalModel _MBDDeclModel)
        {
            MBDResponseModels _resultobj = new MBDResponseModels();
            using (SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                con.Close();
                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                SqlCommand cmd = new SqlCommand();
                try
                {
                        cmd = new SqlCommand("USP_INSERT_SFC_MBD_ESTIMATE_APPROVAL", con, trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ApprovedBy", _MBDDeclModel.approvalDomainID);
                        cmd.Parameters.AddWithValue("@ApprovedBy_Name", _MBDDeclModel.approvalName);
                        cmd.Parameters.AddWithValue("@Approved_Status", _MBDDeclModel.approvalStatus);
                        cmd.Parameters.AddWithValue("@Approved_Comment", _MBDDeclModel.approvalComment);
                        cmd.Parameters.AddWithValue("@Approved_ActionTaken", _MBDDeclModel.ApprovalActionTaken);
                        cmd.Parameters.AddWithValue("@MBDSTATUS", _MBDDeclModel.MBDSTATUS);
                    //MBDEstimate Start
                        cmd.Parameters.AddWithValue("@CustomerContractvalidDate", _MBDDeclModel.CustomerContractvalidDate);
                        cmd.Parameters.AddWithValue("@Amountoutstanding", _MBDDeclModel.Amountoutstanding);
                        cmd.Parameters.AddWithValue("@DateofIncident", _MBDDeclModel.DateofIncident);
                        cmd.Parameters.AddWithValue("@WarrantyType", _MBDDeclModel.WarrantyType);
                        cmd.Parameters.AddWithValue("@DateofRestoration", _MBDDeclModel.DateofRestoration);
                        cmd.Parameters.AddWithValue("@IsComponentReplaced", _MBDDeclModel.IsComponentReplaced);
                        cmd.Parameters.AddWithValue("@StructureMovement", _MBDDeclModel.StructureMovement);
                        cmd.Parameters.AddWithValue("@Timeofstructurereachingsite", _MBDDeclModel.Timeofstructurereachingsite);
                        cmd.Parameters.AddWithValue("@Reasonofreplacement", _MBDDeclModel.Reasonofreplacement);
                        cmd.Parameters.AddWithValue("@IscomponentAvailable", _MBDDeclModel.IscomponentAvailable);
                        cmd.Parameters.AddWithValue("@NoofdaysreachingComponent", _MBDDeclModel.NoofdaysreachingComponent);
                        cmd.Parameters.AddWithValue("@DatecomponentReach", _MBDDeclModel.DatecomponentReach);
                        cmd.Parameters.AddWithValue("@issueofROWapproachRoad", _MBDDeclModel.issueofROWapproachRoad);
                        cmd.Parameters.AddWithValue("@recoverablefromInsurance", _MBDDeclModel.recoverablefromInsurance);
                    //MBDEstimate End
                        cmd.Parameters.AddWithValue("@CostofComponent", _MBDDeclModel.CostofComponent);
                        cmd.Parameters.AddWithValue("@CostofcraneCraneless", _MBDDeclModel.CostofcraneCraneless);
                        cmd.Parameters.AddWithValue("@Costoflabour", "0");
                        cmd.Parameters.AddWithValue("@AnyotherCost", _MBDDeclModel.AnyotherCost);
                        cmd.Parameters.AddWithValue("@TotalCost", _MBDDeclModel.TotalCost);
                        cmd.Parameters.AddWithValue("@MBDESTIMETSTATUS", _MBDDeclModel.MBDESTIMETSTATUS);

                        cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();

                    #region Annexure

                    if (_MBDDeclModel.MaterialList.Count > 0)
                    {
                        cmd = new SqlCommand("USP_Remove_MBD_MATERIAL_DATAByMBDID", con, trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();

                        for (int i = 0; i < _MBDDeclModel.MaterialList.Count; i++)
                        {
                            cmd = new SqlCommand("INSERT_MBD_MATERIAL_DATA", con, trans);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@MaterialCode", _MBDDeclModel.MaterialList[i].MaterialCode);
                            cmd.Parameters.AddWithValue("@MaterialDesc", _MBDDeclModel.MaterialList[i].MaterialDesc);
                            cmd.Parameters.AddWithValue("@UOM", _MBDDeclModel.MaterialList[i].UOM);
                            cmd.Parameters.AddWithValue("@MNewRepaired", _MBDDeclModel.MaterialList[i].MNewRepaired);
                            cmd.Parameters.AddWithValue("@MQty", _MBDDeclModel.MaterialList[i].MQty);
                            cmd.Parameters.AddWithValue("@MCost", _MBDDeclModel.MaterialList[i].MCost);
                            cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                        }
                    }

                    if (_MBDDeclModel.AnnexureFirstList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureFirstList.Count; i++)
                        {
                            if (_MBDDeclModel.AnnexureFirstList[i].AnnexureID == 0)
                            {
                                cmd = new SqlCommand("USP_INSERT_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureFirstList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureFirstList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureFirstList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureFirstList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureFirstList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureFirstList[i].AType == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureFirstList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureFirstList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                            else
                            {
                                cmd = new SqlCommand("USP_UPDATE_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureFirstList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureFirstList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureFirstList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureFirstList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureFirstList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureFirstList[i].AType == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureFirstList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureFirstList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureFirstList[i].AnnexureID);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    if (_MBDDeclModel.AnnexureSecondList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureSecondList.Count; i++)
                        {
                            if (_MBDDeclModel.AnnexureSecondList[i].AnnexureID == 0)
                            {
                                cmd = new SqlCommand("USP_INSERT_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureSecondList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureSecondList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureSecondList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureSecondList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureSecondList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureSecondList[i].AType == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureSecondList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureSecondList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                            else
                            {
                                cmd = new SqlCommand("USP_UPDATE_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureSecondList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureSecondList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureSecondList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureSecondList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureSecondList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureSecondList[i].AType == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureSecondList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureSecondList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureSecondList[i].AnnexureID);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                        }

                    }

                    if (_MBDDeclModel.AnnexureRemoveList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureRemoveList.Count; i++)
                        {
                            cmd = new SqlCommand("USP_REMOVE_MBD_ANNEXURE", con, trans);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureRemoveList[i].AnnexureID);
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    #endregion

                    trans.Commit();
                    bool mailstatus = sendmailMailNotification(_MBDDeclModel.mbd_ID, _MBDDeclModel.mailType, _MBDDeclModel.approvalStatus.ToString());
                    _resultobj.statusCode = "200";
                    _resultobj.responseMessage = "success";
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    _resultobj.statusCode = "502";
                    _resultobj.responseMessage = "failure";
                    _resultobj.failureMessage = "Error occured:" + ex.Message.ToString();
                }
            }
            return _resultobj;
        }

        public DataTable GetMBDExportExcelData()
        {
            DataTable dt = new DataTable();
            dt.Clear();
            using (SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                conn.Close(); conn.Open();
                SqlCommand cmd = new SqlCommand("USP_GETREPORTMBD", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adpt = new SqlDataAdapter(cmd);
                    adpt.Fill(dt);
                }
            }
            return dt;
        }

        public List<MBDUSERModels> GetMBDUSERDATA()
        {
            List<MBDUSERModels> userlist = new List<MBDUSERModels>();
            using (SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                conn.Close(); conn.Open();
                SqlCommand cmd = new SqlCommand("USP_GETMBDUSER", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr;
                    dr = cmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            MBDUSERModels userobj = new MBDUSERModels();
                            userobj.mbduserID = dr["MBDUSER_ID"].ToString();
                            userobj.mbduserDomainId = dr["USER_DOMAIN_ID"].ToString();
                            userobj.mbduserfullName = dr["USER_FULL_NAME"].ToString();
                            userobj.mbduserEmailID = dr["USER_EMAIL_ID"].ToString();
                            userobj.mbduserRoleName = dr["MBD_Role_Name"].ToString();
                            userobj.mbduserStateName = dr["STATE"].ToString();
                            userobj.mbduserIsActive =Convert.ToInt32(dr["IsActive"].ToString());
                            userlist.Add(userobj);
                        }
                    }
                }
            }
            return userlist;
        }

        public List<MBDAttachedfileModel> RemoveFile(string mbdattachedFileID , string MBDID)
        {
            List<MBDAttachedfileModel> filelist = new List<MBDAttachedfileModel>();
            using (SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                conn.Close(); conn.Open();
                SqlCommand cmd = new SqlCommand("USP_REMOVEFILE", conn);
                {
                    cmd.Parameters.AddWithValue("@mbdattachedFileID", mbdattachedFileID);
                    cmd.Parameters.AddWithValue("@MBDID", MBDID);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr;
                    dr = cmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        int valueROwID = 0;
                        while (dr.Read())
                        {
                                MBDAttachedfileModel attachedobj = new MBDAttachedfileModel();
                                attachedobj.attachedRowid = (valueROwID + 1);
                                attachedobj.MBDID = Convert.ToInt32(dr["MBD_ID"].ToString());
                                attachedobj.mbdattachedFileID = Convert.ToInt32(dr["MBD_ATTACHED_ID"].ToString());
                                attachedobj.FileName = dr["MBD_ATTACHED_NAME"].ToString();
                                filelist.Add(attachedobj);
                                valueROwID = (valueROwID + 1);
                        }
                    }
                }
            }
            return filelist;
        }

        public string UserActiveInactiveStatus(string mbdUserID, string  activeinactive)
        {
            string strmessage = string.Empty;
            MBDResponseModels _resultobj = new MBDResponseModels();
            using (SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                con.Close();
                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                SqlCommand cmd = new SqlCommand();
                try
                {
                    cmd = new SqlCommand("USP_USERACTIVEINACTIVE", con, trans);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IsActive", activeinactive);
                    cmd.Parameters.AddWithValue("@MBDUSER_ID", mbdUserID);
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();
                    trans.Commit();
                    strmessage = "200";
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    strmessage = "502";
                }
            }
            return strmessage;
        }

        public MBDFileRespnse GetfileName(string mbdattachedFileID)
        {
            MBDFileRespnse strfileName = new MBDFileRespnse();
            using (SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                conn.Close(); conn.Open();
                SqlCommand cmd = new SqlCommand("USP_GETFileName", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MBD_ATTACHED_ID", mbdattachedFileID);
                    DataSet ds = new DataSet();
                    ds.Clear();
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adpt = new SqlDataAdapter(cmd);
                    adpt.Fill(ds);
                   if(ds!=null)
                    {
                        if(ds.Tables.Count>0)
                        {
                            strfileName.FileName = ds.Tables[0].Rows[0]["MBD_ATTACHED_NAME"].ToString();
                            strfileName.MBD_ATTACHED_FOLDER_NAME = ds.Tables[0].Rows[0]["MBD_ATTACHED_FOLDER_NAME"].ToString();
                        }
                    }

                }
            }
            return strfileName;
        }

        public MBDMASTER GetMBDROLEDATA()
        {
            MBDMASTER masterlist = new MBDMASTER();
            using (SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                conn.Close(); conn.Open();
                SqlCommand cmd = new SqlCommand("USP_GETMBDROLEANDSTATEMASTER", conn);
                {
                    DataSet ds = new DataSet();
                    ds.Clear();
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adpt = new SqlDataAdapter(cmd);
                    adpt.Fill(ds);
                    if(ds.Tables.Count>0)
                    {
                        List<MBDRoleModels> rolelist = new List<MBDRoleModels>();
                        if(ds.Tables[0].Rows.Count>0)
                        {
                            foreach(DataRow dr in ds.Tables[0].Rows)
                            {
                                MBDRoleModels roleobj = new MBDRoleModels();
                                roleobj.mbdRoleName = dr["MBD_Role_Name"].ToString();
                                roleobj.mbdroleID = Convert.ToInt32(dr["MBDRole_ID"].ToString());
                                rolelist.Add(roleobj);
                            }
                        }
                        masterlist._rolelist = rolelist;

                        List<StateModels> statelist = new List<StateModels>();
                        if (ds.Tables[1].Rows.Count > 0)
                        {
                            foreach (DataRow dr in ds.Tables[1].Rows)
                            {
                                StateModels stateobj = new StateModels();
                                stateobj.stateCode = dr["STATE_CODE"].ToString();
                                stateobj.stateName = dr["STATE"].ToString();
                                statelist.Add(stateobj);
                            }
                        }
                        masterlist._statelist = statelist;

                    }

                    
                }
            }
            return masterlist;
        }

        public List<SiteModels> GetSiteList(string areaCode)
        {
            List<SiteModels> sitelist = new List<SiteModels>();
            using (SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                conn.Close(); conn.Open();
                SqlCommand cmd = new SqlCommand("USP_GETSITELIST", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AREA_CODE", areaCode);
                    SqlDataReader dr;
                    dr = cmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            SiteModels areaobj = new SiteModels();
                            areaobj.areaCode = dr["AREA_CODE"].ToString();
                            areaobj.siteCode = dr["MAIN_SITE_CODE"].ToString();
                            areaobj.siteName = dr["MAIN_SITE"].ToString();
                            sitelist.Add(areaobj);
                        }
                    }
                }
            }
            return sitelist;
        }
        public List<FunctionalLocationModels> GetFuncationalLocList(string siteCode)
        {
            List<FunctionalLocationModels> loclist = new List<FunctionalLocationModels>();
            using (SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                conn.Close(); conn.Open();
                SqlCommand cmd = new SqlCommand("USP_GETFUNCTIONALLOCATIONLIST", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MAIN_SITE_CODE", siteCode);
                    SqlDataReader dr;
                    dr = cmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            FunctionalLocationModels locobj = new FunctionalLocationModels();
                            locobj.siteCode = dr["MAIN_SITE_CODE"].ToString();
                            locobj.functionalLocation = dr["SAP_FUNC_LOC_CODE"].ToString();
                            loclist.Add(locobj);
                        }
                    }
                }
            }
            return loclist;
        }
        public FunctionalLocationInfoModels GetFuncationalLocInfo(string functionalLocation)
        {
            FunctionalLocationInfoModels funlocinfo = new FunctionalLocationInfoModels();
            using (SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                conn.Close(); conn.Open();
                SqlCommand cmd = new SqlCommand("USP_GETFUNCTIONALLOCATIONINFORMATION", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SAP_FUNC_LOC_CODE", functionalLocation);
                    SqlDataReader dr;
                    dr = cmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            funlocinfo.wtgModel = dr["WTG_MODEL_NAME"].ToString();
                            funlocinfo.wtgMake = dr["WTG_MAKE"].ToString();
                            funlocinfo.wtgCapacity = dr["INST_CAPACITY"].ToString();
                            funlocinfo.wtgCustomerName = dr["CUSTOMER_NAME"].ToString();
                            funlocinfo.wtgTypeofTower = dr["TOWERTYPE"].ToString();
                            funlocinfo.wtgDOC = dr["COMM_DATE"].ToString();
                        }
                    }
                }
            }
            return funlocinfo;
        }
        public MBDResponseModels InsertMBDDeclaration(MBDDeclarationModels _MBDDeclModel)
        {
            MBDResponseModels _resultobj = new MBDResponseModels();
            int MBDID = 0;
            using (SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                con.Close();
                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                SqlCommand cmd = new SqlCommand();
                try
                {
                    if (_MBDDeclModel.mbd_ID == 0)
                    {
                        cmd = new SqlCommand("USP_INSERTMBDDECLARATION", con, trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@State_Code", _MBDDeclModel.stateCode);
                        cmd.Parameters.AddWithValue("@Area_Code", _MBDDeclModel.areaCode);
                        cmd.Parameters.AddWithValue("@Site_Code", _MBDDeclModel.siteCode);
                        cmd.Parameters.AddWithValue("@Function_Location_No", _MBDDeclModel.functionalLocation);
                        cmd.Parameters.AddWithValue("@WTG_Model_Name", _MBDDeclModel.wtgModel);
                        cmd.Parameters.AddWithValue("@WTG_Make_Name", _MBDDeclModel.wtgMake);
                        cmd.Parameters.AddWithValue("@WTG_Capacity", _MBDDeclModel.wtgCapacity);
                        cmd.Parameters.AddWithValue("@Customer_Name", _MBDDeclModel.wtgCustomerName);
                        cmd.Parameters.AddWithValue("@WTG_Tower_Type", _MBDDeclModel.wtgTypeofTower);
                        cmd.Parameters.AddWithValue("@DOC", _MBDDeclModel.wtgDOC);
                        cmd.Parameters.AddWithValue("@Breakdown_Date", _MBDDeclModel.dateofbreakdown);
                        cmd.Parameters.AddWithValue("@ComponentType", _MBDDeclModel.ComponentType);
                        cmd.Parameters.AddWithValue("@ComponentFailType", _MBDDeclModel.ComponentFail);
                        cmd.Parameters.AddWithValue("@Failure_Reason", _MBDDeclModel.failureReason == null ? "" : _MBDDeclModel.failureReason);
                        cmd.Parameters.AddWithValue("@ClassificationType", _MBDDeclModel.ClassificationType);
                        cmd.Parameters.AddWithValue("@Recommended_Restore_Method", _MBDDeclModel.RestorationType == null ? "" : _MBDDeclModel.RestorationType);
                        cmd.Parameters.AddWithValue("@Major_A_Confirmation", _MBDDeclModel.confirmationType == null ? "" : _MBDDeclModel.confirmationType);
                        cmd.Parameters.AddWithValue("@Remark", _MBDDeclModel.mbdRemark == null ? "" : _MBDDeclModel.mbdRemark);
                        cmd.Parameters.AddWithValue("@Attachment", "");
                        cmd.Parameters.AddWithValue("@Created_By", _MBDDeclModel.createdBy);
                        cmd.Parameters.AddWithValue("@MBD_Status", _MBDDeclModel.buttonType);
                        cmd.Parameters.Add("@MBD_ID", SqlDbType.Int, 10);
                        cmd.Parameters["@MBD_ID"].Direction = ParameterDirection.Output;
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();
                        MBDID = (Int32)cmd.Parameters["@MBD_ID"].Value;
                        if(_MBDDeclModel.MBDAttachedfile.Count>0)
                        {
                            for (int i = 0; i < _MBDDeclModel.MBDAttachedfile.Count; i++)
                            {
                                cmd = new SqlCommand("USP_MBD_ATTACHED_FILE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@MBD_ID", MBDID);
                                cmd.Parameters.AddWithValue("@MBD_ATTACHED_NAME", _MBDDeclModel.MBDAttachedfile[i].FileName);
                                cmd.Parameters.AddWithValue("@MBD_ATTACHED_FOLDER_NAME", _MBDDeclModel.MBDAttachedfile[i].MBD_ATTACHED_FOLDER_NAME);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    else
                    {
                        MBDID = _MBDDeclModel.mbd_ID;
                        cmd = new SqlCommand("USP_UPDATEMBDDECLARATION", con, trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@State_Code", _MBDDeclModel.stateCode);
                        cmd.Parameters.AddWithValue("@Area_Code", _MBDDeclModel.areaCode);
                        cmd.Parameters.AddWithValue("@Site_Code", _MBDDeclModel.siteCode);
                        cmd.Parameters.AddWithValue("@Function_Location_No", _MBDDeclModel.functionalLocation);
                        cmd.Parameters.AddWithValue("@WTG_Model_Name", _MBDDeclModel.wtgModel);
                        cmd.Parameters.AddWithValue("@WTG_Make_Name", _MBDDeclModel.wtgMake);
                        cmd.Parameters.AddWithValue("@WTG_Capacity", _MBDDeclModel.wtgCapacity);
                        cmd.Parameters.AddWithValue("@Customer_Name", _MBDDeclModel.wtgCustomerName);
                        cmd.Parameters.AddWithValue("@WTG_Tower_Type", _MBDDeclModel.wtgTypeofTower);
                        cmd.Parameters.AddWithValue("@DOC", _MBDDeclModel.wtgDOC);
                        cmd.Parameters.AddWithValue("@Breakdown_Date", _MBDDeclModel.dateofbreakdown);
                        cmd.Parameters.AddWithValue("@ComponentType", _MBDDeclModel.ComponentType);
                        cmd.Parameters.AddWithValue("@ComponentFailType", _MBDDeclModel.ComponentFail);
                        cmd.Parameters.AddWithValue("@Failure_Reason", _MBDDeclModel.failureReason);
                        cmd.Parameters.AddWithValue("@ClassificationType", _MBDDeclModel.ClassificationType);
                        cmd.Parameters.AddWithValue("@Recommended_Restore_Method", _MBDDeclModel.RestorationType == null ? "" : _MBDDeclModel.RestorationType);
                        cmd.Parameters.AddWithValue("@Major_A_Confirmation", _MBDDeclModel.confirmationType == null ? "" : _MBDDeclModel.confirmationType);
                        cmd.Parameters.AddWithValue("@Remark", _MBDDeclModel.mbdRemark);
                        cmd.Parameters.AddWithValue("@Attachment", "");
                        cmd.Parameters.AddWithValue("@MBD_Status", _MBDDeclModel.buttonType);
                        cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                        cmd.ExecuteNonQuery();

                        if (_MBDDeclModel.MBDAttachedfile.Count > 0)
                        {
                            for (int i = 0; i < _MBDDeclModel.MBDAttachedfile.Count; i++)
                            {
                                cmd = new SqlCommand("USP_MBD_ATTACHED_FILE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@MBD_ID", MBDID);
                                cmd.Parameters.AddWithValue("@MBD_ATTACHED_NAME", _MBDDeclModel.MBDAttachedfile[i].FileName);
                                cmd.Parameters.AddWithValue("@MBD_ATTACHED_FOLDER_NAME", _MBDDeclModel.MBDAttachedfile[i].MBD_ATTACHED_FOLDER_NAME);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                        }

                    }
                    trans.Commit();
                    if (_MBDDeclModel.buttonType == "submit")
                    {
                        if(_MBDDeclModel.ComponentType == "Mechanical")
                        {
                            bool mailstatus = sendmailMailNotification(MBDID,"SOEM", "");
                        }
                        else if (_MBDDeclModel.ComponentType == "Electrical")
                        {
                            bool mailstatus = sendmailMailNotification(MBDID,"SOEE", "");
                        }
                        else if (_MBDDeclModel.ComponentType == "Blades")
                        {
                            bool mailstatus = sendmailMailNotification(MBDID, "SOBM", "");
                        }
                    }
                    _resultobj.statusCode = "200";
                    _resultobj.responseMessage = "success";
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    _resultobj.statusCode = "502";
                    _resultobj.responseMessage = "failure";
                    _resultobj.failureMessage = "Error occured:" + ex.Message.ToString();
                }
            }
            return _resultobj;
        }

        private bool sendmailMailNotification(int mBDID, string mailType,string approvedRejected)
        {
            using (SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                con.Close();
                con.Open();
                DataSet ds = new DataSet();
                ds.Clear();
                SqlCommand cmd = new SqlCommand();
                cmd = new SqlCommand("USP_GETMAILNOTIFICATION", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MBDID", mBDID);
                cmd.Parameters.AddWithValue("@ACTIONTYPE", mailType);
                SqlDataAdapter adpt = new SqlDataAdapter(cmd);
                adpt.Fill(ds);
                if(ds.Tables.Count>0)
                {
                    MBDMailNotificationModels obj = new MBDMailNotificationModels();
                    obj.MailSubject = "MBD Declaration Notification Alert.";
                    if (ds.Tables.Count > 0 && ds.Tables[2].Rows.Count > 0)
                    {
                        obj.Mailbody = ds.Tables[2].Rows[0]["MAILNOTIFICATIONBODY"].ToString();
                    }
                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        if (obj.Mailbody != null || obj.Mailbody != "")
                        {
                            if (obj.Mailbody.Contains("<%Sendername%>") && (mailType == "SMBDH" || mailType== "SMBDHCR" || mailType== "SMBDHEV" || mailType =="COMPLETED" || mailType == "SH" || mailType == "HO" || mailType == "CSCM" || mailType == "SSCM" || mailType== "SHEST" || mailType== "SFC" || mailType == "HOF" || mailType == "HEADENG" || mailType == "HEADFINANCE" || mailType== "HOEST" || mailType== "CEOGOMS"))
                            {
                                if (ds.Tables.Count > 3)
                                {
                                    if (ds.Tables[4].Rows.Count > 0)
                                    {
                                        obj.Mailbody = obj.Mailbody.Replace("<%Sendername%>", ds.Tables[4].Rows[0]["USER_FULL_NAME"].ToString());
                                    }
                                }
                            }
                            else
                            {
                                obj.Mailbody = obj.Mailbody.Replace("<%Sendername%>", ds.Tables[0].Rows[0]["USER_FULL_NAME"].ToString());
                            }


                            if (obj.Mailbody.Contains("<%MBD%>") && (mailType == "SMBDH" || mailType == "SMBDHCR" || mailType == "SMBDHEV" || mailType == "COMPLETED" || mailType == "SH" || mailType == "HO"))
                            {
                                obj.Mailbody = obj.Mailbody.Replace("<%MBD%>", ds.Tables[0].Rows[0]["Recommended_Restore_Method"].ToString() == "Crane" ? "Crane Requisition" : "MBD Estimate");
                            }
                            else if (obj.Mailbody.Contains("<%MBD%>") && mailType == "CSCM")
                            {
                                obj.Mailbody = obj.Mailbody.Replace("<%MBD%>", ds.Tables[0].Rows[0]["Recommended_Restore_Method"].ToString() == "Crane" ? "Crane Offer" : "MBD Estimate");
                            }
                            else if (obj.Mailbody.Contains("<%MBD%>") && mailType == "SSCM")
                            {
                                obj.Mailbody = obj.Mailbody.Replace("<%MBD%>", ds.Tables[0].Rows[0]["Recommended_Restore_Method"].ToString() == "Crane" ? "Crane Offer PO" : "MBD Estimate");
                            }
                            else if (obj.Mailbody.Contains("<%MBD%>") && mailType == "SHEST" || mailType == "SFC" || mailType == "HOF" || mailType == "HEADENG" || mailType == "HEADFINANCE" || mailType == "HOEST" || mailType == "CEOGOMS")
                            {
                                obj.Mailbody = obj.Mailbody.Replace("<%MBD%>","MBD Estimate");
                            }
                            else
                            {
                                obj.Mailbody = obj.Mailbody.Replace("<%MBD%>", "MBD");
                            }

                            if (obj.Mailbody.Contains("<%approvalnamestatus%>") && (mailType == "SMBDH" || mailType == "SFC"))
                            {
                                obj.Mailbody = obj.Mailbody.Replace("<%approvalnamestatus%>", "Approval");
                            }

                            //

                            if (obj.Mailbody.Contains("<%FunctionalLocation%>"))
                            {
                                obj.Mailbody = obj.Mailbody.Replace("<%FunctionalLocation%>", ds.Tables[0].Rows[0]["Function_Location_No"].ToString());
                            }
                            if (obj.Mailbody.Contains("<%sitename%>"))
                            {
                                obj.Mailbody = obj.Mailbody.Replace("<%sitename%>", ds.Tables[0].Rows[0]["MAIN_SITE"].ToString());
                            }
                            if (obj.Mailbody.Contains("<%stateame%>"))
                            {
                                obj.Mailbody = obj.Mailbody.Replace("<%stateame%>", ds.Tables[0].Rows[0]["STATE"].ToString());
                            }
                            if (obj.Mailbody.Contains("<%mbdbreakdowndate%>") && (mailType == "SH" || mailType == "HO" || mailType == "CSCM" || mailType == "SSCM" || mailType== "SHEST" || mailType == "HOF" || mailType == "HEADENG" || mailType == "HEADFINANCE" || mailType == "HOEST" || mailType == "CEOGOMS"))
                            {
                                obj.Mailbody = obj.Mailbody.Replace("<%mbdbreakdowndate%>", DateTime.Now.ToString("dd/MM/yyyy"));
                            }
                            else
                            {
                                if (obj.Mailbody.Contains("<%mbdbreakdowndate%>"))
                                {
                                    obj.Mailbody = obj.Mailbody.Replace("<%mbdbreakdowndate%>", ds.Tables[0].Rows[0]["Breakdown_Date"].ToString());
                                }
                            }

                            if (obj.Mailbody.Contains("<%proceeddate%>"))
                            {
                                obj.Mailbody = obj.Mailbody.Replace("<%proceeddate%>", DateTime.Now.ToString("dd/MM/yyyy"));
                            }

                            if (obj.Mailbody.Contains("<%approved%>"))
                            {
                                obj.Mailbody = obj.Mailbody.Replace("<%approved%>", ds.Tables[0].Rows[0]["Major_A_Confirmation"].ToString());
                            }



                            if (ds.Tables.Count > 3)
                            {
                                if (ds.Tables[3].Rows.Count > 0)
                                {
                                    if (obj.Mailbody.Contains("<%approvalname%>"))
                                    {
                                        obj.Mailbody = obj.Mailbody.Replace("<%approvalname%>", ds.Tables[3].Rows[0]["USER_FULL_NAME"].ToString());
                                    }
                                }

                                if (obj.Mailbody.Contains("<%nextapprovalname%>") && mailType == "SSCM")
                                {
                                    if (ds.Tables[0].Rows[0]["Recommended_Restore_Method"].ToString() == "Crane")
                                    {
                                        obj.Mailbody = obj.Mailbody.Replace("<%nextapprovalname%>", "Your request is send to <b>" + ds.Tables[4].Rows[0]["USER_FULL_NAME"].ToString() + "</b> for further process.");
                                    }
                                    else
                                    {
                                        obj.Mailbody = obj.Mailbody.Replace("<%nextapprovalname%>", "");
                                    }
                                }
                            }

                            if (ds.Tables.Count > 5)
                            {
                                if (ds.Tables[5].Rows.Count > 0)
                                {
                                    if (obj.Mailbody.Contains("<%nextapprovalname%>") && (mailType == "SH" || mailType=="SHEST" || mailType == "SFC" || mailType == "HOF" || mailType == "HEADENG" || mailType == "HEADFINANCE" || mailType == "HOEST"))
                                    {
                                        if (approvedRejected == "Approved")
                                        {
                                            obj.Mailbody = obj.Mailbody.Replace("<%nextapprovalname%>", "Your request is in pending with next approval by <b>" + ds.Tables[5].Rows[0]["USER_FULL_NAME"].ToString() + "</b>.");
                                        }
                                        else
                                        {
                                            obj.Mailbody = obj.Mailbody.Replace("<%nextapprovalname%>", "Your request is rejected.");
                                        }
                                    }

                                    if (obj.Mailbody.Contains("<%nextapprovalname%>") && mailType == "CEOGOMS")
                                    {
                                        if (approvedRejected == "Approved")
                                        {
                                            obj.Mailbody = obj.Mailbody.Replace("<%nextapprovalname%>", "Your request is send to <b>" + ds.Tables[5].Rows[0]["USER_FULL_NAME"].ToString() + "</b> for further process.");
                                        }
                                        else
                                        {
                                            obj.Mailbody = obj.Mailbody.Replace("<%nextapprovalname%>", "Your request is rejected.");
                                        }
                                    }

                                    if (obj.Mailbody.Contains("<%nextapprovalname%>") && mailType == "HO")
                                    {
                                        if (approvedRejected == "Approved" && ds.Tables[0].Rows[0]["Recommended_Restore_Method"].ToString() == "Crane")
                                        {
                                            obj.Mailbody = obj.Mailbody.Replace("<%nextapprovalname%>", "Your request is sent to submit crane offer by <b>" + ds.Tables[5].Rows[0]["USER_FULL_NAME"].ToString() + "</b>.");
                                        }
                                        else
                                        {
                                            obj.Mailbody = obj.Mailbody.Replace("<%nextapprovalname%>", "");
                                        }
                                    }

                                    if (obj.Mailbody.Contains("<%nextapprovalname%>") && mailType == "CSCM")
                                    {
                                        if (ds.Tables[0].Rows[0]["Recommended_Restore_Method"].ToString() == "Crane")
                                        {
                                            obj.Mailbody = obj.Mailbody.Replace("<%nextapprovalname%>", "Your request is sent to generate crane offer PO by <b>" + ds.Tables[5].Rows[0]["USER_FULL_NAME"].ToString() + "</b>.");
                                        }
                                        else
                                        {
                                            obj.Mailbody = obj.Mailbody.Replace("<%nextapprovalname%>", "");
                                        }
                                    }

                                }


                            }
                        }
                    }
                    if (obj.Mailbody != null || obj.Mailbody != "")
                    {
                        if (obj.Mailbody.Contains("<%approvedrejected%>") && (mailType == "SH" || mailType == "HO" || mailType == "SHEST" || mailType == "SFC" || mailType == "HOF" || mailType== "HEADENG" || mailType == "HEADFINANCE" || mailType == "HOEST" || mailType == "CEOGOMS"))
                        {
                            obj.Mailbody = obj.Mailbody.Replace("<%approvedrejected%>", approvedRejected);
                        }
                        
                        if (mailType == "SOEE" || mailType == "SOEM")
                        {
                            obj.MailTo += ds.Tables[0].Rows[0]["USER_EMAIL_ID"].ToString() + ",";
                        }
                        else if (mailType == "SMBDH" || mailType == "SMBDHCR" || mailType == "SMBDHEV" || mailType == "COMPLETED")
                        {
                            if (ds.Tables.Count > 3)
                            {
                                if (ds.Tables[4].Rows.Count > 0)
                                {
                                    obj.MailTo += ds.Tables[4].Rows[0]["USER_EMAIL_ID"].ToString() + ",";
                                }
                            }
                        }
                        // Mail To and Cc details
                        if (ds.Tables.Count > 1 && ds.Tables[1] != null && ds.Tables[1].Rows.Count > 0)
                        {
                            foreach (DataRow dr in ds.Tables[1].Rows)
                            {
                                if (!String.IsNullOrEmpty(Convert.ToString(dr["ToCc"])) && Convert.ToString(dr["ToCc"]).ToUpper() == "CC")
                                    if ((string.IsNullOrEmpty(obj.MailCc) || !obj.MailCc.Contains(Convert.ToString(dr["EmailID"]))))
                                        obj.MailCc += Convert.ToString(dr["EmailID"]) + ",";
                                if (!String.IsNullOrEmpty(Convert.ToString(dr["ToCc"])) && Convert.ToString(dr["ToCc"]).ToUpper() == "TO")
                                    if ((string.IsNullOrEmpty(obj.MailTo) || !obj.MailTo.Contains(Convert.ToString(dr["EmailID"]))))
                                        obj.MailTo += Convert.ToString(dr["EmailID"]) + ",";
                            }
                        }

                        if (obj.MailTo != null)
                        {
                            obj.MailTo = obj.MailTo.Remove(obj.MailTo.LastIndexOf(','), 1);
                        }

                        if (obj.MailCc != null)
                        {
                            obj.MailCc = obj.MailCc.Remove(obj.MailCc.LastIndexOf(','), 1);
                        }
                    }

                  bool sendstatusmail = mlconfig.SendMailMBD(obj);
                }
            }
            return true;
        }

        public MBD GetMBDDATAInfo(string roleType,string DomainId)
        {
            MBD mbdobj = new MBD();
            using (SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                conn.Close(); conn.Open();
                DataSet ds = new DataSet();
                ds.Clear();
                SqlCommand cmd = new SqlCommand("USP_GETMBD", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@roleType", roleType);
                    cmd.Parameters.AddWithValue("@DomainId", DomainId);
                    SqlDataAdapter adpt = new SqlDataAdapter(cmd);
                    adpt.Fill(ds);
                    if (ds.Tables.Count > 0)
                    {
                        List<MBDModels> mbdpendinglist = new List<MBDModels>();
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow dr in ds.Tables[0].Rows)
                            {
                                MBDModels mbdpendobj = new MBDModels();
                                mbdpendobj.mbd_ID = Convert.ToInt32(dr["MBD_ID"].ToString());
                                mbdpendobj.stateName = dr["STATE"].ToString();
                                mbdpendobj.siteName = dr["MAIN_SITE"].ToString();
                                mbdpendobj.funcationalLocation = dr["Function_Location_No"].ToString();
                                mbdpendobj.dateofBreakdown = dr["Breakdown_Date"].ToString();
                                mbdpendobj.ComponentType = dr["ComponentType"].ToString();
                                mbdpendobj.restorationMethod = dr["Recommended_Restore_Method"].ToString();
                                mbdpendobj.mbdStatus = dr["MBD_Status"].ToString();
                                mbdpendinglist.Add(mbdpendobj);
                            }
                        }
                        mbdobj.mbdPending = mbdpendinglist;
                        List<MBDModels> mbdcomplist = new List<MBDModels>();
                        if (ds.Tables[1].Rows.Count > 0)
                        {
                            foreach (DataRow dr in ds.Tables[1].Rows)
                            {
                                MBDModels mbdcompdobj = new MBDModels();
                                mbdcompdobj.mbd_ID = Convert.ToInt32(dr["MBD_ID"].ToString());
                                mbdcompdobj.stateName = dr["STATE"].ToString();
                                mbdcompdobj.siteName = dr["MAIN_SITE"].ToString();
                                mbdcompdobj.funcationalLocation = dr["Function_Location_No"].ToString();
                                mbdcompdobj.dateofBreakdown = dr["Breakdown_Date"].ToString();
                                mbdcompdobj.ComponentType = dr["ComponentType"].ToString();
                                mbdcompdobj.restorationMethod = dr["Recommended_Restore_Method"].ToString();
                                mbdcompdobj.mbdStatus = dr["MBD_Status"].ToString();
                                mbdcomplist.Add(mbdcompdobj);
                            }
                        }
                        mbdobj.mbdComplated = mbdcomplist;
                    }
                    //SqlDataReader dr;
                    //dr = cmd.ExecuteReader();
                    //if (dr.HasRows)
                    //{
                    //    while (dr.Read())
                    //    {
                    //        MBDModels mbdobj = new MBDModels();
                    //        mbdobj.mbd_ID =Convert.ToInt32(dr["MBD_ID"].ToString());
                    //        mbdobj.stateName = dr["STATE"].ToString();
                    //        mbdobj.siteName = dr["MAIN_SITE"].ToString();
                    //        mbdobj.funcationalLocation = dr["Function_Location_No"].ToString();
                    //        mbdobj.dateofBreakdown = dr["Breakdown_Date"].ToString();
                    //        mbdobj.ComponentType = dr["ComponentType"].ToString();
                    //        mbdlist.Add(mbdobj);
                    //    }
                    //}
                }
            }
            return mbdobj;
        }
        public MBDDeclarationModels FillMBDDetailsByEdit(string mBDID)
        {
            MBDDeclarationModels mbdobj = new MBDDeclarationModels();
            List<MBDAttachedfileModel> attachedList = new List<MBDAttachedfileModel>();
            using (SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                conn.Close(); conn.Open();
                SqlCommand cmd = new SqlCommand("usp_GETMBDDETAILSBYID", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("MBD_ID", mBDID);
                    DataSet ds = new DataSet();
                    ds.Clear();
                    SqlDataAdapter adpt = new SqlDataAdapter(cmd);
                    adpt.Fill(ds);
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            foreach(DataRow dr in ds.Tables[0].Rows)
                            {
                                mbdobj.mbd_ID = Convert.ToInt32(dr["MBD_ID"].ToString());
                                mbdobj.stateCode = dr["State_Code"].ToString();
                                mbdobj.areaCode = dr["Area_Code"].ToString();
                                mbdobj.siteCode = dr["Site_Code"].ToString();
                                mbdobj.functionalLocation = dr["Function_Location_No"].ToString();
                                mbdobj.wtgModel = dr["WTG_Model_Name"].ToString();
                                mbdobj.wtgMake = dr["WTG_Make_Name"].ToString();
                                mbdobj.wtgCapacity = dr["WTG_Capacity"].ToString();
                                mbdobj.wtgCustomerName = dr["Customer_Name"].ToString();
                                mbdobj.wtgTypeofTower = dr["WTG_Tower_Type"].ToString();
                                mbdobj.wtgDOC = dr["DOC"].ToString();
                                mbdobj.dateofbreakdown = dr["Breakdown_Date"].ToString();
                                mbdobj.ComponentType = dr["ComponentType"].ToString();
                                mbdobj.ComponentFail = dr["ComponentFailType"].ToString();
                                mbdobj.ClassificationType = dr["ClassificationType"].ToString();
                                mbdobj.failureReason = dr["Failure_Reason"].ToString();
                                mbdobj.RestorationType = dr["Recommended_Restore_Method"].ToString();
                                mbdobj.planneddateofrestart = dr["Planned_Date_Restart"].ToString();
                                mbdobj.actualdateofrestart = dr["Actaual_Date_Restart"].ToString();
                                mbdobj.confirmationType = dr["Major_A_Confirmation"].ToString();
                                mbdobj.mbdRemark = dr["Remark"].ToString();
                            }
                        }

                        if (ds.Tables[4].Rows.Count > 0)
                        {
                            int valueROwID = 0;
                            foreach (DataRow dr in ds.Tables[4].Rows)
                            {
                                MBDAttachedfileModel attachedobj = new MBDAttachedfileModel();
                                attachedobj.attachedRowid = (valueROwID + 1);
                                attachedobj.MBDID = Convert.ToInt32(dr["MBD_ID"].ToString());
                                attachedobj.mbdattachedFileID = Convert.ToInt32(dr["MBD_ATTACHED_ID"].ToString());
                                attachedobj.FileName = dr["MBD_ATTACHED_NAME"].ToString();
                                attachedList.Add(attachedobj);
                                valueROwID = (valueROwID + 1);
                            }
                        }
                    }
                    mbdobj.MBDAttachedfile = attachedList;
                }
            }
            return mbdobj;
        }
        public MBDDeclarationModels GetMBDDetails(string mBDID)
        {
            MBDDeclarationModels mbdobj = new MBDDeclarationModels();
            List<CraneRequisition> CRList = new List<CraneRequisition>();
            List<MBDApprovalModel> approvalList = new List<MBDApprovalModel>();
            List<MBDApprovalModel> estimetapprovalList = new List<MBDApprovalModel>();
            List<MBDCraneOfferModel> CraneOfferList = new List<MBDCraneOfferModel>();
            List<MBDAttachedfileModel> attachedList = new List<MBDAttachedfileModel>();
            List<MasterialListModel> materiallist = new List<MasterialListModel>();
            List<AnnexureModel> AnnexureFList = new List<AnnexureModel>();
            List<AnnexureModel> AnnexureSList = new List<AnnexureModel>();

            using (SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                conn.Close(); conn.Open();
                SqlCommand cmd = new SqlCommand("usp_GETMBDDETAILSBYID", conn);
                {
                    DataSet ds = new DataSet();
                    ds.Clear();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MBD_ID", mBDID);
                    SqlDataAdapter adpt = new SqlDataAdapter(cmd);
                    adpt.Fill(ds);
                    if(ds.Tables.Count>0)
                    {
                        if(ds.Tables[0].Rows.Count>0)
                        {
                            foreach (DataRow dr in ds.Tables[0].Rows)
                            {
                                mbdobj.mbd_ID = Convert.ToInt32(dr["MBD_ID"].ToString());
                                mbdobj.stateName = dr["STATE"].ToString();
                                mbdobj.areaName = dr["AREA"].ToString();
                                mbdobj.siteName = dr["MAIN_SITE"].ToString();
                                mbdobj.functionalLocation = dr["Function_Location_No"].ToString();
                                mbdobj.wtgModel = dr["WTG_Model_Name"].ToString();
                                mbdobj.wtgMake = dr["WTG_Make_Name"].ToString();
                                mbdobj.wtgCapacity = dr["WTG_Capacity"].ToString();
                                mbdobj.wtgCustomerName = dr["Customer_Name"].ToString();
                                mbdobj.wtgTypeofTower = dr["WTG_Tower_Type"].ToString();
                                mbdobj.wtgDOC = dr["DOC"].ToString();
                                mbdobj.dateofbreakdown = dr["Breakdown_Date"].ToString();
                                mbdobj.ComponentType = dr["ComponentType"].ToString();
                                mbdobj.ComponentFail = dr["ComponentFailType"].ToString();
                                mbdobj.ClassificationType = dr["ClassificationType"].ToString();
                                mbdobj.failureReason = dr["Failure_Reason"].ToString();
                                mbdobj.RestorationType = dr["Recommended_Restore_Method"].ToString();
                                mbdobj.planneddateofrestart = dr["Planned_Date_Restart"].ToString();
                                mbdobj.actualdateofrestart = dr["Actaual_Date_Restart"].ToString();
                                mbdobj.confirmationType = dr["Major_A_Confirmation"].ToString();
                                mbdobj.Major_A_Confirmation_Date = dr["Major_A_Confirmation_Date"].ToString();
                                mbdobj.HOENGComment = dr["HOEngComment"].ToString();
                                mbdobj.SMBDHComment = dr["SMBDHComment"].ToString();
                                mbdobj.mbdRemark = dr["Remark"].ToString();
                                mbdobj.MBDSTATUS = dr["MBD_Status"].ToString();
                                mbdobj.MBDESTIMETSTATUS = dr["MBDESTIMETSTATUS"].ToString();
                                mbdobj.CustomerContractvalidDate= dr["CustomerContractvalidDate"].ToString();
                                mbdobj.Amountoutstanding =Convert.ToDouble(dr["Amountoutstanding"].ToString());
                                mbdobj.DateofIncident = dr["DateofIncident"].ToString();
                                mbdobj.WarrantyType = dr["WarrantyType"].ToString();
                                mbdobj.DateofRestoration = dr["DateofRestoration"].ToString();
                                mbdobj.IsComponentReplaced = dr["IsComponentReplaced"].ToString();
                                mbdobj.StructureMovement = dr["StructureMovement"].ToString();
                                mbdobj.Timeofstructurereachingsite = dr["Timeofstructurereachingsite"].ToString();
                                mbdobj.Reasonofreplacement = dr["Reasonofreplacement"].ToString();
                                mbdobj.IscomponentAvailable = dr["IscomponentAvailable"].ToString();
                                mbdobj.NoofdaysreachingComponent = dr["NoofdaysreachingComponent"].ToString();
                                mbdobj.DatecomponentReach = dr["DatecomponentReach"].ToString();
                                mbdobj.issueofROWapproachRoad = dr["issueofROWapproachRoad"].ToString();
                                mbdobj.recoverablefromInsurance = dr["recoverablefromInsurance"].ToString();
                                mbdobj.CostofComponent = Convert.ToDouble(dr["CostofComponent"].ToString());
                                mbdobj.CostofcraneCraneless = Convert.ToDouble(dr["CostofcraneCraneless"].ToString());
                                mbdobj.VendorCode = dr["VendorCode"].ToString();
                                mbdobj.VendorName = dr["VendorName"].ToString();
                                mbdobj.Costoflabour = Convert.ToDouble(dr["Costoflabour"].ToString());
                                mbdobj.AnyotherCost = Convert.ToDouble(dr["AnyotherCost"].ToString());
                                mbdobj.TotalCost = Convert.ToDouble(dr["TotalCost"].ToString());
                                mbdobj.insuranceType =dr["InsuranceType"].ToString();
                                mbdobj.MBDPONO =dr["PONO"].ToString();
                            }

                            if(ds.Tables[1].Rows.Count>0)
                            {
                             
                                int rowid = 0;
                                foreach (DataRow dr in ds.Tables[1].Rows)
                                {
                                    CraneRequisition crobj = new CraneRequisition();
                                    crobj.CRID = (rowid + 1).ToString();
                                    crobj.Crane = dr["Crane_Group"].ToString();
                                    crobj.CraneType = dr["Crane_Type"].ToString();
                                    crobj.CraneCapacity = dr["Crane_Capacity"].ToString();
                                    crobj.Maxweight = dr["Max_Job_Weight"].ToString();
                                    crobj.MaxHeight = dr["Max_Job_Height"].ToString();
                                    crobj.BoomLength = dr["Required_Boom_Length"].ToString();
                                    crobj.RequiredDay = dr["Required_Day_for_Job"].ToString();
                                    crobj.MaxRadius = dr["Max_Radius_Available"].ToString();
                                    crobj.JobDetails = dr["Crane_Job_Details"].ToString();
                                    crobj.CraneRemark = dr["Crane_Remark"].ToString();
                                    CRList.Add(crobj);
                                    rowid = rowid + 1;
                                }
                               
                            }
                          

                            if (ds.Tables[2].Rows.Count > 0)
                            {
                               
                                foreach (DataRow dr in ds.Tables[2].Rows)
                                {
                                    MBDApprovalModel approverobj = new MBDApprovalModel();
                                    approverobj.approvalDomainID = dr["ApprovedBy"].ToString();
                                    approverobj.approvalName = dr["ApprovedBy_Name"].ToString();
                                    approverobj.approvalStatus = dr["Approved_Status"].ToString();
                                    approverobj.approvalDate = dr["Approved_On_Date"].ToString();
                                    approverobj.approvalComment = dr["Approved_Comment"].ToString();
                                    approverobj.ApprovalActionTaken = dr["Approved_ActionTaken"].ToString();
                                    approvalList.Add(approverobj);
                                }
                              
                            }

                            if (ds.Tables[3].Rows.Count > 0)
                            {
                                int valueCROID = 0;
                               
                                foreach (DataRow dr in ds.Tables[3].Rows)
                                {
                                    MBDCraneOfferModel CraneOffer = new MBDCraneOfferModel();
                                    CraneOffer.CROID = (valueCROID + 1);
                                    CraneOffer.CraneOffer_ID= dr["CraneOffer_ID"].ToString();
                                    CraneOffer.PONO = dr["PONO"].ToString();
                                    CraneOffer.Equipment = dr["Equipment"].ToString();
                                    CraneOffer.VendorName = dr["VendorName"].ToString();
                                    CraneOffer.craneofferCapacity = dr["craneofferCapacity"].ToString();
                                    CraneOffer.CraneSpecifications = dr["CraneSpecifications"].ToString();
                                    CraneOffer.MobilizationScope = dr["MobilizationScope"].ToString();
                                    CraneOffer.MobilizationRate = dr["MobilizationRate"].ToString();
                                    CraneOffer.OfferType = dr["OfferType"].ToString();
                                    CraneOffer.noofdaysavailable = dr["noofdaysavailable"].ToString();
                                    CraneOffer.craneavailabledate = dr["craneavailabledate"].ToString();
                                    CraneOffer.PaymentTerms = dr["PaymentTerms"].ToString();
                                    CraneOffer.contactperson = dr["contactperson"].ToString();
                                    CraneOffer.CraneofferRemark = dr["CraneofferRemark"].ToString();
                                    CraneOffer.CommentsSSCM = dr["CommentsSSCM"].ToString();
                                    CraneOfferList.Add(CraneOffer);
                                    valueCROID = (valueCROID + 1);
                                }
                             
                            }

                            if (ds.Tables[4].Rows.Count > 0)
                            {
                                int valueROwID = 0;
                              
                                foreach (DataRow dr in ds.Tables[4].Rows)
                                {
                                    MBDAttachedfileModel attachedobj = new MBDAttachedfileModel();
                                    attachedobj.attachedRowid = (valueROwID + 1);
                                    attachedobj.MBDID =Convert.ToInt32(dr["MBD_ID"].ToString());
                                    attachedobj.mbdattachedFileID =Convert.ToInt32(dr["MBD_ATTACHED_ID"].ToString());
                                    attachedobj.FileName = dr["MBD_ATTACHED_NAME"].ToString();
                                    attachedList.Add(attachedobj);
                                    valueROwID = (valueROwID + 1);
                                }
                                
                            }

                            if (ds.Tables[5].Rows.Count > 0)
                            {
                                int valueMROwID = 0;

                                foreach (DataRow dr in ds.Tables[5].Rows)
                                {
                                    MasterialListModel materialobj = new MasterialListModel();
                                    materialobj.MID = (valueMROwID + 1);
                                    materialobj.MBD_ID = Convert.ToInt32(dr["MBD_ID"].ToString());
                                    materialobj.MBD_Material_ID = Convert.ToInt32(dr["MBD_Material_ID"].ToString());
                                    materialobj.MaterialCode = dr["MaterialCode"].ToString();
                                    materialobj.MaterialDesc = dr["MaterialDesc"].ToString();
                                    materialobj.UOM = dr["UOM"].ToString();
                                    materialobj.MNewRepaired = dr["MNewRepaired"].ToString();
                                    materialobj.MQty =Convert.ToDouble(dr["MQty"].ToString());
                                    materialobj.MCost = Convert.ToDouble(dr["MCost"].ToString());
                                    materialobj.MTotalCost = Convert.ToDouble(dr["MTotalCost"].ToString());
                                    materiallist.Add(materialobj);
                                    valueMROwID = (valueMROwID + 1);
                                }

                            }

                            if (ds.Tables[6].Rows.Count > 0)
                            {

                                foreach (DataRow dr in ds.Tables[6].Rows)
                                {
                                    MBDApprovalModel estapproverobj = new MBDApprovalModel();
                                    estapproverobj.approvalDomainID = dr["ApprovedBy"].ToString();
                                    estapproverobj.approvalName = dr["ApprovedBy_Name"].ToString();
                                    estapproverobj.approvalStatus = dr["Approved_Status"].ToString();
                                    estapproverobj.approvalDate = dr["Approved_On_Date"].ToString();
                                    estapproverobj.approvalComment = dr["Approved_Comment"].ToString();
                                    estapproverobj.ApprovalActionTaken = dr["Approved_ActionTaken"].ToString();
                                    estimetapprovalList.Add(estapproverobj);
                                }

                            }

                            if (ds.Tables[7].Rows.Count > 0)
                            {
                                int valueAnnexureFROwID = 0;

                                foreach (DataRow dr in ds.Tables[7].Rows)
                                {
                                    AnnexureModel Afobj = new AnnexureModel();
                                    Afobj.AID = (valueAnnexureFROwID + 1);
                                    Afobj.AnnexureID = Convert.ToInt32(dr["AnnexureID"].ToString());
                                    Afobj.ItemDescription = dr["ItemDescription"].ToString();
                                    Afobj.AQty = Convert.ToDouble(dr["AQty"].ToString());
                                    Afobj.ARate = Convert.ToDouble(dr["ARate"].ToString());
                                    Afobj.AAmount = Convert.ToDouble(dr["ATotalCost"].ToString());
                                    Afobj.AType = dr["AType"].ToString();
                                    Afobj.AFRemark = dr["AFRemark"].ToString();
                                    Afobj.AVendorCode = dr["AVendorCode"].ToString();
                                    Afobj.AVendorName = dr["AVendorName"].ToString();
                                    AnnexureFList.Add(Afobj);
                                    valueAnnexureFROwID = (valueAnnexureFROwID + 1);
                                }
                            }

                            if (ds.Tables[8].Rows.Count > 0)
                            {
                                int valueAnnexureSROwID = 0;

                                foreach (DataRow dr in ds.Tables[8].Rows)
                                {
                                    AnnexureModel ASobj = new AnnexureModel();
                                    ASobj.AID = (valueAnnexureSROwID + 1);
                                    ASobj.AnnexureID = Convert.ToInt32(dr["AnnexureID"].ToString());
                                    ASobj.ItemDescription = dr["ItemDescription"].ToString();
                                    ASobj.AQty = Convert.ToDouble(dr["AQty"].ToString());
                                    ASobj.ARate = Convert.ToDouble(dr["ARate"].ToString());
                                    ASobj.AAmount = Convert.ToDouble(dr["ATotalCost"].ToString());
                                    ASobj.AType = dr["AType"].ToString();
                                    ASobj.AFRemark = dr["AFRemark"].ToString();
                                    ASobj.AVendorCode = dr["AVendorCode"].ToString();
                                    ASobj.AVendorName = dr["AVendorName"].ToString();
                                    AnnexureSList.Add(ASobj);
                                    valueAnnexureSROwID = (valueAnnexureSROwID + 1);
                                }
                            }

                        }
                    }
                    mbdobj.CraneRequisition = CRList;
                    mbdobj.MBDApproval = approvalList;
                    mbdobj.MBDEstimateApproval = estimetapprovalList;
                    mbdobj.MBDCraneOffer = CraneOfferList;
                    mbdobj.MBDAttachedfile = attachedList;
                    mbdobj.MaterialList = materiallist;
                    mbdobj.AnnexureFirstList = AnnexureFList;
                    mbdobj.AnnexureSecondList = AnnexureSList;
                }
            }
            return mbdobj;
        }

        public MBD GetCRANEMBDDetails(string roleType)
        {
            MBD mbdobj = new MBD();
            using (SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                conn.Close(); conn.Open();
                SqlCommand cmd = new SqlCommand("USP_GETCRANEMBD", conn);
                {
                    DataSet ds = new DataSet();
                    ds.Clear();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@roleType", roleType);
                    SqlDataAdapter adpt = new SqlDataAdapter(cmd);
                    adpt.Fill(ds);
                    if(ds.Tables.Count>0)
                    {
                        List<MBDModels> mbdpendinglist = new List<MBDModels>();
                        if (ds.Tables[0].Rows.Count>0)
                        {
                            foreach(DataRow dr in ds.Tables[0].Rows)
                            {
                                MBDModels mbdpendobj = new MBDModels();
                                mbdpendobj.mbd_ID = Convert.ToInt32(dr["MBD_ID"].ToString());
                                mbdpendobj.stateName = dr["STATE"].ToString();
                                mbdpendobj.siteName = dr["MAIN_SITE"].ToString();
                                mbdpendobj.funcationalLocation = dr["Function_Location_No"].ToString();
                                mbdpendobj.dateofBreakdown = dr["Breakdown_Date"].ToString();
                                mbdpendobj.ComponentType = dr["ComponentType"].ToString();
                                mbdpendobj.restorationMethod = dr["Recommended_Restore_Method"].ToString();
                                mbdpendobj.mbdStatus = dr["MBD_Status"].ToString();
                                mbdpendinglist.Add(mbdpendobj);
                            }
                        }
                        mbdobj.mbdPending = mbdpendinglist;
                        List<MBDModels> mbdcomplist = new List<MBDModels>();
                        if (ds.Tables[1].Rows.Count > 0)
                        {
                            foreach (DataRow dr in ds.Tables[1].Rows)
                            {
                                MBDModels mbdcompdobj = new MBDModels();
                                mbdcompdobj.mbd_ID = Convert.ToInt32(dr["MBD_ID"].ToString());
                                mbdcompdobj.stateName = dr["STATE"].ToString();
                                mbdcompdobj.siteName = dr["MAIN_SITE"].ToString();
                                mbdcompdobj.funcationalLocation = dr["Function_Location_No"].ToString();
                                mbdcompdobj.dateofBreakdown = dr["Breakdown_Date"].ToString();
                                mbdcompdobj.ComponentType = dr["ComponentType"].ToString();
                                mbdcompdobj.restorationMethod = dr["Recommended_Restore_Method"].ToString();
                                mbdcompdobj.mbdStatus = dr["MBD_Status"].ToString();
                                mbdcomplist.Add(mbdcompdobj);
                            }
                        }
                        mbdobj.mbdComplated = mbdcomplist;
                    }
                    //SqlDataReader dr;
                    //dr = cmd.ExecuteReader();
                    //if (dr.HasRows)
                    //{
                    //    while (dr.Read())
                    //    {
                    //        MBDModels mbdobj = new MBDModels();
                    //        mbdobj.mbd_ID = Convert.ToInt32(dr["MBD_ID"].ToString());
                    //        mbdobj.stateName = dr["STATE"].ToString();
                    //        mbdobj.siteName = dr["MAIN_SITE"].ToString();
                    //        mbdobj.funcationalLocation = dr["Function_Location_No"].ToString();
                    //        mbdobj.dateofBreakdown = dr["Breakdown_Date"].ToString();
                    //        mbdobj.ComponentType = dr["ComponentType"].ToString();
                    //        mbdobj.restorationMethod= dr["Recommended_Restore_Method"].ToString();
                    //        mbdobj.mbdStatus = dr["MBD_Status"].ToString();
                    //        mbdlist.Add(mbdobj);
                    //    }
                    //}
                }
            }
            return mbdobj;
        }

        public MBDResponseModels InsertHOMBDDeclaration(MBDDeclarationModels _MBDDeclModel)
        {
            MBDResponseModels _resultobj = new MBDResponseModels();
            using (SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                con.Close();
                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                SqlCommand cmd = new SqlCommand();
                try
                {
                    cmd = new SqlCommand("USP_INSERTHOMBDDECLARATION", con, trans);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Recommended_Restore_Method", _MBDDeclModel.RestorationType);
                    cmd.Parameters.AddWithValue("@Major_A_Confirmation", _MBDDeclModel.confirmationType);
                    cmd.Parameters.AddWithValue("@HOEngComment", _MBDDeclModel.HOENGComment);
                    cmd.Parameters.AddWithValue("@MBDSTATUS", _MBDDeclModel.MBDSTATUS);
                    cmd.Parameters.AddWithValue("@mbd_ID", _MBDDeclModel.mbd_ID);
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();
                    trans.Commit();
                    bool mailstatus = sendmailMailNotification(_MBDDeclModel.mbd_ID, _MBDDeclModel.mailType,"");
                    _resultobj.statusCode = "200";
                    _resultobj.responseMessage = "success";
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    _resultobj.statusCode = "502";
                    _resultobj.responseMessage = "failure";
                    _resultobj.failureMessage = "Error occured:" + ex.Message.ToString();
                }
            }
            return _resultobj;
        }

        public MBDResponseModels InsertNeedmoreinfo(MBDDeclarationModels _MBDDeclModel)
        {
            MBDResponseModels _resultobj = new MBDResponseModels();
            using (SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                con.Close();
                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                SqlCommand cmd = new SqlCommand();
                try
                {
                    cmd = new SqlCommand("USP_INSERREQUESTFORNEEDMOREINFORMATION", con, trans);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MBDSTATUS", _MBDDeclModel.MBDSTATUS);
                    cmd.Parameters.AddWithValue("@mbd_ID", _MBDDeclModel.mbd_ID);
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();
                    trans.Commit();
                   // bool mailstatus = sendmailMailNotification(_MBDDeclModel.mbd_ID, _MBDDeclModel.mailType, "");
                    _resultobj.statusCode = "200";
                    _resultobj.responseMessage = "success";
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    _resultobj.statusCode = "502";
                    _resultobj.responseMessage = "failure";
                    _resultobj.failureMessage = "Error occured:" + ex.Message.ToString();
                }
            }
            return _resultobj;
        }

        public MBDResponseModels InsertSMBDHDeclaration(MBDDeclarationModels _MBDDeclModel)
        {
            MBDResponseModels _resultobj = new MBDResponseModels();
            using (SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                con.Close();
                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                SqlCommand cmd = new SqlCommand();
                try
                {
                    cmd = new SqlCommand("USP_INSERTSMBDHDECLARATION", con, trans);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@planneddateofrestart", _MBDDeclModel.planneddateofrestart);
                    cmd.Parameters.AddWithValue("@actualdateofrestart", _MBDDeclModel.actualdateofrestart);
                    cmd.Parameters.AddWithValue("@SMBDHComment", _MBDDeclModel.SMBDHComment);
                    cmd.Parameters.AddWithValue("@CustomerContractvalidDate", _MBDDeclModel.CustomerContractvalidDate);
                    cmd.Parameters.AddWithValue("@Amountoutstanding", _MBDDeclModel.Amountoutstanding);
                    cmd.Parameters.AddWithValue("@DateofIncident", _MBDDeclModel.DateofIncident);
                    cmd.Parameters.AddWithValue("@WarrantyType", _MBDDeclModel.WarrantyType);
                    cmd.Parameters.AddWithValue("@DateofRestoration", _MBDDeclModel.DateofRestoration);
                    cmd.Parameters.AddWithValue("@IsComponentReplaced", _MBDDeclModel.IsComponentReplaced);
                    cmd.Parameters.AddWithValue("@StructureMovement", _MBDDeclModel.StructureMovement);
                    cmd.Parameters.AddWithValue("@Timeofstructurereachingsite", _MBDDeclModel.Timeofstructurereachingsite);
                    cmd.Parameters.AddWithValue("@Reasonofreplacement", _MBDDeclModel.Reasonofreplacement);
                    cmd.Parameters.AddWithValue("@IscomponentAvailable", _MBDDeclModel.IscomponentAvailable);
                    cmd.Parameters.AddWithValue("@NoofdaysreachingComponent", _MBDDeclModel.NoofdaysreachingComponent);
                    cmd.Parameters.AddWithValue("@DatecomponentReach", _MBDDeclModel.DatecomponentReach);
                    cmd.Parameters.AddWithValue("@issueofROWapproachRoad", _MBDDeclModel.issueofROWapproachRoad);
                    cmd.Parameters.AddWithValue("@recoverablefromInsurance", _MBDDeclModel.recoverablefromInsurance);
                    cmd.Parameters.AddWithValue("@CostofComponent", _MBDDeclModel.CostofComponent);
                    cmd.Parameters.AddWithValue("@CostofcraneCraneless", _MBDDeclModel.CostofcraneCraneless);
                    cmd.Parameters.AddWithValue("@VendorCode", _MBDDeclModel.VendorCode);
                    cmd.Parameters.AddWithValue("@VendorName", _MBDDeclModel.VendorName);
                    cmd.Parameters.AddWithValue("@Costoflabour","0");
                    cmd.Parameters.AddWithValue("@AnyotherCost", _MBDDeclModel.AnyotherCost);
                    cmd.Parameters.AddWithValue("@TotalCost", _MBDDeclModel.TotalCost);
                    cmd.Parameters.AddWithValue("@MBDSTATUS", _MBDDeclModel.MBDSTATUS);
                    cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();

                    #region
                    if (_MBDDeclModel.CraneRequisition.Count>0)
                    {
                        cmd = new SqlCommand("USP_RemoveCraneRequisitionByMBDID", con, trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();

                        for (int i=0; i<_MBDDeclModel.CraneRequisition.Count;i++)
                        {
                            cmd = new SqlCommand("USP_InsertCraneRequisition", con, trans);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@Crane", _MBDDeclModel.CraneRequisition[i].Crane);
                            cmd.Parameters.AddWithValue("@CraneType", _MBDDeclModel.CraneRequisition[i].CraneType);
                            cmd.Parameters.AddWithValue("@CraneCapacity", _MBDDeclModel.CraneRequisition[i].CraneCapacity);
                            cmd.Parameters.AddWithValue("@Maxweight", _MBDDeclModel.CraneRequisition[i].Maxweight);
                            cmd.Parameters.AddWithValue("@MaxHeight", _MBDDeclModel.CraneRequisition[i].MaxHeight);
                            cmd.Parameters.AddWithValue("@BoomLength", _MBDDeclModel.CraneRequisition[i].BoomLength);
                            cmd.Parameters.AddWithValue("@RequiredDay", _MBDDeclModel.CraneRequisition[i].RequiredDay);
                            cmd.Parameters.AddWithValue("@MaxRadius", _MBDDeclModel.CraneRequisition[i].MaxRadius);
                            cmd.Parameters.AddWithValue("@JobDetails", _MBDDeclModel.CraneRequisition[i].JobDetails);
                            cmd.Parameters.AddWithValue("@CraneRemark", _MBDDeclModel.CraneRequisition[i].CraneRemark);
                            cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                        }
                    }

                    if (_MBDDeclModel.MBDCraneOffer!=null && _MBDDeclModel.MBDCraneOffer.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.MBDCraneOffer.Count; i++)
                        {
                            cmd = new SqlCommand("USP_UPDATECRANEPONUMBER", con, trans);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@PONO", _MBDDeclModel.MBDCraneOffer[i].PONO);
                            cmd.Parameters.AddWithValue("@CommentsSSCM", _MBDDeclModel.MBDCraneOffer[i].CommentsSSCM);
                            cmd.Parameters.AddWithValue("@CraneOffer_ID", _MBDDeclModel.MBDCraneOffer[i].CraneOffer_ID);
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    #endregion

                    #region
                    if (_MBDDeclModel.MaterialList != null && _MBDDeclModel.MaterialList.Count > 0)
                    {
                        cmd = new SqlCommand("USP_Remove_MBD_MATERIAL_DATAByMBDID", con, trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();

                        for (int i = 0; i < _MBDDeclModel.MaterialList.Count; i++)
                        {
                            cmd = new SqlCommand("INSERT_MBD_MATERIAL_DATA", con, trans);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@MaterialCode", _MBDDeclModel.MaterialList[i].MaterialCode);
                            cmd.Parameters.AddWithValue("@MaterialDesc", _MBDDeclModel.MaterialList[i].MaterialDesc);
                            cmd.Parameters.AddWithValue("@UOM", _MBDDeclModel.MaterialList[i].UOM);
                            cmd.Parameters.AddWithValue("@MNewRepaired", _MBDDeclModel.MaterialList[i].MNewRepaired);
                            cmd.Parameters.AddWithValue("@MQty", _MBDDeclModel.MaterialList[i].MQty);
                            cmd.Parameters.AddWithValue("@MCost", _MBDDeclModel.MaterialList[i].MCost);
                            cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    #endregion

                    #region Annexure

                    if (_MBDDeclModel.AnnexureFirstList != null && _MBDDeclModel.AnnexureFirstList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureFirstList.Count; i++)
                        {
                            if(_MBDDeclModel.AnnexureFirstList[i].AnnexureID == 0)
                            {
                                cmd = new SqlCommand("USP_INSERT_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureFirstList[i].ItemDescription==null?"" : _MBDDeclModel.AnnexureFirstList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureFirstList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureFirstList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureFirstList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureFirstList[i].AType == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureFirstList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureFirstList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                            else
                            {
                                cmd = new SqlCommand("USP_UPDATE_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureFirstList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureFirstList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureFirstList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureFirstList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureFirstList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureFirstList[i].AType == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureFirstList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureFirstList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureFirstList[i].AnnexureID);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    if (_MBDDeclModel.AnnexureSecondList != null && _MBDDeclModel.AnnexureSecondList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureSecondList.Count; i++)
                        {
                            if (_MBDDeclModel.AnnexureSecondList[i].AnnexureID == 0)
                            {
                                cmd = new SqlCommand("USP_INSERT_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureSecondList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureSecondList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureSecondList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureSecondList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureSecondList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureSecondList[i].AType == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureSecondList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureSecondList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                            else
                            {
                                cmd = new SqlCommand("USP_UPDATE_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureSecondList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureSecondList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureSecondList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureSecondList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureSecondList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureSecondList[i].AType == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureSecondList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureSecondList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureSecondList[i].AnnexureID);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                        }

                    }

                    if (_MBDDeclModel.AnnexureRemoveList != null && _MBDDeclModel.AnnexureRemoveList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureRemoveList.Count; i++)
                        {
                            cmd = new SqlCommand("USP_REMOVE_MBD_ANNEXURE", con, trans);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureRemoveList[i].AnnexureID);
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    #endregion

                    trans.Commit();
                    if (_MBDDeclModel.buttonType == "submit")
                    {
                        if (_MBDDeclModel.mailType != "SMBDH")
                        {
                            bool mailstatus = sendmailMailNotification(_MBDDeclModel.mbd_ID, _MBDDeclModel.mailType, "");
                        }

                    }
                    _resultobj.statusCode = "200";
                    _resultobj.responseMessage = "success";
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    _resultobj.statusCode = "502";
                    _resultobj.responseMessage = "failure";
                    _resultobj.failureMessage = "Error occured:" + ex.Message.ToString();
                }
            }
            return _resultobj;
        }

        public MBDResponseModels InsertMBDApproval(MBDApprovalModel _MBDDeclModel)
        {
            MBDResponseModels _resultobj = new MBDResponseModels();
            using (SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                con.Close();
                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                SqlCommand cmd = new SqlCommand();
                try
                {
                    if (_MBDDeclModel.ApprovalActionTaken == "STATE HEAD" || _MBDDeclModel.ApprovalActionTaken == "STATE FINANCE CONTROL")
                    {
                        cmd = new SqlCommand("USP_INSERT_MBD_ESTIMATE_APPROVAL", con, trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ApprovedBy", _MBDDeclModel.approvalDomainID);
                        cmd.Parameters.AddWithValue("@ApprovedBy_Name", _MBDDeclModel.approvalName);
                        cmd.Parameters.AddWithValue("@Approved_Status", _MBDDeclModel.approvalStatus);
                        cmd.Parameters.AddWithValue("@Approved_Comment", _MBDDeclModel.approvalComment);
                        cmd.Parameters.AddWithValue("@Approved_ActionTaken", _MBDDeclModel.ApprovalActionTaken);
                        cmd.Parameters.AddWithValue("@MBDSTATUS", _MBDDeclModel.MBDSTATUS);

                        //MBDEstimate Start
                        cmd.Parameters.AddWithValue("@CustomerContractvalidDate", _MBDDeclModel.CustomerContractvalidDate);
                        cmd.Parameters.AddWithValue("@Amountoutstanding", _MBDDeclModel.Amountoutstanding);
                        cmd.Parameters.AddWithValue("@DateofIncident", _MBDDeclModel.DateofIncident);
                        cmd.Parameters.AddWithValue("@WarrantyType", _MBDDeclModel.WarrantyType);
                        cmd.Parameters.AddWithValue("@DateofRestoration", _MBDDeclModel.DateofRestoration);
                        cmd.Parameters.AddWithValue("@IsComponentReplaced", _MBDDeclModel.IsComponentReplaced);
                        cmd.Parameters.AddWithValue("@StructureMovement", _MBDDeclModel.StructureMovement);
                        cmd.Parameters.AddWithValue("@Timeofstructurereachingsite", _MBDDeclModel.Timeofstructurereachingsite);
                        cmd.Parameters.AddWithValue("@Reasonofreplacement", _MBDDeclModel.Reasonofreplacement);
                        cmd.Parameters.AddWithValue("@IscomponentAvailable", _MBDDeclModel.IscomponentAvailable);
                        cmd.Parameters.AddWithValue("@NoofdaysreachingComponent", _MBDDeclModel.NoofdaysreachingComponent);
                        cmd.Parameters.AddWithValue("@DatecomponentReach", _MBDDeclModel.DatecomponentReach);
                        cmd.Parameters.AddWithValue("@issueofROWapproachRoad", _MBDDeclModel.issueofROWapproachRoad);
                        cmd.Parameters.AddWithValue("@recoverablefromInsurance", _MBDDeclModel.recoverablefromInsurance);
                        //MBDEstimate End


                        cmd.Parameters.AddWithValue("@CostofComponent", _MBDDeclModel.CostofComponent);
                        cmd.Parameters.AddWithValue("@CostofcraneCraneless", _MBDDeclModel.CostofcraneCraneless);
                        cmd.Parameters.AddWithValue("@Costoflabour", "0");
                        cmd.Parameters.AddWithValue("@AnyotherCost", _MBDDeclModel.AnyotherCost);
                        cmd.Parameters.AddWithValue("@TotalCost", _MBDDeclModel.TotalCost);
                        cmd.Parameters.AddWithValue("@MBDESTIMETSTATUS", _MBDDeclModel.MBDESTIMETSTATUS);

                        cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();

                    }
                    else
                    {
                        cmd = new SqlCommand("USP_INSERT_MBD_APPROVAL", con, trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ApprovedBy", _MBDDeclModel.approvalDomainID);
                        cmd.Parameters.AddWithValue("@ApprovedBy_Name", _MBDDeclModel.approvalName);
                        cmd.Parameters.AddWithValue("@Approved_Status", _MBDDeclModel.approvalStatus);
                        cmd.Parameters.AddWithValue("@Approved_Comment", _MBDDeclModel.approvalComment);
                        cmd.Parameters.AddWithValue("@Approved_ActionTaken", _MBDDeclModel.ApprovalActionTaken);
                        cmd.Parameters.AddWithValue("@MBDSTATUS", _MBDDeclModel.MBDSTATUS);
                        cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();
                    }

                    if (_MBDDeclModel.MaterialList.Count > 0)
                    {
                        cmd = new SqlCommand("USP_Remove_MBD_MATERIAL_DATAByMBDID", con, trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();

                        for (int i = 0; i < _MBDDeclModel.MaterialList.Count; i++)
                        {
                            cmd = new SqlCommand("INSERT_MBD_MATERIAL_DATA", con, trans);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@MaterialCode", _MBDDeclModel.MaterialList[i].MaterialCode);
                            cmd.Parameters.AddWithValue("@MaterialDesc", _MBDDeclModel.MaterialList[i].MaterialDesc);
                            cmd.Parameters.AddWithValue("@UOM", _MBDDeclModel.MaterialList[i].UOM);
                            cmd.Parameters.AddWithValue("@MNewRepaired", _MBDDeclModel.MaterialList[i].MNewRepaired);
                            cmd.Parameters.AddWithValue("@MQty", _MBDDeclModel.MaterialList[i].MQty);
                            cmd.Parameters.AddWithValue("@MCost", _MBDDeclModel.MaterialList[i].MCost);
                            cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                        }
                    }


                    #region Annexure

                    if (_MBDDeclModel.AnnexureFirstList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureFirstList.Count; i++)
                        {
                            if (_MBDDeclModel.AnnexureFirstList[i].AnnexureID == 0)
                            {
                                cmd = new SqlCommand("USP_INSERT_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureFirstList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureFirstList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureFirstList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureFirstList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureFirstList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureFirstList[i].AType == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureFirstList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureFirstList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                            else
                            {
                                cmd = new SqlCommand("USP_UPDATE_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureFirstList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureFirstList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureFirstList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureFirstList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureFirstList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureFirstList[i].AType == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureFirstList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureFirstList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureFirstList[i].AnnexureID);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    if (_MBDDeclModel.AnnexureSecondList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureSecondList.Count; i++)
                        {
                            if (_MBDDeclModel.AnnexureSecondList[i].AnnexureID == 0)
                            {
                                cmd = new SqlCommand("USP_INSERT_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureSecondList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureSecondList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureSecondList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureSecondList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureSecondList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureSecondList[i].AType == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureSecondList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureSecondList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                            else
                            {
                                cmd = new SqlCommand("USP_UPDATE_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureSecondList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureSecondList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureSecondList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureSecondList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureSecondList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureSecondList[i].AType == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureSecondList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureSecondList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureSecondList[i].AnnexureID);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                        }

                    }

                    if (_MBDDeclModel.AnnexureRemoveList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureRemoveList.Count; i++)
                        {
                            cmd = new SqlCommand("USP_REMOVE_MBD_ANNEXURE", con, trans);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureRemoveList[i].AnnexureID);
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    #endregion



                    trans.Commit();
                    bool mailstatus = sendmailMailNotification(_MBDDeclModel.mbd_ID, _MBDDeclModel.mailType, _MBDDeclModel.approvalStatus.ToString());
                    _resultobj.statusCode = "200";
                    _resultobj.responseMessage = "success";
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    _resultobj.statusCode = "502";
                    _resultobj.responseMessage = "failure";
                    _resultobj.failureMessage = "Error occured:" + ex.Message.ToString();
                }
            }
            return _resultobj;
        }

        public MBDResponseModels InsertHEADENGMBDApproval(MBDApprovalModel _MBDDeclModel)
        {
            MBDResponseModels _resultobj = new MBDResponseModels();
            using (SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                con.Close();
                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                SqlCommand cmd = new SqlCommand();
                try
                {
                        cmd = new SqlCommand("USP_INSERT_HEADENG_MBD_ESTIMATE_APPROVAL", con, trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ApprovedBy", _MBDDeclModel.approvalDomainID);
                        cmd.Parameters.AddWithValue("@ApprovedBy_Name", _MBDDeclModel.approvalName);
                        cmd.Parameters.AddWithValue("@Approved_Status", _MBDDeclModel.approvalStatus);
                        cmd.Parameters.AddWithValue("@Approved_Comment", _MBDDeclModel.approvalComment);
                        cmd.Parameters.AddWithValue("@Approved_ActionTaken", _MBDDeclModel.ApprovalActionTaken);
                        cmd.Parameters.AddWithValue("@MBDSTATUS", _MBDDeclModel.MBDSTATUS);
                    //MBDEstimate Start
                        cmd.Parameters.AddWithValue("@CustomerContractvalidDate", _MBDDeclModel.CustomerContractvalidDate);
                        cmd.Parameters.AddWithValue("@Amountoutstanding", _MBDDeclModel.Amountoutstanding);
                        cmd.Parameters.AddWithValue("@DateofIncident", _MBDDeclModel.DateofIncident);
                        cmd.Parameters.AddWithValue("@WarrantyType", _MBDDeclModel.WarrantyType);
                        cmd.Parameters.AddWithValue("@DateofRestoration", _MBDDeclModel.DateofRestoration);
                        cmd.Parameters.AddWithValue("@IsComponentReplaced", _MBDDeclModel.IsComponentReplaced);
                        cmd.Parameters.AddWithValue("@StructureMovement", _MBDDeclModel.StructureMovement);
                        cmd.Parameters.AddWithValue("@Timeofstructurereachingsite", _MBDDeclModel.Timeofstructurereachingsite);
                        cmd.Parameters.AddWithValue("@Reasonofreplacement", _MBDDeclModel.Reasonofreplacement);
                        cmd.Parameters.AddWithValue("@IscomponentAvailable", _MBDDeclModel.IscomponentAvailable);
                        cmd.Parameters.AddWithValue("@NoofdaysreachingComponent", _MBDDeclModel.NoofdaysreachingComponent);
                        cmd.Parameters.AddWithValue("@DatecomponentReach", _MBDDeclModel.DatecomponentReach);
                        cmd.Parameters.AddWithValue("@issueofROWapproachRoad", _MBDDeclModel.issueofROWapproachRoad);
                        cmd.Parameters.AddWithValue("@recoverablefromInsurance", _MBDDeclModel.recoverablefromInsurance);
                        cmd.Parameters.AddWithValue("@InsuranceType", _MBDDeclModel.insuranceType);
                    //MBDEstimate End

                        cmd.Parameters.AddWithValue("@CostofComponent", _MBDDeclModel.CostofComponent);
                        cmd.Parameters.AddWithValue("@CostofcraneCraneless", _MBDDeclModel.CostofcraneCraneless);
                        cmd.Parameters.AddWithValue("@Costoflabour", "0");
                        cmd.Parameters.AddWithValue("@AnyotherCost", _MBDDeclModel.AnyotherCost);
                        cmd.Parameters.AddWithValue("@TotalCost", _MBDDeclModel.TotalCost);
                        cmd.Parameters.AddWithValue("@MBDESTIMETSTATUS", _MBDDeclModel.MBDESTIMETSTATUS);

                        cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();

                    if (_MBDDeclModel.MaterialList.Count > 0)
                    {
                        cmd = new SqlCommand("USP_Remove_MBD_MATERIAL_DATAByMBDID", con, trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();

                        for (int i = 0; i < _MBDDeclModel.MaterialList.Count; i++)
                        {
                            cmd = new SqlCommand("INSERT_MBD_MATERIAL_DATA", con, trans);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@MaterialCode", _MBDDeclModel.MaterialList[i].MaterialCode);
                            cmd.Parameters.AddWithValue("@MaterialDesc", _MBDDeclModel.MaterialList[i].MaterialDesc);
                            cmd.Parameters.AddWithValue("@UOM", _MBDDeclModel.MaterialList[i].UOM);
                            cmd.Parameters.AddWithValue("@MNewRepaired", _MBDDeclModel.MaterialList[i].MNewRepaired);
                            cmd.Parameters.AddWithValue("@MQty", _MBDDeclModel.MaterialList[i].MQty);
                            cmd.Parameters.AddWithValue("@MCost", _MBDDeclModel.MaterialList[i].MCost);
                            cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                        }
                    }

                    #region Annexure

                    if (_MBDDeclModel.AnnexureFirstList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureFirstList.Count; i++)
                        {
                            if (_MBDDeclModel.AnnexureFirstList[i].AnnexureID == 0)
                            {
                                cmd = new SqlCommand("USP_INSERT_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureFirstList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureFirstList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureFirstList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureFirstList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureFirstList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureFirstList[i].AType == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureFirstList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureFirstList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                            else
                            {
                                cmd = new SqlCommand("USP_UPDATE_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureFirstList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureFirstList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureFirstList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureFirstList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureFirstList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureFirstList[i].AType == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureFirstList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureFirstList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureFirstList[i].AnnexureID);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    if (_MBDDeclModel.AnnexureSecondList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureSecondList.Count; i++)
                        {
                            if (_MBDDeclModel.AnnexureSecondList[i].AnnexureID == 0)
                            {
                                cmd = new SqlCommand("USP_INSERT_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureSecondList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureSecondList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureSecondList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureSecondList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureSecondList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureSecondList[i].AType == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureSecondList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureSecondList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                            else
                            {
                                cmd = new SqlCommand("USP_UPDATE_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureSecondList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureSecondList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureSecondList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureSecondList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureSecondList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureSecondList[i].AType == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureSecondList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureSecondList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureSecondList[i].AnnexureID);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                        }

                    }

                    if (_MBDDeclModel.AnnexureRemoveList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureRemoveList.Count; i++)
                        {
                            cmd = new SqlCommand("USP_REMOVE_MBD_ANNEXURE", con, trans);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureRemoveList[i].AnnexureID);
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    #endregion

                    trans.Commit();
                    bool mailstatus = sendmailMailNotification(_MBDDeclModel.mbd_ID, _MBDDeclModel.mailType, _MBDDeclModel.approvalStatus.ToString());
                    _resultobj.statusCode = "200";
                    _resultobj.responseMessage = "success";
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    _resultobj.statusCode = "502";
                    _resultobj.responseMessage = "failure";
                    _resultobj.failureMessage = "Error occured:" + ex.Message.ToString();
                }
            }
            return _resultobj;
        }
       public MBDResponseModels InsertHOFINANCEMBDApproval(MBDApprovalModel _MBDDeclModel)
        {
            MBDResponseModels _resultobj = new MBDResponseModels();
            using (SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                con.Close();
                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                SqlCommand cmd = new SqlCommand();
                try
                {
                    cmd = new SqlCommand("USP_INSERT_HOFINANCE_MBD_ESTIMATE_APPROVAL", con, trans);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ApprovedBy", _MBDDeclModel.approvalDomainID);
                    cmd.Parameters.AddWithValue("@ApprovedBy_Name", _MBDDeclModel.approvalName);
                    cmd.Parameters.AddWithValue("@Approved_Status", _MBDDeclModel.approvalStatus);
                    cmd.Parameters.AddWithValue("@Approved_Comment", _MBDDeclModel.approvalComment);
                    cmd.Parameters.AddWithValue("@Approved_ActionTaken", _MBDDeclModel.ApprovalActionTaken);
                    cmd.Parameters.AddWithValue("@MBDSTATUS", _MBDDeclModel.MBDSTATUS);
                    cmd.Parameters.AddWithValue("@InsuranceType", _MBDDeclModel.insuranceType);
                    //MBDEstimate Start
                    cmd.Parameters.AddWithValue("@CustomerContractvalidDate", _MBDDeclModel.CustomerContractvalidDate);
                    cmd.Parameters.AddWithValue("@Amountoutstanding", _MBDDeclModel.Amountoutstanding);
                    cmd.Parameters.AddWithValue("@DateofIncident", _MBDDeclModel.DateofIncident);
                    cmd.Parameters.AddWithValue("@WarrantyType", _MBDDeclModel.WarrantyType);
                    cmd.Parameters.AddWithValue("@DateofRestoration", _MBDDeclModel.DateofRestoration);
                    cmd.Parameters.AddWithValue("@IsComponentReplaced", _MBDDeclModel.IsComponentReplaced);
                    cmd.Parameters.AddWithValue("@StructureMovement", _MBDDeclModel.StructureMovement);
                    cmd.Parameters.AddWithValue("@Timeofstructurereachingsite", _MBDDeclModel.Timeofstructurereachingsite);
                    cmd.Parameters.AddWithValue("@Reasonofreplacement", _MBDDeclModel.Reasonofreplacement);
                    cmd.Parameters.AddWithValue("@IscomponentAvailable", _MBDDeclModel.IscomponentAvailable);
                    cmd.Parameters.AddWithValue("@NoofdaysreachingComponent", _MBDDeclModel.NoofdaysreachingComponent);
                    cmd.Parameters.AddWithValue("@DatecomponentReach", _MBDDeclModel.DatecomponentReach);
                    cmd.Parameters.AddWithValue("@issueofROWapproachRoad", _MBDDeclModel.issueofROWapproachRoad);
                    cmd.Parameters.AddWithValue("@recoverablefromInsurance", _MBDDeclModel.recoverablefromInsurance);
                    //MBDEstimate End
                    cmd.Parameters.AddWithValue("@CostofComponent", _MBDDeclModel.CostofComponent);
                    cmd.Parameters.AddWithValue("@CostofcraneCraneless", _MBDDeclModel.CostofcraneCraneless);
                    cmd.Parameters.AddWithValue("@Costoflabour", "0");
                    cmd.Parameters.AddWithValue("@AnyotherCost", _MBDDeclModel.AnyotherCost);
                    cmd.Parameters.AddWithValue("@TotalCost", _MBDDeclModel.TotalCost);
                    cmd.Parameters.AddWithValue("@MBDESTIMETSTATUS", _MBDDeclModel.MBDESTIMETSTATUS);

                    cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();

                    if (_MBDDeclModel.MaterialList.Count > 0)
                    {
                        cmd = new SqlCommand("USP_Remove_MBD_MATERIAL_DATAByMBDID", con, trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();

                        for (int i = 0; i < _MBDDeclModel.MaterialList.Count; i++)
                        {
                            cmd = new SqlCommand("INSERT_MBD_MATERIAL_DATA", con, trans);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@MaterialCode", _MBDDeclModel.MaterialList[i].MaterialCode);
                            cmd.Parameters.AddWithValue("@MaterialDesc", _MBDDeclModel.MaterialList[i].MaterialDesc);
                            cmd.Parameters.AddWithValue("@UOM", _MBDDeclModel.MaterialList[i].UOM);
                            cmd.Parameters.AddWithValue("@MNewRepaired", _MBDDeclModel.MaterialList[i].MNewRepaired);
                            cmd.Parameters.AddWithValue("@MQty", _MBDDeclModel.MaterialList[i].MQty);
                            cmd.Parameters.AddWithValue("@MCost", _MBDDeclModel.MaterialList[i].MCost);
                            cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                        }
                    }

                    #region Annexure

                    if (_MBDDeclModel.AnnexureFirstList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureFirstList.Count; i++)
                        {
                            if (_MBDDeclModel.AnnexureFirstList[i].AnnexureID == 0)
                            {
                                cmd = new SqlCommand("USP_INSERT_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureFirstList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureFirstList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureFirstList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureFirstList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureFirstList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureFirstList[i].AType == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureFirstList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureFirstList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                            else
                            {
                                cmd = new SqlCommand("USP_UPDATE_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureFirstList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureFirstList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureFirstList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureFirstList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureFirstList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureFirstList[i].AType == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureFirstList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureFirstList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureFirstList[i].AnnexureID);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    if (_MBDDeclModel.AnnexureSecondList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureSecondList.Count; i++)
                        {
                            if (_MBDDeclModel.AnnexureSecondList[i].AnnexureID == 0)
                            {
                                cmd = new SqlCommand("USP_INSERT_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureSecondList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureSecondList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureSecondList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureSecondList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureSecondList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureSecondList[i].AType == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureSecondList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureSecondList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                            else
                            {
                                cmd = new SqlCommand("USP_UPDATE_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureSecondList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureSecondList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureSecondList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureSecondList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureSecondList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureSecondList[i].AType == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureSecondList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureSecondList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureSecondList[i].AnnexureID);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                        }

                    }

                    if (_MBDDeclModel.AnnexureRemoveList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureRemoveList.Count; i++)
                        {
                            cmd = new SqlCommand("USP_REMOVE_MBD_ANNEXURE", con, trans);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureRemoveList[i].AnnexureID);
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    #endregion

                    trans.Commit();
                    bool mailstatus = sendmailMailNotification(_MBDDeclModel.mbd_ID, _MBDDeclModel.mailType, _MBDDeclModel.approvalStatus.ToString());
                    _resultobj.statusCode = "200";
                    _resultobj.responseMessage = "success";
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    _resultobj.statusCode = "502";
                    _resultobj.responseMessage = "failure";
                    _resultobj.failureMessage = "Error occured:" + ex.Message.ToString();
                }
            }
            return _resultobj;
        }
        public MBDResponseModels InsertHEADFINANCEApproval(MBDApprovalModel _MBDDeclModel)
        {
            MBDResponseModels _resultobj = new MBDResponseModels();
            using (SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                con.Close();
                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                SqlCommand cmd = new SqlCommand();
                try
                {
                    cmd = new SqlCommand("USP_INSERT_HEADFINANCE_MBD_ESTIMATE_APPROVAL", con, trans);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ApprovedBy", _MBDDeclModel.approvalDomainID);
                    cmd.Parameters.AddWithValue("@ApprovedBy_Name", _MBDDeclModel.approvalName);
                    cmd.Parameters.AddWithValue("@Approved_Status", _MBDDeclModel.approvalStatus);
                    cmd.Parameters.AddWithValue("@Approved_Comment", _MBDDeclModel.approvalComment);
                    cmd.Parameters.AddWithValue("@Approved_ActionTaken", _MBDDeclModel.ApprovalActionTaken);
                    cmd.Parameters.AddWithValue("@MBDSTATUS", _MBDDeclModel.MBDSTATUS);

                    //MBDEstimate Start
                    cmd.Parameters.AddWithValue("@CustomerContractvalidDate", _MBDDeclModel.CustomerContractvalidDate);
                    cmd.Parameters.AddWithValue("@Amountoutstanding", _MBDDeclModel.Amountoutstanding);
                    cmd.Parameters.AddWithValue("@DateofIncident", _MBDDeclModel.DateofIncident);
                    cmd.Parameters.AddWithValue("@WarrantyType", _MBDDeclModel.WarrantyType);
                    cmd.Parameters.AddWithValue("@DateofRestoration", _MBDDeclModel.DateofRestoration);
                    cmd.Parameters.AddWithValue("@IsComponentReplaced", _MBDDeclModel.IsComponentReplaced);
                    cmd.Parameters.AddWithValue("@StructureMovement", _MBDDeclModel.StructureMovement);
                    cmd.Parameters.AddWithValue("@Timeofstructurereachingsite", _MBDDeclModel.Timeofstructurereachingsite);
                    cmd.Parameters.AddWithValue("@Reasonofreplacement", _MBDDeclModel.Reasonofreplacement);
                    cmd.Parameters.AddWithValue("@IscomponentAvailable", _MBDDeclModel.IscomponentAvailable);
                    cmd.Parameters.AddWithValue("@NoofdaysreachingComponent", _MBDDeclModel.NoofdaysreachingComponent);
                    cmd.Parameters.AddWithValue("@DatecomponentReach", _MBDDeclModel.DatecomponentReach);
                    cmd.Parameters.AddWithValue("@issueofROWapproachRoad", _MBDDeclModel.issueofROWapproachRoad);
                    cmd.Parameters.AddWithValue("@recoverablefromInsurance", _MBDDeclModel.recoverablefromInsurance);
                    cmd.Parameters.AddWithValue("@InsuranceType", _MBDDeclModel.insuranceType);
                    //MBDEstimate End

                    cmd.Parameters.AddWithValue("@CostofComponent", _MBDDeclModel.CostofComponent);
                    cmd.Parameters.AddWithValue("@CostofcraneCraneless", _MBDDeclModel.CostofcraneCraneless);
                    cmd.Parameters.AddWithValue("@Costoflabour","0");
                    cmd.Parameters.AddWithValue("@AnyotherCost", _MBDDeclModel.AnyotherCost);
                    cmd.Parameters.AddWithValue("@TotalCost", _MBDDeclModel.TotalCost);
                    cmd.Parameters.AddWithValue("@MBDESTIMETSTATUS", _MBDDeclModel.MBDESTIMETSTATUS);

                    cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();

                    if (_MBDDeclModel.MaterialList.Count > 0)
                    {
                        cmd = new SqlCommand("USP_Remove_MBD_MATERIAL_DATAByMBDID", con, trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();

                        for (int i = 0; i < _MBDDeclModel.MaterialList.Count; i++)
                        {
                            cmd = new SqlCommand("INSERT_MBD_MATERIAL_DATA", con, trans);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@MaterialCode", _MBDDeclModel.MaterialList[i].MaterialCode);
                            cmd.Parameters.AddWithValue("@MaterialDesc", _MBDDeclModel.MaterialList[i].MaterialDesc);
                            cmd.Parameters.AddWithValue("@UOM", _MBDDeclModel.MaterialList[i].UOM);
                            cmd.Parameters.AddWithValue("@MNewRepaired", _MBDDeclModel.MaterialList[i].MNewRepaired);
                            cmd.Parameters.AddWithValue("@MQty", _MBDDeclModel.MaterialList[i].MQty);
                            cmd.Parameters.AddWithValue("@MCost", _MBDDeclModel.MaterialList[i].MCost);
                            cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                        }
                    }

                    #region Annexure

                    if (_MBDDeclModel.AnnexureFirstList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureFirstList.Count; i++)
                        {
                            if (_MBDDeclModel.AnnexureFirstList[i].AnnexureID == 0)
                            {
                                cmd = new SqlCommand("USP_INSERT_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureFirstList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureFirstList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureFirstList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureFirstList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureFirstList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureFirstList[i].AType == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureFirstList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureFirstList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                            else
                            {
                                cmd = new SqlCommand("USP_UPDATE_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureFirstList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureFirstList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureFirstList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureFirstList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureFirstList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureFirstList[i].AType == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureFirstList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureFirstList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureFirstList[i].AnnexureID);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    if (_MBDDeclModel.AnnexureSecondList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureSecondList.Count; i++)
                        {
                            if (_MBDDeclModel.AnnexureSecondList[i].AnnexureID == 0)
                            {
                                cmd = new SqlCommand("USP_INSERT_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureSecondList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureSecondList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureSecondList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureSecondList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureSecondList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureSecondList[i].AType == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureSecondList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureSecondList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                            else
                            {
                                cmd = new SqlCommand("USP_UPDATE_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureSecondList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureSecondList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureSecondList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureSecondList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureSecondList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureSecondList[i].AType == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureSecondList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureSecondList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureSecondList[i].AnnexureID);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                        }

                    }

                    if (_MBDDeclModel.AnnexureRemoveList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureRemoveList.Count; i++)
                        {
                            cmd = new SqlCommand("USP_REMOVE_MBD_ANNEXURE", con, trans);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureRemoveList[i].AnnexureID);
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    #endregion

                    trans.Commit();
                     bool mailstatus = sendmailMailNotification(_MBDDeclModel.mbd_ID, _MBDDeclModel.mailType, _MBDDeclModel.approvalStatus.ToString());
                    _resultobj.statusCode = "200";
                    _resultobj.responseMessage = "success";
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    _resultobj.statusCode = "502";
                    _resultobj.responseMessage = "failure";
                    _resultobj.failureMessage = "Error occured:" + ex.Message.ToString();
                }
            }
            return _resultobj;
        }

        public MBDResponseModels InsertHEADOPERATIONApproval(MBDApprovalModel _MBDDeclModel)
        {
            MBDResponseModels _resultobj = new MBDResponseModels();
            using (SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                con.Close();
                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                SqlCommand cmd = new SqlCommand();
                try
                {
                    cmd = new SqlCommand("USP_INSERT_HEADOPERATION_MBD_ESTIMATE_APPROVAL", con, trans);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ApprovedBy", _MBDDeclModel.approvalDomainID);
                    cmd.Parameters.AddWithValue("@ApprovedBy_Name", _MBDDeclModel.approvalName);
                    cmd.Parameters.AddWithValue("@Approved_Status", _MBDDeclModel.approvalStatus);
                    cmd.Parameters.AddWithValue("@Approved_Comment", _MBDDeclModel.approvalComment);
                    cmd.Parameters.AddWithValue("@Approved_ActionTaken", _MBDDeclModel.ApprovalActionTaken);
                    cmd.Parameters.AddWithValue("@MBDSTATUS", _MBDDeclModel.MBDSTATUS);

                    //MBDEstimate Start
                    cmd.Parameters.AddWithValue("@CustomerContractvalidDate", _MBDDeclModel.CustomerContractvalidDate);
                    cmd.Parameters.AddWithValue("@Amountoutstanding", _MBDDeclModel.Amountoutstanding);
                    cmd.Parameters.AddWithValue("@DateofIncident", _MBDDeclModel.DateofIncident);
                    cmd.Parameters.AddWithValue("@WarrantyType", _MBDDeclModel.WarrantyType);
                    cmd.Parameters.AddWithValue("@DateofRestoration", _MBDDeclModel.DateofRestoration);
                    cmd.Parameters.AddWithValue("@IsComponentReplaced", _MBDDeclModel.IsComponentReplaced);
                    cmd.Parameters.AddWithValue("@StructureMovement", _MBDDeclModel.StructureMovement);
                    cmd.Parameters.AddWithValue("@Timeofstructurereachingsite", _MBDDeclModel.Timeofstructurereachingsite);
                    cmd.Parameters.AddWithValue("@Reasonofreplacement", _MBDDeclModel.Reasonofreplacement);
                    cmd.Parameters.AddWithValue("@IscomponentAvailable", _MBDDeclModel.IscomponentAvailable);
                    cmd.Parameters.AddWithValue("@NoofdaysreachingComponent", _MBDDeclModel.NoofdaysreachingComponent);
                    cmd.Parameters.AddWithValue("@DatecomponentReach", _MBDDeclModel.DatecomponentReach);
                    cmd.Parameters.AddWithValue("@issueofROWapproachRoad", _MBDDeclModel.issueofROWapproachRoad);
                    cmd.Parameters.AddWithValue("@recoverablefromInsurance", _MBDDeclModel.recoverablefromInsurance);
                    cmd.Parameters.AddWithValue("@InsuranceType", _MBDDeclModel.insuranceType);
                    //MBDEstimate End

                    cmd.Parameters.AddWithValue("@CostofComponent", _MBDDeclModel.CostofComponent);
                    cmd.Parameters.AddWithValue("@CostofcraneCraneless", _MBDDeclModel.CostofcraneCraneless);
                    cmd.Parameters.AddWithValue("@Costoflabour","0");
                    cmd.Parameters.AddWithValue("@AnyotherCost", _MBDDeclModel.AnyotherCost);
                    cmd.Parameters.AddWithValue("@TotalCost", _MBDDeclModel.TotalCost);
                    cmd.Parameters.AddWithValue("@MBDESTIMETSTATUS", _MBDDeclModel.MBDESTIMETSTATUS);

                    cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();

                    if (_MBDDeclModel.MaterialList.Count > 0)
                    {
                        cmd = new SqlCommand("USP_Remove_MBD_MATERIAL_DATAByMBDID", con, trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();

                        for (int i = 0; i < _MBDDeclModel.MaterialList.Count; i++)
                        {
                            cmd = new SqlCommand("INSERT_MBD_MATERIAL_DATA", con, trans);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@MaterialCode", _MBDDeclModel.MaterialList[i].MaterialCode);
                            cmd.Parameters.AddWithValue("@MaterialDesc", _MBDDeclModel.MaterialList[i].MaterialDesc);
                            cmd.Parameters.AddWithValue("@UOM", _MBDDeclModel.MaterialList[i].UOM);
                            cmd.Parameters.AddWithValue("@MNewRepaired", _MBDDeclModel.MaterialList[i].MNewRepaired);
                            cmd.Parameters.AddWithValue("@MQty", _MBDDeclModel.MaterialList[i].MQty);
                            cmd.Parameters.AddWithValue("@MCost", _MBDDeclModel.MaterialList[i].MCost);
                            cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                        }
                    }

                    #region Annexure

                    if (_MBDDeclModel.AnnexureFirstList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureFirstList.Count; i++)
                        {
                            if (_MBDDeclModel.AnnexureFirstList[i].AnnexureID == 0)
                            {
                                cmd = new SqlCommand("USP_INSERT_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureFirstList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureFirstList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureFirstList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureFirstList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureFirstList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureFirstList[i].AType == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureFirstList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureFirstList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                            else
                            {
                                cmd = new SqlCommand("USP_UPDATE_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureFirstList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureFirstList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureFirstList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureFirstList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureFirstList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureFirstList[i].AType == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureFirstList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureFirstList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureFirstList[i].AnnexureID);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    if (_MBDDeclModel.AnnexureSecondList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureSecondList.Count; i++)
                        {
                            if (_MBDDeclModel.AnnexureSecondList[i].AnnexureID == 0)
                            {
                                cmd = new SqlCommand("USP_INSERT_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureSecondList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureSecondList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureSecondList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureSecondList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureSecondList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureSecondList[i].AType == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureSecondList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureSecondList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                            else
                            {
                                cmd = new SqlCommand("USP_UPDATE_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureSecondList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureSecondList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureSecondList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureSecondList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureSecondList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureSecondList[i].AType == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureSecondList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureSecondList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureSecondList[i].AnnexureID);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                        }

                    }

                    if (_MBDDeclModel.AnnexureRemoveList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureRemoveList.Count; i++)
                        {
                            cmd = new SqlCommand("USP_REMOVE_MBD_ANNEXURE", con, trans);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureRemoveList[i].AnnexureID);
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    #endregion

                    trans.Commit();
                    bool mailstatus = sendmailMailNotification(_MBDDeclModel.mbd_ID, _MBDDeclModel.mailType, _MBDDeclModel.approvalStatus.ToString());
                    _resultobj.statusCode = "200";
                    _resultobj.responseMessage = "success";
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    _resultobj.statusCode = "502";
                    _resultobj.responseMessage = "failure";
                    _resultobj.failureMessage = "Error occured:" + ex.Message.ToString();
                }
            }
            return _resultobj;
        }

        public MBDResponseModels InsertCEOGOMSApproval(MBDApprovalModel _MBDDeclModel)
        {
            MBDResponseModels _resultobj = new MBDResponseModels();
            using (SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                con.Close();
                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                SqlCommand cmd = new SqlCommand();
                try
                {
                    cmd = new SqlCommand("USP_INSERT_CEOGOMS_MBD_ESTIMATE_APPROVAL", con, trans);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ApprovedBy", _MBDDeclModel.approvalDomainID);
                    cmd.Parameters.AddWithValue("@ApprovedBy_Name", _MBDDeclModel.approvalName);
                    cmd.Parameters.AddWithValue("@Approved_Status", _MBDDeclModel.approvalStatus);
                    cmd.Parameters.AddWithValue("@Approved_Comment", _MBDDeclModel.approvalComment);
                    cmd.Parameters.AddWithValue("@Approved_ActionTaken", _MBDDeclModel.ApprovalActionTaken);
                    cmd.Parameters.AddWithValue("@MBDSTATUS", _MBDDeclModel.MBDSTATUS);

                    //MBDEstimate Start
                    cmd.Parameters.AddWithValue("@CustomerContractvalidDate", _MBDDeclModel.CustomerContractvalidDate);
                    cmd.Parameters.AddWithValue("@Amountoutstanding", _MBDDeclModel.Amountoutstanding);
                    cmd.Parameters.AddWithValue("@DateofIncident", _MBDDeclModel.DateofIncident);
                    cmd.Parameters.AddWithValue("@WarrantyType", _MBDDeclModel.WarrantyType);
                    cmd.Parameters.AddWithValue("@DateofRestoration", _MBDDeclModel.DateofRestoration);
                    cmd.Parameters.AddWithValue("@IsComponentReplaced", _MBDDeclModel.IsComponentReplaced);
                    cmd.Parameters.AddWithValue("@StructureMovement", _MBDDeclModel.StructureMovement);
                    cmd.Parameters.AddWithValue("@Timeofstructurereachingsite", _MBDDeclModel.Timeofstructurereachingsite);
                    cmd.Parameters.AddWithValue("@Reasonofreplacement", _MBDDeclModel.Reasonofreplacement);
                    cmd.Parameters.AddWithValue("@IscomponentAvailable", _MBDDeclModel.IscomponentAvailable);
                    cmd.Parameters.AddWithValue("@NoofdaysreachingComponent", _MBDDeclModel.NoofdaysreachingComponent);
                    cmd.Parameters.AddWithValue("@DatecomponentReach", _MBDDeclModel.DatecomponentReach);
                    cmd.Parameters.AddWithValue("@issueofROWapproachRoad", _MBDDeclModel.issueofROWapproachRoad);
                    cmd.Parameters.AddWithValue("@recoverablefromInsurance", _MBDDeclModel.recoverablefromInsurance);
                    cmd.Parameters.AddWithValue("@InsuranceType", _MBDDeclModel.insuranceType);
                    //MBDEstimate End
                    
                    cmd.Parameters.AddWithValue("@CostofComponent", _MBDDeclModel.CostofComponent);
                    cmd.Parameters.AddWithValue("@CostofcraneCraneless", _MBDDeclModel.CostofcraneCraneless);
                    cmd.Parameters.AddWithValue("@Costoflabour","0");
                    cmd.Parameters.AddWithValue("@AnyotherCost", _MBDDeclModel.AnyotherCost);
                    cmd.Parameters.AddWithValue("@TotalCost", _MBDDeclModel.TotalCost);
                    cmd.Parameters.AddWithValue("@MBDESTIMETSTATUS", _MBDDeclModel.MBDESTIMETSTATUS);

                    cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();

                    if (_MBDDeclModel.MaterialList.Count > 0)
                    {
                        cmd = new SqlCommand("USP_Remove_MBD_MATERIAL_DATAByMBDID", con, trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();

                        for (int i = 0; i < _MBDDeclModel.MaterialList.Count; i++)
                        {
                            cmd = new SqlCommand("INSERT_MBD_MATERIAL_DATA", con, trans);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@MaterialCode", _MBDDeclModel.MaterialList[i].MaterialCode);
                            cmd.Parameters.AddWithValue("@MaterialDesc", _MBDDeclModel.MaterialList[i].MaterialDesc);
                            cmd.Parameters.AddWithValue("@UOM", _MBDDeclModel.MaterialList[i].UOM);
                            cmd.Parameters.AddWithValue("@MNewRepaired", _MBDDeclModel.MaterialList[i].MNewRepaired);
                            cmd.Parameters.AddWithValue("@MQty", _MBDDeclModel.MaterialList[i].MQty);
                            cmd.Parameters.AddWithValue("@MCost", _MBDDeclModel.MaterialList[i].MCost);
                            cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                        }
                    }

                    #region Annexure

                    if (_MBDDeclModel.AnnexureFirstList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureFirstList.Count; i++)
                        {
                            if (_MBDDeclModel.AnnexureFirstList[i].AnnexureID == 0)
                            {
                                cmd = new SqlCommand("USP_INSERT_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureFirstList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureFirstList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureFirstList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureFirstList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureFirstList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureFirstList[i].AType == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureFirstList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureFirstList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                            else
                            {
                                cmd = new SqlCommand("USP_UPDATE_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureFirstList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureFirstList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureFirstList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureFirstList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureFirstList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureFirstList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureFirstList[i].AType == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureFirstList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureFirstList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureFirstList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureFirstList[i].AnnexureID);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    if (_MBDDeclModel.AnnexureSecondList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureSecondList.Count; i++)
                        {
                            if (_MBDDeclModel.AnnexureSecondList[i].AnnexureID == 0)
                            {
                                cmd = new SqlCommand("USP_INSERT_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureSecondList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureSecondList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureSecondList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureSecondList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureSecondList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureSecondList[i].AType == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureSecondList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureSecondList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                            else
                            {
                                cmd = new SqlCommand("USP_UPDATE_MBD_ANNEXURE", con, trans);
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ItemDescription", _MBDDeclModel.AnnexureSecondList[i].ItemDescription == null ? "" : _MBDDeclModel.AnnexureSecondList[i].ItemDescription);
                                cmd.Parameters.AddWithValue("@AQty", _MBDDeclModel.AnnexureSecondList[i].AQty == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].AQty);
                                cmd.Parameters.AddWithValue("@ARate", _MBDDeclModel.AnnexureSecondList[i].ARate == null ? 0 : _MBDDeclModel.AnnexureSecondList[i].ARate);
                                cmd.Parameters.AddWithValue("@AFRemark", _MBDDeclModel.AnnexureSecondList[i].AFRemark == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AFRemark);
                                cmd.Parameters.AddWithValue("@AType", _MBDDeclModel.AnnexureSecondList[i].AType == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AType);
                                cmd.Parameters.AddWithValue("@AVendorCode", _MBDDeclModel.AnnexureSecondList[i].AVendorCode == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorCode);
                                cmd.Parameters.AddWithValue("@AVendorName", _MBDDeclModel.AnnexureSecondList[i].AVendorName == null ? "" : _MBDDeclModel.AnnexureSecondList[i].AVendorName);
                                cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureSecondList[i].AnnexureID);
                                cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                                cmd.CommandTimeout = 0;
                                cmd.ExecuteNonQuery();
                            }
                        }

                    }

                    if (_MBDDeclModel.AnnexureRemoveList.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.AnnexureRemoveList.Count; i++)
                        {
                            cmd = new SqlCommand("USP_REMOVE_MBD_ANNEXURE", con, trans);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@AnnexureID", _MBDDeclModel.AnnexureRemoveList[i].AnnexureID);
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    #endregion

                    trans.Commit();
                    bool mailstatus = sendmailMailNotification(_MBDDeclModel.mbd_ID, _MBDDeclModel.mailType, _MBDDeclModel.approvalStatus.ToString());
                    _resultobj.statusCode = "200";
                    _resultobj.responseMessage = "success";
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    _resultobj.statusCode = "502";
                    _resultobj.responseMessage = "failure";
                    _resultobj.failureMessage = "Error occured:" + ex.Message.ToString();
                }
            }
            return _resultobj;
        }

        public MBDResponseModels InsertUserData(MBDUSERModels _MBDUSERModels)
        {
            MBDResponseModels _resultobj = new MBDResponseModels();
            using (SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                con.Close();
                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                SqlCommand cmd = new SqlCommand();
                try
                {
                    cmd = new SqlCommand("USP_INSERT_MBD_USER_DATA", con, trans);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@mbduserID", _MBDUSERModels.mbduserID==null?"0" : _MBDUSERModels.mbduserID);
                    cmd.Parameters.AddWithValue("@mbduserDomainId", _MBDUSERModels.mbduserDomainId);
                    cmd.Parameters.AddWithValue("@mbduserfullName", _MBDUSERModels.mbduserfullName);
                    cmd.Parameters.AddWithValue("@mbduserEmailID", _MBDUSERModels.mbduserEmailID);
                    cmd.Parameters.AddWithValue("@mbduserRoleName", _MBDUSERModels.mbduserRoleName);
                    cmd.Parameters.AddWithValue("@mbduserStateName", _MBDUSERModels.mbduserStateName==null?"": _MBDUSERModels.mbduserStateName);
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();
                    trans.Commit();
                    _resultobj.statusCode = "200";
                    _resultobj.responseMessage = "success";
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    _resultobj.statusCode = "502";
                    _resultobj.responseMessage = "failure";
                    _resultobj.failureMessage = "Error occured:" + ex.Message.ToString();
                }
            }
            return _resultobj;
        }

        public MBDUSERModels EDITMBDUSER(string mbdUserID)
        {
            MBDUSERModels userobj = new MBDUSERModels();
            using (SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                conn.Close(); conn.Open();
                SqlCommand cmd = new SqlCommand("UST_GET_USER_DATA_BYUSERID", conn);
                {
                    DataSet ds = new DataSet();
                    ds.Clear();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MBDUSER_ID", mbdUserID);
                    SqlDataReader dr;
                    dr = cmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            userobj.mbduserID = dr["MBDUSER_ID"].ToString();
                            userobj.mbduserDomainId = dr["USER_DOMAIN_ID"].ToString();
                            userobj.mbduserEmailID = dr["USER_EMAIL_ID"].ToString();
                            userobj.mbduserfullName = dr["USER_FULL_NAME"].ToString();
                            userobj.mbduserRoleName = dr["MBDRole_ID"].ToString();
                            userobj.mbduserStateName = dr["STATE_CODE"].ToString();
                        }
                    }

                }
            }
            return userobj;
        }

        public MBDResponseModels InsertMBDCraneOffer(MBDDeclarationModels _MBDDeclModel)
        {
            MBDResponseModels _resultobj = new MBDResponseModels();
            using (SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                con.Close();
                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                SqlCommand cmd = new SqlCommand();
                try
                {
                    if (_MBDDeclModel.MBDCraneOffer.Count > 0)
                    {
                        cmd = new SqlCommand("USP_RemoveCraneOfferByMBDID", con, trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();

                        for (int i = 0; i < _MBDDeclModel.MBDCraneOffer.Count; i++)
                        {
                            cmd = new SqlCommand("USP_INSERTCRANEOFFERDETAILS", con, trans);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@Equipment", _MBDDeclModel.MBDCraneOffer[i].Equipment);
                            cmd.Parameters.AddWithValue("@VendorName", _MBDDeclModel.MBDCraneOffer[i].VendorName);
                            cmd.Parameters.AddWithValue("@craneofferCapacity", _MBDDeclModel.MBDCraneOffer[i].craneofferCapacity);
                            cmd.Parameters.AddWithValue("@CraneSpecifications", _MBDDeclModel.MBDCraneOffer[i].CraneSpecifications);
                            cmd.Parameters.AddWithValue("@MobilizationScope", _MBDDeclModel.MBDCraneOffer[i].MobilizationScope);
                            cmd.Parameters.AddWithValue("@MobilizationRate", _MBDDeclModel.MBDCraneOffer[i].MobilizationRate);
                            cmd.Parameters.AddWithValue("@OfferType", _MBDDeclModel.MBDCraneOffer[i].OfferType);
                            cmd.Parameters.AddWithValue("@noofdaysavailable", _MBDDeclModel.MBDCraneOffer[i].noofdaysavailable);
                            cmd.Parameters.AddWithValue("@craneavailabledate", _MBDDeclModel.MBDCraneOffer[i].craneavailabledate);
                            cmd.Parameters.AddWithValue("@PaymentTerms", _MBDDeclModel.MBDCraneOffer[i].PaymentTerms);
                            cmd.Parameters.AddWithValue("@contactperson", _MBDDeclModel.MBDCraneOffer[i].contactperson);
                            cmd.Parameters.AddWithValue("@CraneofferRemark", _MBDDeclModel.MBDCraneOffer[i].CraneofferRemark);
                            cmd.Parameters.AddWithValue("@Created_By", _MBDDeclModel.createdBy);
                            cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                        }

                        cmd = new SqlCommand("USP_UpdateMBDStatus", con, trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                        cmd.Parameters.AddWithValue("@MBDSTATUS", _MBDDeclModel.MBDSTATUS);
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();
                    }
                   
                    trans.Commit();
                    bool mailstatus = sendmailMailNotification(_MBDDeclModel.mbd_ID, _MBDDeclModel.mailType, "");
                    _resultobj.statusCode = "200";
                    _resultobj.responseMessage = "success";
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    _resultobj.statusCode = "502";
                    _resultobj.responseMessage = "failure";
                    _resultobj.failureMessage = "Error occured:" + ex.Message.ToString();
                }
            }
            return _resultobj;
        }

        public string GetUserrole(string domainID)
        {
            string userRoleName = string.Empty;
            using (SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                conn.Close(); conn.Open();
                SqlCommand cmd = new SqlCommand("USP_GETUSERROLE", conn);
                {
                    DataSet ds = new DataSet();
                    ds.Clear();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@USER_DOMAIN_ID", domainID);
                    SqlDataReader dr;
                    dr = cmd.ExecuteReader();
                    if(dr.HasRows)
                    {
                        while(dr.Read())
                        {
                            userRoleName = dr["MBD_Role_Name"].ToString();
                        }
                    }
                   
                }
            }
            return userRoleName;
        }

        public MBDResponseModels InsertSSCMMBDCraneOffer(MBDDeclarationModels _MBDDeclModel)
        {
            MBDResponseModels _resultobj = new MBDResponseModels();
            using (SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["MBDConn"].ToString()))
            {
                con.Close();
                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                SqlCommand cmd = new SqlCommand();
                try
                {
                    if (_MBDDeclModel.MBDCraneOffer.Count > 0)
                    {
                        for (int i = 0; i < _MBDDeclModel.MBDCraneOffer.Count; i++)
                        {
                            cmd = new SqlCommand("USP_UPDATECRANEPONUMBER", con, trans);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@PONO", _MBDDeclModel.MBDCraneOffer[i].PONO);
                            cmd.Parameters.AddWithValue("@CommentsSSCM", _MBDDeclModel.MBDCraneOffer[i].CommentsSSCM);
                            cmd.Parameters.AddWithValue("@CraneOffer_ID", _MBDDeclModel.MBDCraneOffer[i].CraneOffer_ID);
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                        }

                        cmd = new SqlCommand("USP_UpdateMBDStatus", con, trans);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MBD_ID", _MBDDeclModel.mbd_ID);
                        cmd.Parameters.AddWithValue("@MBDSTATUS", _MBDDeclModel.MBDSTATUS);
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();
                    }

                    trans.Commit();
                    bool mailstatus = sendmailMailNotification(_MBDDeclModel.mbd_ID, _MBDDeclModel.mailType, "");
                    _resultobj.statusCode = "200";
                    _resultobj.responseMessage = "success";
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    _resultobj.statusCode = "502";
                    _resultobj.responseMessage = "failure";
                    _resultobj.failureMessage = "Error occured:" + ex.Message.ToString();
                }
            }
            return _resultobj;
        }
    }
}