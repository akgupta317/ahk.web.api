using System;

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AHKAPIs
{
   
    
    [BsonIgnoreExtraElements]
    public class UserLogin
    {
        [BsonRepresentation(BsonType.Binary)]
        public byte[] hashpassword { get; set; }

        [BsonRepresentation(BsonType.Binary)]
        public byte[] saltpassword { get; set; }

        public string userid { get; set; }
        public string username { get; set; }
    }
}