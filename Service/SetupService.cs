using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Service
{
    public class SetupService
    {
        private readonly SetupRepo repo;

        public SetupService()
        {
            repo = new SetupRepo();
        }

        #region Customer
        public List<Customer> GetCustomers()
        {
            return repo.GetCustomers();
        }

        public Customer GetCustomer(int custID)
        {
            return repo.GetCustomer(custID);
        }

        public bool EditCustomer(Customer info)
        {
            return repo.EditCustomer(info);
        }

        public bool AddCustomer(Customer info)
        {
            return repo.AddCustomer(info);
        }
        #endregion

        #region Product
        public List<ProductAPI> GetProductsForAPI()
        {
            return repo.GetProductsForAPI();
        }

        public List<Product> GetProducts()
        {
            return repo.GetProducts();
        }

        public Product GetProduct(int prodID)
        {
            return repo.GetProduct(prodID);
        }

        public string GetSKU(int prodID)
        {
            return repo.GetSKU(prodID);
        }

        public bool EditProduct(Product info, int userID, string username)
        {
            return repo.EditProduct(info, userID, username);
        }

        public bool AddProduct(Product info)
        {
            return repo.AddProduct(info);
        }

        public bool EnableDisableProduct(int prodID, bool value)
        {
            return repo.EnableDisableProduct(prodID, value);
        }

        public void LoadProductsToSclaes()
        {
            repo.LoadProductsToSclaes();
        }
        #endregion
    }
}
