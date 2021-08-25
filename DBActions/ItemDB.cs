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

    public List<Item> GetItemsByCategories(string categories)
    {
        List<Item> items = new List<Item>();
        MongoDBActions mongoInstance = new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();
        if (ahkdb != null)
        {
            foreach (var item in categories.Split(","))
            {
                //FilterDefinition<Item> filter = "{ description : { $regex : /" + item + "/ } }";
                var ItemCollection = ahkdb.GetCollection<Item>("items");
                FilterDefinition<Item> nameFilter = Builders<Item>.Filter.Regex("Category", new BsonRegularExpression(item));
                List<Item> documents = ItemCollection.Find<Item>(nameFilter).ToList();
                items.AddRange(documents);
            }

            return items;

        }
        else
        {
            return null;
        }
    }

    public bool SaveItem(List<Item> items)
    {
        try
        {
            MongoDBActions mongoInstance = new MongoDBActions();
            MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();
            if (ahkdb != null)
            {
                foreach (var item in items)
                {
                    var ItemCollection = ahkdb.GetCollection<Item>("Item");
                    ItemCollection.InsertOne(item);
                }

                return true;

            }
            else
            {
                return false;
            }

        }
        catch (Exception ex)
        {
            return false;
        }

    }


    public List<Item> SearchItem(string keyword)
    {
        List<Item> items = new List<Item>();
        MongoDBActions mongoInstance = new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();
        if (ahkdb != null)
        {
            var BsonSearchDocument = BsonDocument.Parse("{$search: { index: 'Item',text: { query: '" + keyword + "',path: { 'wildcard': '*'} } } }");
            var pipeline = new BsonDocument[]
                {
                    new BsonDocument().AddRange(BsonSearchDocument)
                };
            var result = ahkdb.GetCollection<Item>("items").Aggregate<Item>(pipeline).ToList();
            return result;

        }
        else
        {
            return items;
        }
    }
}