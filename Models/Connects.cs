using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AHKAPIs
{
    [BsonIgnoreExtraElements]
    public class Connects
    {
        public ObjectId ID { get; set; }
        public int connectid { get; set; }
        public string connecttype { get; set; }
        public DateTime starttimestamp { get; set; }
        public string startdate { get; set; }
        public string starttime { get; set; }
        public string enddate { get; set; }
        public string endtime { get; set; }
        public string storeusername { get; set; }
        public string username { get; set; }
        public int userid { get; set; }
        public int streid { get; set; }
    }
}