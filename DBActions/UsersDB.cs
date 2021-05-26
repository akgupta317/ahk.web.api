using System;
using System.Collections.Generic;

using MongoDB.Bson;
using MongoDB.Driver;
using AHKAPIs;

class UsersDB
{
    public List<Users> GetAllUsers()
    {
        MongoDBActions mongoInstance=new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();

        if(ahkdb !=null)
        {
            var usersCollection = ahkdb.GetCollection<Users>("users") ;
            List<Users> documents = usersCollection.Find<Users>(new BsonDocument{}).ToList();
            return documents;
        }
        else
        {
            return null;
        }
    }

    public List<Users> GetUsersByUsername(string username)
    {
        MongoDBActions mongoInstance=new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();
        if(ahkdb !=null)
        {
            var nameFieldDefinition = new ExpressionFieldDefinition<Users, string>(x => x.username);

            FilterDefinition<Users> nameFilter = Builders<Users>.Filter.Eq(nameFieldDefinition, username);

            var UsersCollection = ahkdb.GetCollection<Users>("users") ;
            List<Users> documents = UsersCollection.Find<Users>(nameFilter).ToList();
            return documents;
        }
        else
        {
            return null;
        }
    }


    public Boolean AddUsers(Users user)
    {
        
        MongoDBActions mongoInstance=new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();
        if(ahkdb != null)
        {
            var usersCollection = ahkdb.GetCollection<Users>("users");
            usersCollection.InsertOne(user);         
            return true;    
        }
        else
        {
            return false;
        }
    }
}