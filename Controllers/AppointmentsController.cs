using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AHKAPIs.Heler;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

using MongoDB.Bson;

namespace AHKAPIs.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AppointmentsController : ControllerBase
    {
        ///gets top 10 brands by default
        [HttpGet]
        [Authorize]
        [Route("GetAllAppointments")]
        public Array Get()
        {
            AppointmentsDB appointments = new AppointmentsDB();
            List<Appointments> documents = appointments.GetAllAppointments();
            return documents.ToArray();
        }

        [HttpGet]
        [Authorize]
        [Route("GetAppointmentsByLoginID")]
        public Array GetAppointmentsByLoginID()
        {
            GenrateContext genrateContext = new GenrateContext();
            Users userContext = genrateContext.GenrateUserContext(User.Claims.FirstOrDefault().Value);
            List<Appointments> documents = new List<Appointments>();
            if (userContext.usertype == 0)
            {
                AppointmentsDB appointmentsDB = new AppointmentsDB();
                documents = appointmentsDB.GetAppointmentsById(userContext.userid);
            }
            else
            {
                StoresDB StoresDB = new StoresDB();
                List<Stores> StoreLst = StoresDB.GetStoresByUser(userContext.username);
                AppointmentsDB appointmentsDB = new AppointmentsDB();
                documents = appointmentsDB.GetAppointmentsByStoreId(StoreLst.FirstOrDefault().storeid);
            }

            return documents.ToArray();
        }

        [HttpPost]
        [Authorize]
        [Route("PostAppointments")]
        public Boolean PostAppointments([FromBody] Appointments appointment)
        {

            GenrateContext genrateContext = new GenrateContext();
            Users userContext = genrateContext.GenrateUserContext(User.Claims.FirstOrDefault().Value);
            appointment.userId = userContext.userid;
            AppointmentsDB appointmentsDB = new AppointmentsDB();
            appointmentsDB.AddAppointments(appointment);
            return true;

        }
    }
}