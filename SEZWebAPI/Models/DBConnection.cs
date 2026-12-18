using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class DBConnection
    {
        private readonly string ConnStr;
        public DBConnection()
        {
            ConnStr = ConfigurationManager.ConnectionStrings["SEZConn"].ToString();
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(ConnStr);
        }

        public DataTable ExecuteReader(string SP_Name, List<SqlParameter> _param = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ConnStr))
            {
                SqlCommand cmd = new SqlCommand(SP_Name, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                if (_param != null)
                    cmd.Parameters.AddRange(_param.ToArray());
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

        public int ExecuteNonQuery(string SpName, List<SqlParameter> _param)
        {
            int res = 0;
            using (SqlConnection conn = new SqlConnection(ConnStr))
            {
                SqlCommand cmd = new SqlCommand(SpName, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                if (_param != null)
                    cmd.Parameters.AddRange(_param.ToArray());
                conn.Open();
                res = cmd.ExecuteNonQuery();
                conn.Close();
            }
            return res;
        }

        public long ExecuteScalar(SqlConnection conn, SqlTransaction sqlTrans, string SpName, List<SqlParameter> _param)
        {
            long res = 0;
            SqlCommand cmd = new SqlCommand(SpName, conn);
            if(sqlTrans != null)
                cmd.Transaction = sqlTrans;
            cmd.CommandType = CommandType.StoredProcedure;
            if (_param != null)
                cmd.Parameters.AddRange(_param.ToArray());
            res = Convert.ToInt64(cmd.ExecuteScalar());
            return res;
        }
        
        public DataSet ExecuteReaderds(string SP_Name, List<SqlParameter> _param = null)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(ConnStr))
            {
                SqlCommand cmd = new SqlCommand(SP_Name, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                if (_param != null)
                    cmd.Parameters.AddRange(_param.ToArray());
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
            }
            return ds;
        }

        public long AddErrorLog(ErrorLog _log)
        {
            long res = 0;
            using (SqlConnection conn = new SqlConnection(ConnStr))
            {
                SqlCommand cmd = new SqlCommand("Usp_InsUpd_ErrorLog", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ErrorId", _log.ErrorId);
                cmd.Parameters.AddWithValue("@ProcessId", _log.ProcessId);
                cmd.Parameters.AddWithValue("@RequestId", _log.RequestId);
                cmd.Parameters.AddWithValue("@FunctionName", _log.FuntName);
                cmd.Parameters.AddWithValue("@Subject", _log.Message);
                cmd.Parameters.AddWithValue("@StackTrace", _log.StackTrace);
                cmd.Parameters.AddWithValue("@OccuredBy", _log.OccureBy);
                cmd.Parameters.AddWithValue("@IsResolve", _log.IsResolve);
                conn.Open();
                res = Convert.ToInt64(cmd.ExecuteScalar());
                conn.Close();
            }
            return res;
        }

        public long ExecuteScalar(string SpName, List<SqlParameter> _param)
        {
            long res = 0;
            using (SqlConnection conn = new SqlConnection(ConnStr))
            {
                SqlCommand cmd = new SqlCommand(SpName, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                if (_param != null)
                    cmd.Parameters.AddRange(_param.ToArray());
                conn.Open();
                res = Convert.ToInt64(cmd.ExecuteScalar());
                conn.Close();
            }
            return res;
        }

        public ClsResponse PostOnStating(string JsonData, string TemplateId, string ReferanceId)
        {
            ClsResponse _Rsp = new ClsResponse();
            try
            {
                int res = 0;
                using (SqlConnection conn = new SqlConnection(ConnStr))
                {
                    SqlCommand cmd = new SqlCommand("Usp_Ins_SavStatingPostingJson", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@JsonDetails", JsonData);
                    cmd.Parameters.AddWithValue("@ProcessTemplateId", TemplateId);
                    cmd.Parameters.AddWithValue("@ProcessRefId", ReferanceId);
                    conn.Open();
                    res = cmd.ExecuteNonQuery();
                    conn.Close();
                    _Rsp.sMessage = "success";
                    _Rsp.IsSuccess = "true";
                }
            }
            catch (Exception exp)
            {
                _Rsp.sMessage = exp.Message;
                _Rsp.IsSuccess = "false";
            }
            return _Rsp;
        }
    }
}