using GarageNearMe.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace GarageNearMe.Controllers
{
    public class AccountsController : Controller
    {
        GarageNearMeEntities entity = new GarageNearMeEntities();
        // GET: Accounts
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(UserDetail credentials)
        {
            bool userExist = entity.UserDetails.Any(x => (x.emailID == credentials.UserName || x.UserName == credentials.UserName) && x.Password == credentials.Password);
            UserDetail u = entity.UserDetails.FirstOrDefault(x => (x.emailID == credentials.UserName || x.UserName == credentials.UserName) && x.Password == credentials.Password);
            if (userExist)
            {
                FormsAuthentication.SetAuthCookie(u.UserName, false);
                return RedirectToAction("adminConfig", "adminConfig");
            }
            ModelState.AddModelError("", "Username or Password is wrong");
            return View("index");
        }

        public ActionResult signOut()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Index", "Home");
        }
    }
}