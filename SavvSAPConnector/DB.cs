using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SavvSAPConnector
{
    public class DB
    {
        private readonly string ConnStr;
        public DB(string DbConn)
        {
            ConnStr = DbConn;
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

        public long ExecuteNonQuery(string SpName,List<SqlParameter> _param = null)
        {
            long recordsAffected = 0;
            try
            {
                using (SqlConnection sqlConn = new SqlConnection(ConnStr))
                {
                    sqlConn.Open();
                    using (var syncCommand = new SqlCommand(SpName, sqlConn))
                    {
                        syncCommand.CommandType = CommandType.StoredProcedure;
                        if (_param != null)
                            syncCommand.Parameters.AddRange(_param.ToArray());
                        recordsAffected = syncCommand.ExecuteNonQuery();
                    }
                }
            }catch(Exception ex)
            {
                Console.WriteLine("Error:" + ex.Message);
            }
            return recordsAffected;
        }
    }
}
