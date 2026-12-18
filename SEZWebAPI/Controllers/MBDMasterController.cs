using OfficeOpenXml;
using OfficeOpenXml.Style;
using SEZWebAPI.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web.Http;

namespace SEZWebAPI.Controllers
{
    
    [RoutePrefix("api/MBDMaster")]
    public class MBDMasterController : ApiController
    {
        public MBDDAL mbdobj = null;
        public MBDMasterController()
        {
            mbdobj = new MBDDAL();
        }

        [Route("StateList/{DomainId}")]
        [HttpGet]
        public IHttpActionResult GetStateList(string DomainId)
        {
            return Ok(mbdobj.GetStateList(DomainId));
        }

        [Route("AreaList/{stateCode}")]
        [HttpGet]
        public IHttpActionResult GetAreaList(string stateCode)
        {
            return Ok(mbdobj.GetAreaList(stateCode));
        }

        [Route("SiteList/{areaCode}")]
        [HttpGet]
        public IHttpActionResult GetSiteList(string areaCode)
        {
            return Ok(mbdobj.GetSiteList(areaCode));
        }

        [Route("FuncationalLocList/{siteCode}")]
        [HttpGet]
        public IHttpActionResult GetFuncationalLocList(string siteCode)
        {
            return Ok(mbdobj.GetFuncationalLocList(siteCode));
        }

        [Route("FuncationalLocData/{functionalLocation}")]
        [HttpGet]
        public IHttpActionResult GetFuncationalLocInfo(string functionalLocation)
        {
            return Ok(mbdobj.GetFuncationalLocInfo(functionalLocation));
        }

        [Route("MBDDATA/{roleType}/{DomainId}")]
        [HttpGet]
        public IHttpActionResult GetMBDDATAInfo(string roleType,string DomainId)
        {
            return Ok(mbdobj.GetMBDDATAInfo(roleType, DomainId));
        }

        [Route("FillMBDDetailsByEdit/{MBDID}")]
        [HttpGet]
        public IHttpActionResult FillMBDDetailsByEdit(string MBDID)
        {
            return Ok(mbdobj.FillMBDDetailsByEdit(MBDID));
        }


        [Route("MBDDetails/{MBDID}")]
        [HttpGet]
        public IHttpActionResult GetMBDDetails(string MBDID)
        {
            return Ok(mbdobj.GetMBDDetails(MBDID));
        }

        [Route("GetUserrole/{domainID}")]
        [HttpGet]
        public IHttpActionResult GetUserrole(string domainID)
        {
            return Ok(mbdobj.GetUserrole(domainID));
        }

        [Route("CRANEMBDDetails/{roleType}")]
        [HttpGet]
        public IHttpActionResult GetCRANEMBDDetails(string roleType)
        {
            return Ok(mbdobj.GetCRANEMBDDetails(roleType));
        }

        [Route("MBDUSERDATA")]
        [HttpGet]
        public IHttpActionResult GetMBDUSERDATA()
        {
            return Ok(mbdobj.GetMBDUSERDATA());
        }

        [Route("MBDROLEDATA")]
        [HttpGet]
        public IHttpActionResult GetMBDROLEDATA()
        {
            return Ok(mbdobj.GetMBDROLEDATA());
        }

        [Route("MBDUSERINACTIVE/{mbdUserID}")]
        [HttpGet]
        public IHttpActionResult MBDUSERINACTIVE(string mbdUserID)
        {
            return Ok(mbdobj.UserActiveInactiveStatus(mbdUserID,"0"));
        }

        [Route("MBDUSERACTIVE/{mbdUserID}")]
        [HttpGet]
        public IHttpActionResult MBDUSERACTIVE(string mbdUserID)
        {
            return Ok(mbdobj.UserActiveInactiveStatus(mbdUserID,"1"));
        }

        [Route("EDITMBDUSER/{mbdUserID}")]
        [HttpGet]
        public IHttpActionResult EDITMBDUSER(string mbdUserID)
        {
            return Ok(mbdobj.EDITMBDUSER(mbdUserID));
        }

        //
        [Route("GetMasterialCode/{MaterialCodedesc}/{Matrialtype}")]
        [HttpGet]
        public IHttpActionResult GetMasterialCode(string MaterialCodedesc,string Matrialtype)
        {
            return Ok(mbdobj.GetMasterialCode(MaterialCodedesc, Matrialtype));
        }

        [Route("FillMaterialInformation/{MaterialCode}")]
        [HttpGet]
        public IHttpActionResult FillMaterialInformation(string MaterialCode)
        {
            return Ok(mbdobj.FillMaterialInformation(MaterialCode));
        }


        [ActionName("MBDExportExcel")]
        public HttpResponseMessage GetMBDExportExcell()
        {
            DataTable dt = mbdobj.GetMBDExportExcelData();
            MemoryStream stream = new MemoryStream(GetMBDExportExcel(dt));
            var result = Request.CreateResponse(HttpStatusCode.OK);
            result.Content = new StreamContent(stream);
            result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = "MBD" + DateTime.Now.ToString("ddMMyyyyHHss") + ".xls"
            };
            return result;
        }

        private byte[] GetMBDExportExcel(DataTable dt)
        {
            // of ExcelPackage
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            ExcelPackage excel = new ExcelPackage();
            var workSheet = excel.Workbook.Worksheets.Add("MBD");
           // workSheet.PrinterSettings.Orientation = eOrientation.Landscape;
            //workSheet.PrinterSettings.PaperSize = ePaperSize.A3;
            if (dt.Rows.Count > 0)
            {

                int StartHeadercolumn =1;
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    // Header of the Excel sheet
                    workSheet.Cells[1, (StartHeadercolumn)].Value = dt.Columns[j].ColumnName.ToString();
                    workSheet.Cells[1, (StartHeadercolumn)].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, (StartHeadercolumn)].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, (StartHeadercolumn)].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, (StartHeadercolumn)].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    Color colFromHex = System.Drawing.ColorTranslator.FromHtml("#B7DEE8");
                    workSheet.Cells[1, (StartHeadercolumn)].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    workSheet.Cells[1, (StartHeadercolumn)].Style.Fill.BackgroundColor.SetColor(colFromHex);
                    workSheet.Column(StartHeadercolumn).AutoFit();
                    StartHeadercolumn = StartHeadercolumn + 1;
                }

                int recordIndex = 2;
                foreach (DataRow row in dt.Rows)
                {
                    int StartDetailscolumnindex =1;
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        workSheet.Cells[recordIndex, (StartDetailscolumnindex)].Value =row[i].ToString()==null?"": row[i].ToString();
                      //  workSheet.Cells[recordIndex, (StartDetailscolumnindex)].Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                        workSheet.Cells[recordIndex, (StartDetailscolumnindex)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        workSheet.Cells[recordIndex, (StartDetailscolumnindex)].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[recordIndex, (StartDetailscolumnindex)].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[recordIndex, (StartDetailscolumnindex)].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[recordIndex, (StartDetailscolumnindex)].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                       // workSheet.Cells[recordIndex, (StartDetailscolumnindex)].Style.WrapText = true;
                        StartDetailscolumnindex = StartDetailscolumnindex + 1;
                    }
                    recordIndex++;
                }
            }
            else
            {
                workSheet.Cells[1, 1].Value = "No Record Found";
            }

            byte[] binary = excel.GetAsByteArray();

            return binary;
        }
    }
}
