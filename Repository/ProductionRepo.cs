using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class ProductionRepo
    {
        private readonly DataAccess db;

        public ProductionRepo()
        {
            db = new DataAccess();
        }

        public List<Production> GetTodaysProduction()
        {
            List<Production> info = new List<Production>();

            DataTable dt = db.GetData("spGetTodaysProduction");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateProductionObj(row));
            }

            return info;
        }

        public List<Production> GetProductionByDates(DateTime startDate, DateTime endDate)
        {
            List<Production> info = new List<Production>();

            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@StartDate", SqlDbType.DateTime, 0, startDate, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.DateTime, 0, endDate, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProductionByDates", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateProductionObj(row));
            }

            return info;
        }

        public List<Production> GetProductionByDatesAndLot(DateTime startDate, DateTime endDate, string lotNo)
        {
            List<Production> info = new List<Production>();

            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@StartDate", SqlDbType.DateTime, 0, startDate, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.DateTime, 0, endDate, ParameterDirection.Input),
                new ParmStruct("@LotNo", SqlDbType.VarChar, 20, lotNo, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProductionByDatesAndLot", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateProductionObj(row));
            }

            return info;
        }

        public List<Production> GetProductionBySearchString(string searchString)
        {
            List<Production> info = new List<Production>();

            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@SearchString", SqlDbType.VarChar, 0, searchString, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProductionBySearchString", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateProductionObj(row));
            }

            return info;
        }

        public Production GetProductionDetails(string serialNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@SerialNo", SqlDbType.VarChar, 20, serialNo, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProductionDetails", parms);

            return PopulateProductionObj(dt.Rows[0]);
        }

        public List<Inventory> GetInventorySummary()
        {
            List<Inventory> info = new List<Inventory>();

            DataTable dt = db.GetData("spGetAllInventoryCounts");

            foreach(DataRow row in dt.Rows)
            {
                info.Add(PopulateInventorySummaryObj(row));
            }

            return info;
        }

        public List<Inventory> GetInventoryDetails()
        {
            List<Inventory> info = new List<Inventory>();

            DataTable dt = db.GetData("spGetInventoryDetails");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateInventoryDetailsObj(row));
            }

            return info;
        }

        public List<Inventory> GetInventoryDetailsBySearchString(string searchString)
        {
            List<Inventory> info = new List<Inventory>();

            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@SearchString", SqlDbType.VarChar, 0, searchString, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetInventoryDetailsBySearchString", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateInventoryDetailsObj(row));
            }

            return info;
        }

        public bool MarkInventoryAsDeleted(int prodID, int amtToDelete)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ProdID", SqlDbType.Int, int.MaxValue, prodID, ParameterDirection.Input),
                new ParmStruct("@AmtToDelete", SqlDbType.Int, int.MaxValue, amtToDelete, ParameterDirection.Input)
            };

            return db.SendData("spMarkInventoryAsDeleted", parms) > 0;
        }

        private static Inventory PopulateInventoryDetailsObj(DataRow row)
        {
            return new Inventory
            {
                ProdID = Convert.ToInt32(row["ProdID"]),
                EnglishName = row["EnglishName"].ToString(),
                SerialNo = row["SerialNo"].ToString(),
                LotNo = row["LotNo"].ToString(),
                RecDateTime = Convert.ToDateTime(row["RecDateTime"])
            };
        }

        private static Inventory PopulateInventorySummaryObj(DataRow row)
        {
            return new Inventory
            {
                ProdID = Convert.ToInt32(row["ProdID"]),
                EnglishName = row["EnglishName"].ToString(),
                QtyInInventory = Convert.ToInt32(row["QtyInInventory"])
            };
        }

        private static Production PopulateProductionObj(DataRow row)
        {
            Production info = new Production
            {
                DeviceID = Convert.ToInt32(row["DeviceID"]),
                ProdID = Convert.ToInt32(row["ProdID"]),
                ProductName = row["EnglishName"].ToString(),
                LotNo = row["LotNo"].ToString(),
                SerialNo = row["SerialNo"].ToString(),
                GrossWeight = Convert.ToDecimal(row["GrossWeight"]),
                TareWeight = Convert.ToDecimal(row["TareWeight"]),
                NetWeight = Convert.ToDecimal(row["NetWeight"]),
                Unit = row["Unit"].ToString(),
                RecDateTime = Convert.ToDateTime(row["RecDateTime"]),
                HST = Convert.ToDecimal(row["HST"]),
                UnitPrice = Convert.ToDecimal(row["UnitPrice"]),
                Price = Convert.ToDecimal(row["Price"]),
                TotalPrice = Convert.ToDecimal(row["TotalPrice"]),
                CustomerName = row["CustName"].ToString(),
                OrderNo = row["OrderNo"].ToString(),
                InventoryFlag = Convert.ToBoolean(row["InventoryFlag"]),
                ProdReturn = Convert.ToBoolean(row["ProdReturn"]),
                DeleteFlag = Convert.ToBoolean(row["DeleteFlag"]),
                DeviceIP = row["DeviceIP"].ToString()
            };

            if (row.IsNull("SoldDateTime"))
                info.SoldDateTime = null;
            else
                info.SoldDateTime = Convert.ToDateTime(row["SoldDateTime"]);

            if (row.IsNull("CustomerID"))
                info.CustomerID = null;
            else
                info.CustomerID = Convert.ToInt32(row["CustomerID"]);

            if (row.IsNull("OrderCollectDateTime"))
                info.OrderCollectDateTime = null;
            else
                info.OrderCollectDateTime = Convert.ToDateTime(row["OrderCollectDateTime"]);

            return info;
        }
    }
}
