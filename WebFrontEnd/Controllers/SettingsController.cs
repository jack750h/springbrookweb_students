using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class SettingsController : Controller
    {
        public ActionResult EditTheme()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            string themeColor = Session["ThemeColor"] != null ? Session["ThemeColor"].ToString() : "#9d2222";
            ViewBag.ThemeColor = themeColor;
            return View();
        }

        [HttpPost]
        public ActionResult EditTheme(string colorHex)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            string textColor = "#FFFFFF";

            Color bgRgb = ColorTranslator.FromHtml(colorHex);

            if (bgRgb.R + bgRgb.G + bgRgb.B > 384)
            {
                textColor = "#000000";
            }

            Session["ThemeColor"] = colorHex;
            Session["TextColor"] = textColor;

            return RedirectToAction("EditTheme","Settings");
        }
    }

}