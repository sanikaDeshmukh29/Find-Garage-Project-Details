using GarageNearMe.DAL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;

namespace GarageNearMe.BAL
{
    public class commonMethods
    {
        public class GarageDetails
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public string Type { get; set; }
            public string Address { get; set; }
            public int Pincode { get; set; }
            public int MobileNumber { get; set; }
            public string TwitterLink { get; set; }
            public string FacebookLink { get; set; }
            public string LinkedInLink { get; set; }
            public string InstagramLink { get; set; }
            public string CreatedBy { get; set; }
            public DateTime CreatedOn { get; set; }
            public HttpPostedFileBase File { get; set; }
        }
        public static string addNewGarage(GarageDetails GarageDetails)
        {
            try
            {
                garageDetailsDAL dynamicServiceCountDAL = new garageDetailsDAL();
                string result = dynamicServiceCountDAL.addNewGarage(GarageDetails);
                return (result);
            }
            catch (Exception ex)
            {
                commonMethods.WriteLog("Message : " + ex.Message + " StackTrace : " + ex.StackTrace + "Source : " + ex.Source, "commonMethods.cs", "updateDynamicCount");
            }
            return ("success");
        }
        public static string updateGarage(GarageDetails GarageDetails)
        {
            try
            {
                garageDetailsDAL dynamicServiceCountDAL = new garageDetailsDAL();
                string result = dynamicServiceCountDAL.updateGarage(GarageDetails);
                return (result);
            }
            catch (Exception ex)
            {
                commonMethods.WriteLog("Message : " + ex.Message + " StackTrace : " + ex.StackTrace + "Source : " + ex.Source, "commonMethods.cs", "updateDynamicCount");
            }
            return ("success");
        }
        

        public static void WriteLog(string strLog, string controller, string action)
        {
            StreamWriter log;
            FileStream fileStream = null;
            DirectoryInfo logDirInfo = null;
            FileInfo logFileInfo;
            string logFilePath = Path.Combine(HttpContext.Current.Server.MapPath("~/Logs/Exception_Log-") + System.DateTime.Today.ToString("MM-dd-yyyy") + "." + "txt").ToString();
            logFileInfo = new FileInfo(logFilePath);
            logDirInfo = new DirectoryInfo(logFileInfo.DirectoryName);

            if (!logDirInfo.Exists) logDirInfo.Create();
            if (!logFileInfo.Exists)
            {
                fileStream = logFileInfo.Create();
            }
            else
            {
                fileStream = new FileStream(logFilePath, FileMode.Append);
            }
            log = new StreamWriter(fileStream);

            log.WriteLine("\r\nLog Entry : ");
            log.WriteLine("Timestamp : {0} {1} ", DateTime.Now.ToLongTimeString(),
                DateTime.Now.ToLongDateString());
            log.WriteLine("Controller : " + controller);
            log.WriteLine("Action : " + action);
            log.WriteLine("Message: {0}", strLog);
            log.WriteLine("-------------------------------*****-------------------------------");
            log.Close();
        }

        public static string UploadFile(HttpPostedFileBase File, string FilePath)
        {
            try
            {
                if (isValidFileType(File))
                {
                    string fileSize = isValidFileSize(File);
                    if (fileSize == "OK")
                    {
                        File.SaveAs(FilePath);
                    }
                    else
                    {
                        return "File size should be less than " + fileSize + "MB!";
                    }
                }
                else
                {
                    return "Only image/video formats(jpg,jpeg,png) are accepted!";
                }
            }
            catch (Exception ex)
            {
                WriteLog("Message : " + ex.Message + " StackTrace : " + ex.StackTrace + "Source : " + ex.Source, "adminConfig", "UploadFile");
                return "Error while uploading image!";
            }
            return "SUCCESS";
        }

        public static bool isValidFileType(HttpPostedFileBase File)
        {
            try
            {
                string extension = Path.GetExtension(File.FileName).ToLower();
                if (extension == ".jpg" || extension == ".jpeg" || extension == ".png")
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {

            }
            return false;
        }

        public static string isValidFileSize(HttpPostedFileBase File)
        {
            string isValidFileSize = "";
            try
            {
                double fileSize = File.ContentLength / 1048576d;
                int maxLength = Int32.Parse(ConfigurationManager.AppSettings["MaxAllowedImageSize"]);
                if (fileSize <= maxLength)
                {
                    isValidFileSize = "OK";
                }
                else
                {
                    isValidFileSize = maxLength.ToString();
                }
            }
            catch (Exception ex)
            {

            }
            return isValidFileSize;
        }


        public static string bindGarages()
        {
            //List<GarageDetails> garages = new List<GarageDetails>();
            string garageListInnerHTML = "";
            try
            {
                garageDetailsDAL dynamicServiceCountDAL = new garageDetailsDAL();
                garageListInnerHTML = dynamicServiceCountDAL.bindGarages();
                return garageListInnerHTML;
            }
            catch (Exception ex)
            {
                commonMethods.WriteLog("Message : " + ex.Message + " StackTrace : " + ex.StackTrace + "Source : " + ex.Source, "commonMethods.cs", "updateDynamicCount");
            }
            return garageListInnerHTML;
        }
        public static string bindGaragesEndUser()
        {
            //List<GarageDetails> garages = new List<GarageDetails>();
            string garageListInnerHTML = "";
            try
            {
                garageDetailsDAL dynamicServiceCountDAL = new garageDetailsDAL();
                garageListInnerHTML = dynamicServiceCountDAL.bindGaragesEndUser();
                return garageListInnerHTML;
            }
            catch (Exception ex)
            {
                commonMethods.WriteLog("Message : " + ex.Message + " StackTrace : " + ex.StackTrace + "Source : " + ex.Source, "commonMethods.cs", "updateDynamicCount");
            }
            return garageListInnerHTML;
        }
        
        public static string getGarageDetailsByID(int ID)
        {
            GarageDetails garageDetail=new GarageDetails();
            try
            {
                garageDetailsDAL dynamicServiceCountDAL = new garageDetailsDAL();
                garageDetail = dynamicServiceCountDAL.getGarageDetailsByID(ID);
                return JsonConvert.SerializeObject(garageDetail);
            }
            catch (Exception ex)
            { 
            return "";
            }
        }
        public static string searchGaragesByPincode(string address)
        {
            //List<GarageDetails> garages = new List<GarageDetails>();
            string garageListInnerHTML = "";
            try
            {
                garageDetailsDAL dynamicServiceCountDAL = new garageDetailsDAL();
                garageListInnerHTML = dynamicServiceCountDAL.searchGaragesByPincode(address);
                return garageListInnerHTML;
            }
            catch (Exception ex)
            {
                commonMethods.WriteLog("Message : " + ex.Message + " StackTrace : " + ex.StackTrace + "Source : " + ex.Source, "commonMethods.cs", "updateDynamicCount");
            }
            return garageListInnerHTML;
        }
    }
}