using System;
using System.Collections.Generic;

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;


namespace AHKAPIs
{
    [BsonIgnoreExtraElements]
    public class Stores
    {
        
    public class Geolocation
    {
        public string latitude { get; set; }
        public string longitude { get; set; }
    }

    public class Offer
    {
        public int offerid { get; set; }
        public string offername { get; set; }
        public string offerdetails { get; set; }
        public string Offerlogo { get; set; }
    }

   
        public ObjectId ID { get; set; }
        public int storeid { get; set; }
        public string storename { get; set; }
        public List<string> storetype { get; set; }
        public string location { get; set; }
        public int brandid { get; set; }
        public string brandname { get; set; }
        public Geolocation geolocation { get; set; }
        public string brandlogourl { get; set; }
        public DateTime opens { get; set; }
        public DateTime closes { get; set; }
        public string createdby { get; set; }
        public DateTime lastcatalogrefreshdate { get; set; }
        public List<Offer> offers { get; set; }
        public int numberofstaff { get; set; }
        public string storecontactname { get; set; }
        public string storecontactphone { get; set; }
        public string storecontactemail { get; set; }
        public string storeusername { get; set; }
        public string storeloginpassword { get; set; }
        public string storesecurityquestion { get; set; }
        public string storesecurityanswer { get; set; }

        public bool islive { get; set; }
    


    }
}