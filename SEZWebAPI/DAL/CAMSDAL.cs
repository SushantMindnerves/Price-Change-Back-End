using SEZWebAPI.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace SEZWebAPI.DAL
{
    public class CAMSDAL
    {
        public AttendanceModel GetAttendance(string mobileNo)
        {
            AttendanceModel attendanceList = new AttendanceModel();
            using (SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["CAMSConn"].ToString()))
            {
                conn.Close(); conn.Open();
                SqlCommand cmd = new SqlCommand("USP_GETATTENDANCEBYMOBILENO", conn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@mobileNo", mobileNo);
                    SqlDataReader dr;
                    dr = cmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            attendanceList.EmpCode = dr["EmpCode"].ToString();
                            attendanceList.EmpName = dr["EmpName"].ToString();
                            attendanceList.EmpMobNo = dr["EmpMobNo"].ToString();
                            attendanceList.MgrCode = dr["MgrCode"].ToString();
                            attendanceList.MgrName = dr["MgrName"].ToString();
                            attendanceList.MgrMobNo = dr["MgrMobNo"].ToString();
                            attendanceList.Date = dr["Date"].ToString();
                            attendanceList.InTime = dr["InTime"].ToString();
                            attendanceList.OutTime = dr["OutTime"].ToString();
                            attendanceList.MgrAction = dr["MgrAction"].ToString();
                        }
                    }
                }
                return attendanceList;
            }
        }

        public string InsertAttendanceApproval(AttendanceModel _attendanceModel)
        {
            string strmessage = string.Empty;
            try
            {
                using (SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.AppSettings["CAMSConn"].ToString()))
                {
                    conn.Close();
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("USP_InsertAttendanceApproval", conn);
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@EmpCode", _attendanceModel.EmpCode);
                        cmd.Parameters.AddWithValue("@Date", _attendanceModel.Date);
                        cmd.Parameters.AddWithValue("@MgrAction", _attendanceModel.MgrAction);
                        cmd.ExecuteNonQuery();
                        strmessage = "success";
                    }
                }
            }
            catch (Exception ex)
            {
                strmessage = "failure:"+ex.Message.ToString();
            }
            finally
            {

            }
            return strmessage;
        }
    }
}