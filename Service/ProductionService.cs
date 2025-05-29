using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ProductionService
    {
        private readonly ProductionRepo repo;

        public ProductionService()
        {
            repo = new ProductionRepo();
        }

        public List<Production> GetTodaysProduction()
        {
            return repo.GetTodaysProduction();
        }

        public List<Production> GetProductionByDates(DateTime startDate, DateTime endDate)
        {
            return repo.GetProductionByDates(startDate, endDate);
        }

        public List<Production> GetProductionByDatesAndLot(DateTime startDate, DateTime endDate, string lotNo)
        {
            return repo.GetProductionByDatesAndLot(startDate, endDate, lotNo);
        }

        public List<Production> GetProductionBySearchString(string searchString)
        {
            return repo.GetProductionBySearchString(searchString);
        }

        public Production GetProductionDetails(string serialNo)
        {
            return repo.GetProductionDetails(serialNo);
        }

        public List<Inventory> GetInventorySummary()
        {
            return repo.GetInventorySummary();
        }

        public List<Inventory> GetInventoryDetails()
        {
            return repo.GetInventoryDetails();
        }

        public List<Inventory> GetInventoryDetailsBySearchString(string searchString)
        {
            return repo.GetInventoryDetailsBySearchString(searchString);
        }

        public bool MarkInventoryAsDeleted(int prodID, int amtToDelete)
        {
            return repo.MarkInventoryAsDeleted(prodID, amtToDelete);
        }
    }
}
