using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AHKAPIs.Controllers
{
    [ApiController]
    [Route("[controller]")]
   public class ItemController: ControllerBase
    {

        [HttpGet]
        [Route("GetAllItmes")]
        public Array Get()
        {
            ItemDB Users = new ItemDB();
            List<Item> documents = Users.GetAllItmes();
            return documents.ToArray();
        }

        [HttpGet]
        [Route("GetItemsByStoreId")]
        public Array Get(int storeId)
        {
            ItemDB Users = new ItemDB();
            List<Item> documents = Users.GetAllItmesByStoreId(storeId);
            return documents.ToArray();
        }
    }
}
