using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonLibrary
{
    public class ERPPostResult
    {
        public ERPPostResult(string processInstanceId, string processTemplateId)
        {
            ProcessInstanceId = processInstanceId;
            ProcessTemplateId = processTemplateId;
            resultDetailCollection = new List<ERPResultDetail>();
        }

        public string ProcessInstanceId { get; set; }
        public string ProcessTemplateId { get; set; }
        public List<ERPResultDetail> resultDetailCollection { get; set; }
        public bool IsSuccess { get; set; }
        public string MessageSummary { get; set; }
        public char Type { get; set; }

        //public bool UpdatePostStatus()
        //{
        //    if (Type == '.') //An exception occurred
        //        return false;

        //    var result = (Type == 'S' ? true : false);
        //    var message = string.Empty;
        //    foreach (var row in resultDetailCollection)
        //    {
        //        message = message + row.MESSAGE + ";";
        //    }
        //    message = message.TrimEnd(';');

        //    this.IsSuccess = result;
        //    this.MessageSummary = message;

        //    return result;
        //}
        
        public static ERPPostResult CreateExceptionPostResult(string processInstanceId, string processTemplateId, Exception ex)
        {
            var result = new ERPPostResult(processInstanceId, processTemplateId);
            result.IsSuccess = false;
            result.Type = '.';
            result.MessageSummary = ex.InnerException == null ? ex.Message : string.Format("{0}. Inner Exception: {1}", ex.Message, ex.InnerException.Message);

            return result;
        }
    }

    public class ERPResultDetail
    {
        public string ProcessInstanceId { get; set; }
        public string ProcessTemplateId { get; set; }
        public char TYPE { get; set; }
        public string ID { get; set; }
        public int NUMBER { get; set; }
        public string MESSAGE { get; set; }
        public string LOG_NO { get; set; }
        public int LOG_MSG_NO { get; set; }
        public string MESSAGE_V1 { get; set; }
        public string MESSAGE_V2 { get; set; }
        public string MESSAGE_V3 { get; set; }
        public string MESSAGE_V4 { get; set; }
        public string PARAMETER { get; set; }
        public int ROW { get; set; }
        public string FIELD { get; set; }
        public string SYSTEM { get; set; }
    }
}
