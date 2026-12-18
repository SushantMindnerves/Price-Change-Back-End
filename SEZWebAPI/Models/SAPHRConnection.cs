using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public static class SAPHRConnection
    {
        static string ConnStr = ConfigurationManager.ConnectionStrings["SAPHrConn"].ToString();

        public static DataTable ExecuteReader(string SP_Name, List<SqlParameter> _param = null)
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

        public static int PostOnStating(string JsonData, string TemplateId, string ReferanceId)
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
            }
            return res;
        }
    }
}