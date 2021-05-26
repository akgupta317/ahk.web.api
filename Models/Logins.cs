using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AHKAPIs
{
    [BsonIgnoreExtraElements]
    public class Logins
    {
        // public ObjectId ID { get; set; }
        public string loginid { get; set; }
        public string datetime { get; set; }    
        public string logintype { get; set; }
        public string sessionid { get; set; }
    }
}