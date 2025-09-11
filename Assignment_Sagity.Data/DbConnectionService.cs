using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Sagity.Data
{
    public class DbConnectionService
    {
        private readonly IConfiguration _configuration;

        public DbConnectionService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Method to get TestDB connection string
        public string GetConnectionString()
        {
            return _configuration.GetConnectionString("SqlConnection");
        }
    }
}
