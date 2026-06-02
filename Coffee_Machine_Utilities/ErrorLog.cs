using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coffee_Machine_Utilities
{
    public class ErrorLog
    {
        private static string _serviceName;
        private static string _connectionString;

        public ErrorLog()
        { }

        public ErrorLog(string serviceName, string connectionString)
        {
            _serviceName = serviceName;
            _connectionString = connectionString;
        }
    }
}
