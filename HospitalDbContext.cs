using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Hospital_TestingEFCore_DB
{
    public class HospitalDbContext : DbContext
    {
        //to override the OnConfiguring method to set the connection string ...
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=DESKTOP-OGTF9QH;Initial Catalog=HospitalTestingEFCoreDB;Integrated Security=True;TrustServerCertificate=True");
        }
    }
}
