//using CommonLibrary;
//using NSAPConnector;
//using SAP.Middleware.Connector;
//using SavWFStagingPost.Models;
//using System;
//using System.Configuration;

//namespace SavWFStagingPost
//{
//    class ERP
//    {
//        private string sapServer = null;
//        private SapConnection sapConnection = null;
//        private RfcDestination rfcDestination = null;

//        public ERP()
//        {
//            sapServer = ConfigurationManager.AppSettings["SAPServer"].ToString();
//            OpenErpConnection();
//        }

//        private bool OpenErpConnection()
//        {
//            if (sapConnection == null)
//            {
//                sapConnection = new SapConnection(sapServer);

//                try
//                {
//                    sapConnection.Open();
//                }
//                catch (Exception)
//                {
//                    sapConnection = null;
//                    throw;
//                }
//            }

//            return IsConnectionOpen();
//        }

//        private bool IsConnectionOpen()
//        {
//            return (sapConnection != null);
//        }

//        public void DisposeErpConnection()
//        {
//            if (sapConnection != null)
//                sapConnection.Dispose();
//        }

//        public IRfcFunction GetBAPIReference(string bapi)
//        {
//            IRfcFunction function = null;

//            if (IsConnectionOpen())
//            {
//                rfcDestination = sapConnection.Destination;
//                var rfcRepository = rfcDestination.Repository;
//                function = rfcRepository.CreateFunction(bapi);
//            }
//            return function;
//        }

//        public IRfcTable InvokeBAPIReturnTable(IRfcFunction function, string returnTableName)
//        {
//            function.Invoke(rfcDestination);
//            var returnTable = function.GetTable(returnTableName);

//            return returnTable;
//        }

//        public IRfcStructure InvokeBAPIReturnStructure(IRfcFunction function, string returnStructureName)
//        {
//            function.Invoke(rfcDestination);
//            var returnStructure = function.GetStructure(returnStructureName);

//            return returnStructure;
//        }

//        public ERPPostResult GetErpPostResultData(IRfcTable resultTable, string processTemplateId, string processInstanceId, string fieldList)
//        {
//            var postResult = new ERPPostResult(processInstanceId, processTemplateId);

//            if (resultTable != null)
//            {
//                for (int i = 0; i < resultTable.Count; i++) //Typically, only one line item received
//                {
//                    var resultDetail = new ERPResultDetail();
//                    resultDetail.ProcessTemplateId = processTemplateId;
//                    resultDetail.ProcessInstanceId = processInstanceId;

//                    if (fieldList.Contains("TYPE"))
//                        resultDetail.TYPE = resultTable[i]["TYPE"].GetChar();

//                    if (fieldList.Contains("ID"))
//                        resultDetail.ID = resultTable[i]["ID"].GetString();

//                    if (fieldList.Contains("CODE"))
//                        resultDetail.ID = resultTable[i]["CODE"].GetString();

//                    if (fieldList.Contains("NUMBER"))
//                        resultDetail.NUMBER = resultTable[i]["NUMBER"].GetInt();

//                    if (fieldList.Contains("MESSAGE"))
//                        resultDetail.MESSAGE = resultTable[i]["MESSAGE"].GetString();

//                    if (fieldList.Contains("LOG_NO"))
//                        resultDetail.LOG_NO = resultTable[i]["LOG_NO"].GetString();

//                    if (fieldList.Contains("LOG_MSG_NO"))
//                        resultDetail.LOG_MSG_NO = resultTable[i]["LOG_MSG_NO"].GetInt();

//                    if (fieldList.Contains("MESSAGE_V1"))
//                        resultDetail.MESSAGE_V1 = resultTable[i]["MESSAGE_V1"].GetString();

//                    if (fieldList.Contains("MESSAGE_V2"))
//                        resultDetail.MESSAGE_V2 = resultTable[i]["MESSAGE_V2"].GetString();

//                    if (fieldList.Contains("MESSAGE_V3"))
//                        resultDetail.MESSAGE_V3 = resultTable[i]["MESSAGE_V3"].GetString();

//                    if (fieldList.Contains("MESSAGE_V4"))
//                        resultDetail.MESSAGE_V4 = resultTable[i]["MESSAGE_V4"].GetString();

//                    if (fieldList.Contains("PARAMETER"))
//                        resultDetail.PARAMETER = resultTable[i]["PARAMETER"].GetString();

//                    if (fieldList.Contains("ROW"))
//                        resultDetail.ROW = resultTable[i]["ROW"].GetInt();

//                    if (fieldList.Contains("FIELD"))
//                        resultDetail.FIELD = resultTable[i]["FIELD"].GetString();

//                    if (fieldList.Contains("SYSTEM"))
//                        resultDetail.SYSTEM = resultTable[i]["SYSTEM"].GetString();

//                    postResult.resultDetailCollection.Add(resultDetail);
//                }
//            }

//            char resultType = '?';
//            foreach (var result in postResult.resultDetailCollection)
//            {
//                //if TYPE contains S, resultType should be S (priority 1), else E (priority 2), else R (priority 3), else anything else.
//                resultType = result.TYPE;
//                if ((result.TYPE == 'S') || (result.TYPE == 'E') || (result.TYPE == 'S'))
//                    break;
//            }

//            postResult.Type = resultType;
//            return postResult;
//        }

//        public ERPPostResult GetErpPostResultData(IRfcStructure resultStructure, string processTemplateId, string processInstanceId, string fieldList)
//        {
//            var postResult = new ERPPostResult(processInstanceId, processTemplateId);

//            if (resultStructure != null)
//            {
//                var resultDetail = new ERPResultDetail();
//                resultDetail.ProcessTemplateId = processTemplateId;
//                resultDetail.ProcessInstanceId = processInstanceId;

//                if (fieldList.Contains("TYPE"))
//                    resultDetail.TYPE = resultStructure["TYPE"].GetChar();

//                if (fieldList.Contains("ID"))
//                    resultDetail.ID = resultStructure["ID"].GetString();

//                if (fieldList.Contains("CODE"))
//                    resultDetail.ID = resultStructure["CODE"].GetString();

//                if (fieldList.Contains("NUMBER"))
//                    resultDetail.NUMBER = resultStructure["NUMBER"].GetInt();

//                if (fieldList.Contains("MESSAGE"))
//                    resultDetail.MESSAGE = resultStructure["MESSAGE"].GetString();

//                if (fieldList.Contains("LOG_NO"))
//                    resultDetail.LOG_NO = resultStructure["LOG_NO"].GetString();

//                if (fieldList.Contains("LOG_MSG_NO"))
//                    resultDetail.LOG_MSG_NO = resultStructure["LOG_MSG_NO"].GetInt();

//                if (fieldList.Contains("MESSAGE_V1"))
//                    resultDetail.MESSAGE_V1 = resultStructure["MESSAGE_V1"].GetString();

//                if (fieldList.Contains("MESSAGE_V2"))
//                    resultDetail.MESSAGE_V2 = resultStructure["MESSAGE_V2"].GetString();

//                if (fieldList.Contains("MESSAGE_V3"))
//                    resultDetail.MESSAGE_V3 = resultStructure["MESSAGE_V3"].GetString();

//                if (fieldList.Contains("MESSAGE_V4"))
//                    resultDetail.MESSAGE_V4 = resultStructure["MESSAGE_V4"].GetString();

//                if (fieldList.Contains("PARAMETER"))
//                    resultDetail.PARAMETER = resultStructure["PARAMETER"].GetString();

//                if (fieldList.Contains("ROW"))
//                    resultDetail.ROW = resultStructure["ROW"].GetInt();

//                if (fieldList.Contains("FIELD"))
//                    resultDetail.FIELD = resultStructure["FIELD"].GetString();

//                if (fieldList.Contains("SYSTEM"))
//                    resultDetail.SYSTEM = resultStructure["SYSTEM"].GetString();

//                postResult.resultDetailCollection.Add(resultDetail);
//            }

//            char resultType = '?';
//            foreach (var result in postResult.resultDetailCollection)
//            {
//                //if TYPE contains S, resultType should be S (priority 1), else E (priority 2), else R (priority 3), else anything else.
//                if (result.TYPE == 'S' && resultType != 'S')
//                    resultType = 'S';
//                else if (result.TYPE == 'E' && resultType != 'E')
//                    resultType = 'E';
//                else if (result.TYPE == 'R' && resultType != 'R')
//                    resultType = 'R';
//                else
//                    resultType = result.TYPE;
//            }

//            postResult.Type = resultType;
//            return postResult;
//        }

//        public string ConvertDdmmyyyyToYyyymmddString(string ddmmyyyy)
//        {
//            var result = string.Empty;

//            if (!string.IsNullOrEmpty(ddmmyyyy) && ddmmyyyy.Contains("/"))
//            {
//                var parts = ddmmyyyy.Split('/');
//                if (parts.Length == 3)
//                {
//                    result = parts[2] + parts[1].PadLeft(2, '0') + parts[0].PadLeft(2, '0');
//                }
//            }
//            return result;
//        }
//    }
//}


using CommonLibrary;
using NSAPConnector;
using SAP.Middleware.Connector;
using SavWFStagingPost.Models;
using System;
using System.Collections.Generic;
using System.Configuration;

namespace SavWFStagingPost
{
    class ERP
    {
        private string sapServer = null;
        private SapConnection sapConnection = null;
        private RfcDestination rfcDestination = null;

        public ERP()
        {
            sapServer = ConfigurationManager.AppSettings["SAPServer"].ToString();
            OpenErpConnection();
        }

        private bool OpenErpConnection()
        {
            if (sapConnection == null)
            {
                sapConnection = new SapConnection(sapServer);

                try
                {
                    sapConnection.Open();
                }
                catch (Exception)
                {
                    sapConnection = null;
                    throw;
                }
            }

            return IsConnectionOpen();
        }

        private bool IsConnectionOpen()
        {
            return (sapConnection != null);
        }

        public void DisposeErpConnection()
        {
            if (sapConnection != null)
                sapConnection.Dispose();
        }

        public IRfcFunction GetBAPIReference(string bapi)
        {
            IRfcFunction function = null;

            if (IsConnectionOpen())
            {
                rfcDestination = sapConnection.Destination;
                var rfcRepository = rfcDestination.Repository;
                function = rfcRepository.CreateFunction(bapi);
            }
            return function;
        }

        public IRfcTable InvokeBAPIReturnTable(IRfcFunction function, string returnTableName)
        {
            function.Invoke(rfcDestination);
            var returnTable = function.GetTable(returnTableName);

            return returnTable;
        }       

        public List<IRfcTable> InvokeBAPIReturnTableVBU(IRfcFunction function, string returnTableName1, string returnTableName2)
        {           
            function.Invoke(rfcDestination);        
            IRfcTable returnTable1 = function.GetTable(returnTableName1);
            IRfcTable returnTable2 = function.GetTable(returnTableName2);
            List<IRfcTable> lsttbl = new List<IRfcTable>();
            lsttbl.Add(returnTable1);
            lsttbl.Add(returnTable2);            
            return lsttbl;
        }

        public IRfcStructure InvokeBAPIReturnStructure(IRfcFunction function, string returnStructureName)
        {
            function.Invoke(rfcDestination);
            var returnStructure = function.GetStructure(returnStructureName);

            return returnStructure;
        }

        public ERPPostResult GetErpPostResultData(IRfcTable resultTable, string processTemplateId, string processInstanceId, string fieldList)
        {
            var postResult = new ERPPostResult(processInstanceId, processTemplateId);

            if (resultTable != null)
            {
                for (int i = 0; i < resultTable.Count; i++) //Typically, only one line item received
                {
                    var resultDetail = new ERPResultDetail();
                    resultDetail.ProcessTemplateId = processTemplateId;
                    resultDetail.ProcessInstanceId = processInstanceId;

                    if (fieldList.Contains("TYPE"))
                        resultDetail.TYPE = resultTable[i]["TYPE"].GetChar();

                    if (fieldList.Contains("ID"))
                        resultDetail.ID = resultTable[i]["ID"].GetString();

                    if (fieldList.Contains("CODE"))
                        resultDetail.ID = resultTable[i]["CODE"].GetString();

                    if (fieldList.Contains("NUMBER"))
                        resultDetail.NUMBER = resultTable[i]["NUMBER"].GetInt();

                    if (fieldList.Contains("MESSAGE"))
                        resultDetail.MESSAGE = resultTable[i]["MESSAGE"].GetString();

                    if (fieldList.Contains("LOG_NO"))
                        resultDetail.LOG_NO = resultTable[i]["LOG_NO"].GetString();

                    if (fieldList.Contains("LOG_MSG_NO"))
                        resultDetail.LOG_MSG_NO = resultTable[i]["LOG_MSG_NO"].GetInt();

                    if (fieldList.Contains("MESSAGE_V1"))
                        resultDetail.MESSAGE_V1 = resultTable[i]["MESSAGE_V1"].GetString();

                    if (fieldList.Contains("MESSAGE_V2"))
                        resultDetail.MESSAGE_V2 = resultTable[i]["MESSAGE_V2"].GetString();

                    if (fieldList.Contains("MESSAGE_V3"))
                        resultDetail.MESSAGE_V3 = resultTable[i]["MESSAGE_V3"].GetString();

                    if (fieldList.Contains("MESSAGE_V4"))
                        resultDetail.MESSAGE_V4 = resultTable[i]["MESSAGE_V4"].GetString();

                    if (fieldList.Contains("PARAMETER"))
                        resultDetail.PARAMETER = resultTable[i]["PARAMETER"].GetString();

                    if (fieldList.Contains("ROW"))
                        resultDetail.ROW = resultTable[i]["ROW"].GetInt();

                    if (fieldList.Contains("FIELD"))
                        resultDetail.FIELD = resultTable[i]["FIELD"].GetString();

                    if (fieldList.Contains("SYSTEM"))
                        resultDetail.SYSTEM = resultTable[i]["SYSTEM"].GetString();

                    postResult.resultDetailCollection.Add(resultDetail);
                }
            }

            char resultType = '?';
            foreach (var result in postResult.resultDetailCollection)
            {
                //if TYPE contains S, resultType should be S (priority 1), else E (priority 2), else R (priority 3), else anything else.
                resultType = result.TYPE;
                if ((result.TYPE == 'S') || (result.TYPE == 'E') || (result.TYPE == 'S'))
                    break;
            }

            postResult.Type = resultType;
            return postResult;
        }

        public ERPPostResult GetErpPostResultData(IRfcStructure resultStructure, string processTemplateId, string processInstanceId, string fieldList)
        {
            var postResult = new ERPPostResult(processInstanceId, processTemplateId);

            if (resultStructure != null)
            {
                var resultDetail = new ERPResultDetail();
                resultDetail.ProcessTemplateId = processTemplateId;
                resultDetail.ProcessInstanceId = processInstanceId;

                if (fieldList.Contains("TYPE"))
                    resultDetail.TYPE = resultStructure["TYPE"].GetChar();

                if (fieldList.Contains("ID"))
                    resultDetail.ID = resultStructure["ID"].GetString();

                if (fieldList.Contains("CODE"))
                    resultDetail.ID = resultStructure["CODE"].GetString();

                if (fieldList.Contains("NUMBER"))
                    resultDetail.NUMBER = resultStructure["NUMBER"].GetInt();

                if (fieldList.Contains("MESSAGE"))
                    resultDetail.MESSAGE = resultStructure["MESSAGE"].GetString();

                if (fieldList.Contains("LOG_NO"))
                    resultDetail.LOG_NO = resultStructure["LOG_NO"].GetString();

                if (fieldList.Contains("LOG_MSG_NO"))
                    resultDetail.LOG_MSG_NO = resultStructure["LOG_MSG_NO"].GetInt();

                if (fieldList.Contains("MESSAGE_V1"))
                    resultDetail.MESSAGE_V1 = resultStructure["MESSAGE_V1"].GetString();

                if (fieldList.Contains("MESSAGE_V2"))
                    resultDetail.MESSAGE_V2 = resultStructure["MESSAGE_V2"].GetString();

                if (fieldList.Contains("MESSAGE_V3"))
                    resultDetail.MESSAGE_V3 = resultStructure["MESSAGE_V3"].GetString();

                if (fieldList.Contains("MESSAGE_V4"))
                    resultDetail.MESSAGE_V4 = resultStructure["MESSAGE_V4"].GetString();

                if (fieldList.Contains("PARAMETER"))
                    resultDetail.PARAMETER = resultStructure["PARAMETER"].GetString();

                if (fieldList.Contains("ROW"))
                    resultDetail.ROW = resultStructure["ROW"].GetInt();

                if (fieldList.Contains("FIELD"))
                    resultDetail.FIELD = resultStructure["FIELD"].GetString();

                if (fieldList.Contains("SYSTEM"))
                    resultDetail.SYSTEM = resultStructure["SYSTEM"].GetString();

                postResult.resultDetailCollection.Add(resultDetail);
            }

            char resultType = '?';
            foreach (var result in postResult.resultDetailCollection)
            {
                postResult.IsSuccess = false;
                //if TYPE contains S, resultType should be S (priority 1), else E (priority 2), else R (priority 3), else anything else.
                if (result.TYPE == 'S' && resultType != 'S')
                {
                    resultType = 'S';
                    postResult.IsSuccess = true;
                }
                else if (result.TYPE == 'E' && resultType != 'E')
                    resultType = 'E';
                else if (result.TYPE == 'R' && resultType != 'R')
                    resultType = 'R';
                else
                    resultType = result.TYPE;
            }

            postResult.Type = resultType;
            return postResult;
        }

        public string ConvertDdmmyyyyToYyyymmddString(string ddmmyyyy)
        {
            var result = string.Empty;

            if (!string.IsNullOrEmpty(ddmmyyyy) && ddmmyyyy.Contains("/"))
            {
                var parts = ddmmyyyy.Split('/');
                if (parts.Length == 3)
                {
                    result = parts[2] + parts[1].PadLeft(2, '0') + parts[0].PadLeft(2, '0');
                }
            }

            return result;
        }

        public ERPPostResult GetErpPostResultDataVBU(IRfcTable resultTable, string processTemplateId, string processInstanceId, string fieldList)
        {
            var postResult = new ERPPostResult(processInstanceId, processTemplateId);

            if (resultTable != null)
            {
                for (int i = 0; i < resultTable.Count; i++) //Typically, only one line item received
                {
                    var resultDetail = new ERPResultDetail();
                    resultDetail.ProcessTemplateId = processTemplateId;
                    resultDetail.ProcessInstanceId = processInstanceId;

                    if (fieldList.Contains("TYPE"))
                        resultDetail.TYPE = resultTable[i]["TYPE"].GetChar();                   

                    if (fieldList.Contains("MESSAGE"))
                        resultDetail.MESSAGE = resultTable[i]["MESSAGE"].GetString();
                    if (fieldList.Contains("MESSAGE_V1"))
                        resultDetail.MESSAGE_V1 = resultTable[i]["MESSAGE_V1"].GetString();
                    if (fieldList.Contains("MESSAGE_V2"))
                        resultDetail.MESSAGE_V2 = resultTable[i]["MESSAGE_V2"].GetString();
                    if (fieldList.Contains("MESSAGE_V3"))
                        resultDetail.MESSAGE_V3 = resultTable[i]["MESSAGE_V3"].GetString();
                    if (fieldList.Contains("MESSAGE_V4"))
                        resultDetail.MESSAGE_V4 = resultTable[i]["MESSAGE_V4"].GetString();

                    postResult.resultDetailCollection.Add(resultDetail);
                }
                postResult.IsSuccess = true;
            }           
            return postResult;
        }
    }
}