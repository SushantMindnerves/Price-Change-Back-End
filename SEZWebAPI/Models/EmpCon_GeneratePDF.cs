using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
//using iTextSharp.tool.xml;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace SEZWebAPI.Models
{
    public class EmpCon_GeneratePDF
    {
        string LogoDSPath = ConfigurationManager.AppSettings["Logo_DigSign"].ToString();
        string BUHRSign = ConfigurationManager.AppSettings["EmpCon_BUHRSign"].ToString();
        //Emp Confirmation
        public byte[] EmpConfirmation_CommonPDF(EmpConfirmationModel _EmpConfiModel)
        {

            string outputstr = "";
            string outputHeader = "";
            string LogoPath = ConfigurationManager.AppSettings["LogoPath"].ToString();

            string EvaluationMatrixTbl = "< STYLE type='text/css'> .TblStyle{border-left: #000000 1px solid;border-right: #000000 1px solid;border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 73px;vertical-align: bottom;}</style>" +
                "<p style='margin-left:80px'>Evaluation Matrix (Applicable for DET/GET Employees only)</p>" +
                " <TABLE cellpadding = 0 cellspacing = 0 class='t1' align='center'>" +

         "<tr>" +
        "<td style='width:150px' class='tr5 td4'><P class='p11 ft16'>Average Score</P></td>" +
        "<td class='tr5 td5'><P class='p12 ft16'>Grade</P></td>" +
        "<td class='tr5 td6'><P class='p13 ft16'>%</P></td>" +
          "<td class='tr5 td6'><P class='p13 ft16'>Remarks</P></td>" +
    "</tr>" +
     "<tr>" +
        "<td class='tr3 td7 TblStyle'><P class='p14 ft11'>4.5 & above</P></td>" +
        "<td class='tr3 td8 TblStyle'><P class='p15 ft9'>A</P></td>" +
        "<td class='tr3 td9 TblStyle'><P class='p16 ft13'>10</P></td>" +
        "<td class='tr3 td9 TblStyle'><P class='p16 ft13'>Excellent</P></td>" +
    "</tr>" +
     "<tr>" +
        "<td class='tr3 td7 TblStyle' style=''><P class='p14 ft11'>3.5 & above</P></td>" +
        "<td class='tr3 td8 TblStyle'><P class='p15 ft9'>B</P></td>" +
        "<td class='tr3 td9 TblStyle'><P class='p16 ft13'>9</P></td>" +
        "<td class='tr3 td9 TblStyle'><P class='p16 ft13'>Very Good</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr3 td7 TblStyle'><P class='p14 ft11'>2.5 & above</P></td>" +
        "<td class='tr3 td8 TblStyle'><P class='p15 ft9'>C</P></td>" +
        "<td class='tr3 td9 TblStyle'><P class='p16 ft13'>8</P></td>" +
        "<td class='tr3 td9 TblStyle'><P class='p16 ft13'>Good</P></td>" +
    "</tr>" +
    "<tr >" +
        "<td class='tr3 td7 TblStyle'><P class='p14 ft11'>below 3.5</P></td>" +
        "<td class='tr3 td8 TblStyle'><P class='p15 ft9'>D & E</P></td>" +
        "<td class='tr3 td9 TblStyle'><P class='p16 ft13'>0</P></td>" +
        "<td class='tr3 td9 TblStyle' ><P class='p16 ft13'>Separation</P></td>" +
    "</tr>" +
         "</TABLE>" + "<BR/>";

            string DOJ = string.Empty;

            if (_EmpConfiModel.DATEOFJOINING != null)
            {
                DOJ = ((DateTime)_EmpConfiModel.DATEOFJOINING).ToString("dd/MM/yyyy");
            }
            else
            {
                DOJ = _EmpConfiModel.DATEOFJOINING.ToString();
            }

            if (_EmpConfiModel.RecoType == "1")
            {
                outputHeader += @" 
<HTML>
<HEAD>

           < STYLE type='text/css'>

body {margin-top: 0px;margin-left: 0px;}

#page_1 {position:relative; overflow: hidden;margin: 144px 0px 12px 113px;padding: 0px;border: none;width: 680px;}
#page_1 #id1_1 {border:none;margin: 3px 0px 0px 0px;padding: 0px;border:none;width: 680px;overflow: hidden;}
#page_1 #id1_2 {border:none;margin: 198px 0px 0px 147px;padding: 0px;border:none;width: 533px;overflow: hidden;}

#page_1 #p1dimg1 {position:absolute;top:0px;left:0px;z-index:-1;width:520px;height:115px;}
#page_1 #p1dimg1 #p1img1 {width:520px;height:115px;}

#page_2 {position:relative; overflow: hidden;margin: 144px 0px 12px 113px;padding: 0px;border: none;width: 680px;}
#page_2 #id2_1 {border:none;margin: 0px 0px 0px 0px;padding: 0px;border:none;width: 680px;overflow: hidden;}
#page_2 #id2_2 {border:none;margin: 638px 0px 0px 147px;padding: 0px;border:none;width: 533px;overflow: hidden;}

.dclr {clear:both;float:none;height:1px;margin:0px;padding:0px;overflow:hidden;}

.ft0{font: bold 19px 'Helvetica';line-height: 22px;}
.ft1{font: bold 19px 'Helvetica';line-height: 20px;}
.ft2{font: bold 19px 'Helvetica';line-height: 18px;}
.ft3{font: bold 19px 'Helvetica';line-height: 19px;}
.ft4{font: bold 11px 'Courier New';line-height: 14px;}
.ft5{font: bold 11px 'Courier New';line-height: 13px;}
.ft6{font: 11px 'Courier New';line-height: 13px;}
.ft7{font: 1px 'Courier New';line-height: 11px;}
.ft8{font: 11px 'Courier New';line-height: 11px;}
.ft9{font: 11px 'Courier New';line-height: 14px;}
.ft10{font: 1px 'Courier New';line-height: 1px;}
.ft11{font: 10px 'Courier New';line-height: 12px;}
.ft12{font: bold 11px 'Courier New';line-height: 11px;}
.ft13{font: bold 10px 'Courier New';line-height: 13px;}
.ft14{font: 8px 'Helvetica';line-height: 10px;}
.ft15{font: 8px 'Helvetica';margin-left: 3px;line-height: 10px;}
.ft16{font: bold 13px 'Helvetica';line-height: 16px;}
.ft17{font: bold 10px 'Courier New';line-height: 11px;}
.ft18{font: 1px 'Courier New';line-height: 10px;}
.ft19{font: 11px 'Courier New';line-height: 10px;}
.ft20{font: bold 10px 'Courier New';line-height: 10px;}
.ft21{font: 10px 'Courier New';line-height: 11px;}
.ft22{font: 8px 'Calibri';line-height: 10px;}

.p0{text-align: left;padding-left: 181px;margin-top: 0px;margin-bottom: 0px;}
.p1{text-align: left;padding-left: 225px;margin-top: 0px;margin-bottom: 0px;}
.p2{text-align: left;padding-left: 177px;margin-top: 0px;margin-bottom: 0px;}
.p3{text-align: left;padding-left: 195px;margin-top: 0px;margin-bottom: 0px;}
.p4{text-align: left;padding-left: 226px;margin-top: 0px;margin-bottom: 0px;}
.p5{text-align: left;padding-left: 3px;margin-top: 0px;margin-bottom: 0px;}
.p6{text-align: left;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p7{text-align: left;padding-left: 13px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p8{text-align: left;padding-left: 7px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p9{text-align: left;padding-left: 2px;margin-top: 29px;margin-bottom: 0px;}
.p10{text-align: left;padding-left: 2px;margin-top: 2px;margin-bottom: 0px;}
.p11{text-align: left;padding-left: 17px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p12{text-align: left;padding-left: 51px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p13{text-align: left;padding-left: 62px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p14{text-align: center;padding-left: 1px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p15{text-align: left;padding-left: 2px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p16{text-align: center;padding-right: 1px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p17{text-align: left;margin-top: 0px;margin-bottom: 0px;}
.p18{text-align: right;padding-right: 26px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p19{text-align: left;padding-left: 40px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p20{text-align: left;padding-left: 2px;margin-top: 26px;margin-bottom: 0px;}
.p21{text-align: left;padding-left: 2px;margin-top: 9px;margin-bottom: 0px;}
.p22{text-align: left;padding-left: 2px;padding-right: 102px;margin-top: 8px;margin-bottom: 0px;}
.p23{text-align: left;padding-left: 2px;margin-top: 11px;margin-bottom: 0px;}
.p24{text-align: left;padding-left: 2px;margin-top: 22px;margin-bottom: 0px;}
.p25{text-align: left;padding-left: 2px;margin-top: 15px;margin-bottom: 0px;}
.p26{text-align: left;padding-left: 2px;margin-top: 16px;margin-bottom: 0px;}

.td0{padding: 0px;margin: 0px;width: 116px;vertical-align: bottom;}
.td1{padding: 0px;margin: 0px;width: 143px;vertical-align: bottom;}
.td2{padding: 0px;margin: 0px;width: 123px;vertical-align: bottom;}
.td3{padding: 0px;margin: 0px;width: 122px;vertical-align: bottom;}
.td4{border-left: #000000 1px solid;border-right: #000000 1px solid;border-top: #000000 1px solid;border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 73px;vertical-align: bottom;background: #c0c0c0;}
.td5{border-right: #000000 1px solid;border-top: #000000 1px solid;border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 222px;vertical-align: bottom;background: #c0c0c0;}
.td6{border-right: #000000 1px solid;border-top: #000000 1px solid;border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 221px;vertical-align: bottom;background: #c0c0c0;}
.td7{border-left: #000000 1px solid;border-right: #000000 1px solid;padding: 0px;margin: 0px;width: 73px;vertical-align: bottom;}
.td8{border-right: #000000 1px solid;padding: 0px;margin: 0px;width: 222px;vertical-align: bottom;}
.td9{border-right: #000000 1px solid;padding: 0px;margin: 0px;width: 221px;vertical-align: bottom;}
.td10{border-left: #000000 1px solid;border-right: #000000 1px solid;border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 73px;vertical-align: bottom;}
.td11{border-right: #000000 1px solid;border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 222px;vertical-align: bottom;}
.td12{border-right: #000000 1px solid;border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 221px;vertical-align: bottom;}
.td13{border-left: #000000 1px solid;border-right: #000000 1px solid;border-top: #000000 1px solid;padding: 0px;margin: 0px;width: 73px;vertical-align: bottom;}
.td14{border-top: #000000 1px solid;padding: 0px;margin: 0px;width: 72px;vertical-align: bottom;}
.td15{border-right: #000000 1px solid;border-top: #000000 1px solid;padding: 0px;margin: 0px;width: 150px;vertical-align: bottom;}
.td16{border-right: #000000 1px solid;border-top: #000000 1px solid;padding: 0px;margin: 0px;width: 221px;vertical-align: bottom;}
.td17{padding: 0px;margin: 0px;width: 72px;vertical-align: bottom;}
.td18{border-right: #000000 1px solid;padding: 0px;margin: 0px;width: 150px;vertical-align: bottom;}
.td19{border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 72px;vertical-align: bottom;}
.td20{border-right: #000000 1px solid;border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 150px;vertical-align: bottom;}

.tr0{height: 14px;}
.tr1{height: 11px;}
.tr2{height: 16px;}
.tr3{height: 15px;}
.tr4{height: 17px;}
.tr5{height: 22px;}
.tr6{height: 10px;}

.t0{width: 504px;margin-left: 3px;margin-top: 18px;font: bold 11px 'Courier New';}
.t1{width: 519px;font: 11px 'Courier New';}
 .td_header{border-right: #000000 1px solid;border-top: #000000 1px solid;border-bottom: #000000 1px solid;}
.p_header{text-align:center;font: bold 19px;line-height:3px}
.p_Center{margin-left:78px}

.center { margin-left: auto; margin-right: auto;}
</STYLE>
</HEAD>

<BODY>


< DIV id='page_1'>

<DIV id='id1_1'>

<TABLE cellpadding=0 cellspacing=0 class='t0 center' style='border-right: #000000 1px solid;border-left: #000000 1px solid;border-top: #000000 1px solid;border-bottom: #000000 1px solid; width:200px;height:20px;' align='center'>
<TR>" +
"<TD class='td_header' ><IMG  src='" + LogoPath + "'/></TD>" +
"<TD  class='td_header' >" +
"<P class='p_header'>Employee Review</P>" +
"<P class='p_header' >- End of</P>" +
"<P class='p_header'>Probation/Training </P>" +
"<P class='p_header' >Suzlon Energy</P>" +
"<P class='p_header' >Limited</P>" +
"</TD>" +
"<TD  style='border-right: #000000 1px solid;border-top: #000000 1px solid;border-bottom: #000000 1px solid;text-align:center;font: bold 19px 'Helvetica''>ISO 9001:2000</TD>" +
"</TR>" +
"<TR>" +
"<TD><p>Print Date:" + DateTime.Now.ToString("dd/MM/yyyy") + "</p></TD>" +
"</TR>" +
"</Table>" +

"<TABLE cellpadding=0 cellspacing=0 class='t0' align='center'>" +
    "<TR>" +
    "<TD class='tr0 td0'><P class='p6 ft5'>Employee Name:</P></TD>" +
    "<TD class='tr0 td1'><P class='p7 ft6'>" + _EmpConfiModel.EMPNAME + "</P></TD>" +
    "<TD class='tr0 td2'><P class='p6 ft5'>Designation:</P></TD>	" +
    "<TD class='tr0 td3' ><P class='p8 ft6'>" + RemoveSPC( _EmpConfiModel.DESIGNATION) + "</P></TD>" +
    "</TR>" +

    "<TR>" +
        "<TD class='tr2 td0'><P class='p6 ft4'>Employee Code:</P></TD>" +
        "<TD class='tr2 td1'><P class='p7 ft9'>" + _EmpConfiModel.EMPLOYEENUMBER + "</P></TD>" +
        "<TD class='tr2 td2'><P class='p6 ft4'>Working Place:</P></TD>" +
        "<TD class='tr2 td3'><P class='p8 ft9'>" + _EmpConfiModel.EMPLOCATION + "</P></TD>" +
    " +</TR>" +
    "<tr>" +
        "<td class='tr2 td0'><P class='p6 ft4'>Grade:</P></td>" +
        "<td class='tr2 td1'><P class='p7 ft9'>" + _EmpConfiModel.GRADE + "</P></td>" +
        "<td class='tr2 td2'><P class='p6 ft10'>&nbsp;</P></td>" +
        "<td class='tr2 td3'><P class='p6 ft10'>&nbsp;</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr2 td0'><P class='p6 ft4'>Department:</P></td>" +
        "<td class='tr2 td1'><P class='p7 ft9'>" + _EmpConfiModel.DEPARTMENT + "</P></td>" +
        "<td class='tr2 td2'><P class='p6 ft4'>Company :</P></td>" +
        "<td class='tr2 td3'><P class='p8 ft9'>" + _EmpConfiModel.COMPANYNAME + "</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr2 td0'><P class='p6 ft4'>Date Of Joining:</P></td>" +
        "<td class='tr2 td1'><P class='p7 ft9'>" + DOJ + "</P></td>" +
        "<td class='tr2 td2'><P class='p6 ft4'>Employee Status:</P></td>" +
        "<td class='tr2 td3'><P class='p8 ft9'>" + _EmpConfiModel.EMPSTATUS + "</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr3 td0'><P class='p6 ft4'>Immediate</P></td>" +
        "<td class='tr3 td1'><P class='p7 ft11'>" + _EmpConfiModel.REPORTINGMANAGERNAME + "</P></td>" +
        "<td class='tr3 td2'><P class='p6 ft4'>Due Date Of</P></td>" +
        "<td class='tr3 td3'><P class='p8 ft9'>" + ((DateTime)_EmpConfiModel.DueDate).AddDays(1).ToString("dd/MM/yyyy") + "</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr1 td0'><P class='p6 ft12'>Supervisor:</P></td>" +
        "<td class='tr1 td1'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td2'><P class='p6 ft12'>Confirmation:</P></td>" +
        "<td class='tr1 td3'><P class='p6 ft7'>&nbsp;</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr4 td0'><P class='p6 ft4'>Gross:</P></td>" +
        "<td class='tr4 td1'><P class='p7 ft9'>" + _EmpConfiModel.GrossSal + "</P></td>" +
        "<td class='tr4 td2'><P class='p6 ft13'>BU HR Coordinator:</P></td>" +
        "<td class='tr4 td3'><P class='p8 ft11'>" + _EmpConfiModel.BUHRNAME + "</P></td>" +
    "</tr>" +
    "</TABLE>" +

    "" + EvaluationMatrixTbl + "" +

    "<TABLE cellpadding = 0 cellspacing = 0 class='t1' align='center'>" +
    "<tr>" +
        "<td class='tr5 td4'><P class='p11 ft16'>Sr.No.</P></td>" +
        "<td class='tr5 td5'><P class='p12 ft16'>Evalution Criterion</P></td>" +
        "<td class='tr5 td6'><P class='p13 ft16'>Manager Score</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr3 td7'><P class='p14 ft11'>1.</P></td>" +
        "<td class='tr3 td8'><P class='p15 ft9'>Grasping Ability: Grasp Of Work</P></td>" +
        "<td class='tr3 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[0].Marks_Desc + "</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td11'><P class='p15 ft8'>Related Concepts and Terms</P></td>" +
        "<td class='tr1 td12'><P class='p16 ft17'></P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr0 td7'><P class='p14 ft11'>2.</P></td>" +
        "<td class='tr0 td8'><P class='p15 ft9'>Suzlon Values: Knowledge and</P></td>" +
        "<td class='tr0 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[1].Marks_Desc + "</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td11'><P class='p15 ft8'>understanding of Suzlon Values</P></td>" +
        "<td class='tr1 td12'><P class='p16 ft17'></P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr3 td7'><P class='p14 ft11'>3.</P></td>" +
        "<td class='tr3 td8'><P class='p15 ft9'>Team player: Shows a genuine</P></td>" +
        "<td class='tr3 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[2].Marks_Desc + "</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td8'><P class='p15 ft8'>intention to work cooperatively</P></td>" +
        "<td class='tr1 td9'><P class='p16 ft17'></P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr6 td7'><P class='p6 ft18'>&nbsp;</P></td>" +
        "<td class='tr6 td8'><P class='p15 ft19'>withothers to be a part of the</P></td>" +
        "<td class='tr6 td9'><P class='p16 ft20'></P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td8'><P class='p15 ft21'>team, to work together as opposed</P></td>" +
        "<td class='tr1 td9'><P class='p6 ft7'>&nbsp;</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td8'><P class='p15 ft8'>toworking</P></td>" +
        "<td class='tr1 td9'><P class='p6 ft7'>&nbsp;</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td11'><P class='p15 ft8'>individually/competitively</P></td>" +
        "<td class='tr1 td12'><P class='p6 ft7'>&nbsp;</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr0 td7'><P class='p14 ft11'>4.</P></td>" +
        "<td class='tr0 td8'><P class='p15 ft11'>Customer Focus: Displays a desire</P></td>" +
        "<td class='tr0 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[3].Marks_Desc + "</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td8'><P class='p15 ft8'>and understanding of</P></td>" +
        "<td class='tr1 td9'><P class='p16 ft17'></P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td8'><P class='p15 ft8'>theimportance to service the</P></td>" +
        "<td class='tr1 td9'><P class='p6 ft7'>&nbsp;</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td11'><P class='p15 ft8'>customer</P></td>" +
        "<td class='tr1 td12'><P class='p6 ft7'>&nbsp;</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr0 td7'><P class='p14 ft11'>5.</P></td>" +
        "<td class='tr0 td8'><P class='p15 ft9'>Functional Knowledge: Possesses</P></td>" +
        "<td class='tr0 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[4].Marks_Desc + "</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td8'><P class='p15 ft8'>the required</P></td>" +
        "<td class='tr1 td9'><P class='p16 ft17'></P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td8'><P class='p15 ft21'>functional/technicalknowledge to</P></td>" +
        "<td class='tr1 td9'><P class='p6 ft7'>&nbsp;</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr6 td7'><P class='p6 ft18'>&nbsp;</P></td>" +
        "<td class='tr6 td8'><P class='p15 ft19'>do the job at a high level of</P></td>" +
        "<td class='tr6 td9'><P class='p6 ft18'>&nbsp;</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td11'><P class='p15 ft8'>accomplishment</P></td>" +
        "<td class='tr1 td12'><P class='p6 ft7'>&nbsp;</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr3 td7'><P class='p14 ft11'>6.</P></td>" +
        "<td class='tr3 td8'><P class='p15 ft11'>Organizing Skills : Is Organized</P></td>" +
        "<td class='tr3 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[5].Marks_Desc + "</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td11'><P class='p15 ft8'>in one's Work</P></td>" +
        "<td class='tr1 td12'><P class='p16 ft17'></P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr3 td7'><P class='p14 ft11'>7.</P></td>" +
        "<td class='tr3 td8'><P class='p15 ft9'>Time Management: Uses time</P></td>" +
        "<td class='tr3 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[6].Marks_Desc + "</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr6 td7'><P class='p6 ft18'>&nbsp;</P></td>" +
        "<td class='tr6 td8'><P class='p15 ft19'>effectively/efficiently</P></td>" +
        "<td class='tr6 td9'><P class='p16 ft20'></P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td11'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td12'><P class='p16 ft17'></P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr3 td7'><P class='p14 ft11'>8.</P></td>" +
        "<td class='tr3 td8'><P class='p15 ft9'>Problem Solving Skills: Has the</P></td>" +
        "<td class='tr3 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[7].Marks_Desc + "</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td8'><P class='p15 ft21'>ability to visualize, articulate</P></td>" +
        "<td class='tr1 td9'><P class='p16 ft17'></P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td11'><P class='p15 ft8'>andapply logical thinking</P></td>" +
        "<td class='tr1 td12'><P class='p6 ft7'>&nbsp;</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr0 td7'><P class='p14 ft11'>9.</P></td>" +
        "<td class='tr0 td8'><P class='p15 ft11'>Communication: Has the ability to</P></td>" +
        "<td class='tr0 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[8].Marks_Desc + "</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td8'><P class='p15 ft8'>transmit and receive</P></td>" +
        "<td class='tr1 td9'><P class='p16 ft17'></P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td8'><P class='p15 ft21'>informationclearly & communicate</P></td>" +
        "<td class='tr1 td9'><P class='p6 ft7'>&nbsp;</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td11'><P class='p15 ft8'>effectively</P></td>" +
        "<td class='tr1 td12'><P class='p6 ft7'>&nbsp;</P></td>" +
    "</tr>" +
    "</TABLE>" +

    "</DIV>" +
    "< DIV id='page_2'>" +


    "<DIV id = 'id2_1' >" +
    "<TABLE cellpadding=0 cellspacing=0 class='t1' align='center'>" +
    "<tr>" +
        "<td class='tr3 td13'><P class='p18 ft9'>10.</P></td>" +
        "<td class='tr3 td14'><P class='p15 ft9'>Discipline</P></td>" +
        "<td class='tr3 td15'><P class='p6 ft10'>&nbsp;</P></td>" +
        "<td class='tr3 td16'><P class='p19 ft4'>" + _EmpConfiModel.lstEvaluationCriteria[9].Marks_Desc + "</P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td17'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td18'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td9'><P class='p16 ft17'></P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td19'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td20'><P class='p6 ft7'>&nbsp;</P></td>" +
        "<td class='tr1 td12'><P class='p16 ft17'></P></td>" +
    "</tr>" +
    "<tr>" +
        "<td class='tr3 td10'><P class='p18 ft9'>11.</P></td>" +
        "<td class='tr3 td19'><P class='p15 ft9'>Additional</P></td>" +
        "<td class='tr3 td20'><P class='p6 ft9'>Comments:</P></td>" +
        "<td class='tr3 td12'><P class='p16 ft13'>" + _EmpConfiModel.AdditionalComments + "</P></td>" +
    "</tr>" +
    "</TABLE>" +
    "< P class='p20 ft4 p_Center'>Average Score: " + _EmpConfiModel.TotalAverageMarks + "</P>" +
    "<P class='p21 ft4 p_Center'>Recommended for confirmation:</P>" +
    "<P class='p22 ft9 p_Center'>Recommended for Extension of Probation/Training for a period of 3/6 <NOBR>months-Extension</NOBR> Given upto:</P>" +
    "<P class='p24 ft4 p_Center'>Declaration :</P>" +
    "<P class='p25 ft9 p_Center'>I have completed the evaluation process of the employee and have taken inputs from the</P>" +
    "<P class='p10 ft9 p_Center'>functional manager of the employee (wherever applicable) and my manager. Accept</P>" +
    "<P class='p26 ft4 p_Center'>List of Apporvers :</P>" +
    "<P class='p25 ft9 p_Center'>" + _EmpConfiModel.BUHRNAME + "</P>" +
    "</DIV>" +
    "</DIV>" +
    "<DIV id='id2_2'>" +
    "</DIV>" +
    "</DIV>" +
    "</BODY>" +
    "</HTML>";

            }
            else if (_EmpConfiModel.RecoType == "2")
            {
                DateTime DueDate = Convert.ToDateTime(_EmpConfiModel.DueDate);
                DateTime ExtendatedDate = DueDate.AddMonths(3);
                // ExtendatedDate = ExtendatedDate.AddDays(1);
                _EmpConfiModel.ExtendDate = ExtendatedDate;

                outputHeader += @" 
<HTML>
<HEAD>

           < STYLE type='text/css'>

body {margin-top: 0px;margin-left: 0px;}

#page_1 {position:relative; overflow: hidden;margin: 144px 0px 12px 113px;padding: 0px;border: none;width: 680px;}
#page_1 #id1_1 {border:none;margin: 3px 0px 0px 0px;padding: 0px;border:none;width: 680px;overflow: hidden;}
#page_1 #id1_2 {border:none;margin: 198px 0px 0px 147px;padding: 0px;border:none;width: 533px;overflow: hidden;}

#page_1 #p1dimg1 {position:absolute;top:0px;left:0px;z-index:-1;width:520px;height:115px;}
#page_1 #p1dimg1 #p1img1 {width:520px;height:115px;}

#page_2 {position:relative; overflow: hidden;margin: 144px 0px 12px 113px;padding: 0px;border: none;width: 680px;}
#page_2 #id2_1 {border:none;margin: 0px 0px 0px 0px;padding: 0px;border:none;width: 680px;overflow: hidden;}
#page_2 #id2_2 {border:none;margin: 638px 0px 0px 147px;padding: 0px;border:none;width: 533px;overflow: hidden;}

.dclr {clear:both;float:none;height:1px;margin:0px;padding:0px;overflow:hidden;}

.ft0{font: bold 19px 'Helvetica';line-height: 22px;}
.ft1{font: bold 19px 'Helvetica';line-height: 20px;}
.ft2{font: bold 19px 'Helvetica';line-height: 18px;}
.ft3{font: bold 19px 'Helvetica';line-height: 19px;}
.ft4{font: bold 11px 'Courier New';line-height: 14px;}
.ft5{font: bold 11px 'Courier New';line-height: 13px;}
.ft6{font: 11px 'Courier New';line-height: 13px;}
.ft7{font: 1px 'Courier New';line-height: 11px;}
.ft8{font: 11px 'Courier New';line-height: 11px;}
.ft9{font: 11px 'Courier New';line-height: 14px;}
.ft10{font: 1px 'Courier New';line-height: 1px;}
.ft11{font: 10px 'Courier New';line-height: 12px;}
.ft12{font: bold 11px 'Courier New';line-height: 11px;}
.ft13{font: bold 10px 'Courier New';line-height: 13px;}
.ft14{font: 8px 'Helvetica';line-height: 10px;}
.ft15{font: 8px 'Helvetica';margin-left: 3px;line-height: 10px;}
.ft16{font: bold 13px 'Helvetica';line-height: 16px;}
.ft17{font: bold 10px 'Courier New';line-height: 11px;}
.ft18{font: 1px 'Courier New';line-height: 10px;}
.ft19{font: 11px 'Courier New';line-height: 10px;}
.ft20{font: bold 10px 'Courier New';line-height: 10px;}
.ft21{font: 10px 'Courier New';line-height: 11px;}
.ft22{font: 8px 'Calibri';line-height: 10px;}

.p0{text-align: left;padding-left: 181px;margin-top: 0px;margin-bottom: 0px;}
.p1{text-align: left;padding-left: 225px;margin-top: 0px;margin-bottom: 0px;}
.p2{text-align: left;padding-left: 177px;margin-top: 0px;margin-bottom: 0px;}
.p3{text-align: left;padding-left: 195px;margin-top: 0px;margin-bottom: 0px;}
.p4{text-align: left;padding-left: 226px;margin-top: 0px;margin-bottom: 0px;}
.p5{text-align: left;padding-left: 3px;margin-top: 0px;margin-bottom: 0px;}
.p6{text-align: left;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p7{text-align: left;padding-left: 13px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p8{text-align: left;padding-left: 7px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p9{text-align: left;padding-left: 2px;margin-top: 29px;margin-bottom: 0px;}
.p10{text-align: left;padding-left: 2px;margin-top: 2px;margin-bottom: 0px;}
.p11{text-align: left;padding-left: 17px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p12{text-align: left;padding-left: 51px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p13{text-align: left;padding-left: 62px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p14{text-align: center;padding-left: 1px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p15{text-align: left;padding-left: 2px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p16{text-align: center;padding-right: 1px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p17{text-align: left;margin-top: 0px;margin-bottom: 0px;}
.p18{text-align: right;padding-right: 26px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p19{text-align: left;padding-left: 40px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p20{text-align: left;padding-left: 2px;margin-top: 26px;margin-bottom: 0px;}
.p21{text-align: left;padding-left: 2px;margin-top: 9px;margin-bottom: 0px;}
.p22{text-align: left;padding-left: 2px;padding-right: 102px;margin-top: 8px;margin-bottom: 0px;}
.p23{text-align: left;padding-left: 2px;margin-top: 11px;margin-bottom: 0px;}
.p24{text-align: left;padding-left: 2px;margin-top: 22px;margin-bottom: 0px;}
.p25{text-align: left;padding-left: 2px;margin-top: 15px;margin-bottom: 0px;}
.p26{text-align: left;padding-left: 2px;margin-top: 16px;margin-bottom: 0px;}

.td0{padding: 0px;margin: 0px;width: 116px;vertical-align: bottom;}
.td1{padding: 0px;margin: 0px;width: 143px;vertical-align: bottom;}
.td2{padding: 0px;margin: 0px;width: 123px;vertical-align: bottom;}
.td3{padding: 0px;margin: 0px;width: 122px;vertical-align: bottom;}
.td4{border-left: #000000 1px solid;border-right: #000000 1px solid;border-top: #000000 1px solid;border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 73px;vertical-align: bottom;background: #c0c0c0;}
.td5{border-right: #000000 1px solid;border-top: #000000 1px solid;border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 222px;vertical-align: bottom;background: #c0c0c0;}
.td6{border-right: #000000 1px solid;border-top: #000000 1px solid;border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 221px;vertical-align: bottom;background: #c0c0c0;}
.td7{border-left: #000000 1px solid;border-right: #000000 1px solid;padding: 0px;margin: 0px;width: 73px;vertical-align: bottom;}
.td8{border-right: #000000 1px solid;padding: 0px;margin: 0px;width: 222px;vertical-align: bottom;}
.td9{border-right: #000000 1px solid;padding: 0px;margin: 0px;width: 221px;vertical-align: bottom;}
.td10{border-left: #000000 1px solid;border-right: #000000 1px solid;border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 73px;vertical-align: bottom;}
.td11{border-right: #000000 1px solid;border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 222px;vertical-align: bottom;}
.td12{border-right: #000000 1px solid;border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 221px;vertical-align: bottom;}
.td13{border-left: #000000 1px solid;border-right: #000000 1px solid;border-top: #000000 1px solid;padding: 0px;margin: 0px;width: 73px;vertical-align: bottom;}
.td14{border-top: #000000 1px solid;padding: 0px;margin: 0px;width: 72px;vertical-align: bottom;}
.td15{border-right: #000000 1px solid;border-top: #000000 1px solid;padding: 0px;margin: 0px;width: 150px;vertical-align: bottom;}
.td16{border-right: #000000 1px solid;border-top: #000000 1px solid;padding: 0px;margin: 0px;width: 221px;vertical-align: bottom;}
.td17{padding: 0px;margin: 0px;width: 72px;vertical-align: bottom;}
.td18{border-right: #000000 1px solid;padding: 0px;margin: 0px;width: 150px;vertical-align: bottom;}
.td19{border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 72px;vertical-align: bottom;}
.td20{border-right: #000000 1px solid;border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 150px;vertical-align: bottom;}

.tr0{height: 14px;}
.tr1{height: 11px;}
.tr2{height: 16px;}
.tr3{height: 15px;}
.tr4{height: 17px;}
.tr5{height: 22px;}
.tr6{height: 10px;}

.t0{width: 504px;margin-left: 3px;margin-top: 18px;font: bold 11px 'Courier New';}
.t1{width: 519px;font: 11px 'Courier New';}
 .td_header{border-right: #000000 1px solid;border-top: #000000 1px solid;border-bottom: #000000 1px solid;}
.p_header{text-align:center;font: bold 19px;line-height:3px}
.p_Center{margin-left:78px}

.center { margin-left: auto; margin-right: auto;}
</STYLE>
</HEAD>

<BODY>


< DIV id='page_1'>

<DIV id='id1_1'>

<TABLE cellpadding=0 cellspacing=0 class='t0 center' style='border-right: #000000 1px solid;border-left: #000000 1px solid;border-top: #000000 1px solid;border-bottom: #000000 1px solid; width:200px;height:20px;' align='center'>
<TR>" +
"<TD class='td_header' ><IMG  src='" + LogoPath + "'/></TD>" +
"<TD  class='td_header' >" +
"<P class='p_header'>Employee Review</P>" +
"<P class='p_header' >- End of</P>" +
"<P class='p_header'>Probation/Training </P>" +
"<P class='p_header' >Suzlon Energy</P>" +
"<P class='p_header' >Limited</P>" +
"</TD>" +
"<TD  style='border-right: #000000 1px solid;border-top: #000000 1px solid;border-bottom: #000000 1px solid;text-align:center;font: bold 19px 'Helvetica''>ISO 9001:2000</TD>" +
"</TR>" +
"<TR>" +
"<TD><p>Print Date:" + DateTime.Now.ToString("dd/MM/yyyy") + "</p></TD>" +
"</TR>" +
"</Table>" +

"< TABLE cellpadding=0 cellspacing=0 class='t0' align='center'>" +
"<TR>" +
"<TD class='tr0 td0'><P class='p6 ft5'>Employee Name:</P></TD>" +
"<TD class='tr0 td1'><P class='p7 ft6'>" + _EmpConfiModel.EMPNAME + "</P></TD>" +
"<TD class='tr0 td2'><P class='p6 ft5'>Designation:</P></TD>	" +
"<TD class='tr0 td3' ><P class='p8 ft6'>" + RemoveSPC(_EmpConfiModel.DESIGNATION) + "</P></TD>" +
"</TR>" +

"<TR>" +
   "<TD class='tr2 td0'><P class='p6 ft4'>Employee Code:</P></TD>" +
   "<TD class='tr2 td1'><P class='p7 ft9'>" + _EmpConfiModel.EMPLOYEENUMBER + "</P></TD>" +
   "<TD class='tr2 td2'><P class='p6 ft4'>Working Place:</P></TD>" +
   "<TD class='tr2 td3'><P class='p8 ft9'>" + _EmpConfiModel.EMPLOCATION + "</P></TD>" +
" +</TR>" +
"<tr>" +
   "<td class='tr2 td0'><P class='p6 ft4'>Grade:</P></td>" +
   "<td class='tr2 td1'><P class='p7 ft9'>" + _EmpConfiModel.GRADE + "</P></td>" +
   "<td class='tr2 td2'><P class='p6 ft10'>&nbsp;</P></td>" +
   "<td class='tr2 td3'><P class='p6 ft10'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr2 td0'><P class='p6 ft4'>Department:</P></td>" +
   "<td class='tr2 td1'><P class='p7 ft9'>" + _EmpConfiModel.DEPARTMENT + "</P></td>" +
   "<td class='tr2 td2'><P class='p6 ft4'>Company :</P></td>" +
   "<td class='tr2 td3'><P class='p8 ft9'>" + _EmpConfiModel.COMPANYNAME + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr2 td0'><P class='p6 ft4'>Date Of Joining:</P></td>" +
   "<td class='tr2 td1'><P class='p7 ft9'>" + DOJ + "</P></td>" +
   "<td class='tr2 td2'><P class='p6 ft4'>Employee Status:</P></td>" +
   "<td class='tr2 td3'><P class='p8 ft9'>" + _EmpConfiModel.EMPSTATUS + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr3 td0'><P class='p6 ft4'>Immediate</P></td>" +
   "<td class='tr3 td1'><P class='p7 ft11'>" + _EmpConfiModel.REPORTINGMANAGERNAME + "</P></td>" +
   "<td class='tr3 td2'><P class='p6 ft4'>Due Date Of</P></td>" +
   "<td class='tr3 td3'><P class='p8 ft9'>" + ((DateTime)_EmpConfiModel.DueDate).ToString("dd/MM/yyyy") + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td0'><P class='p6 ft12'>Supervisor:</P></td>" +
   "<td class='tr1 td1'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td2'><P class='p6 ft12'>Confirmation:</P></td>" +
   "<td class='tr1 td3'><P class='p6 ft7'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr4 td0'><P class='p6 ft4'>Gross:</P></td>" +
   "<td class='tr4 td1'><P class='p7 ft9'>" + _EmpConfiModel.GrossSal + "</P></td>" +
   "<td class='tr4 td2'><P class='p6 ft13'>BU HR Coordinator:</P></td>" +
   "<td class='tr4 td3'><P class='p8 ft11'>" + _EmpConfiModel.BUHRNAME + "</P></td>" +
"</tr>" +
"</TABLE>" +

"" + EvaluationMatrixTbl + "" +

"< TABLE cellpadding = 0 cellspacing = 0 class='t1' align='center'>" +
"<tr>" +
   "<td class='tr5 td4'><P class='p11 ft16'>Sr.No.</P></td>" +
   "<td class='tr5 td5'><P class='p12 ft16'>Evalution Criterion</P></td>" +
   "<td class='tr5 td6'><P class='p13 ft16'>Manager Score</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr3 td7'><P class='p14 ft11'>1.</P></td>" +
   "<td class='tr3 td8'><P class='p15 ft9'>Grasping Ability: Grasp Of Work</P></td>" +
   "<td class='tr3 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[0].Marks_Desc + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td11'><P class='p15 ft8'>Related Concepts and Terms</P></td>" +
   "<td class='tr1 td12'><P class='p16 ft17'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr0 td7'><P class='p14 ft11'>2.</P></td>" +
   "<td class='tr0 td8'><P class='p15 ft9'>Suzlon Values: Knowledge and</P></td>" +
   "<td class='tr0 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[1].Marks_Desc + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td11'><P class='p15 ft8'>understanding of Suzlon Values</P></td>" +
   "<td class='tr1 td12'><P class='p16 ft17'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr3 td7'><P class='p14 ft11'>3.</P></td>" +
   "<td class='tr3 td8'><P class='p15 ft9'>Team player: Shows a genuine</P></td>" +
   "<td class='tr3 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[2].Marks_Desc + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td8'><P class='p15 ft8'>intention to work cooperatively</P></td>" +
   "<td class='tr1 td9'><P class='p16 ft17'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr6 td7'><P class='p6 ft18'>&nbsp;</P></td>" +
   "<td class='tr6 td8'><P class='p15 ft19'>withothers to be a part of the</P></td>" +
   "<td class='tr6 td9'><P class='p16 ft20'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td8'><P class='p15 ft21'>team, to work together as opposed</P></td>" +
   "<td class='tr1 td9'><P class='p6 ft7'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td8'><P class='p15 ft8'>toworking</P></td>" +
   "<td class='tr1 td9'><P class='p6 ft7'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td11'><P class='p15 ft8'>individually/competitively</P></td>" +
   "<td class='tr1 td12'><P class='p6 ft7'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr0 td7'><P class='p14 ft11'>4.</P></td>" +
   "<td class='tr0 td8'><P class='p15 ft11'>Customer Focus: Displays a desire</P></td>" +
   "<td class='tr0 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[3].Marks_Desc + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td8'><P class='p15 ft8'>and understanding of</P></td>" +
   "<td class='tr1 td9'><P class='p16 ft17'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td8'><P class='p15 ft8'>theimportance to service the</P></td>" +
   "<td class='tr1 td9'><P class='p6 ft7'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td11'><P class='p15 ft8'>customer</P></td>" +
   "<td class='tr1 td12'><P class='p6 ft7'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr0 td7'><P class='p14 ft11'>5.</P></td>" +
   "<td class='tr0 td8'><P class='p15 ft9'>Functional Knowledge: Possesses</P></td>" +
   "<td class='tr0 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[4].Marks_Desc + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td8'><P class='p15 ft8'>the required</P></td>" +
   "<td class='tr1 td9'><P class='p16 ft17'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td8'><P class='p15 ft21'>functional/technicalknowledge to</P></td>" +
   "<td class='tr1 td9'><P class='p6 ft7'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr6 td7'><P class='p6 ft18'>&nbsp;</P></td>" +
   "<td class='tr6 td8'><P class='p15 ft19'>do the job at a high level of</P></td>" +
   "<td class='tr6 td9'><P class='p6 ft18'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td11'><P class='p15 ft8'>accomplishment</P></td>" +
   "<td class='tr1 td12'><P class='p6 ft7'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr3 td7'><P class='p14 ft11'>6.</P></td>" +
   "<td class='tr3 td8'><P class='p15 ft11'>Organizing Skills : Is Organized</P></td>" +
   "<td class='tr3 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[5].Marks_Desc + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td11'><P class='p15 ft8'>in one's Work</P></td>" +
   "<td class='tr1 td12'><P class='p16 ft17'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr3 td7'><P class='p14 ft11'>7.</P></td>" +
   "<td class='tr3 td8'><P class='p15 ft9'>Time Management: Uses time</P></td>" +
   "<td class='tr3 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[6].Marks_Desc + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr6 td7'><P class='p6 ft18'>&nbsp;</P></td>" +
   "<td class='tr6 td8'><P class='p15 ft19'>effectively/efficiently</P></td>" +
   "<td class='tr6 td9'><P class='p16 ft20'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td11'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td12'><P class='p16 ft17'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr3 td7'><P class='p14 ft11'>8.</P></td>" +
   "<td class='tr3 td8'><P class='p15 ft9'>Problem Solving Skills: Has the</P></td>" +
   "<td class='tr3 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[7].Marks_Desc + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td8'><P class='p15 ft21'>ability to visualize, articulate</P></td>" +
   "<td class='tr1 td9'><P class='p16 ft17'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td11'><P class='p15 ft8'>andapply logical thinking</P></td>" +
   "<td class='tr1 td12'><P class='p6 ft7'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr0 td7'><P class='p14 ft11'>9.</P></td>" +
   "<td class='tr0 td8'><P class='p15 ft11'>Communication: Has the ability to</P></td>" +
   "<td class='tr0 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[8].Marks_Desc + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td8'><P class='p15 ft8'>transmit and receive</P></td>" +
   "<td class='tr1 td9'><P class='p16 ft17'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td8'><P class='p15 ft21'>informationclearly & communicate</P></td>" +
   "<td class='tr1 td9'><P class='p6 ft7'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td11'><P class='p15 ft8'>effectively</P></td>" +
   "<td class='tr1 td12'><P class='p6 ft7'>&nbsp;</P></td>" +
"</tr>" +
"</TABLE>" +

"</DIV>" +
"< DIV id='page_2'>" +


"< DIV id = 'id2_1' >" +
"< TABLE cellpadding=0 cellspacing=0 class='t1' align='center'>" +
"<tr>" +
   "<td class='tr3 td13'><P class='p18 ft9'>10.</P></td>" +
   "<td class='tr3 td14'><P class='p15 ft9'>Discipline</P></td>" +
   "<td class='tr3 td15'><P class='p6 ft10'>&nbsp;</P></td>" +
   "<td class='tr3 td16'><P class='p19 ft4'>" + _EmpConfiModel.lstEvaluationCriteria[9].Marks_Desc + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td17'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td18'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td9'><P class='p16 ft17'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td19'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td20'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td12'><P class='p16 ft17'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr3 td10'><P class='p18 ft9'>11.</P></td>" +
   "<td class='tr3 td19'><P class='p15 ft9'>Additional</P></td>" +
   "<td class='tr3 td20'><P class='p6 ft9'>Comments:</P></td>" +
   "<td class='tr3 td12'><P class='p16 ft13'>" + _EmpConfiModel.AdditionalComments + "</P></td>" +
"</tr>" +
"</TABLE>" +
"< P class='p20 ft4 p_Center'>Average Score: " + _EmpConfiModel.TotalAverageMarks + "</P>" +
"<P class='p21 ft4 p_Center'>Recommended for confirmation:</P>" +
"<P class='p22 ft9 p_Center'>Recommended for Extension of Probation/Training for a period of 3/6 <NOBR>months-Extension</NOBR> Given upto: " + ((DateTime)_EmpConfiModel.DueDate).ToString("dd/MM/yyyy") + "----3 Months----" + ((DateTime)_EmpConfiModel.ExtendDate).ToString("dd/MM/yyyy") + "</ P>" +
"<P class='p24 ft4 p_Center'>Declaration :</P>" +
"<P class='p25 ft9 p_Center'>I have completed the evaluation process of the employee and have taken inputs from the</P>" +
"<P class='p10 ft9 p_Center'>functional manager of the employee (wherever applicable) and my manager. Accept</P>" +
"<P class='p26 ft4 p_Center'>List of Apporvers :</P>" +
"<P class='p25 ft9 p_Center'>" + _EmpConfiModel.BUHRNAME + "</P>" +
"</DIV>" +
"</DIV>" +
"<DIV id='id2_2'>" +
"</DIV>" +
"</DIV>" +
"</BODY>" +
"</HTML>";
            }
            else if (_EmpConfiModel.RecoType == "3")
            {
                outputHeader += @" 
<HTML>
<HEAD>

           < STYLE type='text/css'>

body {margin-top: 0px;margin-left: 0px;}

#page_1 {position:relative; overflow: hidden;margin: 144px 0px 12px 113px;padding: 0px;border: none;width: 680px;}
#page_1 #id1_1 {border:none;margin: 3px 0px 0px 0px;padding: 0px;border:none;width: 680px;overflow: hidden;}
#page_1 #id1_2 {border:none;margin: 198px 0px 0px 147px;padding: 0px;border:none;width: 533px;overflow: hidden;}

#page_1 #p1dimg1 {position:absolute;top:0px;left:0px;z-index:-1;width:520px;height:115px;}
#page_1 #p1dimg1 #p1img1 {width:520px;height:115px;}

#page_2 {position:relative; overflow: hidden;margin: 144px 0px 12px 113px;padding: 0px;border: none;width: 680px;}
#page_2 #id2_1 {border:none;margin: 0px 0px 0px 0px;padding: 0px;border:none;width: 680px;overflow: hidden;}
#page_2 #id2_2 {border:none;margin: 638px 0px 0px 147px;padding: 0px;border:none;width: 533px;overflow: hidden;}

.dclr {clear:both;float:none;height:1px;margin:0px;padding:0px;overflow:hidden;}

.ft0{font: bold 19px 'Helvetica';line-height: 22px;}
.ft1{font: bold 19px 'Helvetica';line-height: 20px;}
.ft2{font: bold 19px 'Helvetica';line-height: 18px;}
.ft3{font: bold 19px 'Helvetica';line-height: 19px;}
.ft4{font: bold 11px 'Courier New';line-height: 14px;}
.ft5{font: bold 11px 'Courier New';line-height: 13px;}
.ft6{font: 11px 'Courier New';line-height: 13px;}
.ft7{font: 1px 'Courier New';line-height: 11px;}
.ft8{font: 11px 'Courier New';line-height: 11px;}
.ft9{font: 11px 'Courier New';line-height: 14px;}
.ft10{font: 1px 'Courier New';line-height: 1px;}
.ft11{font: 10px 'Courier New';line-height: 12px;}
.ft12{font: bold 11px 'Courier New';line-height: 11px;}
.ft13{font: bold 10px 'Courier New';line-height: 13px;}
.ft14{font: 8px 'Helvetica';line-height: 10px;}
.ft15{font: 8px 'Helvetica';margin-left: 3px;line-height: 10px;}
.ft16{font: bold 13px 'Helvetica';line-height: 16px;}
.ft17{font: bold 10px 'Courier New';line-height: 11px;}
.ft18{font: 1px 'Courier New';line-height: 10px;}
.ft19{font: 11px 'Courier New';line-height: 10px;}
.ft20{font: bold 10px 'Courier New';line-height: 10px;}
.ft21{font: 10px 'Courier New';line-height: 11px;}
.ft22{font: 8px 'Calibri';line-height: 10px;}

.p0{text-align: left;padding-left: 181px;margin-top: 0px;margin-bottom: 0px;}
.p1{text-align: left;padding-left: 225px;margin-top: 0px;margin-bottom: 0px;}
.p2{text-align: left;padding-left: 177px;margin-top: 0px;margin-bottom: 0px;}
.p3{text-align: left;padding-left: 195px;margin-top: 0px;margin-bottom: 0px;}
.p4{text-align: left;padding-left: 226px;margin-top: 0px;margin-bottom: 0px;}
.p5{text-align: left;padding-left: 3px;margin-top: 0px;margin-bottom: 0px;}
.p6{text-align: left;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p7{text-align: left;padding-left: 13px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p8{text-align: left;padding-left: 7px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p9{text-align: left;padding-left: 2px;margin-top: 29px;margin-bottom: 0px;}
.p10{text-align: left;padding-left: 2px;margin-top: 2px;margin-bottom: 0px;}
.p11{text-align: left;padding-left: 17px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p12{text-align: left;padding-left: 51px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p13{text-align: left;padding-left: 62px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p14{text-align: center;padding-left: 1px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p15{text-align: left;padding-left: 2px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p16{text-align: center;padding-right: 1px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p17{text-align: left;margin-top: 0px;margin-bottom: 0px;}
.p18{text-align: right;padding-right: 26px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p19{text-align: left;padding-left: 40px;margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
.p20{text-align: left;padding-left: 2px;margin-top: 26px;margin-bottom: 0px;}
.p21{text-align: left;padding-left: 2px;margin-top: 9px;margin-bottom: 0px;}
.p22{text-align: left;padding-left: 2px;padding-right: 102px;margin-top: 8px;margin-bottom: 0px;}
.p23{text-align: left;padding-left: 2px;margin-top: 11px;margin-bottom: 0px;}
.p24{text-align: left;padding-left: 2px;margin-top: 22px;margin-bottom: 0px;}
.p25{text-align: left;padding-left: 2px;margin-top: 15px;margin-bottom: 0px;}
.p26{text-align: left;padding-left: 2px;margin-top: 16px;margin-bottom: 0px;}

.td0{padding: 0px;margin: 0px;width: 116px;vertical-align: bottom;}
.td1{padding: 0px;margin: 0px;width: 143px;vertical-align: bottom;}
.td2{padding: 0px;margin: 0px;width: 123px;vertical-align: bottom;}
.td3{padding: 0px;margin: 0px;width: 122px;vertical-align: bottom;}
.td4{border-left: #000000 1px solid;border-right: #000000 1px solid;border-top: #000000 1px solid;border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 73px;vertical-align: bottom;background: #c0c0c0;}
.td5{border-right: #000000 1px solid;border-top: #000000 1px solid;border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 222px;vertical-align: bottom;background: #c0c0c0;}
.td6{border-right: #000000 1px solid;border-top: #000000 1px solid;border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 221px;vertical-align: bottom;background: #c0c0c0;}
.td7{border-left: #000000 1px solid;border-right: #000000 1px solid;padding: 0px;margin: 0px;width: 73px;vertical-align: bottom;}
.td8{border-right: #000000 1px solid;padding: 0px;margin: 0px;width: 222px;vertical-align: bottom;}
.td9{border-right: #000000 1px solid;padding: 0px;margin: 0px;width: 221px;vertical-align: bottom;}
.td10{border-left: #000000 1px solid;border-right: #000000 1px solid;border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 73px;vertical-align: bottom;}
.td11{border-right: #000000 1px solid;border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 222px;vertical-align: bottom;}
.td12{border-right: #000000 1px solid;border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 221px;vertical-align: bottom;}
.td13{border-left: #000000 1px solid;border-right: #000000 1px solid;border-top: #000000 1px solid;padding: 0px;margin: 0px;width: 73px;vertical-align: bottom;}
.td14{border-top: #000000 1px solid;padding: 0px;margin: 0px;width: 72px;vertical-align: bottom;}
.td15{border-right: #000000 1px solid;border-top: #000000 1px solid;padding: 0px;margin: 0px;width: 150px;vertical-align: bottom;}
.td16{border-right: #000000 1px solid;border-top: #000000 1px solid;padding: 0px;margin: 0px;width: 221px;vertical-align: bottom;}
.td17{padding: 0px;margin: 0px;width: 72px;vertical-align: bottom;}
.td18{border-right: #000000 1px solid;padding: 0px;margin: 0px;width: 150px;vertical-align: bottom;}
.td19{border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 72px;vertical-align: bottom;}
.td20{border-right: #000000 1px solid;border-bottom: #000000 1px solid;padding: 0px;margin: 0px;width: 150px;vertical-align: bottom;}

.tr0{height: 14px;}
.tr1{height: 11px;}
.tr2{height: 16px;}
.tr3{height: 15px;}
.tr4{height: 17px;}
.tr5{height: 22px;}
.tr6{height: 10px;}

.t0{width: 504px;margin-left: 3px;margin-top: 18px;font: bold 11px 'Courier New';}
.t1{width: 519px;font: 11px 'Courier New';}
 .td_header{border-right: #000000 1px solid;border-top: #000000 1px solid;border-bottom: #000000 1px solid;}
.p_header{text-align:center;font: bold 19px;line-height:3px}
.p_Center{margin-left:78px}

.center { margin-left: auto; margin-right: auto;}
</STYLE>
</HEAD>

<BODY>


< DIV id='page_1'>

<DIV id='id1_1'>

<TABLE cellpadding=0 cellspacing=0 class='t0 center' style='border-right: #000000 1px solid;border-left: #000000 1px solid;border-top: #000000 1px solid;border-bottom: #000000 1px solid; width:200px;height:20px;' align='center'>
<TR>" +
"<TD class='td_header' ><IMG  src='" + LogoPath + "'/></TD>" +
"<TD  class='td_header' >" +
"<P class='p_header'>Employee Review</P>" +
"<P class='p_header' >- End of</P>" +
"<P class='p_header'>Probation/Training </P>" +
"<P class='p_header' >Suzlon Energy</P>" +
"<P class='p_header' >Limited</P>" +
"</TD>" +
"<TD  style='border-right: #000000 1px solid;border-top: #000000 1px solid;border-bottom: #000000 1px solid;text-align:center;font: bold 19px 'Helvetica''>ISO 9001:2000</TD>" +
"</TR>" +
"<TR>" +
"<TD><p>Print Date:" + DateTime.Now.ToString("dd/MM/yyyy") + "</p></TD>" +
"</TR>" +
"</Table>" +

"< TABLE cellpadding=0 cellspacing=0 class='t0' align='center'>" +
"<TR>" +
"<TD class='tr0 td0'><P class='p6 ft5'>Employee Name:</P></TD>" +
"<TD class='tr0 td1'><P class='p7 ft6'>" + _EmpConfiModel.EMPNAME + "</P></TD>" +
"<TD class='tr0 td2'><P class='p6 ft5'>Designation:</P></TD>	" +
"<TD class='tr0 td3' ><P class='p8 ft6'>" + RemoveSPC(_EmpConfiModel.DESIGNATION) + "</P></TD>" +
"</TR>" +

"<TR>" +
   "<TD class='tr2 td0'><P class='p6 ft4'>Employee Code:</P></TD>" +
   "<TD class='tr2 td1'><P class='p7 ft9'>" + _EmpConfiModel.EMPLOYEENUMBER + "</P></TD>" +
   "<TD class='tr2 td2'><P class='p6 ft4'>Working Place:</P></TD>" +
   "<TD class='tr2 td3'><P class='p8 ft9'>" + _EmpConfiModel.EMPLOCATION + "</P></TD>" +
" +</TR>" +
"<tr>" +
   "<td class='tr2 td0'><P class='p6 ft4'>Grade:</P></td>" +
   "<td class='tr2 td1'><P class='p7 ft9'>" + _EmpConfiModel.GRADE + "</P></td>" +
   "<td class='tr2 td2'><P class='p6 ft10'>&nbsp;</P></td>" +
   "<td class='tr2 td3'><P class='p6 ft10'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr2 td0'><P class='p6 ft4'>Department:</P></td>" +
   "<td class='tr2 td1'><P class='p7 ft9'>" + _EmpConfiModel.DEPARTMENT + "</P></td>" +
   "<td class='tr2 td2'><P class='p6 ft4'>Company :</P></td>" +
   "<td class='tr2 td3'><P class='p8 ft9'>" + _EmpConfiModel.COMPANYNAME + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr2 td0'><P class='p6 ft4'>Date Of Joining:</P></td>" +
   "<td class='tr2 td1'><P class='p7 ft9'>" + DOJ + "</P></td>" +
   "<td class='tr2 td2'><P class='p6 ft4'>Employee Status:</P></td>" +
   "<td class='tr2 td3'><P class='p8 ft9'>" + _EmpConfiModel.EMPSTATUS + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr3 td0'><P class='p6 ft4'>Immediate</P></td>" +
   "<td class='tr3 td1'><P class='p7 ft11'>" + _EmpConfiModel.REPORTINGMANAGERNAME + "</P></td>" +
   "<td class='tr3 td2'><P class='p6 ft4'>Due Date Of</P></td>" +
   "<td class='tr3 td3'><P class='p8 ft9'>" + ((DateTime)_EmpConfiModel.DueDate).ToString("dd/MM/yyyy") + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td0'><P class='p6 ft12'>Supervisor:</P></td>" +
   "<td class='tr1 td1'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td2'><P class='p6 ft12'>Confirmation:</P></td>" +
   "<td class='tr1 td3'><P class='p6 ft7'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr4 td0'><P class='p6 ft4'>Gross:</P></td>" +
   "<td class='tr4 td1'><P class='p7 ft9'>" + _EmpConfiModel.GrossSal + "</P></td>" +
   "<td class='tr4 td2'><P class='p6 ft13'>BU HR Coordinator:</P></td>" +
   "<td class='tr4 td3'><P class='p8 ft11'>" + _EmpConfiModel.BUHRNAME + "</P></td>" +
"</tr>" +
"</TABLE>" +

"" + EvaluationMatrixTbl + "" +

"< TABLE cellpadding = 0 cellspacing = 0 class='t1' align='center'>" +
"<tr>" +
   "<td class='tr5 td4'><P class='p11 ft16'>Sr.No.</P></td>" +
   "<td class='tr5 td5'><P class='p12 ft16'>Evalution Criterion</P></td>" +
   "<td class='tr5 td6'><P class='p13 ft16'>Manager Score</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr3 td7'><P class='p14 ft11'>1.</P></td>" +
   "<td class='tr3 td8'><P class='p15 ft9'>Grasping Ability: Grasp Of Work</P></td>" +
   "<td class='tr3 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[0].Marks_Desc + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td11'><P class='p15 ft8'>Related Concepts and Terms</P></td>" +
   "<td class='tr1 td12'><P class='p16 ft17'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr0 td7'><P class='p14 ft11'>2.</P></td>" +
   "<td class='tr0 td8'><P class='p15 ft9'>Suzlon Values: Knowledge and</P></td>" +
   "<td class='tr0 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[1].Marks_Desc + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td11'><P class='p15 ft8'>understanding of Suzlon Values</P></td>" +
   "<td class='tr1 td12'><P class='p16 ft17'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr3 td7'><P class='p14 ft11'>3.</P></td>" +
   "<td class='tr3 td8'><P class='p15 ft9'>Team player: Shows a genuine</P></td>" +
   "<td class='tr3 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[2].Marks_Desc + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td8'><P class='p15 ft8'>intention to work cooperatively</P></td>" +
   "<td class='tr1 td9'><P class='p16 ft17'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr6 td7'><P class='p6 ft18'>&nbsp;</P></td>" +
   "<td class='tr6 td8'><P class='p15 ft19'>withothers to be a part of the</P></td>" +
   "<td class='tr6 td9'><P class='p16 ft20'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td8'><P class='p15 ft21'>team, to work together as opposed</P></td>" +
   "<td class='tr1 td9'><P class='p6 ft7'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td8'><P class='p15 ft8'>toworking</P></td>" +
   "<td class='tr1 td9'><P class='p6 ft7'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td11'><P class='p15 ft8'>individually/competitively</P></td>" +
   "<td class='tr1 td12'><P class='p6 ft7'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr0 td7'><P class='p14 ft11'>4.</P></td>" +
   "<td class='tr0 td8'><P class='p15 ft11'>Customer Focus: Displays a desire</P></td>" +
   "<td class='tr0 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[3].Marks_Desc + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td8'><P class='p15 ft8'>and understanding of</P></td>" +
   "<td class='tr1 td9'><P class='p16 ft17'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td8'><P class='p15 ft8'>theimportance to service the</P></td>" +
   "<td class='tr1 td9'><P class='p6 ft7'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td11'><P class='p15 ft8'>customer</P></td>" +
   "<td class='tr1 td12'><P class='p6 ft7'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr0 td7'><P class='p14 ft11'>5.</P></td>" +
   "<td class='tr0 td8'><P class='p15 ft9'>Functional Knowledge: Possesses</P></td>" +
   "<td class='tr0 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[4].Marks_Desc + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td8'><P class='p15 ft8'>the required</P></td>" +
   "<td class='tr1 td9'><P class='p16 ft17'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td8'><P class='p15 ft21'>functional/technicalknowledge to</P></td>" +
   "<td class='tr1 td9'><P class='p6 ft7'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr6 td7'><P class='p6 ft18'>&nbsp;</P></td>" +
   "<td class='tr6 td8'><P class='p15 ft19'>do the job at a high level of</P></td>" +
   "<td class='tr6 td9'><P class='p6 ft18'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td11'><P class='p15 ft8'>accomplishment</P></td>" +
   "<td class='tr1 td12'><P class='p6 ft7'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr3 td7'><P class='p14 ft11'>6.</P></td>" +
   "<td class='tr3 td8'><P class='p15 ft11'>Organizing Skills : Is Organized</P></td>" +
   "<td class='tr3 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[5].Marks_Desc + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td11'><P class='p15 ft8'>in one's Work</P></td>" +
   "<td class='tr1 td12'><P class='p16 ft17'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr3 td7'><P class='p14 ft11'>7.</P></td>" +
   "<td class='tr3 td8'><P class='p15 ft9'>Time Management: Uses time</P></td>" +
   "<td class='tr3 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[6].Marks_Desc + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr6 td7'><P class='p6 ft18'>&nbsp;</P></td>" +
   "<td class='tr6 td8'><P class='p15 ft19'>effectively/efficiently</P></td>" +
   "<td class='tr6 td9'><P class='p16 ft20'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td11'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td12'><P class='p16 ft17'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr3 td7'><P class='p14 ft11'>8.</P></td>" +
   "<td class='tr3 td8'><P class='p15 ft9'>Problem Solving Skills: Has the</P></td>" +
   "<td class='tr3 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[7].Marks_Desc + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td8'><P class='p15 ft21'>ability to visualize, articulate</P></td>" +
   "<td class='tr1 td9'><P class='p16 ft17'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td11'><P class='p15 ft8'>andapply logical thinking</P></td>" +
   "<td class='tr1 td12'><P class='p6 ft7'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr0 td7'><P class='p14 ft11'>9.</P></td>" +
   "<td class='tr0 td8'><P class='p15 ft11'>Communication: Has the ability to</P></td>" +
   "<td class='tr0 td9'><P class='p16 ft13'>" + _EmpConfiModel.lstEvaluationCriteria[8].Marks_Desc + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td8'><P class='p15 ft8'>transmit and receive</P></td>" +
   "<td class='tr1 td9'><P class='p16 ft17'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td8'><P class='p15 ft21'>informationclearly & communicate</P></td>" +
   "<td class='tr1 td9'><P class='p6 ft7'>&nbsp;</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td11'><P class='p15 ft8'>effectively</P></td>" +
   "<td class='tr1 td12'><P class='p6 ft7'>&nbsp;</P></td>" +
"</tr>" +
"</TABLE>" +

"</DIV>" +
"< DIV id='page_2'>" +


"< DIV id = 'id2_1' >" +
"< TABLE cellpadding=0 cellspacing=0 class='t1' align='center'>" +
"<tr>" +
   "<td class='tr3 td13'><P class='p18 ft9'>10.</P></td>" +
   "<td class='tr3 td14'><P class='p15 ft9'>Discipline</P></td>" +
   "<td class='tr3 td15'><P class='p6 ft10'>&nbsp;</P></td>" +
   "<td class='tr3 td16'><P class='p19 ft4'>" + _EmpConfiModel.lstEvaluationCriteria[9].Marks_Desc + "</P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td7'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td17'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td18'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td9'><P class='p16 ft17'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr1 td10'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td19'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td20'><P class='p6 ft7'>&nbsp;</P></td>" +
   "<td class='tr1 td12'><P class='p16 ft17'></P></td>" +
"</tr>" +
"<tr>" +
   "<td class='tr3 td10'><P class='p18 ft9'>11.</P></td>" +
   "<td class='tr3 td19'><P class='p15 ft9'>Additional</P></td>" +
   "<td class='tr3 td20'><P class='p6 ft9'>Comments:</P></td>" +
   "<td class='tr3 td12'><P class='p16 ft13'>" + _EmpConfiModel.AdditionalComments + "</P></td>" +
"</tr>" +
"</TABLE>" +
"< P class='p20 ft4 p_Center'>Average Score: " + _EmpConfiModel.TotalAverageMarks + "</P>" +
"<P class='p21 ft4 p_Center'>Recommended for confirmation:</P>" +
"<P class='p22 ft9 p_Center'>Recommended for Extension of Probation/Training for a period of 3/6 <NOBR>months-Extension</NOBR> Given upto:</P>" +
"<P class='p23 ft9 p_Center'>Not found suitable,Personal Improvement Plan to be prepared</P>" +
"<P class='p24 ft4 p_Center'>Declaration :</P>" +
"<P class='p25 ft9 p_Center'>I have completed the evaluation process of the employee and have taken inputs from the</P>" +
"<P class='p10 ft9 p_Center'>functional manager of the employee (wherever applicable) and my manager. Accept</P>" +
"<P class='p26 ft4 p_Center'>List of Apporvers :</P>" +
"<P class='p25 ft9 p_Center'>" + _EmpConfiModel.BUHRNAME + "</P>" +
"</DIV>" +
"</DIV>" +
"<DIV id='id2_2'>" +
"</DIV>" +
"</DIV>" +
"</BODY>" +
"</HTML>";
            }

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
        public byte[] EmpConfirmation_ConfirmationPDF(EmpConfirmationModel _EmpConfiModel)
        {
            string outputstr = "";
            string outputHeader = "";
            String CompanyFulName = ReturnCompanyName(_EmpConfiModel.COMPANYNAME);
            string EmpSubGroup = string.Empty;
            if (_EmpConfiModel.EmpSubGroup == "A3")
            {
                EmpSubGroup = "Jr.Engineer";
            }
            else if (_EmpConfiModel.EmpSubGroup == "57")
            {
                EmpSubGroup = "Engineer";
            }
            else
            {
                EmpSubGroup = "";
            }


            outputHeader += @"
            <HTML>
            <HEAD>

            <STYLE type='text/css'>

            body {margin-top: 0px;margin-left: 0px}

            #page_1 {position:relative; overflow: hidden;margin: 246px 0px 12px 116px;padding: 0px;border: none;width: 677px;}
            #page_1 #id1_1 {border:none;margin: 0px 0px 0px 0px;padding: 0px;border:none;width: 677px;overflow: hidden;}
            #page_1 #id1_2 {border:none;margin: 309px 0px 0px 144px;padding: 0px;border:none;width: 533px;overflow: hidden;}
             p { margin : 2 1;}

            .ft0{ font: bold 16px 'Courier New'; line - height: 18px; }
            .ft1{font: bold 15px 'Courier New'; line-height: 17px;}
            .ft2{font: 16px 'Courier New'; line-height: 18px;}
            .ft3{font: bold 15px 'Courier New'; line-height: 21px;}
            .ft4{font: 15px 'Courier New'; line-height: 21px;}
            .ft5{ font: 16px 'Courier New'; line - height: 23px; }
            .ft6{font: 16px 'Courier New'; line-height: 21px;}
            .ft7{ font: 16px 'Courier New'; line-height: 23px; }

            .p0{text-align: left; margin-top: 0px;margin-bottom: 0px;white-space: nowrap;}
            .p1{text-align: left; padding-left: 5px;margin-top: 34px;margin-bottom: 0px;}
            .p2{text-align: left; padding-left: 5px;margin-top: 6px;margin-bottom: 0px;}
            .p3{text-align: left; padding-left: 132px;margin-top: 32px;margin-bottom: 0px;}
            .p4{text-align: left; padding-left: 5px;margin-top: 33px;margin-bottom: 0px;}
            .p5{text-align: left; padding-left: 5px;padding-right: 50px;margin-top: 33px;margin-bottom: 0px;}
            .p6{text-align: left; padding-left: 5px;margin-top: 5px;margin-bottom: 0px;}
            .p7{text-align: justify; padding-left: 5px;padding-right: 96px;margin-top: 30px;margin-bottom: 0px;}
            .p8{ text - align: left; padding - left: 5px; margin - top: 19px; margin - bottom: 0px;   }
             .p9{ text - align: left; padding - left: 5px; margin - top: 46px; margin - bottom: 0px;   }
            .p91{ text - align: left; padding - left: 5px; margin - top: 30px; margin - bottom: 0px;   }

            .td0{padding: 0px;margin: 0px;width: 379px;vertical-align: bottom;}
            .td1{padding: 0px;margin: 0px;width: 135px;vertical-align: bottom;}

            .tdLogoDivConf{display : flex; justify-conent: flex-end; align-items: center;}

            .tr0{height: 20px;}

            .t0{width: 514px;font: bold 15px 'Courier New';}
            .ml{margin-left:60px;}
            .mls{margin-left:90px;}
            </STYLE>
            </HEAD>

            <BODY>

            <DIV id='page_1'   >


            <DIV id='id1_1'  >

             <TABLE cellpadding=0 cellspacing=0 class='t0'style='position:relative; overflow: hidden;margin: 10px 0px 12px 116px;padding: 0px;border: none;width: 677px;' >
            <TR> 
                <TD>&nbsp;</TD>       
                <TD>&nbsp;</TD>       
                <TD class='tdLogoDivConf'>" +
                    "<DIV ><IMG src='" + LogoDSPath + "' height='100px'/></DIV> " +
                @"</TD>
            </TR>
             <TR> 
                <TD>&nbsp;</TD>       
                <TD>&nbsp;</TD>       
                
            </TR>
               <TR> 
                <TD>&nbsp;</TD>       
                <TD>&nbsp;</TD>       
                
            </TR>
             <TR> 
                <TD>&nbsp;</TD>       
                <TD>&nbsp;</TD>       
                
            </TR>
          <TR> 
                <TD>&nbsp;</TD>       
                <TD>&nbsp;</TD>       
                
            </TR>
             <TR> 
                <TD>&nbsp;</TD>       
                <TD>&nbsp;</TD>       
                
            </TR>
            <TR>
                <TD style='width:50px'></TD >" +
                "<TD class='tr0 td0'><P class='p0 ft0'>" + _EmpConfiModel.COMPANYNAME + "/HR/" + _EmpConfiModel.EMPLOCATION + "</P></TD>" +
                "<TD class='tr0 td1'><P class='p0 ft1'>&nbsp;&nbsp; DATE:" + DateTime.Now.ToString("dd/MM/yyyy") + "</P></TD>" +
            "</TR>" +
            
            "</TABLE>" +
            "<P class='p1 ft2 ml'>" + _EmpConfiModel.EMPNAME +  "</P>" +
            "<P class='p2 ft2 ml'>" + RemoveSPC(_EmpConfiModel.DESIGNATION )+  "</P>" +
            "<P class='p2 ft2 ml'>Emp Code :" + _EmpConfiModel.EMPLOYEENUMBER +  "</P>" +
            "<P class='p3 ft0 mls'>Subject : Confirmation of Services </P>" +
            "<P class='p4 ft0 ml'><SPAN class='ft2'>Dear </SPAN>" + _EmpConfiModel.EMPNAME +  ",</P>" +
            "<P class='p5 ft4 ml' style='text-indent : 60px; margin-top: 20px'>On successful completion of your probation/training, we are glad to confirm your services with effect from  <NOBR><SPAN class='ft3'>" + ((DateTime)_EmpConfiModel.DueDate).AddDays(1).ToString("dd/MM/yyyy") + "</SPAN></NOBR></P>" +
            "<P class='p6 ft0 ml'>" + EmpSubGroup + "</P>" +
            "<P class='p7 ft6 ml' style='text-indent : 60px; margin-top: 20px'>All other terms and conditions of your services remain unaltered.</P>" +
            "<P class='p4 ft2 ml'>Wishing you the very best.</P><BR/>" +
            "<P class='p8 ft0 ml'>For " + CompanyFulName + "</P><BR/>" +
            "<P  class='p91 ft5 ml' style='margin-left: 63px !important'><IMG  src='" + BUHRSign + "\\" + _EmpConfiModel.BUHRSignFileName + "' height='100px'/></P>" +
            "<P  class='p9 ft0 ml'>Authorised Signatory</P>" +
            "</DIV>" +
            "<DIV id='id1_2'>" +

            "</DIV>" +
            "</DIV>" +
            "</BODY>" +
            "</HTML>";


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
        public byte[] EmpConfirmation_ExtensionPDF(EmpConfirmationModel _EmpConfiModel)
        {


            DateTime duedateformat = Convert.ToDateTime(_EmpConfiModel.DueDate);
            duedateformat = duedateformat.AddDays(1); //Add 1 day in extension cas
            string duedateformat_format = duedateformat.ToString("dd/MM/yyyy");

            String CompanyFulName = ReturnCompanyName(_EmpConfiModel.COMPANYNAME);

            string outputstr = "";
            string outputHeader = "";

            outputHeader += @"
                        <HTML>
                        <HEAD>

                        <STYLE type='text / css'>

                        body { margin-top:0px; margin-left:0px; }

                        #page_1 {position:relative; overflow: hidden;margin: 246px 0px 12px 116px;padding: 0px;border: none;width: 677px;}
                        #page_1 #id1_1 {border:none;margin: 0px 0px 0px 0px;padding: 0px;border:none;width: 677px;overflow: hidden;}
                        #page_1 #id1_2 {border:none;margin: 213px 0px 0px 144px;padding: 0px;border:none;width: 533px;overflow: hidden;}

                        p { margin : 2 1;}

                        .ft0{ font: bold 16px 'Courier New'; line - height: 18px; }
                        .ft1{ font: bold 15px 'Courier New'; line - height: 17px;}
                        .ft2{ font: 16px 'Courier New'; line - height: 18px;     }
                        .ft3{ font: 16px 'Courier New'; line - height: 23px;     }
                        .ft4{ font: 8px 'Calibri'; line - height: 10px;     }
                        .ft5{ font: 16px 'Courier New'; line - height: 23px; }

                        .p0{ text - align: left; margin - top: 0px; margin - bottom: 0px; white - space: nowrap;  }
                        .p1{ text - align: left; padding - left: 5px; margin - top: 34px; margin - bottom: 0px;  }
                        .p2{ text - align: left; padding - left: 5px; margin - top: 6px; margin - bottom: 0px;   }
                        .p3{ text - align: left; padding - left: 132px; margin - top: 32px; margin - bottom: 0px; }
                        .p4{ text - align: left; padding - left: 5px; margin - top: 33px; margin - bottom: 0px;  }
                        .p5{ text - align: justify; padding - left: 5px; padding - right: 92px; margin - top: 33px; margin - bottom: 0px;   }
                        .p6{ text - align: justify; padding - left: 5px; padding - right: 96px; margin - top: 31px; margin - bottom: 0px;   }
                        .p7{ text - align: left; padding - left: 5px; margin - top: 30px; margin - bottom: 0px;   }
                        .p8{ text - align: left; padding - left: 5px; margin - top: 19px; margin - bottom: 0px;   }
                        .p9{ text - align: left; padding - left: 5px; margin - top: 46px; margin - bottom: 0px;   }
                        .p91{ text - align: left; padding - left: 5px; margin - top: 30px; margin - bottom: 0px;   }
                        .p10{ text - align: left; margin - top: 0px; margin - bottom: 0px;    }

                        .td0{ padding: 0px; margin: 0px; width: 379px; vertical - align: bottom;   }
                        .td1{ padding: 0px; margin: 0px; width: 135px; vertical - align: bottom;   }

                        .tr0{ height: 20px; }
                        .tdLogoDivExt{display : flex; justify-conent: flex-end; align-items: center;}

                        .t0{ width: 514px; font: bold 15px 'Courier New';   }
                         .ml{margin-left:60px    }
                        .mls{margin-left:180px    }
                        </ STYLE >
                        </ HEAD >

                        <BODY >

                        <DIV id = 'page_1' >
 


                         <DIV id = 'id1_1' >
                          <TABLE cellpadding = 0 cellspacing = 0 class='t0' style='position:relative; overflow: hidden;margin: 10px 0px 12px 116px;padding: 0px;border: none;width: 677px;'>

                              <TR> 
                                <TD>&nbsp;</TD>       
                                <TD>&nbsp;</TD>       
                                <TD class='tdLogoDivExt'>" +
                                    "<DIV ><IMG src='" + LogoDSPath + "' height='100px'/></DIV> " +
                                @"</TD>
                               </TR>

                              <TR> 
                                <TD>&nbsp;</TD>       
                                <TD>&nbsp;</TD>       
                
                            </TR>
                               <TR> 
                                <TD>&nbsp;</TD>       
                                <TD>&nbsp;</TD>       
                
                            </TR>
                             <TR> 
                                <TD>&nbsp;</TD>       
                                <TD>&nbsp;</TD>       
                
                            </TR>
                          <TR> 
                                <TD>&nbsp;</TD>       
                                <TD>&nbsp;</TD>       
                
                            </TR>
                             <TR> 
                                <TD>&nbsp;</TD>       
                                <TD>&nbsp;</TD>       
                
                            </TR>

                            <TR>
                                <TD style='width:50px'></TD >
	                            <TD class='tr0 td0'><P class='p0 ft0'>" + _EmpConfiModel.COMPANYNAME + "/HR/" + _EmpConfiModel.EMPLOCATION + "</P></TD>" +
                                "<TD class='tr0 td1'><P class='p0 ft1'>&nbsp;&nbsp; DATE:" + DateTime.Now.ToString("dd/MM/yyyy") + " </P></TD>" +
                            "</TR>" +
                          "</TABLE>" +

                        "<P  class='p1 ft2 ml' >" + _EmpConfiModel.EMPNAME + "</P>" +
                        "<P class='p2 ft2 ml'>" + RemoveSPC(_EmpConfiModel.DESIGNATION) + "</P>" +

                        "<P class='p2 ft2 ml'>Emp Code :" + _EmpConfiModel.EMPLOYEENUMBER + "</P><BR />" +
                        "<P class='p3 ft0 mls'>Subject: Extension of Probation/Training</P><BR />"  +
                        "<P class='p4 ft0 ml'><SPAN class='ft2'>Dear</SPAN> " + _EmpConfiModel.EMPNAME + ",</P>" +
                        "<P class='p5 ft3 ml' style='text-indent : 60px; margin-top: 20px'>This is to inform you that your probation period has been extended upto  " + ((DateTime)_EmpConfiModel.ExtendDate).ToString("dd/MM/yyyy") + "  starting from " + duedateformat_format + ". As you are aware the confirmation is subject to satisfactory performance during the probation period however; your performance has been found to be less than satisfactory.</P>" +
                        "<P class='p6 ft3 ml' style='text-indent : 60px'>At the end of the extended probationary period your performance shall be evaluated again to consider the confirmation of your services.</P>" +
                        "<P class='p7 ft2 ml' style='margin-top:20px'>We wish you all the best.</P><BR/>" +
                        "<P class='p8 ft0 ml'>For " + CompanyFulName + "</P><BR/>" +
                          //"<P class='p91 ft5 ml' style='margin-left: 35px !important'><IMG  src='" + LogoDSPath + "'/></P>" +
                          "<P  class='p91 ft5 ml' style='margin-left: 63px !important'><IMG  src='" + BUHRSign + "\\" + _EmpConfiModel.BUHRSignFileName + "' height='100px'/></P>" +
                          //"<P class='p91 ft5 ml' >" + _EmpConfiModel.BUHRNAME + "</P>" +
                          "<P class='p9 ft0 ml'>Authorised Signatory</P>" +
                        "</DIV>" +

                        "</DIV>" +

                        "</BODY>" +
                        "</HTML>";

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

        public string ReturnCompanyName(string Company)
        {
            string CompanyFullName = string.Empty;
            if (Company == "SEL")
            {
                CompanyFullName = "Suzlon Energy Limited";
            }
            else if (Company == "SPIL")
            {
                CompanyFullName = "Suzlon Power Infrastructure Limited";
            }
            else if (Company == "SGWPL")
            {
                CompanyFullName = "Suzlon Gujrat windpark Limited";
            }
            else if (Company == "SGL")
            {
                CompanyFullName = "Suzlon Generateors Limited";

            }
            else if (Company == "SGSL")
            {
                CompanyFullName = "Suzlon Global Services Limited";
            }
            else
            {
                CompanyFullName = "Suzlon Energy Limited";
            }
            return CompanyFullName;
        }
        public static string RemoveSPC(string text)
        {
            return Regex.Replace(text, "[^0-9A-Za-z _-]", "");
        }
    }
}