using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IRepository
    {
        public Task<bool> RegisterForMembership(PatientInfoDetail pObj);


        public Task<IList<PatientInfoDetail>> GetAllPatients();

        public Task<bool> CancelMembership(int registrationId);

        public Task<bool> UpdateEmail(int registrationId, string email);
    }
}
