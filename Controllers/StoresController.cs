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
    public class StoresController : ControllerBase
    {

        private readonly ILogger<StoresController> _logger;

        public StoresController(ILogger<StoresController> logger)
        {
            _logger = logger;
            _logger.LogDebug(1, "NLog injected into StoresController");
        }

        ///gets top 10 brands by default
        [HttpGet]
        [Route("GetAllStores")]
        public Array Get()
        {
            StoresDB Stores = new StoresDB();
            List<Stores> documents =  Stores.GetAllStores();
            return documents.ToArray();
        }

        [HttpGet]
        [Route("GetStoresByUsername")]
        public Array Get(string username)
        {
            StoresDB StoresDB = new StoresDB();
            List<Stores> documents =  StoresDB.GetStoresByUsername(username);
            return documents.ToArray();
        }

        [HttpPost]
        [Route("AddStore")]
        public Boolean PostAddStore([FromBody] Stores store)
        {   
            StoresDB StoresDB = new StoresDB();
            StoresDB.AddStores(store);
            return true;
        }

        [HttpGet]
        [Route("SearchStore")]
        public List<Stores> SearchStore(string keyword)
        {
            StoresDB StoresDB = new StoresDB();
           return StoresDB.SearchStore(keyword);
            
        }
    }
}