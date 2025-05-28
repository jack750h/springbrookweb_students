using Model;
using Newtonsoft.Json.Linq;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Protocols;

namespace WebFrontEnd.Controllers
{
    public class SetupController : Controller
    {
        private readonly SetupService service = new SetupService();

        public ActionResult Index()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View();
        }

        public ActionResult GetInformationFrom()
        {
            if (Session["Username"] == null)
                return RedirectToAction("Index", "Login");

            return View();
        }

        #region Customer
        public ActionResult ManageCustomers()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetCustomers());
        }

        public ActionResult AddCustomer()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(new Customer());
        }

        [HttpPost]
        public ActionResult AddCustomer(Customer info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(info.CustName) || string.IsNullOrWhiteSpace(info.CustName) || info.CustName.Length > 255)
            {
                ViewBag.Msg = "Customer Name is required and cannot be more than 255 characters!";
                return View(info);
            }

            if (string.IsNullOrEmpty(info.CustPhone))
                info.CustPhone = "";
            if (string.IsNullOrEmpty(info.CustEmail))
                info.CustEmail = "";
            if (string.IsNullOrEmpty(info.CustAddress))
                info.CustAddress = "";
            if (string.IsNullOrEmpty(info.CustNote))
                info.CustNote = "";

            if (!service.AddCustomer(info))
            {
                ViewBag.Msg = "There was a problem creating that customer, please screenshot this entire page and submit a ticket at: https://advateksupport.azurewebsites.net/Home/";
                return View(info);
            }

            return RedirectToAction("ManageCustomers");
        }

        public ActionResult EditCustomer(int custID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetCustomer(custID));
        }

        [HttpPost]
        public ActionResult EditCustomer(Customer info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(info.CustName) || string.IsNullOrWhiteSpace(info.CustName) || info.CustName.Length > 255)
            {
                ViewBag.Msg = "Customer Name is required and cannot be more than 255 characters!";
                return View(info);
            }

            if (string.IsNullOrEmpty(info.CustPhone))
                info.CustPhone = "";
            if (string.IsNullOrEmpty(info.CustEmail))
                info.CustEmail = "";
            if (string.IsNullOrEmpty(info.CustAddress))
                info.CustAddress = "";
            if (string.IsNullOrEmpty(info.CustNote))
                info.CustNote = "";

            if (!service.EditCustomer(info))
            {
                ViewBag.Msg = "There was a problem saving that customer, please screenshot this entire page and submit a ticket at: https://advateksupport.azurewebsites.net/Home/";
                return View(info);
            }

            return RedirectToAction("ManageCustomers");
        }
        #endregion

        #region Product
        public ActionResult ManageProducts()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetProducts());
        }

        public ActionResult EditProduct(int prodID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetProduct(prodID));
        }

        [HttpPost]
        public ActionResult EditProduct(Product info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(info.EnglishName) || string.IsNullOrWhiteSpace(info.EnglishName) || info.EnglishName.Length > 255)
            {
                ViewBag.Msg = "English Product Name is required and cannot be more 255 characters!";
                return View(info);
            }
            if (string.IsNullOrEmpty(info.FrenchName) || string.IsNullOrWhiteSpace(info.FrenchName))
                info.FrenchName = "";
            if (string.IsNullOrEmpty(info.Code) || string.IsNullOrWhiteSpace(info.Code))
                info.Code = "";
            if (string.IsNullOrEmpty(info.SKU) || string.IsNullOrWhiteSpace(info.SKU))
                info.SKU = "";
            if (info.UnitPrice < 0m)
            {
                ViewBag.Msg = "Unit Price cannot be less than zero!";
                return View(info);
            }
            if (info.HST < 0m)
            {
                ViewBag.Msg = "HST cannot be less than zero!";
                return View(info);
            }
            if (info.PricePerKg < 0m)
            {
                ViewBag.Msg = "Price per KG cannot be less than zero!";
                return View(info);
            }
            if (info.PricePerLbs < 0m)
            {
                ViewBag.Msg = "Price per Pound cannot be less than zero!";
                return View(info);
            }
            if (info.BestBeforeDateDays < 0m)
            {
                ViewBag.Msg = "BBD cannot be less than zero!";
                return View(info);
            }
            if (!service.EditProduct(info, Convert.ToInt32(Session["UserID"]), Session["Username"].ToString()))
            {
                ViewBag.Msg = "There was a problem saving that product, please screenshot this entire page and submit a ticket at: https://advateksupport.azurewebsites.net/Home/";
                return View(info);
            }

            return RedirectToAction("ManageProducts");
        }

        public ActionResult AddProduct()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(new Product());
        }

        [HttpPost]
        public ActionResult AddProduct(Product info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(info.EnglishName) || string.IsNullOrWhiteSpace(info.EnglishName) || info.EnglishName.Length > 255)
            {
                ViewBag.Msg = "English Product Name is required and cannot be more 255 characters!";
                return View(info);
            }
            if (string.IsNullOrEmpty(info.FrenchName) || string.IsNullOrWhiteSpace(info.FrenchName))
                info.FrenchName = "";
            if (string.IsNullOrEmpty(info.Code) || string.IsNullOrWhiteSpace(info.Code))
                info.Code = "";
            if (info.UnitPrice < 0m)
            {
                ViewBag.Msg = "Unit Price cannot be less than zero!";
                return View(info);
            }
            if (info.HST < 0m)
            {
                ViewBag.Msg = "HST cannot be less than zero!";
                return View(info);
            }
            if (info.PricePerKg < 0m)
            {
                ViewBag.Msg = "Price per KG cannot be less than zero!";
                return View(info);
            }
            if (info.PricePerLbs < 0m)
            {
                ViewBag.Msg = "Price per Pound cannot be less than zero!";
                return View(info);
            }
            if (!service.AddProduct(info))
            {
                ViewBag.Msg = "There was a problem creating that product, please screenshot this entire page and submit a ticket at: https://advateksupport.azurewebsites.net/Home/";
                return View(info);
            }

            return RedirectToAction("ManageProducts");
        }

        public ActionResult EnableDisableProduct(int prodID, bool value)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            service.EnableDisableProduct(prodID, value);

            return RedirectToAction("ManageProducts");
        }

        public ActionResult GetProductBarcode(int prodID, string prodName)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            ViewBag.Barcode = "BAR-"+prodID.ToString();
            ViewBag.BarcodeText = prodID + " - " + prodName;
            ViewBag.SKU = service.GetSKU(prodID);

            return View();
        }

        public ActionResult LoadProductsToScales()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            service.LoadProductsToSclaes();

            return RedirectToAction("ManageProducts");
        }
        #endregion
    }
}