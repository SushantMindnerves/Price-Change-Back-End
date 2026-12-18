using NSAPConnector;
using SAP.Middleware.Connector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SavvSAPConnector
{
    public class ERP
    {
        string ERPServer = null;
        SapConnection erpConnection = null;
        SapConnection erpConnection_GL = null;
        string BAPI_Name = null;

        public ERP(string sapDest, string bapi)
        {
            this.ERPServer = sapDest;
            this.BAPI_Name = bapi;
        }

        public DataSet GetBAPIData(SapParameterCollection SapParameter)
        {
            DataSet resultTable = null;
            try
            {
                using (erpConnection = new SapConnection(ERPServer))
                {
                    erpConnection.Open();
                    var function = new SapCommand(BAPI_Name, erpConnection);
                    function.Parameters = SapParameter;
                    var data = function.ExecuteDataSet();
                    if (data != null && data.Tables.Count > 0)
                    {
                        resultTable = data;
                    }
                }
            }
            catch (Exception e)
            {
                throw;
            }
            return resultTable;
        }
        public DataSet GetBAPIDataVBU(SearchWR obj)
        {
            DataSet resultTable = null;
            try
            {
                    var dest = RfcDestinationManager.GetDestination(ERPServer);                                    
                    var function = dest.Repository.CreateFunction(BAPI_Name);
                    function.SetValue("S_BUKRS", obj.CompanyCode == null ? "" : obj.CompanyCode);
                    var Tbl_Ven = function.GetTable("IT_LIFNR");
                    var Tbl_Pan = function.GetTable("IT_STENR");
                    var Tbl_Gst = function.GetTable("IT_STCD3");
                    if (obj.lstVendorBUVen!=null)
                    {
                        foreach (var oRow in obj.lstVendorBUVen)
                        {
                            Tbl_Ven.Append();
                            Tbl_Ven.SetValue("LIFNR", Convert.ToString(oRow.VenName));
                        }
                    }
                    if (obj.lstVendorBUPan!= null)
                    {
                        foreach (var oRow in obj.lstVendorBUPan)
                        {
                            Tbl_Pan.Append();
                            Tbl_Pan.SetValue("STENR", Convert.ToString(oRow.PanNo));
                        }
                    }
                    if (obj.lstVendorBUGst!= null)
                    {
                        foreach (var oRow in obj.lstVendorBUGst)
                        {
                            Tbl_Gst.Append();
                            Tbl_Gst.SetValue("STCD3", Convert.ToString(oRow.GstNo));
                        }
                    }

                    function.Invoke(dest);
                //var returnTable1 = function.GetTable("IT_FINAL");
                //var returnTable2 = function.GetTable("IT_FINAL1");
                DataTable one = new DataTable("IT_FINAL");
                DataTable two = new DataTable("IT_FINAL1");
                
                one = GetDataTableFromRFCTable(function.GetTable("IT_FINAL"));
                two = GetDataTableFromRFCTable(function.GetTable("IT_FINAL1"));

                resultTable = new DataSet();
                resultTable.Tables.Add(one);
                resultTable.Tables.Add(two);

                //List<IRfcTable> lsttbl = new List<IRfcTable>();
                //lsttbl.Add(returnTable1);
                //lsttbl.Add(returnTable2);
                //return lsttbl;

                //var data = function.ExecuteDataSet();
                //    if (data != null && data.Tables.Count > 0)
                //    {
                //        resultTable = data;
                //    }

            }
            catch (Exception e)
            {
                throw;
            }
            return resultTable;
        }
        //gl details bapi
        public DataSet GetBAPIData_GLDetails(SapParameterCollection SapParameter)
        {
            DataSet resultTable = new DataSet();
            try
            {
                using (erpConnection = new SapConnection(ERPServer))
                {
                    erpConnection.Open();
                    var function = new SapCommand(BAPI_Name, erpConnection);
                    function.Parameters = SapParameter;
                    var data1 = function.ExecuteRfc().GetStructure("WA_SKA1");
                    var data2 = function.ExecuteRfc().GetStructure("WA_SKAT");
                    var data3 = function.ExecuteRfc().GetStructure("WA_SKB1");
                    DataTable table1 = new DataTable();
                    DataTable table2 = new DataTable();
                    DataTable table3 = new DataTable();
                    int columns = 0;

                    //Data1
                    // Add columns.
                    for (int i = 0; i < data1.Count; i++)
                    {
                        string valuestring = data1[i].ToString();
                        string[] values = data1[i].ToString().Split('=');
                        table1.Columns.Add(values[0]);
                    }

                    DataRow dataRow1 = table1.NewRow();
                    // Add rows.
                    for (int i = 0; i < data1.Count; i++)
                    {

                        string valuestring = data1[i].ToString();
                        string[] values = data1[i].ToString().Split('=');
                        dataRow1[values[0]] = values[1];
                    }

                    table1.Rows.Add(dataRow1);

                    resultTable.Tables.Add(table1);

                    //Data2
                    // Add columns.
                    for (int i = 0; i < data2.Count; i++)
                    {
                        string valuestring = data2[i].ToString();
                        string[] values = data2[i].ToString().Split('=');
                        table2.Columns.Add(values[0]);
                    }

                    DataRow dataRow2 = table2.NewRow();
                    // Add rows.
                    for (int i = 0; i < data2.Count; i++)
                    {

                        string valuestring = data2[i].ToString();
                        string[] values = data2[i].ToString().Split('=');
                        dataRow2[values[0]] = values[1];
                    }

                    table2.Rows.Add(dataRow2);

                    resultTable.Tables.Add(table2);

                    //Data3
                    // Add columns.
                    for (int i = 0; i < data3.Count; i++)
                    {
                        string valuestring = data3[i].ToString();
                        string[] values = data3[i].ToString().Split('=');
                        table3.Columns.Add(values[0]);
                    }

                    DataRow dataRow3 = table3.NewRow();
                    // Add rows.
                    for (int i = 0; i < data3.Count; i++)
                    {

                        string valuestring = data3[i].ToString();
                        string[] values = data3[i].ToString().Split('=');
                        dataRow3[values[0]] = values[1];
                    }

                    table3.Rows.Add(dataRow3);

                    resultTable.Tables.Add(table3);
                }
            }
            catch (Exception e)
            {
                throw;
            }
            return resultTable;
        }

        //material gl code
        public string GetBAPIData_MaterialGL(string MaterialCode, string PlantCode, string CompanyCode)
        {
            string res = string.Empty;
            try
            {
                var dest = RfcDestinationManager.GetDestination(ERPServer);

                RfcSessionManager.BeginContext(dest);

                IRfcFunction rfcFunction = dest.Repository.CreateFunction(BAPI_Name);
                //rfcFunction.SetValue("WERKS", "2703");
                //rfcFunction.SetValue("MATNR", "5200246");
                //rfcFunction.SetValue("BUKRS", "2700");
                //rfcFunction.SetValue("GLACC", "*");
                //rfcFunction.SetValue("GLACCTEXT", "*");

                rfcFunction.SetValue("WERKS", PlantCode);
                rfcFunction.SetValue("MATNR", MaterialCode);
                rfcFunction.SetValue("BUKRS", CompanyCode);
                rfcFunction.SetValue("GLACC", "*");
                rfcFunction.SetValue("GLACCTEXT", "*");
                rfcFunction.Invoke(dest);

                var data3 = rfcFunction["GL_TEXT"].GetValue();
                var GLCode = rfcFunction["GL_CONFIG"].GetValue();
                res = GLCode.ToString();
            }
            catch (Exception e)
            {
                throw;
            }
            return res;
        }

        //Get Account Group
        public DataSet GetBAPIData_AccountGroup(SapParameterCollection SapParameter)
        {
            DataSet resultTable = new DataSet();
            try
            {

                var dest = RfcDestinationManager.GetDestination(ERPServer);

                RfcSessionManager.BeginContext(dest);

                IRfcFunction rfcFunction = dest.Repository.CreateFunction(BAPI_Name);
                //rfcFunction.SetValue("WERKS", "2703");
                //rfcFunction.SetValue("MATNR", "5200246");
                //rfcFunction.SetValue("BUKRS", "2700");
                //rfcFunction.SetValue("GLACC", "*");
                //rfcFunction.SetValue("GLACCTEXT", "*");

                rfcFunction.SetValue("VONNR", "*");

                rfcFunction.Invoke(dest);

                var data3 = rfcFunction["GL_TEXT"].GetValue();
                var GLCode = rfcFunction["GL_CONFIG"].GetValue();
                string res = GLCode.ToString();


            }
            catch (Exception e)
            {
                throw;
            }
            return resultTable;
        }


        public DataSet GetBAPIData_PriceStructureDate(SapParameterCollection SapParameter)
        {
            DataSet resultTable = new DataSet();
            try
            {



                using (erpConnection = new SapConnection(ERPServer))
                {
                    erpConnection.Open();
                    var function = new SapCommand(BAPI_Name, erpConnection);
                    function.Parameters = SapParameter;
                    var data1 = function.ExecuteRfc().GetStructure("WA_INFO_DETAIL");
                    DataTable table1 = new DataTable();
                    int columns = 0;

                    //Data1
                    // Add columns.
                    for (int i = 0; i < data1.Count; i++)
                    {
                        string valuestring = data1[i].ToString();
                        string[] values = data1[i].ToString().Split('=');
                        table1.Columns.Add(values[0]);
                    }

                    DataRow dataRow1 = table1.NewRow();
                    // Add rows.
                    for (int i = 0; i < data1.Count; i++)
                    {

                        string valuestring = data1[i].ToString();
                        string[] values = data1[i].ToString().Split('=');
                        dataRow1[values[0]] = values[1];
                    }

                    table1.Rows.Add(dataRow1);

                    resultTable.Tables.Add(table1);

                }
            }
            catch (Exception e)
            {
                throw;
            }
            return resultTable;
        }
        public DataTable GetDataTableFromRFCTable(IRfcTable lrfcTable)
        {
            //sapnco_util
            DataTable loTable = new DataTable();

            //... Create ADO.Net table.
            for (int liElement = 0; liElement < lrfcTable.ElementCount; liElement++)
            {
                RfcElementMetadata metadata = lrfcTable.GetElementMetadata(liElement);
                loTable.Columns.Add(metadata.Name);
            }

            //... Transfer rows from lrfcTable to ADO.Net table.
            foreach (IRfcStructure row in lrfcTable)
            {
                DataRow ldr = loTable.NewRow();
                for (int liElement = 0; liElement < lrfcTable.ElementCount; liElement++)
                {
                    RfcElementMetadata metadata = lrfcTable.GetElementMetadata(liElement);
                    ldr[metadata.Name] = row.GetString(metadata.Name);
                }
                loTable.Rows.Add(ldr);
            }

            return loTable;
        }

    }
}
