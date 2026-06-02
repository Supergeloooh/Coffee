using Coffee_Machine_Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coffee_Machine_DTO.Coffee
{
    public class GetBrewCoffee
    {
        public class GetCaseList : JQGridFilter
        {
            public int ID { get; set; }
        }
    }
}
