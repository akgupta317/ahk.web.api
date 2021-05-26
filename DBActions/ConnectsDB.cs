using System;
using System.Collections.Generic;

using MongoDB.Bson;
using MongoDB.Driver;
using AHKAPIs;

class ConnectsDB
{
    public List<Connects> GetAllConnects()
    {
        MongoDBActions mongoInstance=new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();

        if(ahkdb !=null)
        {
            var connectsCollection = ahkdb.GetCollection<Connects>("connects") ;
            List<Connects> documents = connectsCollection.Find<Connects>(new BsonDocument{}).ToList();
            return documents;
        }
        else
        {
            return null;
        }
    }

    public List<Connects> GetConnectsByUsername(string username)
    {
        MongoDBActions mongoInstance=new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();
        if(ahkdb !=null)
        {
            var nameFieldDefinition = new ExpressionFieldDefinition<Connects, string>(x => x.username);

            FilterDefinition<Connects> nameFilter = Builders<Connects>.Filter.Eq(nameFieldDefinition, username);

            var connectsCollection = ahkdb.GetCollection<Connects>("connects") ;
            List<Connects> documents = connectsCollection.Find<Connects>(nameFilter).ToList();
            return documents;
        }
        else
        {
            return null;
        }
    }


    public Boolean AddConnects(Connects user)
    {
        
        MongoDBActions mongoInstance=new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();
        if(ahkdb != null)
        {
            var connectsCollection = ahkdb.GetCollection<Connects>("connects");
            connectsCollection.InsertOne(user);         
            return true;    
        }
        else
        {
            return false;
        }
    }
}