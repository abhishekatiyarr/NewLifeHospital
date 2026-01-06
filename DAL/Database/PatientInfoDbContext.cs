using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DAL.Database
{
    public class PatientInfoDbContext : DbContext
    {
        public PatientInfoDbContext(DbContextOptions<PatientInfoDbContext> options) : base(options) { }

        public DbSet<PatientInfoDetail> PatientInfoDetails { get; set; }
    }
}
