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
                    TempData["Success"] = "Customer edited successfully.";
                    return RedirectToAction("ManageCustomers");
                }

                return View(info);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem updating the customer, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());

                return View(info);
            }
        }

        public ActionResult ViewCustomer(int? customerID)
        {
            if (customerID == null)
                return RedirectToAction("ManageCustomers");

            var customer = service.GetCustomer(customerID.Value);

            if (customer == null)
                return RedirectToAction("ManageCustomers");

            var vm = new CustomerWithOrdersVM
            {
                Customer = customer,
                Orders = service.GetOrdersByCustomer(customerID.Value)
            };

            return View(vm);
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
                            ViewBag.ErrorMsg = "Maximum unit price must be upper than the minimum unit price.";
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
            try
            {
                if (Session["Username"] == null)
                    return RedirectToAction("NoPermission", "Login");

                ModelHelpers.ReplaceNullStringsWithEmpty(info);

                info = service.EditProduct(info, Convert.ToInt32(Session["UserID"]), 
                    Session["Username"].ToString());

                if (info.Errors.Count == 0)
                {
                    TempData["Success"] = "Product edited successfully.";
                    return RedirectToAction("ManageProducts");
                }

                return View(info);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem updating the product, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());

                return View(info);
            }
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
            try { 

            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            service.EnableDisableProduct(prodID, value);
            TempData["Success"] = "Product " + (value? "enabled " : "disabled ")  +  "successfully.";

            return RedirectToAction("ManageProducts");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was a problem " + (value? "enabling " : "disabling ")  + 
                    "the product, please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home";
                Console.Write(ex.ToString());

                return RedirectToAction("ManageProducts");
            }
        }

        [HttpGet]
        public JsonResult GetProductInfo(int id)
        {
            Product prod = service.GetProduct(id);

            return Json(prod, JsonRequestBehavior.AllowGet);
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