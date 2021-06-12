using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace AHKAPIs.Controllers
{

    [ApiController]
    [Route("[controller]")]

    public class AuthController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetTonken(string username,string pass )
        {
           if(username!="" && pass!=""){
               var claims= new[]{
                   new Claim(JwtRegisteredClaimNames.Sub,username),
                   new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString())
               };
               var singinkey= new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(Encoding.UTF8.GetBytes("this is my custom Secret key for authnetication"));
               var token= new JwtSecurityToken(
                   issuer: AppConstant.HostName,
                   audience: AppConstant.HostName,
                   expires:DateTime.UtcNow.AddHours(1),
                   claims:claims,
                   signingCredentials:new Microsoft.IdentityModel.Tokens.SigningCredentials(singinkey,SecurityAlgorithms.HmacSha256) 
               );
               return Ok(new {
                token= new JwtSecurityTokenHandler().WriteToken(token),
                expiration= token.ValidTo
               });
           }
            else
           {
               return Unauthorized();
           }
        }
    }
}
