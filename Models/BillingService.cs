using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_TestingEFCore_DB.Models
{
    public class BillingService
    {
        public int BillingServiceID { get; set; }
        public int BillingID { get; set; }
        public string ServicesName { get; set; }
         public double ServiceCost { get; set; }

    }
}
