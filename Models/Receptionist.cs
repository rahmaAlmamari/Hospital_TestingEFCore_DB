using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_TestingEFCore_DB.Models
{
    public class Receptionist
    {
        public int ReceptionistID { get; set; }
        public int UserID { get; set; }
        public int StaffID { get; set; }
        public string ReceptionistName { get; set; }
    }
}
