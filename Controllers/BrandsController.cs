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
    public class BrandsController : ControllerBase
    {
        ///gets top 10 brands by default
        [HttpGet]
        public Array Get()
        {
            BrandsDB Brands = new BrandsDB();
            List<Brands> documents =  Brands.GetAllBrands();
            return documents.ToArray();
        }

        [HttpGet]
        [Route("GetBrandsByUsername")]
        public Array Get(string username)
        {
            BrandsDB BrandsDB = new BrandsDB();
            List<Brands> documents =  BrandsDB.GetBrandsByUsername(username);
            return documents.ToArray();
        }

        [HttpPost]
        [Route("AddBrand")]
        public Boolean PostAddAppointment([FromBody] Brands brand)
        {   
            BrandsDB BrandsDB = new BrandsDB();
            BrandsDB.AddBrands(brand);
            return true;
        }
    }
}