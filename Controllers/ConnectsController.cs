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
    public class ConnectsController : ControllerBase
    {
        [HttpGet]
        [Route("GetAllConnects")]
        public Array Get()
        {
            ConnectsDB Connects = new ConnectsDB();
            List<Connects> documents =  Connects.GetAllConnects();
            return documents.ToArray();
        }

        [HttpGet]
        [Route("GetConnectsByUsername")]
        public Array Get(string username)
        {
            ConnectsDB ConnectsDB = new ConnectsDB();
            List<Connects> documents =  ConnectsDB.GetConnectsByUsername(username);
            return documents.ToArray();
        }

        [HttpPost]
        [Route("AddConnect")]
        public Boolean PostAddAppointment([FromBody] Connects connect)
        {   
            ConnectsDB ConnectsDB = new ConnectsDB();
            ConnectsDB.AddConnects(connect);
            return true;
        }
    }
}