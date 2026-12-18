using SavWFStagingPost.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace SavWFStagingPost
{
    class DB
    {
        
        private static SqlConnection conn = null;
        //private static string selectedDb = ConfigurationManager.AppSettings["DBServer"].ToString();
        private static string connStr = ConfigurationManager.ConnectionStrings["SEZConn"].ToString();

        internal static void OpenConnection()
        {
            if (!IsConnectionOpen())
                conn.Open();
        }

        internal static bool IsConnectionOpen()
        {
            return (conn != null && conn.State == ConnectionState.Open);
        }

        internal static void CloseConnection()
        {
            if (IsConnectionOpen())
                conn.Close();
        }

        internal static DataTable GetSavStagingData(long RequestId)
        {
            DataTable result = null;

            try
            {
                using (conn = new SqlConnection(connStr))
                {
                    OpenConnection();
                    var proc = "[dbo].[GetSavStagingData_SEZ]";
                    //var proc = "[dbo].[GetSavStagingData_Debug]";
                    using (var cmd = new SqlCommand(proc, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@RequestId", RequestId);
                        using (var dataAdapter = new SqlDataAdapter(cmd))
                        {
                            var resultSet = new DataSet();
                            dataAdapter.Fill(resultSet);
                            if (resultSet != null && resultSet.Tables.Count > 0)
                                result = resultSet.Tables[0];
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //TODO
            }
            finally
            {
                CloseConnection();
            }

            return result;
        }

        //internal static List<Workflow> GetActiveWorkflows(long WorkflowId)
        //{
        //    List<Workflow> wfList = null;
        //    try
        //    {
        //        using (conn = new SqlConnection(connStr))
        //        {
        //            var proc = "[dbo].[GetSavWorkflows_SEZ]";
        //            //var proc = "[dbo].[GetSavWorkflows_Debug]";
        //            OpenConnection();

        //            using (var cmd = new SqlCommand(proc, conn))
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.Parameters.AddWithValue("@WorkflowId", WorkflowId);
        //                using (var reader = cmd.ExecuteReader())
        //                {
        //                    wfList = new List<Workflow>();
        //                    while (reader.Read())
        //                    {
        //                        var wfId = reader["WorkflowId"].ToString();
        //                        var wfName = reader["WorkflowName"].ToString();
        //                        var wfWrapperName = reader["WorkflowWrapperName"].ToString();

        //                        var workflow = new Workflow(wfId, wfName, wfWrapperName);
        //                        wfList.Add(workflow);
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch
        //    {
        //        //TODO
        //    }
        //    finally
        //    {
        //        CloseConnection();
        //    }

        //    return wfList;
        //}

        internal static int SavePostResults(string resultsJson)
        {
            var rowsAffected = 0;

            try
            {
                using (conn = new SqlConnection(connStr))
                {
                    var proc = "[dbo].[SaveSavPostResults]";

                    OpenConnection();

                    using (var cmd = new SqlCommand(proc, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@resultsJson", resultsJson);

                        rowsAffected = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                //TODO
            }
            finally
            {
                CloseConnection();
            }

            return rowsAffected;
        }
        internal static int SavePostResultsVBU(string resultsJson)
        {
            var rowsAffected = 0;

            try
            {
                using (conn = new SqlConnection(connStr))
                {
                    var proc = "[dbo].[SaveSavPostResultsVBU]";

                    OpenConnection();

                    using (var cmd = new SqlCommand(proc, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@resultsJson", resultsJson);

                        rowsAffected = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                //TODO
            }
            finally
            {
                CloseConnection();
            }

            return rowsAffected;
        }

        internal static int SyncPostResults(string resultsJson)
        {
            var rowsAffected = 0;
            try
            {
                using (conn = new SqlConnection(connStr))
                {
                    var proc = "[dbo].[SyncSavPostResults]";

                    OpenConnection();

                    using (var cmd = new SqlCommand(proc, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@resultsJson", resultsJson);

                        rowsAffected = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                //TODO
            }
            finally
            {
                CloseConnection();
            }
            return rowsAffected;
        }
        internal static int SyncPostResultsVBU(string resultsJson)
        {
            var rowsAffected = 0;
            try
            {
                using (conn = new SqlConnection(connStr))
                {
                    var proc = "[dbo].[SyncSavPostResultsVBU]";

                    OpenConnection();

                    using (var cmd = new SqlCommand(proc, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@resultsJson", resultsJson);

                        rowsAffected = cmd.ExecuteNonQuery();
                    }
                CloseConnection();
            }
            }
            catch (Exception ex)
            {
                
            }
            finally
            {
                CloseConnection();
            }
            return rowsAffected;
        }
    }
}
