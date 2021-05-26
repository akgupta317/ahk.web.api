using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AHKAPIs
{
    [BsonIgnoreExtraElements]
    public class Brands
    {
        public ObjectId ID { get; set; }
        public int brandid { get; set; }
        public string brandname { get; set; }
        public string speciality { get; set; }
        public List<string> regions { get; set; }
        public string numberofstores { get; set; }
        public string contactname { get; set; }
        public string contactphone { get; set; }
        public string contactemail { get; set; }
        public string headoffice { get; set; }
        public int billingaccountid { get; set; }
        public string billingaccountname { get; set; }
    }
}