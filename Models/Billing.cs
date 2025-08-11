using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_TestingEFCore_DB.Models
{
    public class Billing
    {
        public int BillingID { get; set; }
        public int PatientID { get; set; }
        public int MedicalRecordsID { get; set; }
        public DateTime BillingDate { get; set; }
    }
}
