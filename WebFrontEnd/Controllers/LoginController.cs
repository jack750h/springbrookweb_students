using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class LoginController : Controller
    {
        private readonly LoginService service = new LoginService();

        public ActionResult NoPermission()
        {
            return View();
        }

        public ActionResult Index()
        {
            try
            {
                Session["Username"] = null;
                Session["UserID"] = null;
                Session["Access"] = null;
                Session["LastLoggedIn"] = null;
                //Session["ThemeColor"] = null;

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Msg = $"{ex.Message}{Environment.NewLine}There was a server error, please try again or contact your system administrator.";
                return View();
            }
        }

        [HttpPost]
        public ActionResult Index(string userID, string password)
        {
            try
            {
                if (userID == string.Empty || password == string.Empty)
                {
                    ViewBag.Msg = "Fields cannot be empty.";
                    return View();
                }
                Login log = service.ValidateUser(userID, password);
                if (log == null)
                {
                    ViewBag.Msg = "Account not found or username or password is incorrect, please try again.";
                    return View();
                }
                else
                {
                    service.UpdateLoginTime(log.UserID);

                    Session["Username"] = log.Username;
                    Session["UserID"] = log.UserID;
                    Session["Access"] = log.AccessID;
                    Session["LastLoggedIn"] = log.LastLoggedIn;

                    return RedirectToAction("Index", "Home");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Msg = $"{ex.Message}{Environment.NewLine}There was a server error, please try again or contact your system administrator.";
                return View();
            }
        }

        public ActionResult ManageAccounts()
        {
            try
            {
                if (IsAdmin())
                {
                    return View(service.GetAccounts());
                }

                return RedirectToAction("NoPermission", "Login");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem retrieving the accounts, " +
                    "please contact your system administrators.";
                Console.Write(ex.ToString());
                return View();
            }
        }

        public ActionResult CreateAccount()
        {
            try
            {
                if (IsAdmin()){

                    ViewBag.AccessLevels = service.GetAccessLevels();

                    return View(new Login());
                }

                return RedirectToAction("NoPermission", "Login");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem retrieving the access levels, " +
                    "please contact your system administrators.";
                Console.Write(ex.ToString());
                return RedirectToAction("ManageAccounts");
            }
        }

        [HttpPost]
        public ActionResult CreateAccount(Login info)
        {
            try
            {
                if (IsAdmin())
                {
                    ViewBag.AccessLevels = service.GetAccessLevels();

                    ModelHelpers.ReplaceNullStringsWithEmpty(info);

                    var validationResults = service.ValidateLogin(info);

                    if (!validationResults.Any())
                    {
                        service.CreateAccount(info);
                        TempData["Success"] = "Account created successfully.";
                        return RedirectToAction("ManageAccounts");
                    }

                    // Push validation results into ModelState
                    foreach (var error in validationResults)
                    {
                        foreach (var member in error.MemberNames.DefaultIfEmpty(""))
                        {
                            ModelState.AddModelError(member, error.ErrorMessage);
                        }
                    }

                    return View(info);
                }

                return RedirectToAction("NoPermission", "Login");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem creating the account, " +
                    "please contact your system administrators.";
                Console.Write(ex.ToString());

                return View(info);
            }
        }

        public ActionResult EditAccount(int userID)
        {
            try
            {
                if (IsAdmin())
                {
                    ViewBag.AccessLevels = service.GetAccessLevels();

                    return View(service.GetAccount(userID));
                }

                return RedirectToAction("NoPermission", "Login");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem retrieving the access levels, " +
                    "please contact your system administrators.";
                Console.Write(ex.ToString());

                return RedirectToAction("ManageAccounts");
            }
        }

        [HttpPost]
        public ActionResult EditAccount(Login info)
        {
            try
            {
                if (IsAdmin())
                {
                    ViewBag.AccessLevels = service.GetAccessLevels();

                    ModelHelpers.ReplaceNullStringsWithEmpty(info);

                    info = service.EditAccount(info);

                    if (info.Errors.Count == 0)
                    {
                        TempData["Success"] = "Account edited successfully.";
                        return RedirectToAction("ManageAccounts");
                    }

                    return View(info);
                }

                return RedirectToAction("NoPermission", "Login");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem editing the account, " +
                    "please contact your system administrators.";
                Console.Write(ex.ToString());

                return View(info);
            }
        }

        #region ValidateAdmin
        public bool IsAdmin()
        {
            return Session["Username"] != null && (int)Session["Access"] == 1;
        }

        #endregion
    }
}