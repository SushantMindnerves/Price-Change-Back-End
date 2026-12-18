using SEZWebAPI.DAL;
using SEZWebAPI.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace SEZWebAPI.Controllers
{
    public class BankKeyController : ApiController
    {
        BankKeyDAL ObjBank = null;

        public BankKeyController()
        {
            ObjBank = new BankKeyDAL();

           // Post_Request_In_SAPHR_Manually("462865");
        }

        [ActionName("Bank")]
        public IHttpActionResult GetBankDetails(long RequestId)
        {
            return Ok(ObjBank.GetBankDetails(RequestId));
        }

        [ActionName("History")]
        public IHttpActionResult GetWorkflowHistory(long RequestId)
        {
            return Ok(ObjBank.GetWorkflowHistory(RequestId));
        }

        [ActionName("CreateBankKey")]
        public IHttpActionResult PostCreateBankKey(BankKeyModel _bankKey)
        {
            return Ok(ObjBank.CreateBankKey(_bankKey));
        }

        [ActionName("CheckAvailability")]
        public IHttpActionResult GetBankKeyDetails(string BankKey)
        {
            return Ok(ObjBank.CheckKeyAvailability(BankKey));
        }

        [ActionName("ApprovedBankKey")]
        public IHttpActionResult PostApprovedBankKey(BankKeyModel _bankKey)
        {
            return Ok(ObjBank.ApprovedBankKey(_bankKey));
        }

        [ActionName("RejectBankKey")]
        public IHttpActionResult PostReject(BankKeyModel _bankKey)
        {
            return Ok(ObjBank.RejectBankKey(_bankKey));
        }
        [ActionName("GetBankkeyVerificationApi")]
        public async Task<ClsResponse> GetBankkeyVerificationApi(string BankKey)
        {
            return await ObjBank.GetBankkeyVerificationApi(BankKey);
        }
        #region
        //Code By  MrRtn for Mannual posting if it's not if request fail save in SAPHR Database for posting
        [ActionName("Request_In_SAPHR_Manually")]
        public IHttpActionResult Post_Request_In_SAPHR_Manually(string RequestId)
        {
            ClsResponse sResponse = new ClsResponse();
            //ClsExpenseReimbursementWrapper lstRequestData = new ClsExpenseReimbursementWrapper();
            
            if (!string.IsNullOrEmpty(RequestId))
            {
                //ObjBank.PostJsonToStatging(Convert.ToInt64(RequestId));
                //int iRowsAffected = SAPHRConnection.PostOnStating(Json_lstRequestData, lstRequestData.processTemplateId, lstRequestData.processInstanceId);
                //if (iRowsAffected > 0)
                //{
                //    sResponse.IsSuccess = "success";
                //    sResponse.sMessage = "Reimbursement is manually posted successfuly..!";
                //}
                //else
                //{
                //    sResponse.IsSuccess = "Error";
                //}
            }

            return Ok(sResponse);
        }
        #endregion
    }
}
