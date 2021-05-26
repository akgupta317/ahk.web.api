using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

using MongoDB.Bson;
using Newtonsoft.Json;

namespace AHKAPIs.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LoginsController : ControllerBase
    {
        ///gets top 10 brands by default
        [HttpGet]
        [Route("GetAllLogins")]
        public Array Get()
        {
            LoginsDB logindb = new LoginsDB();
            List<Logins> documents =  logindb.GetAllLogins();
            return documents.ToArray();
        }

        [HttpGet]
        [Route("GetLoginById")]
        public Array Get(string loginid)
        {
            LoginsDB logindb = new LoginsDB();
            List<Logins> documents =  logindb.GetLoginById(loginid);
            return documents.ToArray();
        }

        [HttpPost]
        [Route("AddLogin")]
        public Boolean PostAddLogin([FromBody] Logins logindata)
        {   
            LoginsDB logindb = new LoginsDB();
            logindb.AddLogins(logindata);
            return true;
        }
    }
}