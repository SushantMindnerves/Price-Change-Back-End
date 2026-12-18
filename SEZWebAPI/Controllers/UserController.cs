using SEZWebAPI.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Http;

namespace SEZWebAPI.Controllers
{
    public class UserController : ApiController
    {
        DBConnection SezConn = null;
        ErrorLog _log = null;

        public UserController() 
        {
            SezConn = new DBConnection();
            _log = new Models.ErrorLog();
            _log.ProcessId = 0;
            _log.RequestId = 0;
        }

        [ActionName("Info")]
        public IHttpActionResult GetUserInfo(string Empcode = null, string Email = null, string Domain = null)
        {
            //List<EmployeeInfo> EmployeeDetails = new List<EmployeeInfo>();
            EmployeeInfo EmployeeDetails = new EmployeeInfo();
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@empCode", SqlDbType =SqlDbType.NVarChar, Value= Empcode },
                    new SqlParameter() {ParameterName = "@emailId", SqlDbType = SqlDbType.NVarChar, Value= Email },
                    new SqlParameter() {ParameterName = "@domainId", SqlDbType =SqlDbType.NVarChar, Value= Domain }
                };
                DataTable dt = SAPHRConnection.ExecuteReader("GetEmployeeBasic", param);

                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    EmployeeDetails.EMPLOYEENUMBER = Convert.ToInt64(dr["EmpCode"]);
                    EmployeeDetails.EMPNAME = dr["EmpName"].ToString();
                    EmployeeDetails.DOMAINID = dr["DomainId"].ToString();
                    EmployeeDetails.EMAILID = dr["EMAILID"].ToString();
                    EmployeeDetails.MOBILENO = dr["MobileNo"].ToString();
                    EmployeeDetails.GENDER = dr["Gender"].ToString();
                    EmployeeDetails.DATEOFBIRTH = string.IsNullOrEmpty(dr["DateOfBirth"].ToString()) ? (DateTime?)null : DateTime.Parse(dr["DateOfBirth"].ToString());
                   if(EmployeeDetails.DATEOFBIRTH != null)
                        EmployeeDetails.Age = ((int.Parse(DateTime.Now.ToString("yyyyMMdd")) - int.Parse(((DateTime)EmployeeDetails.DATEOFBIRTH).ToString("yyyyMMdd"))) / 10000);
                    EmployeeDetails.COMPANYCODE = Convert.ToInt64(dr["CompanyCode"]);
                    EmployeeDetails.COMPANYNAME = dr["CompanyName"].ToString();
                    EmployeeDetails.COSTCENTER = Convert.ToString(dr["CostCenterCode"]);
                    EmployeeDetails.DEPARTMENT = dr["DeptName"].ToString();
                    EmployeeDetails.EMPLOCATION = dr["EmpLocation"].ToString();
                    EmployeeDetails.COUNTRYNAME = dr["CountryName"].ToString();
                    EmployeeDetails.COUNTRYCODE = dr["CountryISO"].ToString();
                    EmployeeDetails.DESIGNATION = dr["Designation"].ToString();
                    EmployeeDetails.REPORTINGMANAGER = string.IsNullOrEmpty(dr["ReportingManager"].ToString()) ? (long?)null : long.Parse(dr["ReportingManager"].ToString());
                    EmployeeDetails.BasicSal = string.IsNullOrEmpty(dr["BasicSalary"].ToString()) ? (decimal?)null : decimal.Parse(dr["BasicSalary"].ToString());
                    EmployeeDetails.GRADE = dr["EmpGrade"].ToString();
                    EmployeeDetails.LocationType = dr["locationtype"].ToString();
                    //EmployeeDetails = (from c in dt.AsEnumerable()
                    //                   select new EmployeeInfo()
                    //                   {
                    //                       EMPLOYEENUMBER = c.Field<Int64>("EmpCode"),
                    //                       EMPNAME = c.Field<string>("EmpName"),
                    //                       DOMAINID = c.Field<string>("DomainId"),
                    //                       EMAILID = c.Field<string>("EMAILID"),
                    //                       MOBILENO = c.Field<string>("MobileNo"),
                    //                       GENDER = c.Field<string>("Gender"),
                    //                       DATEOFBIRTH = c.Field<DateTime?>("DateOfBirth"),
                    //                       Age = ((int.Parse(DateTime.Now.ToString("yyyyMMdd")) - int.Parse(c.Field<DateTime>("DateOfBirth").ToString("yyyyMMdd"))) / 10000),
                    //                       //COMPANYCODE = c.Field<Int64>("CompanyCode"),
                    //                       COMPANYCODE = c.Field<Int32>("CompanyCode"),
                    //                       COMPANYNAME = c.Field<string>("CompanyName"),
                    //                       //COSTCENTER = c.Field<Int64>("CostCenterCode"),
                    //                       COSTCENTER = c.Field<Int32>("CostCenterCode"),
                    //                       DEPARTMENT = c.Field<string>("DeptName"),
                    //                       EMPLOCATION = c.Field<string>("EmpLocation"),
                    //                       COUNTRYNAME = c.Field<string>("CountryName"),
                    //                       COUNTRYCODE = c.Field<string>("CountryISO"),
                    //                       DESIGNATION = c.Field<string>("Designation"),
                    //                       REPORTINGMANAGER = c.Field<Int64?>("ReportingManager"),
                    //                       BasicSal = c.Field<decimal>("BasicSalary"),
                    //                       LocationType = c.Field<string>("locationtype")
                    //                   }).ToList<EmployeeInfo>();
                }
            }
            catch (Exception ex)
            {
                EmployeeDetails = null;
                _log.FuntName = "GetUserInfo";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                _log.OccureBy = string.IsNullOrEmpty(Domain)?Empcode:Domain;
                SezConn.AddErrorLog(_log);
                return NotFound();
            }
            return Ok(EmployeeDetails);
        }

        [ActionName("ExpInfo")]
        public IHttpActionResult GetUserInfoForExpense(string Empcode = null, string Email = null, string Domain = null)
        {
            EmployeeInfo EmployeeDetails = new EmployeeInfo();
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@empCode", SqlDbType =SqlDbType.NVarChar, Value= Empcode },
                    new SqlParameter() {ParameterName = "@emailId", SqlDbType = SqlDbType.NVarChar, Value= Email },
                    new SqlParameter() {ParameterName = "@domainId", SqlDbType =SqlDbType.NVarChar, Value= Domain }
                };
                DataTable dt = SAPHRConnection.ExecuteReader("GetEmployeeForExpenseRem", param);

                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    EmployeeDetails.EMPLOYEENUMBER = Convert.ToInt64(dr["EmpCode"]);
                    EmployeeDetails.EMPNAME = dr["EmpName"].ToString();
                    EmployeeDetails.DOMAINID = dr["DomainId"].ToString();
                    EmployeeDetails.EMAILID = dr["EMAILID"].ToString();
                    EmployeeDetails.MOBILENO = dr["MobileNo"].ToString();
                    EmployeeDetails.GENDER = dr["Gender"].ToString();
                    EmployeeDetails.DATEOFBIRTH = string.IsNullOrEmpty(dr["DateOfBirth"].ToString()) ? (DateTime?)null : DateTime.Parse(dr["DateOfBirth"].ToString());
                    if (EmployeeDetails.DATEOFBIRTH != null)
                        EmployeeDetails.Age = ((int.Parse(DateTime.Now.ToString("yyyyMMdd")) - int.Parse(((DateTime)EmployeeDetails.DATEOFBIRTH).ToString("yyyyMMdd"))) / 10000);
                    EmployeeDetails.COMPANYCODE = Convert.ToInt64(dr["CompanyCode"]);
                    EmployeeDetails.COMPANYNAME = dr["CompanyName"].ToString();
                    EmployeeDetails.COSTCENTER = Convert.ToString(dr["CostCenterCode"]);
                    EmployeeDetails.DEPARTMENT = dr["DeptName"].ToString();
                    EmployeeDetails.EMPLOCATION = dr["EmpLocation"].ToString();
                    EmployeeDetails.COUNTRYNAME = dr["CountryName"].ToString();
                    EmployeeDetails.COUNTRYCODE = dr["CountryISO"].ToString();
                    EmployeeDetails.DESIGNATION = dr["Designation"].ToString();
                    EmployeeDetails.REPORTINGMANAGER = string.IsNullOrEmpty(dr["ReportingManager"].ToString()) ? (long?)null : long.Parse(dr["ReportingManager"].ToString());
                    EmployeeDetails.BasicSal = string.IsNullOrEmpty(dr["BasicSalary"].ToString()) ? (decimal?)null : decimal.Parse(dr["BasicSalary"].ToString());
                    EmployeeDetails.LocationType = dr["locationtype"].ToString();
                    EmployeeDetails.GRADE = dr["EmpGrade"].ToString();
                }
            }
            catch (Exception ex)
            {
                EmployeeDetails = null;
                _log.FuntName = "GetUserInfo";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                _log.OccureBy = string.IsNullOrEmpty(Domain) ? Empcode : Domain;
                SezConn.AddErrorLog(_log);
                return NotFound();
            }
            return Ok(EmployeeDetails);
        }

        [ActionName("Menu")]
        public IHttpActionResult GetMenuList(string Domain, bool IsInternet=false)
        {
            List<MenuItem> rootMenu = new List<MenuItem>();
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@DomainId", SqlDbType = SqlDbType.NVarChar, Value= Domain }
                    //new SqlParameter() {ParameterName = "@IsInternet", SqlDbType = SqlDbType.Bit, Value= IsInternet }
                };
                DBConnection conn = new DBConnection();
                DataTable dt = conn.ExecuteReader("Usp_Get_RoleMenuItem", param);
                Dictionary<int, MenuItem> dict = dt.Rows.Cast<DataRow>()
                                      .Select(r => new MenuItem
                                      {
                                          MenuId = r.Field<int>("MenuId"),
                                          ParentMenuId = r.Field<int>("ParentMenuId"),
                                          DisplayName = r.Field<string>("MenuText"),
                                          Url = r.Field<string>("Area") + '/' + r.Field<string>("Controller") + '/' + r.Field<string>("Action"),
                                          IconClass = r.Field<string>("IconClass")
                                      }).ToDictionary(m => m.MenuId);
                foreach (var kvp in dict)
                {
                    List<MenuItem> menu = rootMenu;
                    MenuItem item = kvp.Value;
                    if (item.ParentMenuId > 0)
                    {
                        menu = dict[item.ParentMenuId].SubMenu;
                    }
                    menu.Add(item);
                }
            }
            catch (Exception ex)
            {
                _log.FuntName = "GetMenuList";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                _log.OccureBy =  Domain;
                SezConn.AddErrorLog(_log);
                return NotFound();
            }
            return Ok(rootMenu);
        }

        [ActionName("Task")]
        public IHttpActionResult GetTask(string DomainId, bool IsInternet = false)
        {
            List<Task> objTask = new List<Task>();
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@DomainId", SqlDbType =SqlDbType.NVarChar, Value= DomainId }
                    //,new SqlParameter() {ParameterName = "@IsInternet", SqlDbType = SqlDbType.Bit, Value= IsInternet }
                };
                DBConnection conn = new DBConnection();
                DataTable dt = conn.ExecuteReader("Usp_Get_MyTasks", param);
                objTask = (from c in dt.AsEnumerable()
                           select new Task()
                           {
                               RequestId = c.Field<long>("RequestId"),
                               Application = c.Field<string>("ProcessName"),
                               Status = c.Field<string>("TaskStatus"),
                               CreatedBy = c.Field<string>("InitiatorName"),
                               Performer = c.Field<string>("PerformerName"),
                               RequestDate = c.Field<DateTime>("RequestDate")
                           }).ToList<Task>();
            }
            catch (Exception ex)
            {
                _log.FuntName = "GetTask";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                _log.OccureBy = DomainId;
                SezConn.AddErrorLog(_log);
                return NotFound();
            }
            return Ok(objTask);
        }

        [ActionName("Instance")]
        public IHttpActionResult GetInstance(string DomainId, bool IsInternet = false)
        {
            List<Task> objTask = new List<Task>();
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@DomainId", SqlDbType =SqlDbType.NVarChar, Value= DomainId }
                    //,new SqlParameter() {ParameterName = "@IsInternet", SqlDbType = SqlDbType.Bit, Value= IsInternet }
                };
                DBConnection conn = new DBConnection();
                DataTable dt = conn.ExecuteReader("Usp_Get_MyInstaces", param);
                objTask = (from c in dt.AsEnumerable()
                           select new Task()
                           {
                               RequestId = c.Field<long>("RequestId"),
                               Application = c.Field<string>("ProcessName"),
                               Status = c.Field<string>("InstanceStatus"),
                               CreatedBy = c.Field<string>("InitiatorName"),
                               Performer = c.Field<string>("PerformerName"),
                               RequestDate = c.Field<DateTime>("RequestDate")
                           }).ToList<Task>();
            }
            catch (Exception ex)
            {
                _log.FuntName = "GetInstance";
                _log.Message = ex.Message;
                _log.StackTrace = (ex.StackTrace.Length > 250 ? ex.StackTrace.Substring(0, 250) : ex.StackTrace);
                _log.OccureBy = DomainId;
                SezConn.AddErrorLog(_log);
                return NotFound();
            }
            return Ok(objTask);
        }


        [ActionName("GetEmployeeReportingLine")]
        public IHttpActionResult GetEmployeeReportingLine(string EmpCode)
        {
            List<ClsEmployeeReportingLine> EmpReportingLine = new List<ClsEmployeeReportingLine>();
            try
            {
                List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@EmpCode", SqlDbType =SqlDbType.NVarChar, Value= EmpCode},
                };
                DataTable dt = SAPHRConnection.ExecuteReader("[dbo].[ExpRemGetEmployeeReportingLine]", param);

                if (dt != null && dt.Rows.Count > 0)
                {
                    EmpReportingLine = (from DataRow drr in dt.Rows
                                 select new ClsEmployeeReportingLine()
                                 {
                                     Id = Convert.ToInt64(drr["Id"]),
                                     EmpCode = Convert.ToInt64(drr["EmpCode"]),
                                     Level = (drr["Level"] == null) ? 0: Convert.ToInt32(drr["Level"]),
                                     Grade =  Convert.ToString(drr["Trfar"]),
                                     EmployeeNumber = (drr["Employeenumber"] == null) ? 0 : Convert.ToInt64(drr["Employeenumber"]),
                                     Firstname = Convert.ToString(drr["Firstname"]), 
                                     LastName = Convert.ToString(drr["Lastname"]), 
                                     Position = (drr["Position"] == null) ? 0 : Convert.ToInt32(drr["Position"]),
                                     NameOfPosition =  Convert.ToString(drr["Nameofposition"]),
                                     Orgunit =  Convert.ToString(drr["Orgunit"]),
                                     NameOfOrgUnit =  Convert.ToString(drr["Nameoforgunit"]),
                                     CompanyCode = (drr["Companycode"] == null) ? 0 : Convert.ToInt32(drr["Companycode"]),
                                     NameOfCompanyCode =  Convert.ToString(drr["Nameofcompanycode"]), 
                                     Location =  Convert.ToString(drr["Location"]),
                                     NameOfLocation = Convert.ToString(drr["Nameoflocation"]),
                                     CostCenter =  (drr["Costcenter"] == null) ? 0 : Convert.ToInt32(drr["Costcenter"]),
                                     NameOfCostcenter =  Convert.ToString(drr["Nameofcostcenter"]),
                                     Contact = Convert.ToString(drr["Contact"]),
                                     EmailId =  Convert.ToString(drr["Emailid"]),
                                     Dar01 = Convert.ToString(drr["Dar01"]),
                                     ReportingUsrid =  Convert.ToString(drr["Usrid"]),
                                     Td =  Convert.ToString(drr["Td"]),
                                     IsSuccess = "success",
                                     sMessage = "success"
                                 }).ToList();
                }
                else
                {
                    EmpReportingLine.Add(new ClsEmployeeReportingLine { IsSuccess = "fail", sMessage = "Employee Reporting details not found!" });
                }
            }
            catch (Exception exp)
            {
                _log.FuntName = "GetEmployeeReportingLine";
                _log.Message = exp.Message;
                _log.StackTrace = (exp.StackTrace.Length > 250 ? exp.StackTrace.Substring(0, 250) : exp.StackTrace);
                _log.OccureBy = EmpCode;
                SezConn.AddErrorLog(_log);
                EmpReportingLine.Add(new ClsEmployeeReportingLine { IsSuccess = "fail", sMessage = "Exception :- " + Convert.ToString(exp.Message) });
            }

            return Ok(EmpReportingLine);
        }
    }
}
