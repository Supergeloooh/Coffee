using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Coffee_Machine_Core.Coffee
{
    public interface ICoffeeService
    {

        Task<IActionResult> GetBrewCoffee(APICredentials credentials, Form param);
    }
    public class CoffeeService : Coffee_Machine_Core.Shared.Utilities, ICoffeeService
    {
        private readonly ICoffeeDBAccess _dbAccess;

        //private readonly IArticleDBAccess _dbArticleAccess;
        public CoffeeService(CoffeeContext dbContext, IConfiguration iconfiguration, ICoffeeDBAccess dbAccess) : base(dbContext, iconfiguration)
        {
            _dbAccess = dbAccess;
            //_dbArticleAccess = dbArticleAccess;
        }
        public async Task<IActionResult> GetBrewCoffee(APICredentials credentials, Form param)
        {
        }
    }
}
