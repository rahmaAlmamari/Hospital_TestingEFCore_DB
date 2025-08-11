using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_TestingEFCore_DB.Models
{
    public class Room
    {
        public int RoomNumber { get; set; }
        public string RoomType { get; set; }
        public string RoomAvailability { get; set; }
    }
}
