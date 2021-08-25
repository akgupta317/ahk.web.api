using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;

namespace AHKAPIs
{
    [BsonIgnoreExtraElements]
    public class Category
    {
        [JsonProperty("_id")]
        public ObjectId _id { get; set; }

        [JsonProperty("name")]
        public string name { get; set; }

        [JsonProperty("level")]
        public int level { get; set; }

        [JsonProperty("categoryId")]
        public Guid categoryId { get; set; }

        [JsonProperty("parentcategoryId")]
        public Guid parentcategoryId { get; set; }

    }
}