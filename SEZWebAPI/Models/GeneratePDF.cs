using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
//using iTextSharp.tool.xml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;

namespace SEZWebAPI.Models
{
    public class GeneratePDF
    {
        public byte[] SalaryReimbursement(ReimbursementClaim _reimbuse)
        {
            string outputstr = "";
            decimal GrandExpAmount = 0; decimal teleAmount = 0; decimal fuelAmount = 0; decimal driverAmount = 0; decimal TravelAmount = 0; decimal OtherThanTravelAmt = 0;decimal OthTravlMember = 0;
            var i = 0;
            List<SqlParameter> param = new List<SqlParameter>()
                {
                    new SqlParameter() {ParameterName = "@empCode", SqlDbType =SqlDbType.NVarChar, Value= DBNull.Value },
                    new SqlParameter() {ParameterName = "@emailId", SqlDbType = SqlDbType.NVarChar, Value= DBNull.Value },
                    new SqlParameter() {ParameterName = "@domainId", SqlDbType =SqlDbType.NVarChar, Value= _reimbuse.CurrentUser }
                };

            DataTable dt = SAPHRConnection.ExecuteReader("GetEmployeeBasic", param);
            outputstr += "<table style='width: 100%; border-collapse: collapse; font-size:9pt; font-family:Calibri;' border='0'><tbody>" +
                        "<tr><td style='text-align:center;font-size-14pt;'><b>Annexure-II</b></td></tr>" +
                        "<tr><td style='text-align:center;'>Reimbursement Claim Form : " + _reimbuse.RequestId + "</td></tr><br/>" +
                        "<tr><td>Submitted Date : " + DateTime.Now.ToString("dd-MMM-yyyy") + "</td></tr>" +
                        "</tbody></table><br/>";
            outputstr += "<table style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt;' border='1' ><tbody><tr><td>";
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                outputstr += "<table style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt;' border='0'>" +
                            "<tbody>" +
                            "<tr>" +
                            "<td style='text-align: left;'>Name:" + dr["EmpName"] + "</td>" +
                            "<td style='text-align: center;'>Employee Code:" + dr["EmpCode"] + "</td>" +
                            "<td style='text-align: right;'></td>" +
                            "</tr><tr>" +
                            "<td style='text-align: left;'>Company:" + dr["CompanyCode"] + "-" + dr["CompanyName"] + "</td>" +
                            "<td style='text-align: center;'>Location:" + dr["EmpLocation"] + "</td>" +
                            "<td style='text-align: right;'>BU/Dept:" + dr["DeptName"].ToString().Replace("&", "&amp;") + "</td>" +
                            "</tr></tbody></table>";
            }
            outputstr += "</td></tr></tbody></table><br/>";

            #region other reimbusement
            if (_reimbuse.CommonBills.Count > 0)
            {
                var tel = _reimbuse.CommonBills.Where(x => x.ReimburseType == "T").ToList();
                if (tel.Count > 0)
                {
                    var objTel = tel.First();
                    outputstr += "<h4>Telephone Reimbursement</h4><table style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt; padding-bottom:10px;' border='0'><tbody><tr><td>Eligible Amount:" + objTel.DecAmount + "</td><td align='center'>Cumulative Declared: " + objTel.CumulativeDeclared + "</td><td align='right'> Balance Amount :" + (objTel.CumulativeDeclared - tel.Sum(x => x.BillAmount)) + "</td></tr></tbody></table>" +
                                        "<table style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt;' border='1'>" +
                                        "<thead>" +
                                        "<tr>" +
                                        "<td style='text-align: center;'>Sr No</td>" +
                                        "<td style='text-align: center;'>Date</td>" +
                                        "<td style='text-align: center;'>Bill No</td>" +
                                        "<td style='text-align: center;'>Service Provider</td>" +
                                        "<td style='text-align: center;'>Telephone Number</td>" +
                                        "<td style='text-align: center;'>Telephone Type</td>" +
                                        "<td style='text-align: center;'>Amount in Rs.</td>" +
                                        "</tr></thead><tbody>";
                    foreach (var item in tel)
                    {
                        i += 1;
                        outputstr += "<tr>" +
                                    "<td style='text-align: center;'>" + i + "</td>" +
                                    "<td style='text-align: center;'>" + item.BillDate.ToString("dd-MMM-yyyy") + "</td>" +
                                    "<td style='text-align: center;'>" + item.BillNumber + "</td>" +
                                    "<td style='text-align: center;'>" + item.VendorName + "</td>" +
                                    "<td style='text-align: center;'>" + item.TelephoneNo + "</td>" +
                                    "<td style='text-align: center;'>" + item.SubType + "</td>" +
                                    "<td style='text-align: right;'>" + item.BillAmount.ToString("#,##0.00") + "</td>" +
                                    "</tr>";
                        teleAmount += item.BillAmount;
                    }
                    outputstr += "<tr>" +
                                "<td colspan='6' style='text-align: right; border:none;'>SUB TOTAL</td>" +
                                "<td style='text-align: right;'>" + teleAmount.ToString("#,##0.00") + "</td>" +
                                "</tr></tbody></table>";
                }
                var fuel = _reimbuse.CommonBills.Where(x => x.ReimburseType == "A").ToList();
                if (fuel.Count > 0)
                {
                    var objfuel = fuel.First();
                    outputstr += "<h4>Fuel Reimbursement</h4><table style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt;padding-bottom:10px;' border='0'><tbody><tr><td>Eligible Amount:" + objfuel.DecAmount + "</td><td align='center'>Cumulative Declared: " + objfuel.CumulativeDeclared + "</td><td align='right'> Balance Amount :" + (objfuel.CumulativeDeclared - fuel.Sum(x => x.BillAmount)) + "</td></tr></tbody></table>" +
                                    "<table style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt;' border='1' >" +
                                    "<thead>" +
                                    "<tr>" +
                                    "<td style='text-align: center;'>Sr No</td>" +
                                    "<td style='text-align: center;'>Date</td>" +
                                    "<td style='text-align: center;'>Bill No</td>" +
                                    "<td style='text-align: center;'>Vendor Name</td>" +
                                    "<td style='text-align: center;'>Vehicle Number</td>" +
                                    "<td style='text-align: center;'>Nature Of Expence</td>" +
                                    "<td style='text-align: center;'>Amount in Rs.</td>" +
                                    "</tr></thead><tbody>";
                    i = 0;
                    foreach (var item in fuel)
                    {
                        i += 1;
                        outputstr += "<tr>" +
                                    "<td style='text-align: center;'>" + i + "</td>" +
                                    "<td style='text-align: center;'>" + item.BillDate.ToString("dd-MMM-yyyy") + "</td>" +
                                    "<td style='text-align: center;'>" + item.BillNumber + "</td>" +
                                    "<td style='text-align: center;'>" + item.VendorName + "</td>" +
                                    "<td style='text-align: center;'>" + item.VehicleNo + "</td>" +
                                    "<td style='text-align: center;'>" + item.SubType + "</td>" +
                                    "<td style='text-align: right;'>" + item.BillAmount.ToString("#,##0.00") + "</td>" +
                                    "</tr>";
                        fuelAmount += item.BillAmount;
                    }
                    outputstr += "<tr>" +
                                "<td colspan='6' style='text-align: right; border:none;'>SUB TOTAL</td>" +
                                "<td style='text-align: right;'>" + fuelAmount.ToString("#,##0.00") + "</td>" +
                                "</tr></tbody></table>";
                }
                var Driver = _reimbuse.CommonBills.Where(x => x.ReimburseType == "B").ToList();
                if (Driver.Count > 0)
                {
                    var objDrv = Driver.First();
                    outputstr += "<h4>Driver Reimbursement</h4><table style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt; padding-bottom:10px;' border='0'><tbody><tr><td>Eligible Amount:" + objDrv.DecAmount + "</td><td align='center'>Cumulative Declared: " + objDrv.CumulativeDeclared + "</td><td align='right'> Balance Amount :" + (objDrv.CumulativeDeclared - Driver.Sum(x => x.BillAmount)) + "</td></tr></tbody></table>" +
                                "<table style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt;' border='1' >" +
                                        "<thead>" +
                                        "<tr>" +
                                        "<td style='text-align: center;'>Sr No</td>" +
                                        "<td style='text-align: center;'>Date</td>" +
                                        "<td style='text-align: center;'>Bill No</td>" +
                                        "<td style='text-align: center;'>Driver Name</td>" +
                                        "<td style='text-align: center;'>Amount in Rs.</td>" +
                                        "</tr></thead><tbody>";
                    i = 0;
                    foreach (var item in Driver)
                    {
                        i += 1;
                        outputstr += "<tr>" +
                                    "<td style='text-align: center;'>" + i + "</td>" +
                                    "<td style='text-align: center;'>" + item.BillDate.ToString("dd-MMM-yyyy") + "</td>" +
                                    "<td style='text-align: center;'>" + item.BillNumber + "</td>" +
                                    "<td style='text-align: center;'>" + item.VendorName + "</td>" +
                                    "<td style='text-align: right;'>" + item.BillAmount.ToString("#,##0.00") + "</td>" +
                                    "</tr>";
                        driverAmount += item.BillAmount;
                    }
                    outputstr += "<tr>" +
                                "<td colspan='4' style='text-align: right; border:none;'>SUB TOTAL</td>" +
                                "<td style='text-align: right;'>" + driverAmount.ToString("#,##0.00") + "</td>" +
                                "</tr></tbody></table>";
                }
            }
            #endregion
            #region LTA Reimbusement
            if (_reimbuse.TravelReimburse.Count > 0)
            {
                var objLTA = _reimbuse.TravelReimburse.First();
                outputstr += "<h4>Travel Reimbursement</h4><table style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt; padding-bottom:10px;' border='0'><tbody><tr><td>Eligible Amount:" + objLTA.DecAmount + "</td><td align='center'>Cumulative Declared: " + objLTA.CumulativeDeclared + "</td><td align='right'> Balance Amount :" + (objLTA.CumulativeDeclared - _reimbuse.TravelReimburse.Sum(x => x.BillAmount)) + "</td></tr></tbody></table>" +
                    "<table style='width: 100%; border-collapse: collapse; font-family:Calibri;font-size:9pt;' border='1' >" +
                                    "<thead><tr>" +
                                    "<td colspan='4'>Dependents Travelling</td>" +
                                    "</tr><tr>" +
                                    "<td style='text-align: left;'>Sr No.</td>" +
                                    "<td style='text-align: left;'>Name</td>" +
                                    "<td style='text-align: left;'>Relationship</td>" +
                                    "<td style='text-align: left;'>Age</td>" +
                                    "</tr></thead><tbody>";
                i = 0;
                foreach (var vitem in _reimbuse.TravelMemberDetails)
                {
                    i += 1;
                    outputstr += "<tr>" +
                            "<td style='text-align: left;'>" + i + "</td>" +
                            "<td style='text-align: left;'>" + vitem.MemberName + "</td>" +
                            "<td style='text-align: left;'>" + vitem.Relation + "</td>" +
                            "<td style='text-align: left;'>" + vitem.Age + "</td>" +
                            "</tr>";
                }
                outputstr += "</tbody></table>";

                outputstr += "<br/>" +
                                "<table style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt;' border='1' >" +
                                "<thead><tr>" +
                                "<td style='text-align: left;'>Sr No</td>" +
                                "<td style='text-align: left;'>From Place</td>" +
                                "<td style='text-align: left;'>Places Travelled</td>" +
                                "<td style='text-align: left;'>Travel from Date</td>" +
                                "<td style='text-align: left;'>Travel to Date</td>" +
                                "<td style='text-align: left;'>Travel Mode</td>" +
                                "<td style='text-align: left;'>Travel Class</td>" +
                                "<td style='text-align: left;'>Document</td>" +
                                "<td style='text-align: left;'>Amount in Rs.</td>" +
                                "</tr></thead><tbody>";
                i = 0;
                foreach (var item in _reimbuse.TravelReimburse)
                {
                    i += 1;
                    outputstr += "<tr>" +
                                "<td style='text-align: center;'>" + i + "</td>" +
                                "<td style='text-align: left;'>" + item.PlaceFrom.Replace("&", "&amp;") + "</td>" +
                                "<td style='text-align: left;'>" + item.PlaceTo.Replace("&", "&amp;") + "</td>" +
                                "<td style='text-align: left;'>" + item.FromDate.ToString("dd-MMM-yyyy") + "</td>" +
                                "<td style='text-align: left;'>" + item.ToDate.ToString("dd-MMM-yyyy") + "</td>" +
                                "<td style='text-align: left;'>" + item.TravelMode + "</td>" +
                                "<td style='text-align: left;'>" + item.TravelClass + "</td>" +
                                "<td style='text-align: left;'>" + item.DocDetails + "</td>" +
                                "<td style='text-align: right;'>" + item.BillAmount + "</td></tr>";
                    TravelAmount += item.BillAmount;
                }
                outputstr += "<tr>" +
                                "<td colspan='8' style='text-align: right; border:none;'>SUB TOTAL</td>" +
                                "<td style='text-align: right;'>" + TravelAmount.ToString("#,##0.00") + "</td>" +
                                "</tr></tbody></table>";
            }
            #endregion
            #region LTA other than travelling reimbusement
            if (_reimbuse.OtherLTA.Count > 0)
            {
                var objOtherLTA = _reimbuse.OtherLTA.First();
                OthTravlMember = (_reimbuse.TravelMemberDetails.Count * 36000);
                outputstr += "<h4>Other Than Travel Reimbursement</h4><table style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt; padding-bottom:10px;' border='0'><tbody><tr><td>Eligible Amount:" + objOtherLTA.DecAmount + "</td><td align='center'>Cumulative Declared: " + objOtherLTA.CumulativeDeclared + "</td><td align='right'> Balance Amount :" + (objOtherLTA.CumulativeDeclared - _reimbuse.TravelReimburse.Sum(x => x.BillAmount)) + "</td></tr></tbody></table>" +
                    "<table style='width: 100%; border-collapse: collapse; font-family:Calibri;font-size:9pt;' border='1' >" +
                                    "<thead><tr>" +
                                    "<td colspan='5'>Claim Amount As Per Family Member</td>" +
                                    "</tr><tr>" +
                                    "<td style='text-align: left;'>Sr No.</td>" +
                                    "<td style='text-align: left;'>Name</td>" +
                                    "<td style='text-align: left;'>Relationship</td>" +
                                    "<td style='text-align: left;'>Age</td>" +
                                    "<td style='text-align: left;'>Eligible Amount</td>" +
                                    "</tr></thead><tbody>";
                i = 0;
                foreach (var vitem in _reimbuse.TravelMemberDetails)
                {
                    i += 1;
                    outputstr += "<tr>" +
                            "<td style='text-align: left;'>" + i + "</td>" +
                            "<td style='text-align: left;'>" + vitem.MemberName + "</td>" +
                            "<td style='text-align: left;'>" + vitem.Relation + "</td>" +
                            "<td style='text-align: left;'>" + vitem.Age + "</td>" +
                            "<td style='text-align: left;'>36000</td>" +
                            "</tr>";
                }
                outputstr += "<tr><td colspan='4'>Sub Total </td><td>" + OthTravlMember.ToString() + "</td></tr>";
                outputstr += "</tbody></table>";

                outputstr += "<br/>" +
                                "<table style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt;' border='1' >" +
                                "<thead><tr>" +
                                "<td colspan='10'>Claim Amount As Per Bills Submitted</td>" +
                                "</tr><tr>" +
                                "<td style='text-align: left;'>Sr No</td>" +
                                "<td style='text-align: left;'>Invoice No</td>" +
                                "<td style='text-align: left;'>Invoice Date</td>" +
                                "<td style='text-align: left;'>Vendor Name</td>" +
                                "<td style='text-align: left;'>Base Amount</td>" +
                                "<td style='text-align: left;'>GST Amount</td>" +
                                "<td style='text-align: left;'>Total Invoice Amount</td>" +
                                "<td style='text-align: left;'>GST Percentage</td>" +
                                "<td style='text-align: left;'>Payment Mode</td>" +
                                "<td style='text-align: left;'>Eligible Amount</td>" +
                                "</tr></thead><tbody>";
                i = 0;
                foreach (var item in _reimbuse.OtherLTA)
                {
                    i += 1;
                    outputstr += "<tr>" +
                                "<td style='text-align: center;'>" + i + "</td>" +
                                "<td style='text-align: left;'>" + item.InvoiceNo.Replace("&", "&amp;") + "</td>" +
                                "<td style='text-align: left;'>" + item.InvoiceDate.ToString("dd-MMM-yyyy") + "</td>" +
                                "<td style='text-align: left;'>" + item.VendorName.Replace("&", "&amp;") + "</td>" +
                                "<td style='text-align: left;'>" + item.BaseAmount + "</td>" +
                                "<td style='text-align: left;'>" + item.GstAmount + "</td>" +
                                "<td style='text-align: left;'>" + item.TotalInvAmt + "</td>" +
                                "<td style='text-align: left;'>" + item.GstPercentage + "</td>" +
                                "<td style='text-align: left;'>" + item.PaymentMode + "</td>" +
                                "<td style='text-align: right;'>" + item.BillAmount + "</td></tr>";
                    OtherThanTravelAmt += item.BillAmount;
                }
                outputstr += "<tr>" +
                                "<td colspan='9' style='text-align: right; border:none;'>SUB TOTAL</td>" +
                                "<td style='text-align: right;'>" + OtherThanTravelAmt.ToString("#,##0.00") + "</td>" +
                                "</tr></tbody></table>";
            }
            #endregion
            GrandExpAmount = teleAmount + fuelAmount + driverAmount + TravelAmount;
            if (_reimbuse.OtherLTA.Count > 0)
            {
                decimal LessAmt = 0;
                if (OthTravlMember < OtherThanTravelAmt)
                    LessAmt = OthTravlMember;
                else
                    LessAmt = OtherThanTravelAmt;
                outputstr += "<br/><table style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt;' border='1' >" +
                    "<thead><tr><td colspan='3' style='text-align: center;'>Grand Total</td></tr><tr><td style='text-align: left;'> As per Family Members </td>" +
                    "<td style='text-align: left;'>As per bills submitted</td>" +
                    "<td style='text-align: left;'>Eligible amount for LTA exemption (Whichever is lower)</td></tr></thead>" +
                    "<tbody>" +
                    "<tr>" +
                    "<td style='text-align: center;'>" + OthTravlMember.ToString("#,##0.00") + "</td>" +
                    "<td style='text-align: center;'>" + OtherThanTravelAmt.ToString("#,##0.00") + "</td>" +
                    "<td style='text-align: center;'>" + LessAmt.ToString("#,##0.00") + "</td>" +
                    "</tr></tbody></table>";
            } else {
                outputstr += "<br/><table style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt;' border='0' >" +
                                "<tbody>" +
                                "<tr>" +
                                "<td style='text-align: right; width: 80%;'>Grand TOTAL</td>" +
                                "<td style='text-align: right; width: 20%; border: 1px solid #000;'>" + GrandExpAmount.ToString("#,##0.00") + "</td>" +
                                "</tr></tbody></table>";
            }
            outputstr += "<br/><table style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt;' border='0'><tbody><tr>" +
                            "<td>I declare that all the details furnshed above are true and in the event of any claim getting rejected/enquiry by Tax Authorities, I will be held responsible for consequence if any.</td>" +
                            "</tr></tbody></table>";
            outputstr += "<br/><table style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt;' border='0'><tbody>" +
                            "<tr><td style='width: 80%;'></td><td style='width: 20%; border-bottom:1px dotted black;'></td></tr>" +
                            "<tr><td style='width: 80%;'></td><td style='text-align: center; width: 20%;'>(" + dt.Rows[0]["EmpName"] + ")</td></tr>" +
                            "</tbody></table>";
            try
            {
                using (MemoryStream stream = new MemoryStream())
                {
                    Document pdfDoc = new Document(PageSize.A4);
                    PdfWriter pdfWriter = PdfWriter.GetInstance(pdfDoc, stream);
                    pdfDoc.Open();
                    XMLWorkerHelper.GetInstance().ParseXHtml(pdfWriter, pdfDoc, new StringReader(outputstr));
                    pdfDoc.Close();
                    return stream.ToArray();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public byte[] GetSRReportPDF(string inputStr)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                Document pdfDoc = new Document(PageSize.A3);
                PdfWriter pdfWriter = PdfWriter.GetInstance(pdfDoc, stream);
                pdfDoc.Open();
                XMLWorkerHelper.GetInstance().ParseXHtml(pdfWriter, pdfDoc, new StringReader(inputStr));
                pdfDoc.Close();
                return stream.ToArray();
            }
        }

        public byte[] ExpenseReimbursement(ClsExpenseReimbursement _ExpRModel, List<ClsManageRequestDetails> ManageRequestDetails)
        {
            //decimal MobileReimbusementTotal = 0;
            //decimal ConveyanceReimbusementTotal = 0;
            //decimal OtherReimbusementTotal = 0;
            string outputstr = "";
            string outputHeader = "";
            //string GrandTotalAmount = string.Empty;
            string GrandTotalAmountInWord = string.Empty;
            //decimal GrandExpAmount = 0;

            string InitiatorName = string.Empty;
            string Approver1NameDate = string.Empty;
            string Approver2NameDate = string.Empty;

            // var lstPreparedBy = ManageRequestDetails.Where(x => x.UserType == "Initiator").ToList();

            var lstInitiator = ManageRequestDetails.Where(x => x.UserType == "Initiator").ToList();
            if (lstInitiator != null && lstInitiator.Count > 0)
            {
                InitiatorName = lstInitiator[0].Name;
            }
            
            var lstApprover1 = ManageRequestDetails.Where(x => x.UserType == "Approver1").ToList();
            if(lstApprover1 != null && lstApprover1.Count > 0)
            {
                Approver1NameDate = lstApprover1[0].SubmittedDate + "<br/>Approved By<br/>" + lstApprover1[0].Name;
            }
            
            var lstApprover2 = ManageRequestDetails.Where(x => x.UserType == "Approver2").ToList();
            if (lstApprover2 != null && lstApprover2.Count > 0)
            {
                Approver2NameDate = lstApprover2[0].SubmittedDate + "<br/>Approved By<br/>" + lstApprover2[0].Name;
            }

            var i = 0;
            #region Mobile reimbusement
            if (_ExpRModel != null && _ExpRModel.lstMobileReimbursement != null &&
                _ExpRModel.lstMobileReimbursement.Count > 0)
            {
                var nMobileReimbursement = _ExpRModel.lstMobileReimbursement.Where(m => m.IsAccepted == true).ToList();

                if (nMobileReimbursement != null && nMobileReimbursement.Count > 0)
                {
                    outputstr += "<h4 style=' font-family:Calibri;'>Mobile(IOCP) Reimbursement</h4><table style='width: 100%; border-collapse: collapse; font-family:Calibri unicode ms; font-size:9pt;' border='1px solid'>" +
                                       "<thead>" +
                                        "<tr>" +
                                        "<td style='text-align: center;'>Sr No.</td>" +
                                        "<td style='text-align: center;'>Month</td>" +
                                        "<td style='text-align: center;'>Date</td>" +
                                        "<td style='text-align: center;'>Bill No</td>" +
                                        "<td style='text-align: center;'>Remarks</td>" +
                                        "<td style='text-align: center;'>Amount(Rs.)</td>" +
                                        "</tr></thead><tbody>";


                    foreach (var item in nMobileReimbursement)
                    {
                        i += 1;
                        outputstr += "<tr>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + i + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.Month + " - " + item.Year + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.BillDate + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.BillNumber.ToString() + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.Remarks.Replace("&", "&amp;") + "</td>" +
                                    "<td style='text-align: right;border : 1px solid;'>" + item.ApprovedAmount.ToString("#,##0.00") + "</td>" +
                                    "</tr>";

                       // MobileReimbusementTotal += item.ApprovedAmount;
                    }
                    /*"<td style='text-align: right;'>" + teleAmount.ToString("#,##0.00") + "</td>" +*/
                    outputstr += "<tr>" +
                                "<td colspan='5' style='text-align: right; border:none;padding-right:5px;'><b>SUB TOTAL</b></td>" +
                                "<td style='text-align: right;'>" + _ExpRModel.AmountTotalMobR.ToString("#,##0.00") + "</td>" +
                                "</tr></tbody></table>";
                }
            }
            #endregion


            #region Conveyance Reimbusement
            if (_ExpRModel != null && _ExpRModel.lstConveyanceReimbursement != null &&
                _ExpRModel.lstConveyanceReimbursement.Count > 0)
            {

                var nConveyanceReimbursement = _ExpRModel.lstConveyanceReimbursement.Where(m => m.IsAccepted == true).ToList();
                if (nConveyanceReimbursement != null && nConveyanceReimbursement.Count > 0)
                {
                    outputstr += "<h4 style=' font-family:Calibri;'>Conveyance Reimbursement</h4><table style='width: 100%; border-collapse: collapse; font-family:Calibri unicode ms; font-size:9pt;' border='1px solid'>" +
                                       "<thead>" +
                                      "<tr>" +
                                      "<td style='text-align: center;'>Sr No.</td>" +
                                      "<td style='text-align: center;'>Date</td>" +
                                      "<td style='text-align: center;'>Bill No</td>" +
                                      "<td style='text-align: center;'>Vehicle Type</td>" +
                                      "<td style='text-align: center;'>Distance In Kms</td>" +
                                      "<td style='text-align: center;'>Remarks</td>" +
                                      "<td style='text-align: center;'>Amount(Rs.)</td>" +
                                      "</tr></thead><tbody>";

                    foreach (var item in nConveyanceReimbursement)
                    {
                        i += 1;
                        outputstr += "<tr>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + i + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.JourneyDate + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.BillNumber.ToString() + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.VehicleReimTypeName + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.DistanceInKm + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.Remarks.Replace("&", "&amp;") + "</td>" +
                                    "<td style='text-align: right;border : 1px solid;'>" + item.ApprovedAmount.ToString("#,##0.00") + "</td>" +
                                    "</tr>";
                    }
                    outputstr += "<tr>" +
                                "<td colspan='6' style='text-align: right; border:none;padding-right:5px;'><b>SUB TOTAL</b></td>" +
                                "<td style='text-align: right;'>" + _ExpRModel.AmountTotalConR.ToString("#,##0.00") + "</td>" +
                                "</tr></tbody></table>";
                }
            }
            #endregion


            #region Other Reimbusement
            if (_ExpRModel != null && _ExpRModel.lstOtherReimbursement != null
                && _ExpRModel.lstOtherReimbursement.Count > 0)
            {
                var nOtherReimbursement = _ExpRModel.lstOtherReimbursement.Where(m => m.IsAccepted == true).ToList();
                if (nOtherReimbursement != null && nOtherReimbursement.Count > 0)
                {
                    outputstr += "<h4 style=' font-family:Calibri;'>Other Reimbursement</h4><table style='width: 100%; border-collapse: collapse; font-family:Calibri unicode ms; font-size:9pt;' border='1px solid'>" +
                                       "<thead>" +
                                      "<tr>" +
                                      "<td style='text-align: center;'>Sr No.</td>" +
                                      "<td style='text-align: center;'>Reimburse Type</td>" +
                                      "<td style='text-align: center;'>Date</td>" +
                                      "<td style='text-align: center;'>Bill No</td>" +
                                      "<td style='text-align: center;'>Remarks</td>" +
                                      "<td style='text-align: center;'>Amount(Rs.)</td>" +
                                      "</tr></thead><tbody>";

                    foreach (var item in nOtherReimbursement)
                    {
                        //.Replace("(", " ").Replace(")", " ")
                        i += 1;
                        outputstr += "<tr>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + i + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.VehicleReimTypeName + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.BillDate + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.BillNumber.ToString() + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.Remarks.Replace("&", "&amp;")+ "</td>" +
                                    "<td style='text-align: right;border : 1px solid;'>" + item.ApprovedAmount.ToString("#,##0.00") + "</td>" +
                                    "</tr>";

                       // OtherReimbusementTotal += item.ApprovedAmount;
                    }
                    /*"<td style='text-align: right;'>" + teleAmount.ToString("#,##0.00") + "</td>" +*/
                    outputstr += "<tr>" +
                                "<td colspan='5' style='text-align: right; border:none;padding-right:5px;'><b>SUB TOTAL</b></td>" +
                                "<td style='text-align: right;'>" + _ExpRModel.AmountTotalOthR.ToString("#,##0.00") + "</td>" +
                                "</tr></tbody></table>";
                }
            }
            #endregion


            //GrandExpAmount = OtherReimbusementTotal + ConveyanceReimbusementTotal + MobileReimbusementTotal;
            outputstr += "<br/><table style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt;' border='0' >" +
                            "<tbody>" +
                            "<tr>" +
                            "<td style='text-align: right; width: 80%;padding-right:5px;font-family:Calibri;'><b>Grand TOTAL</b></td>" +
                            "<td style='text-align: right; width: 20%; border: 1px solid #000;'>" + _ExpRModel.GrandTotalAmount.ToString("#,##0.00") + "</td>" +
                            "</tr></tbody></table>";

            GrandTotalAmountInWord = DAL.ClsCommon.words(string.Format("{0:0.00}",_ExpRModel.GrandTotalAmount));

            //_ExpRModel.TotalAmount = GrandExpAmount.ToString("#,##0.00");
            outputHeader += @"<table style='width: 100%; border-collapse: collapse; font-size:9pt; font-family:Calibri;' border='0'>
<tbody><tr> <td>" + _ExpRModel.CompanyName + @"</td></tr> </tbody></table><br/><br/>";
            outputHeader += @"<table style='width: 100%; border-collapse: collapse; font-size:9pt; font-family:Calibri;' border='0'>
<tbody><tr><td style='text-align:center;'><b>REIMBURSEMENT CLAIM VOUCHER - " + _ExpRModel.RequestId + @"</b></td></tr><br/>
<tr><td>Date :" + DateTime.Now.ToString("dd-MMM-yyyy") + @" ,  Place : " + _ExpRModel.InitiatorPlace + @"</td></tr></tbody></table>";

            outputHeader += @"<table style='width: 100%; border-collapse: collapse; font-size:9pt; font-family:Calibri;' border='1'>
<tbody>
<tr>
<td style='font-size-14pt;border : 1px solid;width: 30%;height:40px; padding-left:10px;'>Paid to : </td>
<td style='font-size-14pt;border : 1px;padding-left:10px;' colspan='2'>" + InitiatorName + " - " + _ExpRModel.InitiatorEmpCode + @"</td></tr>
<tr>
<td style='font-size-14pt;border : 1px solid;height:40px; padding-left:10px;'>Cost Center : </td>
<td style='font-size-14pt;border : 1px solid;padding-left:10px;' colspan='2'>" + _ExpRModel.CostCenterCode + @"</td>
</tr>
<tr>
<td style='font-size-14pt;border : 1px solid;height:40px; padding-left:10px;'>Particular : </td>
<td style='font-size-14pt;border : 1px solid; padding-left:10px;'>Please Refer Table Below</td>
<td style='font-size-14pt;border : 1px solid; padding-left:10px;'>Amount(Rs.)</td>
</tr>
<tr>
<td style='font-size-14pt;border : 1px solid;height:40px; padding-left:10px;'>Amount In Words : </td>
<td style='font-size-14pt;border : 1px solid; padding-left:10px;'>" + GrandTotalAmountInWord + @"</td>
<td style='font-size-14pt;border : 1px solid; padding-left:10px;'>" + _ExpRModel.GrandTotalAmount.ToString("#,##0.00") + @"</td>
</tr>
<tr>
<td style='font-size-14pt;border : 1px solid;border-right: none;height:120px; padding-left:10px;'><br/>Prepared By <br/>" + InitiatorName + @"</td>
<td style='font-size-14pt;border : 1px solid;border-left: none;border-right: none; padding-left:10px;'>" + Approver1NameDate + @"</td>
<td style='font-size-14pt;border : 1px solid;border-left: none; padding-left:10px;'>" + Approver2NameDate + @"</td>
</tr>
</tbody>
</table><br/>";

            outputHeader += "<h4 style='font-family:Calibri;'>EXPENSE ACCOUNT HEAD</h4>";
            outputHeader += outputstr;
            try
            {
                using (MemoryStream stream = new MemoryStream())
                {
                    Document pdfDoc = new Document(PageSize.A4);
                    PdfWriter pdfWriter = PdfWriter.GetInstance(pdfDoc, stream);
                    pdfDoc.Open();
                    XMLWorkerHelper.GetInstance().ParseXHtml(pdfWriter, pdfDoc, new StringReader(outputHeader));
                    pdfDoc.Close();
                    return stream.ToArray();
                }

                //byte[] array = System.Text.Encoding.ASCII.GetBytes(outputstr);
                //return array;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public byte[] ExpenseMobileWithinLimitReimbursement(ClsExpenseReimbursement _ExpRModel)
        {
            string outputstr = "";
            string outputHeader = "";
            string GrandTotalAmountInWord = string.Empty;

            var i = 0;
            #region Mobile reimbusement
            if (_ExpRModel != null && _ExpRModel.lstMobileReimbursement != null &&
                _ExpRModel.lstMobileReimbursement.Count > 0)
            {
                    outputstr += "<h4 style=' font-family:Calibri;'>Mobile(IOCP) Reimbursement</h4><table style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt;' border='1px solid'>" +
                                       "<thead>" +
                                        "<tr>" +
                                        "<td style='text-align: center;'>Sr No.</td>" +
                                        "<td style='text-align: center;'>Month</td>" +
                                        "<td style='text-align: center;'>Date</td>" +
                                        "<td style='text-align: center;'>Bill No</td>" +
                                        "<td style='text-align: center;'>Remarks</td>" +
                                        "<td style='text-align: center;'>Amount(Rs.)</td>" +
                                        "</tr></thead><tbody>";


                    foreach (var item in _ExpRModel.lstMobileReimbursement)
                    {
                        i += 1;
                        outputstr += "<tr>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + i + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.Month + " - " + item.Year + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.BillDate + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.BillNumber.ToString() + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + Convert.ToString(item.Remarks) + "</td>" +
                                    "<td style='text-align: right;border : 1px solid;'>" + item.BillAmount.ToString("#,##0.00") + "</td>" +
                                    "</tr>";
                    }
                    outputstr += "<tr>" +
                                "<td colspan='5' style='text-align: right; border:none;padding-right:5px;'><b>SUB TOTAL</b></td>" +
                                "<td style='text-align: right;'>" + _ExpRModel.lstMobileReimbursement.Sum(x=>x.BillAmount).ToString("#,##0.00") + "</td>" +
                                "</tr></tbody></table>";
            }
            #endregion

        
            outputstr += "<br/><table style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt;' border='0' >" +
                            "<tbody>" +
                            "<tr>" +
                            "<td style='text-align: right; width: 80%;padding-right:5px;font-family:Calibri;'><b>Grand TOTAL</b></td>" +
                            "<td style='text-align: right; width: 20%; border: 1px solid #000;'>" + _ExpRModel.lstMobileReimbursement.Sum(x => x.BillAmount).ToString("#,##0.00") + "</td>" +
                            "</tr></tbody></table>";

            GrandTotalAmountInWord = DAL.ClsCommon.words(string.Format("{0:0.00}", _ExpRModel.lstMobileReimbursement.Sum(x => x.BillAmount)));

            //_ExpRModel.TotalAmount = GrandExpAmount.ToString("#,##0.00");
            outputHeader += @"<table style='width: 100%; border-collapse: collapse; font-size:9pt; font-family:Calibri;' border='0'>
            <tbody><tr> <td>" + _ExpRModel.CompanyName + @"</td></tr> </tbody></table><br/><br/>";

            outputHeader += @"<table style='width: 100%; border-collapse: collapse; font-size:9pt; font-family:Calibri;' border='0'>
                <tbody><tr><td style='text-align:center;'><b>REIMBURSEMENT CLAIM VOUCHER - " + _ExpRModel.RequestId + @"</b></td></tr><br/>
                <tr><td>Date :" + DateTime.Now.ToString("dd-MMM-yyyy") + @" ,  Place : " + _ExpRModel.InitiatorPlace + @"</td></tr></tbody></table>";

                            outputHeader += @"<table style='width: 100%; border-collapse: collapse; font-size:9pt; font-family:Calibri;' border='1'>
                <tbody>
                <tr>
                <td style='font-size-14pt;border : 1px solid;width: 30%;height:40px; padding-left:10px;'>Paid to : </td>
                <td style='font-size-14pt;border : 1px;padding-left:10px;' colspan='2'>" + _ExpRModel.InitiatorName + " - " + _ExpRModel.InitiatorEmpCode + @"</td></tr>
                <tr>
                <td style='font-size-14pt;border : 1px solid;height:40px; padding-left:10px;'>Cost Center : </td>
                <td style='font-size-14pt;border : 1px solid;padding-left:10px;' colspan='2'>" + _ExpRModel.CostCenterCode + @"</td>
                </tr>
                <tr>
                <td style='font-size-14pt;border : 1px solid;height:40px; padding-left:10px;'>Particular : </td>
                <td style='font-size-14pt;border : 1px solid; padding-left:10px;'>Please Refer Table Below</td>
                <td style='font-size-14pt;border : 1px solid; padding-left:10px;'>Amount(Rs.)</td>
                </tr>
                <tr>
                <td style='font-size-14pt;border : 1px solid;height:40px; padding-left:10px;'>Amount In Words : </td>
                <td style='font-size-14pt;border : 1px solid; padding-left:10px;'>" + GrandTotalAmountInWord + @"</td>
                <td style='font-size-14pt;border : 1px solid; padding-left:10px;'>" + _ExpRModel.lstMobileReimbursement.Sum(x => x.BillAmount).ToString("#,##0.00") + @"</td>
                </tr>
                <tr>
                <td style='font-size-14pt;border : 1px solid;height:80px; padding-left:10px;'><br/>Prepared By <br/>" + _ExpRModel.InitiatorName + @"</td>
                <td style='font-size-14pt;border : 1px solid;border-right: none; padding-left:10px;'>" + DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss") + @"</td>
                <td style='font-size-14pt;border : 1px solid;border-left: none; padding-left:10px;'></td>
                </tr>
                </tbody>
                </table><br/>";

            outputHeader += "<h4 style='font-family:Calibri;'>EXPENSE ACCOUNT HEAD</h4>";
            outputHeader += outputstr;
            try
            {
                using (MemoryStream stream = new MemoryStream())
                {
                    Document pdfDoc = new Document(PageSize.A4);
                    PdfWriter pdfWriter = PdfWriter.GetInstance(pdfDoc, stream);
                    pdfDoc.Open();
                    XMLWorkerHelper.GetInstance().ParseXHtml(pdfWriter, pdfDoc, new StringReader(outputHeader));
                    pdfDoc.Close();
                    return stream.ToArray();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public byte[] GetExpenseSelfApprovePDF(ClsExpenseReimbursement _ExpRModel)
        {
            string outputstr = "";
            string outputHeader = "";
            string GrandTotalAmountInWord = string.Empty;

            string InitiatorName = string.Empty;
            string Approver1NameDate = string.Empty;
            string Approver2NameDate = string.Empty;
            
            InitiatorName = _ExpRModel.InitiatorName;
            var i = 0;
            #region Mobile reimbusement
            if (_ExpRModel != null && _ExpRModel.lstMobileReimbursement != null &&
                _ExpRModel.lstMobileReimbursement.Count > 0)
            {
                var nMobileReimbursement = _ExpRModel.lstMobileReimbursement.Where(m=>m.BillAmount > 0).ToList();

                if (nMobileReimbursement != null && nMobileReimbursement.Count > 0)
                {
                    outputstr += "<h4 style=' font-family:Calibri;'>Mobile(IOCP) Reimbursement</h4><table style='width: 100%; border-collapse: collapse; font-family:Calibri unicode ms; font-size:9pt;' border='1px solid'>" +
                                       "<thead>" +
                                        "<tr>" +
                                        "<td style='text-align: center;'>Sr No.</td>" +
                                        "<td style='text-align: center;'>Month</td>" +
                                        "<td style='text-align: center;'>Date</td>" +
                                        "<td style='text-align: center;'>Bill No</td>" +
                                        "<td style='text-align: center;'>Remarks</td>" +
                                        "<td style='text-align: center;'>Amount(Rs.)</td>" +
                                        "</tr></thead><tbody>";


                    foreach (var item in nMobileReimbursement)
                    {
                        i += 1;
                        outputstr += "<tr>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + i + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.Month + " - " + item.Year + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.BillDate + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.BillNumber.ToString() + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.Remarks + "</td>" +
                                    "<td style='text-align: right;border : 1px solid;'>" + item.BillAmount.ToString("#,##0.00") + "</td>" +
                                    "</tr>";
                    }
                    
                    outputstr += "<tr>" +
                                "<td colspan='5' style='text-align: right; border:none;padding-right:5px;'><b>SUB TOTAL</b></td>" +
                                "<td style='text-align: right;'>" + _ExpRModel.lstMobileReimbursement.Sum(m=> m.BillAmount).ToString("#,##0.00") + "</td>" +
                                "</tr></tbody></table>";
                }
            }
            #endregion
            
            #region Conveyance Reimbusement
            if (_ExpRModel != null && _ExpRModel.lstConveyanceReimbursement != null &&
                _ExpRModel.lstConveyanceReimbursement.Count > 0)
            {
                var nConveyanceReimbursement = _ExpRModel.lstConveyanceReimbursement.Where(m => m.BillAmount > 0).ToList();
                if (nConveyanceReimbursement != null && nConveyanceReimbursement.Count > 0)
                {
                    outputstr += "<h4 style=' font-family:Calibri;'>Conveyance Reimbursement</h4><table style='width: 100%; border-collapse: collapse; font-family:Calibri unicode ms; font-size:9pt;' border='1px solid'>" +
                                       "<thead>" +
                                      "<tr>" +
                                      "<td style='text-align: center;'>Sr No.</td>" +
                                      "<td style='text-align: center;'>Date</td>" +
                                      "<td style='text-align: center;'>Bill No</td>" +
                                      "<td style='text-align: center;'>Vehicle Type</td>" +
                                      "<td style='text-align: center;'>Distance In Kms</td>" +
                                      "<td style='text-align: center;'>Remarks</td>" +
                                      "<td style='text-align: center;'>Amount(Rs.)</td>" +
                                      "</tr></thead><tbody>";

                    foreach (var item in nConveyanceReimbursement)
                    {
                        i += 1;
                        outputstr += "<tr>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + i + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.JourneyDate + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.BillNumber.ToString() + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.VehicleReimTypeName + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.DistanceInKm + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.Remarks.Replace("&", "&amp;") + "</td>" +
                                    "<td style='text-align: right;border : 1px solid;'>" + item.BillAmount.ToString("#,##0.00") + "</td>" +
                                    "</tr>";
                    }
                    outputstr += "<tr>" +
                                "<td colspan='6' style='text-align: right; border:none;padding-right:5px;'><b>SUB TOTAL</b></td>" +
                                "<td style='text-align: right;'>" + _ExpRModel.lstConveyanceReimbursement.Sum(m=>m.BillAmount).ToString("#,##0.00") + "</td>" +
                                "</tr></tbody></table>";
                }
            }
            #endregion
            
            #region Other Reimbusement
            if (_ExpRModel != null && _ExpRModel.lstOtherReimbursement != null
                && _ExpRModel.lstOtherReimbursement.Count > 0)
            {
                var nOtherReimbursement = _ExpRModel.lstOtherReimbursement.Where(m => m.BillAmount > 0).ToList();
                if (nOtherReimbursement != null && nOtherReimbursement.Count > 0)
                {
                    outputstr += "<h4 style=' font-family:Calibri;'>Other Reimbursement</h4><table style='width: 100%; border-collapse: collapse; font-family:Calibri unicode ms; font-size:9pt;' border='1px solid'>" +
                                       "<thead>" +
                                      "<tr>" +
                                      "<td style='text-align: center;'>Sr No.</td>" +
                                      "<td style='text-align: center;'>Reimburse Type</td>" +
                                      "<td style='text-align: center;'>Date</td>" +
                                      "<td style='text-align: center;'>Bill No</td>" +
                                      "<td style='text-align: center;'>Remarks</td>" +
                                      "<td style='text-align: center;'>Amount(Rs.)</td>" +
                                      "</tr></thead><tbody>";

                    foreach (var item in nOtherReimbursement)
                    {
                        i += 1;
                        outputstr += "<tr>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + i + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.VehicleReimTypeName + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.BillDate + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.BillNumber.ToString() + "</td>" +
                                    "<td style='text-align: center;border : 1px solid;'>" + item.Remarks + "</td>" +
                                    "<td style='text-align: right;border : 1px solid;'>" + item.BillAmount.ToString("#,##0.00") + "</td>" +
                                    "</tr>";

                        // OtherReimbusementTotal += item.ApprovedAmount;
                    }
                    /*"<td style='text-align: right;'>" + teleAmount.ToString("#,##0.00") + "</td>" +*/
                    outputstr += "<tr>" +
                                "<td colspan='5' style='text-align: right; border:none;padding-right:5px;'><b>SUB TOTAL</b></td>" +
                                "<td style='text-align: right;'>" + _ExpRModel.lstOtherReimbursement.Sum(m=>m.BillAmount).ToString("#,##0.00") + "</td>" +
                                "</tr></tbody></table>";
                }
            }
            #endregion
            decimal grandtotal = _ExpRModel.lstOtherReimbursement.Sum(m=>m.BillAmount) + _ExpRModel.lstConveyanceReimbursement.Sum(m=>m.BillAmount) + _ExpRModel.lstMobileReimbursement.Sum(m=>m.BillAmount);

            outputstr += "<br/><table style='width: 100%; border-collapse: collapse; font-family:Calibri; font-size:9pt;' border='0' >" +
                            "<tbody>" +
                            "<tr>" +
                            "<td style='text-align: right; width: 80%;padding-right:5px;font-family:Calibri;'><b>Grand TOTAL</b></td>" +
                            "<td style='text-align: right; width: 20%; border: 1px solid #000;'>" + grandtotal.ToString("#,##0.00") + "</td>" +
                            "</tr></tbody></table>";

            GrandTotalAmountInWord = DAL.ClsCommon.words(string.Format("{0:0.00}", grandtotal));
            
            outputHeader += @"<table style='width: 100%; border-collapse: collapse; font-size:9pt; font-family:Calibri;' border='0'>
            <tbody><tr> <td>" + _ExpRModel.CompanyName + @"</td></tr> </tbody></table><br/><br/>";
            outputHeader += @"<table style='width: 100%; border-collapse: collapse; font-size:9pt; font-family:Calibri;' border='0'>
            <tbody><tr><td style='text-align:center;'><b>REIMBURSEMENT CLAIM VOUCHER - " + _ExpRModel.RequestId + @"</b></td></tr><br/>
            <tr><td>Date :" + DateTime.Now.ToString("dd-MMM-yyyy") + @" ,  Place : " + _ExpRModel.InitiatorPlace + @"</td></tr></tbody></table>";

            outputHeader += @"<table style='width: 100%; border-collapse: collapse; font-size:9pt; font-family:Calibri;' border='1'>
            <tbody>
            <tr>
            <td style='font-size-14pt;border : 1px solid;width: 30%;height:40px; padding-left:10px;'>Paid to : </td>
            <td style='font-size-14pt;border : 1px;padding-left:10px;' colspan='2'>" + InitiatorName + " - " + _ExpRModel.InitiatorEmpCode + @"</td></tr>
            <tr>
            <td style='font-size-14pt;border : 1px solid;height:40px; padding-left:10px;'>Cost Center : </td>
            <td style='font-size-14pt;border : 1px solid;padding-left:10px;' colspan='2'>" + _ExpRModel.CostCenterCode + @"</td>
            </tr>
            <tr>
            <td style='font-size-14pt;border : 1px solid;height:40px; padding-left:10px;'>Particular : </td>
            <td style='font-size-14pt;border : 1px solid; padding-left:10px;'>Please Refer Table Below</td>
            <td style='font-size-14pt;border : 1px solid; padding-left:10px;'>Amount(Rs.)</td>
            </tr>
            <tr>
            <td style='font-size-14pt;border : 1px solid;height:40px; padding-left:10px;'>Amount In Words : </td>
            <td style='font-size-14pt;border : 1px solid; padding-left:10px;'>" + GrandTotalAmountInWord + @"</td>
            <td style='font-size-14pt;border : 1px solid; padding-left:10px;'>" + grandtotal.ToString("#,##0.00") + @"</td>
            </tr>
            <tr>
            <td style='font-size-14pt;border : 1px solid;border-right: none;height:120px; padding-left:10px;'><br/>Prepared By <br/>" + InitiatorName + @"</td>
            <td style='font-size-14pt;border : 1px solid;border-left: none;border-right: none; padding-left:10px;'>" + Approver1NameDate + @"</td>
            <td style='font-size-14pt;border : 1px solid;border-left: none; padding-left:10px;'>" + Approver2NameDate + @"</td>
            </tr>
            </tbody>
            </table><br/>";

            outputHeader += "<h4 style='font-family:Calibri;'>EXPENSE ACCOUNT HEAD</h4>";
            outputHeader += outputstr;
            try
            {
                using (MemoryStream stream = new MemoryStream())
                {
                    Document pdfDoc = new Document(PageSize.A4);
                    PdfWriter pdfWriter = PdfWriter.GetInstance(pdfDoc, stream);
                    pdfDoc.Open();
                    XMLWorkerHelper.GetInstance().ParseXHtml(pdfWriter, pdfDoc, new StringReader(outputHeader));
                    pdfDoc.Close();
                    return stream.ToArray();
                }

                //byte[] array = System.Text.Encoding.ASCII.GetBytes(outputstr);
                //return array;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}