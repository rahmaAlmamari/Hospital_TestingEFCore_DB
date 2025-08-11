using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_TestingEFCore_DB.Models
{
    public class User
    {
        public int UserID { get; set; }
        public int StaffID { get; set; }
        public string UserName { get; set; }
        public string UserPassword { get; set; }
    }
}
