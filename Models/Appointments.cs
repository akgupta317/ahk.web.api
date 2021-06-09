using System;

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AHKAPIs
{
    [BsonIgnoreExtraElements]
    public class Appointments
    {
        public ObjectId ID { get; set; }
        public string userId { get; set; }
        public string datetime { get; set; }
        public int storeId { get; set; }
   
    }
}