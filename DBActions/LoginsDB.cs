using System;
using System.Collections.Generic;

using MongoDB.Bson;
using MongoDB.Driver;
using AHKAPIs;

class LoginsDB
{
    #region Logins DB Methods
    public List<Logins> GetAllLogins()
    {
        MongoDBActions mongoInstance=new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();

        if(ahkdb !=null)
        {
            var loginCollection = ahkdb.GetCollection<Logins>("logins") ;
            List<Logins> documents = loginCollection.Find<Logins>(new BsonDocument{}).ToList();
            return documents;
        }
        else
        {
            return null;
        }
    }

    public List<Logins> GetLoginById(string loginId)
    {
        MongoDBActions mongoInstance=new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();
        if(ahkdb !=null)
        {
            var nameFieldDefinition = new ExpressionFieldDefinition<Logins, string>(x => x.loginid);

            FilterDefinition<Logins> nameFilter = Builders<Logins>.Filter.Eq(nameFieldDefinition, loginId);

            var loginCollection = ahkdb.GetCollection<Logins>("logins") ;
            List<Logins> documents = loginCollection.Find<Logins>(nameFilter).ToList();
            return documents;
        }
        else
        {
            return null;
        }
    }


    public Boolean AddLogins(Logins login)
    {
        
        MongoDBActions mongoInstance=new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();
        if(ahkdb != null)
        {
            var loginCollection = ahkdb.GetCollection<Logins>("logins");
            loginCollection.InsertOne(login);
            return true;    
        }
        else
        {
            return false;
        }
    }

    #endregion
}