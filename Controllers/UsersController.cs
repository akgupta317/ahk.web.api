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
    public class UsersController : ControllerBase
    {
        [HttpGet]
        [Route("GetAllUsers")]
        public Array Get()
        {
            UsersDB Users = new UsersDB   ();
            List<Users> documents =  Users.GetAllUsers();
            return documents.ToArray();
        }

        [HttpGet]
        [Route("GetUsersByUsername")]
        public Array Get(string username)
        {
            UsersDB UsersDB = new UsersDB  ();
            List<Users> documents =  UsersDB  .GetUsersByUsername(username);
            return documents.ToArray();
        }

        [HttpPost]
        [Route("AddUser")]
        public Boolean PostAddStore([FromBody] Users user)
        {   
            UsersDB UsersDB = new UsersDB  ();
            UsersDB.AddUsers(user);
            return true;
        }
    }
}