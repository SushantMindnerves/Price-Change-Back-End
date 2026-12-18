using NSAPConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SavvSAPConnector
{
   public class MaterialDesc_GLCode
    {
        private string dbConnString;
        private string sapDest;
        private string BAPI_MaterialGLCode = "YMMF_BPM_GL_4_PR1";
        string GLCode = string.Empty;
        SapParameterCollection sapInputPara_GL = new SapParameterCollection();
     
        public MaterialDesc_GLCode(string dbConnString, string sapDest, string MaterialCode,string PlantCode)
        {
            this.dbConnString = dbConnString;
            this.sapDest = sapDest;

            sapInputPara_GL.Add("WERKS", "2703", string.Empty, string.Empty);
            sapInputPara_GL.Add("MATNR", "5200246", string.Empty, string.Empty);
            sapInputPara_GL.Add("BUKRS", "2700", string.Empty, string.Empty);
            sapInputPara_GL.Add("GLACC", "*", string.Empty, string.Empty);
            sapInputPara_GL.Add("GLACCTEXT", "*", string.Empty, string.Empty);


        }
        public string GetMaterial_GLCode(string MaterialCode, string PlantCode, string CompanyCode)
        {
            try
            {
                Console.WriteLine("CompanyInfo:Get data from SAP:");
                ERP objERP = new ERP(sapDest, BAPI_MaterialGLCode);
                GLCode = objERP.GetBAPIData_MaterialGL(MaterialCode, PlantCode, CompanyCode);
            }
            catch (Exception ex)
            {

            }
            return GLCode;
        }
    }
}
