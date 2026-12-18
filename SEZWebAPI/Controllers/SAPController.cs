using NSAPConnector;
using SEZWebAPI.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Http;

namespace SEZWebAPI.Controllers
{
    public class SAPController : ApiController
    {
        #region Salary Reimbursement
        [ActionName("SalaryInfo")]
        public IHttpActionResult GetEmployeeRemMonthly(string EmpCode)
        {
            SalaryInfo objInfo = new SalaryInfo();
            try
            {
                objInfo.MontlyRemInfo = GetMonthlyReimbursement(EmpCode);
                objInfo.FamilyMember = getFamilyMemberDetails(EmpCode);
                DataTable dt = getEmployeePeriod(EmpCode);
                if (dt.Rows.Count > 0)
                {
                    objInfo.LTAFromDate = Convert.ToDateTime(dt.Rows[0]["LTAPeriodFrom"]);
                    objInfo.LTAToDate = Convert.ToDateTime(dt.Rows[0]["LTAPeriodTo"]);
                    objInfo.LTAApplyCount = Convert.ToInt32(dt.Rows[0]["ClaimLTACount"]);
                    objInfo.CurrentFYCount = Convert.ToInt32(dt.Rows[0]["CurrentFYCount"]);
                }
            }
            catch (Exception ex)
            {
                string body = "<!Doctype><html><head></head><body><span style='font-family:calibri(Body); font-size: 11pt;'>";
                body += ex.Message + " <br/>";
                body += ex.StackTrace;
                body += "</span></body></html>";
                MailConfig objMail = new MailConfig();
                objMail.SendMail("Exception Occured", body, ConfigurationManager.AppSettings["ErrorMailTo"].ToString(), ConfigurationManager.AppSettings["ErrorMailCC"].ToString(), null, null);
                return InternalServerError(ex);
            }
            return Ok(objInfo);
        }

        [ActionName("GetExpense")]
        public IHttpActionResult GetExpenseReimbusement(string EmpCode)
        {
            try
            {
                SapParameterCollection sapParaColl = new SapParameterCollection();
                sapParaColl.Add("I_NCHMC",  string.Empty, string.Empty, string.Empty);
                sapParaColl.Add("I_VNAMC",  string.Empty, string.Empty, string.Empty);
                sapParaColl.Add("I_ENAME",  string.Empty, string.Empty, string.Empty);
                sapParaColl.Add("I_DEPT",  string.Empty, string.Empty, string.Empty);
                sapParaColl.Add("I_EMAILID",  string.Empty, string.Empty, string.Empty);
                sapParaColl.Add("I_EMPNUM", string.IsNullOrEmpty(EmpCode) ? string.Empty : EmpCode, string.Empty, string.Empty);
                DataSet resultDataSet = SAPConnection.getBAPIOutputTable("YHRF_BPM_EMP_SEARCHHELP", sapParaColl);
                DataTable dt1 = resultDataSet.Tables[0];
                DataTable dt2 = resultDataSet.Tables[1];
                return (Ok(dt2));
            }
            catch (Exception ex)
            {
                NotFound();
            }
            return Ok();
        }
        #endregion

        #region Common Method
        public static DataTable getEmployeePeriod(string empcode)
        {
            List<SqlParameter> param = new List<SqlParameter>()
            {
                new SqlParameter() {ParameterName = "@EmpCode", SqlDbType =SqlDbType.NVarChar, Value= empcode }
            };

            DBConnection conn = new DBConnection();
            return conn.ExecuteReader("Usp_Get_SR_M_LTAPeriod", param);
        }
        public static List<FamilyInfo> getFamilyMemberDetails(string empcode)
        {
            List<FamilyInfo> FamilyDetails = new List<FamilyInfo>();
            DataSet resultDataSet;
            SapParameterCollection sapParaColl = new SapParameterCollection();
            sapParaColl.Add("PERNR", string.IsNullOrEmpty(empcode) ? string.Empty : empcode, string.Empty, string.Empty);

            resultDataSet = SAPConnection.getBAPIOutputTable("YHRF_BPM_DEPENDENTS_4_LTA", sapParaColl);

            DataTable dt = new DataTable();
            dt = resultDataSet.Tables["IT_DEPENDENTS_4_LTA"];

            // USE LINQ to go through the dataset to make it easily available for the Model to display on the View page
            FamilyDetails = (from c in dt.AsEnumerable()
                             select new FamilyInfo()
                             {
                                 MemberName = c.Field<string>("FAVOR") + " " + c.Field<string>("FANAM"),
                                 Relation = c.Field<string>("STEXT"),
                                 Gender = c.Field<string>("DDTEXT"),
                                 Age = ((int.Parse(DateTime.Now.ToString("yyyyMMdd")) - int.Parse(Convert.ToDateTime(c.Field<string>("FGBDT")).ToString("yyyyMMdd")))/10000),
                                 isSelected = true
                             }).ToList<FamilyInfo>();
            return FamilyDetails;
        }
        public static List<SRMontly> GetMonthlyReimbursement(string EmpCode)
        {
            List<SRMontly> monthlyReport = new List<SRMontly>();
            DataSet resultDataSet;
            SapParameterCollection sapParaColl = new SapParameterCollection();
            sapParaColl.Add("EMPLOYEE", string.IsNullOrEmpty(EmpCode) ? string.Empty : EmpCode, string.Empty, string.Empty);
            sapParaColl.Add("DATE", DateTime.Now.ToString("yyyyMMdd"), string.Empty, string.Empty);
            resultDataSet = SAPConnection.getBAPIOutputTable("YHRF_BPM_AVAI_REIM_4_EMP_DNET", sapParaColl);
            DataTable dt = new DataTable();
            dt = resultDataSet.Tables["IT_OUTPUT"];

            // USE LINQ to go through the dataset to make it easily available for the Model to display on the View page
            monthlyReport = (from c in dt.AsEnumerable()
                             select new SRMontly()
                             {
                                 EMPLOYEE = c.Field<int>("EMPLOYEE"),
                                 REIMBURSE_TYP = c.Field<string>("REIMBURSE_TYP"),
                                 REIM_MONTH = c.Field<int>("REIM_MONTH"),
                                 FY_YEAR = c.Field<int>("FY_YEAR"),
                                 ELIGIBLE = c.Field<string>("ELIGIBLE"),
                                 DEC_AMT = c.Field<string>("DEC_AMT"),
                                 CUMULATIVE_DECLARED = c.Field<string>("CUMULATIVE_DECLARED"),
                                 BILLS_AMOUNT_TILL_DATE = c.Field<string>("BILLS_AMOUNT_TILL_DATE"),
                                 BILLS_FOR_THIS_MONTH = c.Field<string>("BILLS_FOR_THIS_MONTH"),
                                 REIM_CLAIMED_TILL_DATE = c.Field<string>("REIM_CLAIMED_TILL_DATE"),
                                 REIM_CLAIMED_CURR_MONTH = c.Field<string>("REIM_CLAIMED_CURR_MONTH"),
                                 BAL_DEC_TILL_PRE = c.Field<string>("BAL_DEC_TILL_PRE"),
                                 EXCESS_BILLS_AMT_TILL_PRE = c.Field<string>("EXCESS_BILLS_AMT_TILL_PRE")
                             }).ToList<SRMontly>();
            return monthlyReport;
        }
        #endregion
        
    }
}
