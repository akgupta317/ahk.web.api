using System;
using System.Collections.Generic;

using MongoDB.Bson;
using MongoDB.Driver;
using AHKAPIs;

class CategoryDB
{
    public List<Category> GetCategories()
    {
        MongoDBActions mongoInstance=new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();

        if(ahkdb !=null)
        {
            var CategoryCollection = ahkdb.GetCollection<Category>("CategoryMaster") ;
            List<Category> documents = CategoryCollection.Find<Category>(new BsonDocument{}).ToList();
            return documents;
        }
        else
        {
            return null;
        }
    }

    public bool SaveCategories(List<Category> categories)
    {
        MongoDBActions mongoInstance = new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();

        if (ahkdb != null)
        {
            foreach (var item in categories)
            {
                var ItemCollection = ahkdb.GetCollection<Category>("CategoryMaster");
                ItemCollection.InsertOne(item);

            }
            return true;
            
        }
        else
        {
            return false;
        }
    }


}