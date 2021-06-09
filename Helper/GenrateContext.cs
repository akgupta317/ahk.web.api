using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;

namespace AHKAPIs.Heler
{
    public  class GenrateContext:ControllerBase
    {
        public Users GenrateUserContext(string userName)
        {
            UsersDB usersDB = new UsersDB();
            return (usersDB.GetUsersByUsername(userName).FirstOrDefault());
            
        }
        
    }

}