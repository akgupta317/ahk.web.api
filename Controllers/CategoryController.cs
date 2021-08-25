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
    public class CategoryController : ControllerBase
    {
        ///gets top 10 brands by default
        [HttpGet]
        [Route("GetCategories")]
        public List<Category> Get()
        {
            CategoryDB categoryDB = new CategoryDB();
            List<Category> documents = categoryDB.GetCategories();
            return documents;
        }

        [HttpPost]
        [Authorize]
        [Route("SaveCategories")]
        public bool SaveCategories(List<Category> categories)
        {
            GenrateContext genrateContext = new GenrateContext();
            Users userContext = genrateContext.GenrateUserContext(User.Claims.FirstOrDefault().Value);
            if (userContext.usertype == 1)
            {
                CategoryDB categoryDB = new CategoryDB();
                return categoryDB.SaveCategories(categories);
            }
            else
            {
                return false;
            }

        }


    }
}