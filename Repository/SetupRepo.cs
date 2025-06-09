using DAL;
using Model;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class SetupRepo
    {
        private readonly DataAccess db;

        public SetupRepo()
        {
            db = new DataAccess();
        }

        #region Customer
        public List<Customer> GetCustomers()
        {
            List<Customer> info = new List<Customer>();

            DataTable dt = db.GetData("spGetCustomers");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateCustomerObj(row));
            }

            return info;
        }

        public Customer GetCustomer(int custID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@CustID", SqlDbType.Int, 0, custID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetCustomer", parms);

            if (dt.Rows.Count > 0)
            {
                return PopulateCustomerObj(dt.Rows[0]);
            }

            return null;
        }

        public Customer EditCustomer(Customer info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@CustID", SqlDbType.Int, 0, info.CustID, ParameterDirection.Input),
                new ParmStruct("@CustName", SqlDbType.VarChar, 255, info.CustName, ParameterDirection.Input),
                new ParmStruct("@CustPhone", SqlDbType.VarChar, 255, info.CustPhone, ParameterDirection.Input),
                new ParmStruct("@CustEmail", SqlDbType.VarChar, 255, info.CustEmail, ParameterDirection.Input),
                new ParmStruct("@CustAddress", SqlDbType.VarChar, 255, info.CustAddress, ParameterDirection.Input),
                new ParmStruct("@CustNote", SqlDbType.VarChar, 255, info.CustNote, ParameterDirection.Input)
            };

            int affected = db.SendData("spEditCustomer", parms);

            if (affected < 0)
            {
                info.AddError(new ValidationError(
                    "There was a problem updating the customer, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home.",
                    ErrorType.System));
            }

            return info;
        }

        public Customer AddCustomer(Customer info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@CustName", SqlDbType.VarChar, 255, info.CustName, ParameterDirection.Input),
                new ParmStruct("@CustPhone", SqlDbType.VarChar, 255, info.CustPhone, ParameterDirection.Input),
                new ParmStruct("@CustEmail", SqlDbType.VarChar, 255, info.CustEmail, ParameterDirection.Input),
                new ParmStruct("@CustAddress", SqlDbType.VarChar, 255, info.CustAddress, ParameterDirection.Input),
                new ParmStruct("@CustNote", SqlDbType.VarChar, 255, info.CustNote, ParameterDirection.Input)
            };

            int affected = db.SendData("spAddCustomer", parms);

            if (affected < 0)
            {
                info.AddError(new ValidationError(
                    "There was a problem creating the customer, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home.",
                    ErrorType.System));
            }

            return info;
        }

        public List<Order> GetOrdersByCustomer(int customerID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@CustomerID", SqlDbType.Int, 0, customerID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetOrdersByCustomer", parms);

            return dt.AsEnumerable().Select(row => PopulateOrder(row)).ToList();
        }

        private static Order PopulateOrder(DataRow row)
        {
            return new Order()
            {
                OrderNo = row["OrderNo"].ToString(),
                CustomerID = Convert.ToInt32(row["CustomerID"]),
                ProductCount = Convert.ToInt32(row["ProductCount"]),
                LastUpdated = Convert.ToDateTime(row["LastUpdated"])
            };
        }

        private static Customer PopulateCustomerObj(DataRow row)
        {
            return new Customer
            {
                CustID = Convert.ToInt32(row["CustID"]),
                CustName = row["CustName"].ToString(),
                CustPhone = row["CustPhone"].ToString(),
                CustEmail = row["CustEmail"].ToString(),
                CustAddress = row["CustAddress"].ToString(),
                CustNote = row["CustNote"].ToString()
            };
        }

        #endregion

        #region Product
        public List<ProductAPI> GetProductsForAPI()
        {
            List<ProductAPI> info = new List<ProductAPI>();

            DataTable dt = db.GetData("spGetProductsForAPI");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                        new ProductAPI
                        {
                            ProductID = Convert.ToInt32(row["ProductID"]),
                            ProductName = row["ProductName"].ToString(),
                            QuantityInInventory = Convert.ToInt32(row["QuantityInInventory"])
                        }
                    );
            }

            return info;
        }

        public List<Product> GetProducts()
        {
            List<Product> info = new List<Product>();

            DataTable dt = db.GetData("spGetProducts");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateProductObj(row));
            }

            return info;
        }

        public Product GetProduct(int prodID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@ProdID", SqlDbType.Int, 0, prodID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProduct", parms);

            return PopulateProductObj(dt.Rows[0]);
        }

        public string GetSKU(int prodID)
        {
            string strSKU = "";
            DataTable dt = db.GetData("SELECT SKU FROM Products WHERE ProdID = " + @prodID.ToString(), null, CommandType.Text);

            foreach (DataRow row in dt.Rows)
            {
                strSKU = row["SKU"].ToString();

            }
            return strSKU;

        }

        public Product EditProduct(Product info, int userID, string username)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@ProdID", SqlDbType.Int, 0, info.ProdID, ParameterDirection.Input),
                new ParmStruct("@EnglishName", SqlDbType.VarChar, 255, info.EnglishName, ParameterDirection.Input),
                new ParmStruct("@FrenchName", SqlDbType.VarChar, 255, info.FrenchName, ParameterDirection.Input),
                new ParmStruct("@Code", SqlDbType.VarChar, 20, info.Code, ParameterDirection.Input),
                new ParmStruct("@SoldIndividually", SqlDbType.Bit, 0, info.SoldIndividually, ParameterDirection.Input),
                new ParmStruct("@UnitPrice", SqlDbType.Money, 0, info.UnitPrice, ParameterDirection.Input),
                new ParmStruct("@HST", SqlDbType.Money, 0, info.HST, ParameterDirection.Input),
                new ParmStruct("@PricePerKg", SqlDbType.Money, 0, info.PricePerKg, ParameterDirection.Input),
                new ParmStruct("@PricePerLbs", SqlDbType.Money, 0, info.PricePerLbs, ParameterDirection.Input),
                new ParmStruct("@UserID", SqlDbType.Int, 0, userID, ParameterDirection.Input),
                new ParmStruct("@Username", SqlDbType.VarChar, 50, username, ParameterDirection.Input),
                new ParmStruct("@BBD", SqlDbType.Int, 0, info.BestBeforeDateDays, ParameterDirection.Input),
                new ParmStruct("@SKU", SqlDbType.VarChar, 20, info.SKU, ParameterDirection.Input)
            };

            int affected = db.SendData("spEditProduct", parms);

            if (affected < 0)
            {
                info.AddError(new ValidationError(
                    "There was a problem updating the product, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home.",
                    ErrorType.System));
            }

            return info;
        }

        public Product AddProduct(Product info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@EnglishName", SqlDbType.VarChar, 0, info.EnglishName, ParameterDirection.Input),
                new ParmStruct("@FrenchName", SqlDbType.VarChar, 0, info.FrenchName, ParameterDirection.Input),
                new ParmStruct("@Code", SqlDbType.VarChar, 0, info.Code, ParameterDirection.Input),
                new ParmStruct("@SoldIndividually", SqlDbType.Bit, 0, info.SoldIndividually, ParameterDirection.Input),
                new ParmStruct("@UnitPrice", SqlDbType.Money, 0, info.UnitPrice, ParameterDirection.Input),
                new ParmStruct("@HST", SqlDbType.Money, 0, info.HST, ParameterDirection.Input),
                new ParmStruct("@PricePerKg", SqlDbType.Money, 0, info.PricePerKg, ParameterDirection.Input),
                new ParmStruct("@PricePerLbs", SqlDbType.Money, 0, info.PricePerLbs, ParameterDirection.Input),
                new ParmStruct("@BBD", SqlDbType.Int, 0, info.BestBeforeDateDays, ParameterDirection.Input)
            };

            int affected = db.SendData("spAddProduct", parms);

            if (affected < 0)
            {
                info.AddError(new ValidationError(
                    "There was a problem creating the product, " +
                    "please screenshot this entire page and submit a ticket at: " +
                    "https://advateksupport.azurewebsites.net/Home.",
                    ErrorType.System));
            }

            return info;
        }

        public bool EnableDisableProduct(int prodID, bool value)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@ProdID", SqlDbType.Int, 0, prodID, ParameterDirection.Input),
                new ParmStruct("@Value", SqlDbType.Bit, 0, value, ParameterDirection.Input)
            };

            return db.SendData("spEnableDisableProduct", parms) > 0;
        }

        public void LoadProductsToSclaes()
        {
            db.SendData("spLoadAllProducts");
        }

        private static Product PopulateProductObj(DataRow row)
        {
            return new Product
            {
                ProdID = Convert.ToInt32(row["ProdID"]),
                EnglishName = row["EnglishName"].ToString(),
                FrenchName = row["FrenchName"].ToString(),
                Code = row["Code"].ToString(),
                SoldIndividually = Convert.ToBoolean(row["SoldIndividually"]),
                UnitPrice = Math.Round(Convert.ToDecimal(row["UnitPrice"]), 2, MidpointRounding.AwayFromZero),
                HST = Math.Round(Convert.ToDecimal(row["HST"]), 2, MidpointRounding.AwayFromZero),
                PricePerKg = Convert.ToDecimal(row["PricePerKg"]),
                PricePerLbs = Convert.ToDecimal(row["PricePerLbs"]),
                Enabled = Convert.ToBoolean(row["Enabled"]),
                BestBeforeDateDays = Convert.ToInt32(row["BestBeforeDateDays"]),
                SKU = row["SKU"].ToString(),
            };
        }


        #endregion
    }
}
