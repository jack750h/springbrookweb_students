using Model;
using Model.Entities;
using Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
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

        public Customer EditCustomer(Customer info)
        {
            if(ValidateCustomer(info))
                return repo.EditCustomer(info);

            return info;
        }

        public Customer AddCustomer(Customer info)
        {
            if(ValidateCustomer(info))
                return repo.AddCustomer(info);

            return info;
        }

        public List<Order> GetOrdersByCustomer(int customerID)
        {
            return repo.GetOrdersByCustomer(customerID);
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

        public Product EditProduct(Product info, int userID, string username)
        {
            if(ValidateProduct(info))
                return repo.EditProduct(info, userID, username);

            return info;
        }

        public Product AddProduct(Product info)
        {
            if (ValidateProduct(info))
                return repo.AddProduct(info);

            return info;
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

        #region Validations
        public bool ValidateCustomer(Customer customer)
        {
            // Validate Entity
            List<ValidationResult> results = new List<ValidationResult>();
            Validator.TryValidateObject(customer, new ValidationContext(customer), results, true);

            foreach (ValidationResult e in results)
            {
                if (string.IsNullOrEmpty(customer.CustEmail) && 
                    e.MemberNames.Contains(nameof(Customer.CustEmail)))
                    continue;

                customer.AddError(new ValidationError(e.ErrorMessage, ErrorType.Model));
            }

            return customer.Errors.Count == 0;
        }

        public bool ValidateProduct(Product product)
        {
            // Validate Entity
            List<ValidationResult> results = new List<ValidationResult>();
            Validator.TryValidateObject(product, new ValidationContext(product), results, true);

            foreach (ValidationResult e in results)
            {
                product.AddError(new ValidationError(e.ErrorMessage, ErrorType.Model));
            }

            return product.Errors.Count == 0;
        }
        #endregion
    }
}
