using DAL.Interfaces;
using DAL.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace NewLifeHospital.Controllers
{
    public class OperationController : Controller
    {

        private readonly IRepository repo;

        public OperationController(IRepository repo)
        {
            this.repo = repo;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult RegisterForMembership()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RegisterForMembership(NewLifeHospital.Models.Patient pObj)
        {
            if (ModelState.IsValid)
            {
                DAL.Models.PatientInfoDetail pInfo = new DAL.Models.PatientInfoDetail()
                {
                    PatientName = pObj.PatientName,
                    Age = pObj.Age,
                    Gender = pObj.Gender,
                    BloodGroup = pObj.BloodGroup,
                    ContactNumber = pObj.ContactNumber,
                    EmailID = pObj.EmailID
                };
                    var result = await repo.RegisterForMembership(pInfo);
                if (result)
                {
                    ViewBag.Message = "Membership Registered Successfully!";
                }
                else
                {
                    ViewBag.Message = "Registration Failed. Please try again.";
                }
            }
            return View();

        }

        [HttpGet]
        public async Task<IActionResult> Cancel()
        {
            var patients = await repo.GetAllPatients();
            if (patients.Count > 0)
            {
              ViewBag.Patients = patients;

            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int ID)
        {
            var patients = await repo.GetAllPatients();
            ViewBag.Patients = patients;
            var result = await repo.CancelMembership(ID);
            if (result)
            {
                ViewBag.Message = "Membership Cancelled Successfully!";
            }
            else
            {
                ViewBag.Message = "Cancellation Failed. Please check the Registration ID.";
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UpdateEmail()
        {
            var res = await repo.GetAllPatients();
            ViewBag.Patients= res;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UpdateEmail(int ID, string EmailId)
        {
            var res = await repo.GetAllPatients();
            ViewBag.Patients = res;

            var result = await repo.UpdateEmail(ID, EmailId);
            if (result)
            {
                ViewBag.Message = "Email Updated Successfully!";
            }
            else
            {
                ViewBag.Message = "Update Failed. Please check the Registration ID.";
            }
            return View();
        }

        
    }
}
