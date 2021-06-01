using System;
using System.Collections.Generic;

using MongoDB.Bson;
using MongoDB.Driver;
using AHKAPIs;

public class ItemDB
{
    public List<Item> GetAllItmes()
    {
        MongoDBActions mongoInstance=new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();

        if(ahkdb !=null)
        {
            var StoresCollection = ahkdb.GetCollection<Item>("items") ;
             List<Item> documents = StoresCollection.Find<Item>(new BsonDocument{}).ToList();
            return documents;
        }
        else
        {
            return null;
        }
    }


    public List<Item> GetAllItmesByStoreId(int storeId)
    {
        
        MongoDBActions mongoInstance=new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();
        if(ahkdb != null)
        {
            var nameFieldDefinition = new ExpressionFieldDefinition<Item, int>(x => x.storeid);
            FilterDefinition<Item> nameFilter = Builders<Item>.Filter.Eq(nameFieldDefinition, storeId);
            var UsersCollection = ahkdb.GetCollection<Item>("items");
            List<Item> documents = UsersCollection.Find<Item>(nameFilter).ToList();
            return documents.Count > 0 ? documents : null;
        }
        else
        {
            return null;
        }
    }
}