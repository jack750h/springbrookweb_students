using Model;
using Newtonsoft.Json.Linq;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Protocols;
using WebFrontEnd.Models;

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
            try
            {
                if (Session["Username"] == null)
                    return RedirectToAction("NoPermission", "Login");

                var customers = service.GetCustomers();
                return View(customers);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem retrieving the customers, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());
                return View();
            }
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
            try
            {
                if (Session["Username"] == null)
                    return RedirectToAction("NoPermission", "Login");

                ModelHelpers.ReplaceNullStringsWithEmpty(info);

                info = service.AddCustomer(info);

                if (info.Errors.Count == 0)
                {
                    TempData["Success"] = "Customer created successfully.";
                    return RedirectToAction("ManageCustomers");
                }

                return View(info);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem creating the customer, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());

                return View(info);
            }
        }

        public ActionResult EditCustomer(int custID)
        {
            try
            {
                if (Session["Username"] == null)
                    return RedirectToAction("NoPermission", "Login");

                return View(service.GetCustomer(custID));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem retrieving the customers, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());

                return RedirectToAction("ManageCustomers");
            }
        }

        [HttpPost]
        public ActionResult EditCustomer(Customer info)
        {

            try
            {
                if (Session["Username"] == null)
                    return RedirectToAction("NoPermission", "Login");

                ModelHelpers.ReplaceNullStringsWithEmpty(info);

                info = service.EditCustomer(info);

                if (info.Errors.Count == 0)
                {
                    TempData["Success"] = "Customer updated successfully.";
                    return RedirectToAction("ManageCustomers");
                }

                return View(info);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem creating the customer, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());

                return View(info);
            }
        }
        #endregion

        #region Product
        public ActionResult ManageProducts(int idQuery = 0, string nameQuery = "", 
            string skuQuery = "", string prodCodeQuery = "", decimal minUnitPriceQuery = 0, 
            decimal maxUnitPriceQuery = 0, bool showOnlyEnabled = false, int page = 1, 
            int pageSize = 10)
        {
            try
            {
                if (Session["Username"] == null)
                    return RedirectToAction("NoPermission", "Login");

                List<Product> filteredProducts = new List<Product>();


                filteredProducts = service.GetProducts();

                bool searchDone = idQuery > 0 || !string.IsNullOrEmpty(nameQuery) || !string.IsNullOrEmpty(skuQuery)
            || !string.IsNullOrEmpty(prodCodeQuery) || minUnitPriceQuery > 0 || maxUnitPriceQuery > 0 || showOnlyEnabled;

                ViewBag.SearchDone = searchDone;

                if (idQuery > 0)
                {
                    filteredProducts = filteredProducts.Where(p => p.ProdID == idQuery).ToList();
                }
                else
                {

                    if (!string.IsNullOrEmpty(nameQuery))
                    {
                        filteredProducts = filteredProducts.Where(p => p.EnglishName.ToLower().Contains(nameQuery.ToLower()) || p.FrenchName.ToLower().Contains(nameQuery.ToLower())).ToList();
                    }

                    if (!string.IsNullOrEmpty(skuQuery))
                    {
                        filteredProducts = filteredProducts.Where(p => p.SKU == skuQuery).ToList();
                    }

                    if (!string.IsNullOrEmpty(prodCodeQuery))
                    {
                        filteredProducts = filteredProducts.Where(p => p.Code == prodCodeQuery).ToList();
                    }

                    if (showOnlyEnabled)
                    {
                        filteredProducts = filteredProducts.Where(p => p.Enabled).ToList();
                    }

                    if (minUnitPriceQuery > 0 && maxUnitPriceQuery > 0)
                    {
                        if (minUnitPriceQuery > maxUnitPriceQuery)
                        {
                            ViewBag.ErrorMsg = "Maximum unit price cannot be less than minimum unit price!";
                            return View(new ProductFilterViewModel
                            {
                                Products = filteredProducts
                            });
                        }
                        else
                        {
                            filteredProducts = filteredProducts.Where(p => p.UnitPrice >= minUnitPriceQuery).ToList();
                            filteredProducts = filteredProducts.Where(p => p.UnitPrice <= maxUnitPriceQuery).ToList();

                        }
                    }
                    else
                    {
                        if (minUnitPriceQuery > 0)
                        {
                            filteredProducts = filteredProducts.Where(p => p.UnitPrice >= minUnitPriceQuery).ToList();
                        }
                        if (maxUnitPriceQuery > 0)
                        {
                            filteredProducts = filteredProducts.Where(p => p.UnitPrice <= maxUnitPriceQuery).ToList();
                        }
                    }
                }
                    // Pagination
                    int totalItems = filteredProducts.Count();
                filteredProducts = filteredProducts.Skip((page - 1) * pageSize).Take(pageSize).ToList();

                ViewBag.Page = page;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalItems = totalItems;

                return View(new ProductFilterViewModel
                {
                    Products = filteredProducts
                });
                //return View(products);
                //return View(service.GetProducts());
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem retrieving the products, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());
                return View();
            }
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
            try
            {
                if (Session["Username"] == null)
                    return RedirectToAction("NoPermission", "Login");

                ModelHelpers.ReplaceNullStringsWithEmpty(info);

                info = service.AddProduct(info);

                if (info.Errors.Count == 0)
                {
                    TempData["Success"] = "Product created successfully.";
                    return RedirectToAction("ManageProducts");
                }

                return View(info);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem creating the product, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());

                return View(info);
            }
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

            ViewBag.Barcode = "BAR-" + prodID.ToString();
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