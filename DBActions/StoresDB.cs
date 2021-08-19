using System;
using System.Collections.Generic;

using MongoDB.Bson;
using MongoDB.Driver;
using AHKAPIs;

public class StoresDB
{
    public List<Stores> GetAllStores()
    {
        MongoDBActions mongoInstance = new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();

        if (ahkdb != null)
        {
            var StoresCollection = ahkdb.GetCollection<Stores>("Stores");
            List<Stores> documents = StoresCollection.Find<Stores>(new BsonDocument { }).ToList();
            return documents;
        }
        else
        {
            return null;
        }
    }

    public List<Stores> GetStoresByUsername(string storename)
    {
        MongoDBActions mongoInstance = new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();
        if (ahkdb != null)
        {
            var nameFieldDefinition = new ExpressionFieldDefinition<Stores, string>(x => x.storename);

            FilterDefinition<Stores> nameFilter = Builders<Stores>.Filter.Eq(nameFieldDefinition, storename);

            var StoresCollection = ahkdb.GetCollection<Stores>("Stores");
            List<Stores> documents = StoresCollection.Find<Stores>(nameFilter).ToList();
            return documents;
        }
        else
        {
            return null;
        }
    }


    public Boolean AddStores(Stores user)
    {

        MongoDBActions mongoInstance = new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();
        if (ahkdb != null)
        {
            var StoresCollection = ahkdb.GetCollection<Stores>("Stores");
            StoresCollection.InsertOne(user);
            return true;
        }
        else
        {
            return false;
        }
    }

    public List<Stores> SearchStore(string keyword)
    {
        List<Stores> stores = new List<Stores>();
        MongoDBActions mongoInstance = new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();
        if (ahkdb != null)
        {
            var BsonSearchDocument = BsonDocument.Parse("{$search: { index: 'store',text: { query: '" + keyword + "',path: { 'wildcard': '*'} } } }");
            var pipeline = new BsonDocument[]
                {
                    new BsonDocument().AddRange(BsonSearchDocument)
                };
            var result = ahkdb.GetCollection<Stores>("Stores").Aggregate<Stores>(pipeline).ToList();
            return result;

        }
        else
        {
            return stores;
        }
    }

    public List<Stores> GetStoresByUser(string username)
    {
        MongoDBActions mongoInstance = new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();
        if (ahkdb != null)
        {
            var nameFieldDefinition = new ExpressionFieldDefinition<Stores, string>(x => x.storeusername);

            FilterDefinition<Stores> nameFilter = Builders<Stores>.Filter.Eq(nameFieldDefinition, username);

            var StoresCollection = ahkdb.GetCollection<Stores>("Stores");
            List<Stores> documents = StoresCollection.Find<Stores>(nameFilter).ToList();
            return documents;
        }
        else
        {
            return null;
        }
    }


}