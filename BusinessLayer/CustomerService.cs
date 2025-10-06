using System.Collections.Generic;
using DAL;

namespace BusinessLayer
{
    public class CustomerService
    {
        private CustomerDB _db;

        // Pass the connection string from UI
        public CustomerService(string connectionString)
        {
            _db = new CustomerDB(connectionString);
        }

        public int GetCustomerCount()
        {
            return _db.GetCustomerCount();
        }

        public List<string> GetCustomerNames()
        {
            return _db.GetCustomerLastNames();
        }
    }
}

