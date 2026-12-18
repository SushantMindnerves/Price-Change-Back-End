using NSAPConnector;
using SAP.Middleware.Connector;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class SAPConnection
    {
        static string SAPConnStr = ConfigurationManager.AppSettings["SAPServer"].ToString();
        static DataSet resultDataSet;
        public static DataSet getBAPIOutputTable(string BAPI_Name, SapParameterCollection collection)
        {
            SapConnection conn = null;
            try
            {
                conn = new SapConnection(SAPConnStr);

                if (conn != null)
                    conn.Open();
                var command = new SapCommand(BAPI_Name);
                command.Connection = conn;
                command.Parameters = collection;
                resultDataSet = command.ExecuteDataSet();
                return resultDataSet;
            }
            catch (Exception ex)
            {
                MailConfig objMail = new MailConfig();
                objMail.SendMail("BAPI Connection", ex.Message, ConfigurationManager.AppSettings["ErrorMailTo"].ToString(), ConfigurationManager.AppSettings["ErrorMailCC"].ToString(), null, null);
                throw;
            }
            finally {
                conn.Dispose();
            }
        }

        /// <summary>
        /// function to create SQL Datatable
        /// </summary>
        /// <param name="results"></param>
        /// <returns></returns>
        private static DataTable ProcessResult(IRfcTable results)
        {
            DataTable ErrDt = new DataTable();
            DataTable ErrorTbl = new DataTable();
            if (results != null)
            {
                for (int liElement = 0; liElement < results.ElementCount; liElement++)
                {
                    RfcElementMetadata metadata = results.GetElementMetadata(liElement);
                    ErrorTbl.Columns.Add(metadata.Name);
                }
                //... Transfer rows from lrfcTable to ADO.Net table.
                foreach (IRfcStructure row in results)
                {
                    DataRow ldr = ErrorTbl.NewRow();
                    for (int liElement = 0; liElement < results.ElementCount; liElement++)
                    {
                        RfcElementMetadata metadata = results.GetElementMetadata(liElement);
                        ldr[metadata.Name] = row.GetString(metadata.Name);
                    }
                    ErrorTbl.Rows.Add(ldr);
                }
            }
            return ErrorTbl;
        }
    }
}