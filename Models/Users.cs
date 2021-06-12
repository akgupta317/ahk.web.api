using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AHKAPIs
{
    [BsonIgnoreExtraElements]
    public class Users
    {
        public ObjectId ID { get; set; }
        public string userid { get; set; }
        public string username { get; set; }
        public string password { get; set; }

        public string useremail { get; set; }
        public string usermobile { get; set; }
        public string securityquestion { get; set; }
        public string securityanswer { get; set; }
        public DateTime dateofbirth { get; set; }
        public string userdisplaypicture { get; set; }
        public string socialidtype { get; set; }
        public string socialid { get; set; }
        public int usertype { get; set; }
    }
}