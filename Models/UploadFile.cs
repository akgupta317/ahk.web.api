using System;
using Microsoft.AspNetCore.Http;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AHKAPIs
{
    [BsonIgnoreExtraElements]
    public class UploadFile
    {
        public int Id { get; set; }

        public IFormFile file { get; set; }

        public  string storeId { get; set; }
       
   
    }
}