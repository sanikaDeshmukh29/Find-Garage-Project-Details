using GarageNearMe.BAL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static GarageNearMe.BAL.commonMethods;

namespace GarageNearMe.Views.adminConfig
{
    public class adminConfigController : Controller
    {
        // GET: adminConfig
        [Authorize]
        public ActionResult adminConfig()
        {
            return View();
        }

        [HttpPost]
        public ContentResult addNewGarage(GarageDetails GarageDetails)
        {
            string result = commonMethods.addNewGarage(GarageDetails);
            string fileName= result+".jpg"; //Path.GetExtension(GarageDetails.File.FileName).ToLower();
            string Result = commonMethods.UploadFile(GarageDetails.File, Path.Combine(Server.MapPath("~/img/Garages/"), fileName));

            return Content(result);
        }
        [HttpPost]
        public ContentResult updateGarage(GarageDetails GarageDetails)
        {
            string result = commonMethods.updateGarage(GarageDetails);

            return Content(result);
        }
        

        public ContentResult bindGarages()
        {
            string garageListInnerHTML = commonMethods.bindGarages();
            return Content(garageListInnerHTML);
        }
        public ContentResult bindGaragesEndUser()
        {
            string garageListInnerHTML = commonMethods.bindGaragesEndUser();
            return Content(garageListInnerHTML);
        }
        [HttpPost]
        public JsonResult getGarageByID(GarageDetails data)
        {
            try
            {
                string garageDetail = commonMethods.getGarageDetailsByID(data.ID);
                return Json(garageDetail, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("ERROR", JsonRequestBehavior.AllowGet);
            }
            return Json("SUCCESS", JsonRequestBehavior.AllowGet);
        }
        public JsonResult searchGaragesByPincode(GarageDetails data)
        {
            try
            {
                string garageListInnerHTML = commonMethods.searchGaragesByPincode(data.Address);
                return Json(garageListInnerHTML, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("ERROR", JsonRequestBehavior.AllowGet);
            }
            return Json("SUCCESS", JsonRequestBehavior.AllowGet);
        }
    }
}