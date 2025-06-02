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
        public ActionResult Index()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View();
        }

        [HttpPost]
        public ActionResult SaveTheme(string colorHex)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            Session["ThemeColor"] = colorHex;

            string textColor = "#FFFFFF";

            Color bgRgb = ColorTranslator.FromHtml(colorHex);

            if (bgRgb.R + bgRgb.G + bgRgb.B > 384)
            {
                textColor = "#000000";
            }

            Session["TextColor"] = textColor;

            return RedirectToAction("Index");
        }
    }

}