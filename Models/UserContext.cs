using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AHKAPIs
{
    [BsonIgnoreExtraElements]
    public class UserContext
    {
        public string userid { get; set; }
        public string username { get; set; }
        public string useremail { get; set; }
        public string usermobile { get; set; }
        public DateTime dateofbirth { get; set; }
        public string userdisplaypicture { get; set; }   
        public int usertype { get; set; }
    }
}