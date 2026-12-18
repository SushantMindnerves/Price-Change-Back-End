using SavvSAPConnector;
using SEZWebAPI.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data;
using SEZWebAPI.DAL;
using System.Data.SqlClient;

namespace SEZWebAPI.Controllers
{
    public class GLAccountController : ApiController
    {
        string connection = System.Configuration.ConfigurationManager.ConnectionStrings["SAPHrConn"].ConnectionString;
        GLAccountDAL objGLACC = null;
        public GLAccountController()
        {
            objGLACC = new GLAccountDAL();
        }
        [ActionName("GLAccountList")]
        public IHttpActionResult GetGLAccount([FromUri]GLAccountModel _glacc)
        {
            string GLAccountNo = string.Empty;
            string GLAccountDesc = string.Empty;
            string ChartsOfAcc = string.Empty;
            string ComapnyCode = string.Empty;
            
            if (_glacc.CompanyCode != null)
            {
                ComapnyCode = _glacc.CompanyCode.ToString();
            }
            else
            {
                ComapnyCode = "*";
            }

            if (_glacc.GLAccount != null)
            {
                 GLAccountNo = _glacc.GLAccount.ToString();
            }
            else
            {
                GLAccountNo ="";
            }

            if (_glacc.GLAccountDesc != null)
            {
                GLAccountDesc = _glacc.GLAccountDesc.ToString();
            }
            else
            {
                GLAccountDesc = "";
            }
            if (_glacc.ChartsOfAccount != null)
            {
                ChartsOfAcc = _glacc.ChartsOfAccount.ToString();
            }
            else
            {
                ChartsOfAcc = "";
            }
            List<GLAccountModel> lstGLAccount = new List<GLAccountModel>();
            GLAccount Objcomm_GL = new GLAccount(connection, ConfigurationManager.AppSettings["SAPServer"].ToString(), ComapnyCode, GLAccountNo, GLAccountDesc, ChartsOfAcc);
            DataTable dt = Objcomm_GL.GetGLAccount();
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    GLAccountModel objGLAccount = new GLAccountModel();
                    objGLAccount.GLAccount = dr["SAKNR"].ToString();
                    objGLAccount.GLAccountDesc = dr["TXT50"].ToString();
                    objGLAccount.CompanyCode = dr["BUKRS"].ToString();
                    objGLAccount.Status = dr["STATUS"].ToString();
                    lstGLAccount.Add(objGLAccount);
                }
            }
            return Ok(lstGLAccount);
        }

        [ActionName("GLAccountDetails")]
        public IHttpActionResult GetSelectedAccountDetails(string CompanyCode ,string GLAccount)
        {
            List<GLAccountDetailsModel> lstGLAccount = new List<GLAccountDetailsModel>();
            GLAccountDetails Objcomm_GLAccDetils = new GLAccountDetails(connection, ConfigurationManager.AppSettings["SAPServer"].ToString(), CompanyCode, GLAccount);
            DataSet ds_GLACCDetails = Objcomm_GLAccDetils.GetGLAccountDetails();
            DataTable dt0 = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            dt0 = ds_GLACCDetails.Tables[0];
            dt1 = ds_GLACCDetails.Tables[1];
            dt2 = ds_GLACCDetails.Tables[2];
            GLAccountDetailsModel objGLAccountdetails = new GLAccountDetailsModel();
            objGLAccountdetails.GLAccountNo = string.IsNullOrEmpty(dt1.Rows[0]["FIELD SAKNR"].ToString())? "Not Available" : dt1.Rows[0]["FIELD SAKNR"].ToString();
            objGLAccountdetails.ChartsOfAccount_GLDetails = string.IsNullOrEmpty(dt1.Rows[0]["FIELD KTOPL"].ToString())? "Not Available" : dt1.Rows[0]["FIELD KTOPL"].ToString();
            objGLAccountdetails.FieldStatusGroup =string.IsNullOrEmpty(dt2.Rows[0]["FIELD FSTAG"].ToString())? "Not Available" : dt2.Rows[0]["FIELD FSTAG"].ToString();
            objGLAccountdetails.ComapnyCode = string.IsNullOrEmpty(dt2.Rows[0]["FIELD BUKRS"].ToString())? "Not Available" :  dt2.Rows[0]["FIELD BUKRS"].ToString();
            objGLAccountdetails.AccountGroup_GLDetails =string.IsNullOrEmpty(dt0.Rows[0]["FIELD KTOKS"].ToString())? "Not Available" : dt0.Rows[0]["FIELD KTOKS"].ToString();

            objGLAccountdetails.ShortText = string.IsNullOrEmpty(dt1.Rows[0]["FIELD TXT20"].ToString())? "Not Available" : dt1.Rows[0]["FIELD TXT20"].ToString();
            objGLAccountdetails.LongText = string.IsNullOrEmpty(dt1.Rows[0]["FIELD TXT50"].ToString())? "Not Available" : dt1.Rows[0]["FIELD TXT50"].ToString();
            objGLAccountdetails.PlStatusAccType = string.IsNullOrEmpty(dt0.Rows[0]["FIELD GVTYP"].ToString())? "Not Available" : dt0.Rows[0]["FIELD GVTYP"].ToString();
            objGLAccountdetails.TaxCategory_GLDetails = string.IsNullOrEmpty(dt2.Rows[0]["FIELD MWSKZ"].ToString())? "Not Available" : dt2.Rows[0]["FIELD MWSKZ"].ToString();
            objGLAccountdetails.TradingPartner = string.IsNullOrEmpty(dt0.Rows[0]["FIELD VBUND"].ToString())? "Not Available" : dt0.Rows[0]["FIELD VBUND"].ToString();
            objGLAccountdetails.AccountType_GLDetails = string.IsNullOrEmpty(dt0.Rows[0]["FIELD XBILK"].ToString())? "Not Available" : dt0.Rows[0]["FIELD XBILK"].ToString();
            objGLAccountdetails.TolleranceGroup = string.IsNullOrEmpty(dt2.Rows[0]["FIELD TOGRU"].ToString())? "Not Available" : dt2.Rows[0]["FIELD TOGRU"].ToString();
            objGLAccountdetails.SortKey = string.IsNullOrEmpty(dt2.Rows[0]["FIELD ZUAWA"].ToString())? "Not Available" : dt2.Rows[0]["FIELD ZUAWA"].ToString();
            objGLAccountdetails.AlternativeAccountNo = string.IsNullOrEmpty(dt2.Rows[0]["FIELD ALTKT"].ToString())? "Not Available" : dt2.Rows[0]["FIELD ALTKT"].ToString();
            objGLAccountdetails.HouseBank = string.IsNullOrEmpty(dt2.Rows[0]["FIELD HBKID"].ToString())? "Not Available" : dt2.Rows[0]["FIELD HBKID"].ToString();
            objGLAccountdetails.AccountId = string.IsNullOrEmpty(dt2.Rows[0]["FIELD HKTID"].ToString())? "Not Available" : dt2.Rows[0]["FIELD HKTID"].ToString();
            objGLAccountdetails.AuthorisationGroup = string.IsNullOrEmpty(dt2.Rows[0]["FIELD BEGRU"].ToString())? "Not Available" : dt2.Rows[0]["FIELD BEGRU"].ToString();
            objGLAccountdetails.PlanningLevel = string.IsNullOrEmpty(dt2.Rows[0]["FIELD FDLEV"].ToString())? "Not Available" : dt2.Rows[0]["FIELD FDLEV"].ToString();
            objGLAccountdetails.PostAutomaticallyOnly = string.IsNullOrEmpty(dt2.Rows[0]["FIELD XINTB"].ToString())? "Not Available" : dt2.Rows[0]["FIELD XINTB"].ToString();
            objGLAccountdetails.ReconcilationAccReadyforIP = string.IsNullOrEmpty(dt2.Rows[0]["FIELD XMITK"].ToString())? "Not Available" : dt2.Rows[0]["FIELD XMITK"].ToString();
            objGLAccountdetails.SupplementAutoPosting = string.IsNullOrEmpty(dt2.Rows[0]["FIELD XNKON"].ToString())? "Not Available" : dt2.Rows[0]["FIELD XNKON"].ToString();
            objGLAccountdetails.PostWOTaxAllowed = string.IsNullOrEmpty(dt2.Rows[0]["FIELD XMWNO"].ToString())? "Not Available" : dt2.Rows[0]["FIELD XMWNO"].ToString();
            objGLAccountdetails.AccManagedinExtSystem = string.IsNullOrEmpty(dt2.Rows[0]["FIELD WMETH"].ToString())? "Not Available" : dt2.Rows[0]["FIELD WMETH"].ToString();
            objGLAccountdetails.OpenItemMgnt = string.IsNullOrEmpty(dt2.Rows[0]["FIELD XOPVW"].ToString())? "Not Available" : dt2.Rows[0]["FIELD XOPVW"].ToString();
            objGLAccountdetails.LineItemDisplay = string.IsNullOrEmpty(dt2.Rows[0]["FIELD XKRES"].ToString())? "Not Available" : dt2.Rows[0]["FIELD XKRES"].ToString();
            objGLAccountdetails.ReleventToCashFlow = string.IsNullOrEmpty(dt2.Rows[0]["FIELD XGKON"].ToString())? "Not Available" : dt2.Rows[0]["FIELD XGKON"].ToString();
            objGLAccountdetails.ReconcilationAccforAccType = string.IsNullOrEmpty(dt2.Rows[0]["FIELD MITKZ"].ToString())? "Not Available" : dt2.Rows[0]["FIELD MITKZ"].ToString();
            objGLAccountdetails.Currency = string.IsNullOrEmpty(dt2.Rows[0]["FIELD WAERS"].ToString())? "Not Available" : dt2.Rows[0]["FIELD WAERS"].ToString();
            objGLAccountdetails.OnlyBalancesinLocalCrncy = string.IsNullOrEmpty(dt2.Rows[0]["FIELD XSALH"].ToString())? "Not Available" : dt2.Rows[0]["FIELD XSALH"].ToString();
            objGLAccountdetails.FunctionalArea = string.IsNullOrEmpty(dt1.Rows[0]["FIELD TXT50"].ToString())? "Not Available" : dt1.Rows[0]["FIELD TXT50"].ToString();
            objGLAccountdetails.GroupAccountNo = string.IsNullOrEmpty(dt0.Rows[0]["FIELD BILKT"].ToString())? "Not Available" : dt0.Rows[0]["FIELD BILKT"].ToString();
            
            lstGLAccount.Add(objGLAccountdetails);
            return Ok(lstGLAccount);
        }

        //get Financial Statement Version
        [ActionName("FinancialStatementVersion")]
        public IHttpActionResult GetFinancialStatementVersion([FromUri]FSVVersionModel _FSV)
        {
            List<FSVVersionModel> lstFSVVersion = new List<FSVVersionModel>();
            FSVVersion Objcomm_FSVersion = new FSVVersion(connection, ConfigurationManager.AppSettings["SAPServer"].ToString(), _FSV.FSVVersion, _FSV.FSVVersionName);
            DataTable dt_FSVVersion = Objcomm_FSVersion.GetFSVVersion();
            if (dt_FSVVersion.Rows.Count > 0)
            {
                foreach (DataRow dr in dt_FSVVersion.Rows)
                {
                    FSVVersionModel objFSVVersion = new FSVVersionModel();
                    objFSVVersion.FSVVersion = dr["VERSN"].ToString();
                    objFSVVersion.FSVVersionName = dr["VSTXT"].ToString();
                    lstFSVVersion.Add(objFSVVersion);
                }
            }
            return Ok(lstFSVVersion);
        }
        //get Financial Statement Version Node
        [ActionName("FinancialStatementVersionNode")]
        public IHttpActionResult GetFinancialStatementVersionNode([FromUri]FSVVersionNodeModel _FSVNode)
        {
            List<FSVVersionNodeModel> lstFSVVersionNode = new List<FSVVersionNodeModel>();
            FSVVersionNode Objcomm_FSVersion = new FSVVersionNode(connection, ConfigurationManager.AppSettings["SAPServer"].ToString(), _FSVNode.FSVVersionNode, _FSVNode.FSVVersion);
            DataTable dt_dt_FSVVersionNode = Objcomm_FSVersion.GetFSVVersionNode();
            if (dt_dt_FSVVersionNode.Rows.Count > 0)
            {
                foreach (DataRow dr in dt_dt_FSVVersionNode.Rows)
                {
                    FSVVersionNodeModel objFSVVersionNode = new FSVVersionNodeModel();
                    objFSVVersionNode.FSCCode = dr["ERGSL"].ToString();
                    objFSVVersionNode.FSVVersion = dr["TXT45"].ToString();
                    lstFSVVersionNode.Add(objFSVVersionNode);
                }
            }
          //  lstFSVVersionNode.Sort();
            return Ok(lstFSVVersionNode);
        }

        [ActionName("CreateGLAccountRequest")]
        public IHttpActionResult PostCreateGLAccountRequest(GLAccRequestModel _GLAccRequestModel)
        {
            
            return Ok(objGLACC.CreateGLAccountRequest(_GLAccRequestModel));
        }
        [ActionName("ApprovedGLAccountRequest")]
        public IHttpActionResult ApprovedGLAccount(GLAccRequestModel _GLAccRequestModel)
        {

            return Ok(objGLACC.ApprovedGLAccountRequest(_GLAccRequestModel));
        }
        [ActionName("GetGLAccountDetails")]
        public IHttpActionResult GetGLAccountDetailsDeatils(string RequestId)
        {
            GLAccRequestModel lstRequestData = new GLAccRequestModel();
            lstRequestData = objGLACC.GetGLAccountDetails(RequestId);
            return Ok(lstRequestData);
        }
        //get FunctionalArea
        [ActionName("FunctionalAreaDetails")]
        public IHttpActionResult GetFunctionalArea([FromUri]FunctionalAreaModel _FunArea)
        {
            List<FunctionalAreaModel> lstFunctionalArea = new List<FunctionalAreaModel>();
            FunctionalArea Objcomm_FSVersion = new FunctionalArea(connection, ConfigurationManager.AppSettings["SAPServer"].ToString(), _FunArea.FunctionalArea, _FunArea.FunctionalAreaDesc);
            DataTable dt_FSVVersion = Objcomm_FSVersion.GetFunctionalArea();
            if (dt_FSVVersion.Rows.Count > 0)
            {
                foreach (DataRow dr in dt_FSVVersion.Rows)
                {
                    FunctionalAreaModel objFunArea = new FunctionalAreaModel();
                    objFunArea.FunctionalArea = dr["FKBER"].ToString();
                    objFunArea.FunctionalAreaDesc = dr["FKBTX"].ToString();
                    lstFunctionalArea.Add(objFunArea);
                }
            }
            return Ok(lstFunctionalArea);
        }

        //get AccountGroup
        [ActionName("AccountGroup_Get")]
        public IHttpActionResult GetAccountGroup_Get(string AccountGroup)
        {
            List<FSVVersionModel> lstFSVVersion = new List<FSVVersionModel>();
            AccountGroup Objcomm_AccGroup = new AccountGroup(connection, ConfigurationManager.AppSettings["SAPServer"].ToString(), AccountGroup);
            DataTable dt_FSVVersion = Objcomm_AccGroup.GetAccountGroup();
            if (dt_FSVVersion.Rows.Count > 0)
            {
                foreach (DataRow dr in dt_FSVVersion.Rows)
                {
                    FSVVersionModel objFSVVersion = new FSVVersionModel();
                    objFSVVersion.FSVVersion = dr["VERSN"].ToString();
                    objFSVVersion.FSVVersionName = dr["VSTXT"].ToString();
                    lstFSVVersion.Add(objFSVVersion);
                }
            }
            return Ok();
        }

        //Charts of Acc-2000
        public List<GLAccountModel> GetGLAccount_ChartsOfAcc_2000([FromUri]GLAccountModel _GL)
        {
            List<GLAccountModel> lstChartOfAcc_2000 = new List<GLAccountModel>();
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@GLAccountNo", SqlDbType =SqlDbType.NVarChar, Value= _GL.GLAccount },
                    new SqlParameter() {ParameterName = "@GLAccountDesc", SqlDbType = SqlDbType.NVarChar, Value=_GL.GLAccountDesc }
                };

                DataTable dt_charts = SAPHRConnection.ExecuteReader("GetGL_ChartsOfAcc_2000", param);
                if (dt_charts.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt_charts.Rows)
                    {
                        GLAccountModel objGLAccount = new GLAccountModel();
                        objGLAccount.GLAccount = dr["SAKNR"].ToString();
                        objGLAccount.GLAccountDesc = dr["TXT50"].ToString();
                        objGLAccount.CompanyCode = dr["BUKRS"].ToString();
                        objGLAccount.Status = dr["STATUS"].ToString();
                        lstChartOfAcc_2000.Add(objGLAccount);
                    }

                }
                
            }
            catch (Exception ex)
            {
                lstChartOfAcc_2000 = null;
            }
            return lstChartOfAcc_2000;
        }
    }
}
