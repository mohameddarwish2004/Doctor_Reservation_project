using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCproject.Models;
using MVCproject.ViewModels;
using System.Diagnostics;

namespace MVCproject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index( Filter filter )
        {
            var doc = db.Doctors.AsQueryable();
            ViewBag.doctors = doc.ToList();
            if (filter.DoctorName is not null)
            {
                doc = doc.Where(d => d.Name.Contains(filter.DoctorName));
            }
            if(filter.Specialization is not null)
            {
                doc = doc.Where(d => d.SpecializationId == filter.Specialization);
            }



            return View(doc.ToList());
        }

        public IActionResult Privacy()
        {
            return View();
        }
        private ApplicationDbContext db = new ApplicationDbContext();
        public IActionResult BookAppointment(int id )
        {
            var doctor = db.Doctors.FirstOrDefault(d => d.Id == id);
            if (doctor == null)
            {
                return NotFound(); // doctor not found
            }
            return View(doctor);
        }
        [HttpPost]
        public IActionResult BookAppointment(int doctorId, string patientName, DateOnly appointDate, TimeOnly appointmentTime)
        {
            if (ModelState.IsValid)
            {
                db.Appointments.Add(new Appointment
                {
                    PatientName = patientName,
                    AppointmentDate = appointDate,
                    AppointmentTime = appointmentTime,
                    DoctorId = doctorId
                });

                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View();
        }





        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
