using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repo
{
    public class Repository:IRepository
    {

        private readonly Database.PatientInfoDbContext _dbContext;
        public Repository(Database.PatientInfoDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        public async Task<bool> RegisterForMembership(Models.PatientInfoDetail pObj)
        {
            await _dbContext.PatientInfoDetails.AddAsync(pObj);
            var result = await _dbContext.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> CancelMembership(int registrationId)
        {
            var patient = await _dbContext.PatientInfoDetails.FindAsync(registrationId);
            if (patient != null)
            {
                _dbContext.PatientInfoDetails.Remove(patient);
                var result = await _dbContext.SaveChangesAsync();
                return result > 0;
            }
            return false;
        }

        public async Task<bool> UpdateEmail(int registrationId, string email)
        {
            var patient = await _dbContext.PatientInfoDetails.FindAsync(registrationId);
            if (patient != null)
            {
                patient.EmailID = email;
                _dbContext.PatientInfoDetails.Update(patient);
                var result = await _dbContext.SaveChangesAsync();
                return result > 0;
            }
            return false;
        }


        public async Task<IList<PatientInfoDetail>> GetAllPatients()
        {
            return await _dbContext.PatientInfoDetails.ToListAsync();
        }

    }

}
