using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using SEZWebAPI.Models;
using SEZWebAPI.DAL;
using Newtonsoft.Json;

namespace SEZWebAPI.Controllers
{
    public class ShipITController : ApiController
    {
        ShipITDAL Objconn = null;
        //ShipITDAL ObjAppExp = null;
        string JsonMaterialList = string.Empty;
        string JsonApproverList = string.Empty;
        string JsonFileUploadList = string.Empty;
        public ShipITController()
        {
            this.Objconn = new ShipITDAL();
        }

        [ActionName("ModeOfShipment")]
        public IHttpActionResult GetModeOfShipment()
        {
            return Ok(Objconn.GetModeOfShipment());
        }
        [ActionName("ShipmentTerm")]
        public IHttpActionResult GetShipmentTerm()
        {
            return Ok(Objconn.GetShipmentTerm());
        }
        [ActionName("GrossWeight")]
        public IHttpActionResult GetGrossWeight()
        {
            return Ok(Objconn.GetGrossWeight());
        }
        [ActionName("searchSupplier")]
        public IHttpActionResult GetsearchSupplier([FromUri]ShipITCommonUse _supplier)
        {
            return Ok(Objconn.GetSearchSupplierDetails(_supplier));
        }
        [ActionName("searchdeliveryplant")]
        public IHttpActionResult Getsearchdeliveryplant([FromUri]ShipITCommonUse _DeliveryPlants)
        {
            return Ok(Objconn.GetSearchDeliveryPlantDetails(_DeliveryPlants));
        }
        
        [ActionName("searchmaterialdetails")]
        public IHttpActionResult GetsearchMaterialDetails([FromUri]ShipITCommonUse _DeliveryPlants)
        {
            return Ok(Objconn.GetSearchMaterialDetails(_DeliveryPlants));
        }

        [ActionName("CreateShipIT")]
        public IHttpActionResult PostCreateShipIT(ShipITModel _ShipITModel)
        {
            _ShipITModel.NextApprover = _ShipITModel.lstApprovalDetails[0].DomainId; //Set Next Approver

            for (int i = 0; i < _ShipITModel.lstApprovalDetails.Count; i++) //Set Approver Level
            {
                var ApproverLevel = i+1;
                _ShipITModel.lstApprovalDetails[i].ApproverLevel = ApproverLevel.ToString();

            }


            if (_ShipITModel.lstMaterialDetail != null && _ShipITModel.lstMaterialDetail.Count > 0)
            {
                JsonMaterialList = JsonConvert.SerializeObject(_ShipITModel.lstMaterialDetail);
            }
            if (_ShipITModel.lstApprovalDetails != null && _ShipITModel.lstApprovalDetails.Count > 0)
            {
                JsonApproverList = JsonConvert.SerializeObject(_ShipITModel.lstApprovalDetails);
            }
            if (_ShipITModel.lstFileUploadDetails != null && _ShipITModel.lstFileUploadDetails.Count > 0)
            {
                JsonFileUploadList = JsonConvert.SerializeObject(_ShipITModel.lstFileUploadDetails);
            }
            return Ok(Objconn.CreateShipIT(_ShipITModel, JsonMaterialList, JsonApproverList, JsonFileUploadList));
        }

        [ActionName("ApprovedShipIT")]
        public IHttpActionResult ApprovalShipITDetails(ShipITModel _ShipITModel)
        {
            _ShipITModel.NextApprover = _ShipITModel.lstApprovalDetails[0].DomainId; //Set Next Approver

            for (int i = 0; i < _ShipITModel.lstApprovalDetails.Count; i++) //Set Approver Level
            {
                var ApproverLevel = i + 1;
                _ShipITModel.lstApprovalDetails[i].ApproverLevel = ApproverLevel.ToString();

            }


            if (_ShipITModel.lstMaterialDetail != null && _ShipITModel.lstMaterialDetail.Count > 0)
            {
                JsonMaterialList = JsonConvert.SerializeObject(_ShipITModel.lstMaterialDetail);
            }
            if (_ShipITModel.lstApprovalDetails != null && _ShipITModel.lstApprovalDetails.Count > 0)
            {
                JsonApproverList = JsonConvert.SerializeObject(_ShipITModel.lstApprovalDetails);
            }
            if (_ShipITModel.lstFileUploadDetails != null && _ShipITModel.lstFileUploadDetails.Count > 0)
            {
                JsonFileUploadList = JsonConvert.SerializeObject(_ShipITModel.lstFileUploadDetails);
            }
            return Ok(Objconn.ApprovedShipIT(_ShipITModel, JsonMaterialList, JsonApproverList, JsonFileUploadList));
        }
        [ActionName("GetShipITApprovalDeatils")]
        public IHttpActionResult GetShipITApprovalDeatils(string RequestId)
        {
            ShipITModel lstRequestData = new ShipITModel();
            lstRequestData = Objconn.GetShipDetailsJson(RequestId);
            return Ok(lstRequestData);
        }

    }
}
