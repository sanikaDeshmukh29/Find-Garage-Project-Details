using GarageNearMe.BAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Xml.Linq;
using static GarageNearMe.BAL.commonMethods;

namespace GarageNearMe.DAL
{
    public class garageDetailsDAL
    {
        private SqlConnection _sqlconnection;
        private SqlCommand _SqlCommand;

        public garageDetailsDAL()
        {
            _sqlconnection = new SqlConnection(ConfigurationManager.ConnectionStrings["GarageNearMeEntitiesADO"].ConnectionString);
            _SqlCommand = new SqlCommand();
        }
        public void addNewGarage1(GarageDetails GarageDetails)
        {
            _sqlconnection.Open();
            _SqlCommand = new SqlCommand("addNewGarage", _sqlconnection);
            _SqlCommand.CommandType = CommandType.StoredProcedure;
            _SqlCommand.Parameters.AddWithValue("@Name", GarageDetails.Name);
            _SqlCommand.Parameters.AddWithValue("@Type", GarageDetails.Type);
            _SqlCommand.Parameters.AddWithValue("@Address", GarageDetails.Address);
            _SqlCommand.Parameters.AddWithValue("@pincode", GarageDetails.Pincode);
            _SqlCommand.Parameters.AddWithValue("@TwitterLink", GarageDetails.TwitterLink);
            _SqlCommand.Parameters.AddWithValue("@FacebookLink", GarageDetails.FacebookLink);
            _SqlCommand.Parameters.AddWithValue("@LinkedInLink", GarageDetails.LinkedInLink);
            _SqlCommand.Parameters.AddWithValue("@InstagramLink", GarageDetails.InstagramLink);
            _SqlCommand.Parameters.AddWithValue("@CreatedBy", GarageDetails.CreatedBy);
            _SqlCommand.Parameters.AddWithValue("@CreatedOn", DateTime.Now);
            _SqlCommand.ExecuteNonQuery();
            _sqlconnection.Close();
        }

        public string addNewGarageww(GarageDetails GarageDetails)
        {
            DataSet dsStudents = new DataSet();

            using (SqlConnection con = new SqlConnection(""))
            {
                SqlCommand cmd = new SqlCommand("addNewGarage", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", GarageDetails.Name);
                cmd.Parameters.AddWithValue("@Type", GarageDetails.Type);
                cmd.Parameters.AddWithValue("@Address", GarageDetails.Address);
                cmd.Parameters.AddWithValue("@pincode", GarageDetails.Pincode);
                cmd.Parameters.AddWithValue("@TwitterLink", GarageDetails.TwitterLink);
                cmd.Parameters.AddWithValue("@FacebookLink", GarageDetails.FacebookLink);
                cmd.Parameters.AddWithValue("@LinkedInLink", GarageDetails.LinkedInLink);
                cmd.Parameters.AddWithValue("@InstagramLink", GarageDetails.InstagramLink);
                cmd.Parameters.AddWithValue("@CreatedBy", GarageDetails.CreatedBy);
                cmd.Parameters.AddWithValue("@CreatedOn", DateTime.Now);
                SqlDataAdapter da = new SqlDataAdapter(cmd);

                try
                {
                    da.Fill(dsStudents);
                }
                catch (Exception)
                {
                    return "";
                }
            }
            return "";
        }

        public string addNewGarage(GarageDetails GarageDetails)
        {
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter();
            DataTable dt = new DataTable();
            try
            {
                cmd = new SqlCommand("addNewGarage", _sqlconnection);
                cmd.Parameters.Add(new SqlParameter("@Name", GarageDetails.Name));
                cmd.Parameters.Add(new SqlParameter("@Type", GarageDetails.Type));
                cmd.Parameters.Add(new SqlParameter("@Address", GarageDetails.Address));
                cmd.Parameters.Add(new SqlParameter("@pincode", GarageDetails.Pincode));
                cmd.Parameters.Add(new SqlParameter("@MobileNumber", GarageDetails.MobileNumber));
                cmd.Parameters.Add(new SqlParameter("@TwitterLink", GarageDetails.TwitterLink));
                cmd.Parameters.Add(new SqlParameter("@FacebookLink", GarageDetails.FacebookLink));
                cmd.Parameters.Add(new SqlParameter("@LinkedInLink", GarageDetails.LinkedInLink));
                cmd.Parameters.Add(new SqlParameter("@InstagramLink", GarageDetails.InstagramLink));
                cmd.Parameters.Add(new SqlParameter("@CreatedBy", GarageDetails.CreatedBy));
                cmd.Parameters.Add(new SqlParameter("@CreatedOn", DateTime.Now));
                cmd.CommandType = CommandType.StoredProcedure;
                da.SelectCommand = cmd;
                da.Fill(dt);
                return dt.Rows[0][0].ToString();
            }
            catch (Exception x)
            {
                return "error";
            }
            finally
            {
                cmd.Dispose();
                _sqlconnection.Close();
            }
            return "";
        }

        public string updateGarage(GarageDetails GarageDetails)
        {
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter();
            DataTable dt = new DataTable();
            try
            {
                cmd = new SqlCommand("updateGarage", _sqlconnection);
                cmd.Parameters.Add(new SqlParameter("@ID", GarageDetails.ID));
                cmd.Parameters.Add(new SqlParameter("@Name", GarageDetails.Name));
                cmd.Parameters.Add(new SqlParameter("@Type", GarageDetails.Type));
                cmd.Parameters.Add(new SqlParameter("@Address", GarageDetails.Address));
                cmd.Parameters.Add(new SqlParameter("@pincode", GarageDetails.Pincode));
                cmd.Parameters.Add(new SqlParameter("@MobileNumber", GarageDetails.MobileNumber));
                cmd.Parameters.Add(new SqlParameter("@TwitterLink", GarageDetails.TwitterLink));
                cmd.Parameters.Add(new SqlParameter("@FacebookLink", GarageDetails.FacebookLink));
                cmd.Parameters.Add(new SqlParameter("@LinkedInLink", GarageDetails.LinkedInLink));
                cmd.Parameters.Add(new SqlParameter("@InstagramLink", GarageDetails.InstagramLink));
                cmd.CommandType = CommandType.StoredProcedure;
                da.SelectCommand = cmd;
                da.Fill(dt);
                return "Updated";
            }
            catch (Exception x)
            {
                return "error";
            }
            finally
            {
                cmd.Dispose();
                _sqlconnection.Close();
            }
            return "";
        }


        public string bindGarages()
        {
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter();
            DataTable dt = new DataTable();
            //List<GarageDetails> garages = new List<GarageDetails>();
            string garageListInnerHTML = "";
            try
            {
                cmd = new SqlCommand("getGarageDetails", _sqlconnection);
                cmd.CommandType = CommandType.StoredProcedure;
                da.SelectCommand = cmd;
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    //garages.Add(new GarageDetails
                    //{
                    //    ID = Int32.Parse(dr[0].ToString()),
                    //    Name = dr[1].ToString(),
                    //    Type = dr[2].ToString(),
                    //    Address = dr[3].ToString(),
                    //    pincode = Int32.Parse(dr[4].ToString()),
                    //    TwitterLink = dr[5].ToString(),
                    //    FacebookLink = dr[6].ToString(),
                    //    LinkedInLink = dr[7].ToString(),
                    //    InstagramLink = dr[8].ToString()
                    //});

                    garageListInnerHTML += "<div class=\"col-lg-3 col-md-6\"><div class=\"team-item\">" +
                        "<div class=\"team-img\"><img src=\"/img/Garages/" + Int32.Parse(dr[0].ToString()) + ".jpg\" " +
                        "alt=\"Team Image\"></div><div class=\"team-text\"><h2>" + dr[1].ToString() + "</h2><p>" + dr[11].ToString() + "</p>" +
                        "<div class=\"team-social\"><a href=\"" + dr[5].ToString() + "\"><i class=\"fab fa-twitter\"></i></a><a href=\"" + dr[6].ToString() + "\" target=\"blank\">" +
                        "<i class=\"fab fa-facebook-f\"></i></a><a href=\"" + dr[7].ToString() + "\" target=\"blank\"><i class=\"fab fa-linkedin-in\"></i></a>" +
                        "<a href=\"" + dr[8].ToString() + "\" target=\"blank\"><i class=\"fab fa-instagram\"></i></a><a href=\"#\" class=\"btnEditGarage\" garageID=\"" + Int32.Parse(dr[0].ToString()) + "\"><i class=\"fa fa-pen\"></i>" +
                        "</a></div></div></div></div>";
                }
                return garageListInnerHTML;
            }
            catch (Exception x)
            {
                return "error";
            }
            finally
            {
                cmd.Dispose();
                _sqlconnection.Close();
            }
            return "error";
        }
        
        public string bindGaragesEndUser()
        {
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter();
            DataTable dt = new DataTable();
            //List<GarageDetails> garages = new List<GarageDetails>();
            string garageListInnerHTML = "";
            try
            {
                cmd = new SqlCommand("getGarageDetails", _sqlconnection);
                cmd.CommandType = CommandType.StoredProcedure;
                da.SelectCommand = cmd;
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {

                    garageListInnerHTML += "<div class=\"col-lg-3 col-md-6\"><div class=\"team-item\">" +
                        "<div class=\"team-img\"><img src=\"/img/Garages/" + Int32.Parse(dr[0].ToString()) + ".jpg\" " +
                        "alt=\"Team Image\"></div><div class=\"team-text\"><h2>" + dr[1].ToString() + "</h2><p>" + dr[11].ToString() + "</p>" +
                        "<div class=\"team-social\"><a href=\"" + dr[5].ToString() + "\"><i class=\"fab fa-twitter\"></i></a><a href=\"" + dr[6].ToString() + "\" target=\"blank\">" +
                        "<i class=\"fab fa-facebook-f\"></i></a><a href=\"" + dr[7].ToString() + "\" target=\"blank\"><i class=\"fab fa-linkedin-in\"></i></a>" +
                        "<a href=\"" + dr[8].ToString() + "\" target=\"blank\"><i class=\"fab fa-instagram\"></i></a></div></div></div></div>";
                }
                return garageListInnerHTML;
            }
            catch (Exception x)
            {
                return "error";
            }
            finally
            {
                cmd.Dispose();
                _sqlconnection.Close();
            }
            return "error";
        }

        public GarageDetails getGarageDetailsByID(int ID)
        {
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter();
            DataTable dt = new DataTable();
            GarageDetails garageDetail = new GarageDetails();
            try
            {
                cmd = new SqlCommand("getGarageDetailsByID", _sqlconnection);
                cmd.Parameters.AddWithValue("@ID", ID);
                cmd.CommandType = CommandType.StoredProcedure;
                da.SelectCommand = cmd;
                da.Fill(dt);
                garageDetail.ID = Int32.Parse(dt.Rows[0][0].ToString());
                garageDetail.Name = dt.Rows[0][1].ToString();
                garageDetail.Type = dt.Rows[0][2].ToString();
                garageDetail.Address = dt.Rows[0][3].ToString();
                garageDetail.Pincode = Int32.Parse(dt.Rows[0][4].ToString());
                garageDetail.TwitterLink = dt.Rows[0][5].ToString();
                garageDetail.FacebookLink = dt.Rows[0][6].ToString();
                garageDetail.LinkedInLink = dt.Rows[0][7].ToString();
                garageDetail.InstagramLink = dt.Rows[0][8].ToString();
                garageDetail.MobileNumber = Int32.Parse(dt.Rows[0][11].ToString());
                return garageDetail;
            }
            catch (Exception x)
            {
                return garageDetail;
            }
            finally
            {
                cmd.Dispose();
                _sqlconnection.Close();
            }
            return garageDetail;
        }
        public string searchGaragesByPincode(string address)
        {
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter();
            DataTable dt = new DataTable();
            //List<GarageDetails> garages = new List<GarageDetails>();
            string garageListInnerHTML = "";
            try
            {
                cmd = new SqlCommand("getGarageDetailsByAddress", _sqlconnection);
                cmd.Parameters.AddWithValue("@address", address);
                cmd.CommandType = CommandType.StoredProcedure;
                da.SelectCommand = cmd;
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {

                    garageListInnerHTML += "<div class=\"col-lg-3 col-md-6\"><div class=\"team-item\">" +
                        "<div class=\"team-img\"><img src=\"/img/Garages/" + Int32.Parse(dr[0].ToString()) + ".jpg\" " +
                        "alt=\"Team Image\"></div><div class=\"team-text\"><h2>" + dr[1].ToString() + "</h2><p>" + dr[11].ToString() + "</p>" +
                        "<div class=\"team-social\"><a href=\"" + dr[5].ToString() + "\"><i class=\"fab fa-twitter\"></i></a><a href=\"" + dr[6].ToString() + "\" target=\"blank\">" +
                        "<i class=\"fab fa-facebook-f\"></i></a><a href=\"" + dr[7].ToString() + "\" target=\"blank\"><i class=\"fab fa-linkedin-in\"></i></a>" +
                        "<a href=\"" + dr[8].ToString() + "\" target=\"blank\"><i class=\"fab fa-instagram\"></i></a></div></div></div></div>";
                }
                return garageListInnerHTML;
            }
            catch (Exception x)
            {
                return "error";
            }
            finally
            {
                cmd.Dispose();
                _sqlconnection.Close();
            }
            return "error";
        }
    }
}