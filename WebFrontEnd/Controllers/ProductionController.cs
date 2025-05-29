using Microsoft.Reporting.WebForms;
using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class ProductionController : Controller
    {
        private readonly ProductionService service = new ProductionService();

        public ActionResult Index()
        {
            try
            {
                if (Session["Username"] == null)
                    return RedirectToAction("NoPermission", "Login");

                ViewBag.ReportViewer = GenerateProductionReport(service.GetTodaysProduction());

                return View();
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home", new { error = ex.Message });
            }
        }

        [HttpPost]
        public ActionResult Index(string searchString)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(searchString) || string.IsNullOrWhiteSpace(searchString))
            {
                ViewBag.ReportViewer = GenerateProductionReport(service.GetTodaysProduction());
                return View();
            }

            ViewBag.ReportViewer = GenerateProductionReport(service.GetProductionBySearchString(searchString));

            return View();
        }

        public ActionResult SearchByDatesAndLot()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View();
        }

        [HttpPost]
        public ActionResult SearchByDatesAndLot(DateTime? start, DateTime? end, string lotNo)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (!start.HasValue)
            {
                ViewBag.Msg = "Start Date is required!";
                return View();
            }
            if (!end.HasValue)
            {
                ViewBag.Msg = "End Date is required!";
                return View();
            }
            if (start.Value > end.Value)
            {
                ViewBag.Msg = "Start Date cannot be ahead of End Date!";
                return View();
            }

            if (string.IsNullOrEmpty(lotNo) || string.IsNullOrWhiteSpace(lotNo))
                ViewBag.ReportViewer = GenerateProductionReport(service.GetProductionByDates(start.Value, end.Value));
            else
                ViewBag.ReportViewer = GenerateProductionReport(service.GetProductionByDatesAndLot(start.Value, end.Value, lotNo));

            return View("Index");
        }

        public ActionResult Inventory()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            //ViewBag.ReportViewer = GenerateInventoryReport(service.GetInventoryDetails());

            return View(service.GetInventorySummary());
        }

        [HttpPost]
        public ActionResult Inventory(string searchString)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            List<Inventory> inventory = service.GetInventorySummary();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                //ViewBag.ReportViewer = GenerateInventoryReport(service.GetInventoryDetails());
                inventory = inventory.Where(prod => prod.EnglishName.ToLower().Contains(searchString.ToLower())).ToList();
            }

            return View(inventory);
        }

        [HttpPost]
        public ActionResult AddRemoveProduct(int amt, string addOrRemove)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return RedirectToAction("Inventory");
        }

        private ReportViewer GenerateProductionReport(List<Production> info)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            ViewBag.Count = info.Count();

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ProductionReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ProductionInfo", info));
            ReportParameter genDateTime = new ReportParameter("genDateTime", DateTime.Now.ToString("dddd, MMMM dd, yyyy"));
            reportViewer.LocalReport.SetParameters(genDateTime);

            return reportViewer;
        }

        private ReportViewer GenerateInventoryReport(List<Inventory> info)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            ViewBag.Count = info.Count();

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\InventoryReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("InventoryInfo", info));
            ReportParameter genDateTime = new ReportParameter("genDateTime", DateTime.Now.ToString("dddd, MMMM dd, yyyy"));
            reportViewer.LocalReport.SetParameters(genDateTime);

            return reportViewer;
        }
    }
}