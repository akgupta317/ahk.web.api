using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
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

        [HttpGet]
        [Route("GetItemsByCategories")]
        public Array GetItemsByCategories(string categories)
        {
            ItemDB itemDB = new ItemDB();
            List<Item> documents = itemDB.GetItemsByCategories(categories);
            return documents.ToArray();
        }

        [Authorize]
        [HttpPost]
        [Route("SaveItems")]
        public bool SaveItems(List<Item> items)
        {
            ItemDB itemDB = new ItemDB();
            return itemDB.SaveItem(items);

        }

        [HttpGet]
        [Route("SearchItem")]
        public List<Item> SearchItem(string keyword)
        {
            ItemDB itemDB = new ItemDB();
            return itemDB.SearchItem(keyword);

        }
    }
}
