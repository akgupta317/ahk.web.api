using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AHKAPIs.Heler;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.IdentityModel.Tokens;

using MongoDB.Bson;
using Newtonsoft.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using SocketIOClient;

namespace AHKAPIs.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LoginsController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public LoginsController(IHttpContextAccessor httpContextAccessor)
        {
            this._httpContextAccessor = httpContextAccessor;
        }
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

        [HttpPost]
        [Route("UserLogin")]
        public UserContext AddLogin([FromBody] Users user)
        {
            Client socket;
            UserContext userContext = new UserContext();
            UsersDB usersDB = new UsersDB();
            UserLogin userLogin = usersDB.GetUsersLoginByUsername(user.username);
            if (!object.ReferenceEquals(null, userLogin))
            {
                PasswordHash passwordHash = new PasswordHash();
                if(passwordHash.Verify(user.password, userLogin.saltpassword, userLogin.hashpassword))
                {
                    GenrateToken(user);
                    userContext= usersDB.GetUserConttextByUsername(user.username);
                    //if (userContext.usertype == 1)
                    //{
                    //    socket = new Client("http://127.0.0.1:3000/");
                    //    socket.Emit("Users", userContext);
                      
                    //}
                   
                }
                else
                {
                    return null;
                }  
            }
            else
            {
                usersDB.AddUsers(user);
                GenrateToken(user);
                userContext= usersDB.GetUserConttextByUsername(user.username);

            }
            return userContext;


        }

        private void GenrateToken(Users user)
        {
            var claims = new[]{
                    new Claim(JwtRegisteredClaimNames.Sub,user.username),
                    new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString())
                    };
            var singinkey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(Encoding.UTF8.GetBytes("this is my custom Secret key for authnetication"));
            var token = new JwtSecurityToken(
                issuer: AppConstant.HostName,
                audience: AppConstant.HostName,
                expires: DateTime.UtcNow.AddHours(1),
                claims: claims,
                signingCredentials: new Microsoft.IdentityModel.Tokens.SigningCredentials(singinkey, SecurityAlgorithms.HmacSha256)
            );
            CookieOptions cookieOptions = new CookieOptions()
            {
                HttpOnly = false,
                Domain = AppConstant.HostName, 
                Secure=true,
                SameSite=SameSiteMode.None
            };
            _httpContextAccessor.HttpContext.Response.Headers.Add("access-control-allow-credentials", "true");
            _httpContextAccessor.HttpContext.Response.Headers.Add("access-control-allow-origin", "https://availablehaikya.in");
            _httpContextAccessor.HttpContext.Response.Headers.Add("access-control-allow-methods", "GET, POST, PUT, HEAD, OPTIONS");
            _httpContextAccessor.HttpContext.Response.Headers.Add("access-control-allow-headers", "X-Custom-Header, Upgrade-Insecure-Requests,Content-Type");
            _httpContextAccessor.HttpContext.Response.Cookies.Append("Token", new JwtSecurityTokenHandler().WriteToken(token), cookieOptions);
        }
    }
}