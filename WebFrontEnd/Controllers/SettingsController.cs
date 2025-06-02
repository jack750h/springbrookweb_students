using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class SettingsController : Controller
    {
        public ActionResult EditTheme()
        {
            string themeColor = Session["ThemeColor"] != null ? Session["ThemeColor"].ToString() : "#9d2222";
            ViewBag.ThemeColor = themeColor;
            return View();
        }

        [HttpPost]
        public ActionResult EditTheme(string colorHex)
        {
            Session["ThemeColor"] = colorHex;
            return RedirectToAction("EditTheme","Settings");
        }
    }

}