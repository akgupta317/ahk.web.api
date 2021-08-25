using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AHKAPIs
{
    [BsonIgnoreExtraElements]
    public class Item
    {
        public ObjectId ID { get; set; }
        public string name { get; set; }
        public int price { get; set; }

        public string imageURL { get; set; }

        public string description { get; set; }
        public string brand { get; set; }
        public string searchKeywords { get; set; }
        public string size { get; set; }
        public string ratingAvg { get; set; }
        public string inventoryCount { get; set; }
        public string dateCreated { get; set; }
        public string storeName { get; set; }
        public int storeid { get; set; }
        public string location { get; set; }
        public string Category { get; set; }
    }
}