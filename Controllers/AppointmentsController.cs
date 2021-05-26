using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
        [Route("GetAllAppointments")]
        public Array Get()
        {
            AppointmentsDB appointments = new AppointmentsDB();
            List<Appointments> documents =  appointments.GetAllAppointments();
            return documents.ToArray();
        }

        [HttpGet]
        [Route("GetAppointmentsByLoginID")]
        public Array Get(string loginid)
        {
            AppointmentsDB appointmentsDB = new AppointmentsDB();
            List<Appointments> documents =  appointmentsDB.GetAppointmentsById(loginid);
            return documents.ToArray();
        }

        [HttpPost]
        [Route("AddAppointment")]
        public Boolean PostAddAppointment([FromBody] Appointments appointment)
        {   
            AppointmentsDB appointmentsDB = new AppointmentsDB();
            appointmentsDB.AddAppointments(appointment);
            return true;
        }
    }
}