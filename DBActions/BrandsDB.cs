using System;
using System.Collections.Generic;

using MongoDB.Bson;
using MongoDB.Driver;
using AHKAPIs;

class BrandsDB
{
    public List<Brands> GetAllBrands()
    {
        MongoDBActions mongoInstance=new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();

        if(ahkdb !=null)
        {
            var brandsCollection = ahkdb.GetCollection<Brands>("brands") ;
            List<Brands> documents = brandsCollection.Find<Brands>(new BsonDocument{}).ToList();
            return documents;
        }
        else
        {
            return null;
        }
    }

    public List<Brands> GetBrandsByUsername(string brandname)
    {
        MongoDBActions mongoInstance=new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();
        if(ahkdb !=null)
        {
            var nameFieldDefinition = new ExpressionFieldDefinition<Brands, string>(x => x.brandname);

            FilterDefinition<Brands> nameFilter = Builders<Brands>.Filter.Eq(nameFieldDefinition, brandname);

            var brandsCollection = ahkdb.GetCollection<Brands>("brands") ;
            List<Brands> documents = brandsCollection.Find<Brands>(nameFilter).ToList();
            return documents;
        }
        else
        {
            return null;
        }
    }


    public Boolean AddBrands(Brands user)
    {
        
        MongoDBActions mongoInstance=new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();
        if(ahkdb != null)
        {
            var brandsCollection = ahkdb.GetCollection<Brands>("brands");
            brandsCollection.InsertOne(user);         
            return true;    
        }
        else
        {
            return false;
        }
    }
}