using SEZWebAPI.DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;

namespace SEZWebAPI.Models
{
    public static class ClsFileTransfer
    {
        public static void GenerateDMS(long ReqId) {
            string combinedDocPath = string.Empty;
            string fileName = string.Empty;
            
            WebRequest requestFTPUploader;
            FileInfo fileInfo;
            FileStream fileStream;
            Stream uploadStream;
            int bufferLength = 2048;
            int contentLength;
            try
            {
                if (ReqId > 0)
                {
                    string ftpServerUAT = ConfigurationManager.AppSettings["SAPFtpServer"].ToString();
                    string ftpUatUsername = ConfigurationManager.AppSettings["SAPftpUsername"].ToString();
                    string ftpUatPassword = ConfigurationManager.AppSettings["SAPftpPassword"].ToString();
                    string folder = ConfigurationManager.AppSettings["SAPftpPath"].ToString() + HttpUtility.UrlEncode(ConfigurationManager.AppSettings["FolderName"].ToString()) + ReqId.ToString();
                    CreateFtpDirectory(folder);
                    CommonDAL objComm = new CommonDAL();
                    var lstFiles = objComm.GetAttachmentDocs(ReqId, 0);
                    foreach (var file in lstFiles)
                    {
                        fileName = string.Empty;
                        fileName = ConfigurationManager.AppSettings["UploadDocumentPath"].ToString() + file.AttchDocName;
                        
                        requestFTPUploader = WebRequest.Create(ftpServerUAT + folder + "/" + file.AttchDocName);
                        
                        requestFTPUploader.Credentials = new NetworkCredential(ftpUatUsername, ftpUatPassword);
                        requestFTPUploader.Method = WebRequestMethods.Ftp.UploadFile;
                        requestFTPUploader.Proxy = null;//added by MrRtn
                        fileInfo = new FileInfo(fileName);
                        fileStream = fileInfo.OpenRead();

                        byte[] buffer = new byte[bufferLength];

                        uploadStream = requestFTPUploader.GetRequestStream();
                        contentLength = fileStream.Read(buffer, 0, bufferLength);

                        while (contentLength != 0)
                        {
                            uploadStream.Write(buffer, 0, contentLength);
                            contentLength = fileStream.Read(buffer, 0, bufferLength);
                        }

                        uploadStream.Close();
                        fileStream.Close();
                        requestFTPUploader = null;
                    }
                }
                else
                {
                }
            }
            catch (Exception ex)
            {
                MailConfig objMail = new MailConfig();
                objMail.SendMail("Error During DMS Generation", FlattenException(ex), ConfigurationManager.AppSettings["ErrorMailTo"].ToString(), ConfigurationManager.AppSettings["ErrorMailCC"].ToString());
                throw;
            }
        }

        public static void GenerateDMSVBU(long ReqId)
        {
            string combinedDocPath = string.Empty;
            string fileName = string.Empty;

            WebRequest requestFTPUploader;
            FileInfo fileInfo;
            FileStream fileStream;
            Stream uploadStream;
            int bufferLength = 2048;
            int contentLength;
            try
            {
                if (ReqId > 0)
                {
                    string ftpServerUAT = ConfigurationManager.AppSettings["SAPFtpServer"].ToString();
                    string ftpUatUsername = ConfigurationManager.AppSettings["SAPftpUsername"].ToString();
                    string ftpUatPassword = ConfigurationManager.AppSettings["SAPftpPassword"].ToString();
                    //string folder = ConfigurationManager.AppSettings["SAPftpPath"].ToString() + HttpUtility.UrlEncode(ConfigurationManager.AppSettings["FolderName"].ToString()) + ReqId.ToString();
                    string dmsfolder = ConfigurationManager.AppSettings["FolderNameVBU"];
                    //CreateFtpDirectory(folder);
                    CommonDAL objComm = new CommonDAL();
                    var lstFiles = objComm.GetAttachmentDocsVBU(ReqId, 0);
                    lstFiles.Insert(0, new ClsAttachment { AttchId = 0, AttchDocName = ReqId + "_WorkFlowHistoryPDF.pdf", AttchBy ="",AttchOn=DateTime.Now,DocPath="" });                   

                    foreach (var file in lstFiles)
                    {
                        fileName = string.Empty;
                        fileName = ConfigurationManager.AppSettings["UploadDocumentPath"].ToString() + file.AttchDocName;

                        requestFTPUploader = WebRequest.Create(ftpServerUAT + dmsfolder + "/" + file.AttchDocName);

                        requestFTPUploader.Credentials = new NetworkCredential(ftpUatUsername, ftpUatPassword);
                        requestFTPUploader.Method = WebRequestMethods.Ftp.UploadFile;
                        requestFTPUploader.Proxy = null;//added by MrRtn
                        fileInfo = new FileInfo(fileName);
                        fileStream = fileInfo.OpenRead();

                        byte[] buffer = new byte[bufferLength];

                        uploadStream = requestFTPUploader.GetRequestStream();
                        contentLength = fileStream.Read(buffer, 0, bufferLength);

                        while (contentLength != 0)
                        {
                            uploadStream.Write(buffer, 0, contentLength);
                            contentLength = fileStream.Read(buffer, 0, bufferLength);
                        }

                        uploadStream.Close();
                        fileStream.Close();
                        requestFTPUploader = null;
                    }
                }
                else
                {
                }
            }
            catch (Exception ex)
            {
                MailConfig objMail = new MailConfig();
                objMail.SendMail("Error During DMS Generation", FlattenException(ex), ConfigurationManager.AppSettings["ErrorMailTo"].ToString(), ConfigurationManager.AppSettings["ErrorMailCC"].ToString());
                throw;
            }
        }

        private static string CreateFtpDirectory(string folder)
        {
            try
            {
                var ftpServerUAT = ConfigurationManager.AppSettings["SAPFtpServer"].ToString();
                var ftpUatUsername = ConfigurationManager.AppSettings["SAPftpUsername"].ToString();
                var ftpUatPassword = ConfigurationManager.AppSettings["SAPftpPassword"].ToString();

                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpServerUAT + folder);
                request.Method = WebRequestMethods.Ftp.MakeDirectory;
                request.Proxy = null;//added by MrRtn
                request.UsePassive = true;
                request.UseBinary = true;
                request.KeepAlive = true;
                request.Credentials = new NetworkCredential(ftpUatUsername, ftpUatPassword);
                using (var resp = (FtpWebResponse)request.GetResponse())
                {
                    return resp.StatusCode.ToString();
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.ToLower().Contains("the remote server returned an error: (550) file unavailable (e.g., file not found, no access)"))
                    throw;
                else
                    return string.Empty;
            }
        }

        public static string FlattenException(Exception exception)
        {
            var stringBuilder = new StringBuilder();

            while (exception != null)
            {
                stringBuilder.AppendLine(exception.Message);
                stringBuilder.AppendLine(exception.StackTrace);

                exception = exception.InnerException;
            }

            return stringBuilder.ToString();
        }
    }
}