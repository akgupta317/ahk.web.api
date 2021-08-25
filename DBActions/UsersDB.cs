using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Driver;
using AHKAPIs;
using System.Security.Cryptography;
using AHKAPIs.Heler;
using System.Text;

public class UsersDB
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

        if (GetUsersByUsername(user.username).Count > 0)
        {
            return false;
        }

        user.userid = Guid.NewGuid().ToString();
        UserLogin userLogin = new UserLogin()
        {
            username = user.username,
            userid= user.userid
           
        };
        MongoDBActions mongoInstance=new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();
        if(ahkdb != null)
        {
            user.usertype = 0;
            var usersCollection = ahkdb.GetCollection<Users>("users");
            usersCollection.InsertOne(user);

            var userLoginCollection = ahkdb.GetCollection<UserLogin>("user_login");
            PasswordHash hash = new PasswordHash(user.password);
            userLogin.hashpassword = hash.Hash;
            userLogin.saltpassword = hash.Salt;
            userLoginCollection.InsertOne(userLogin);
            return true;    
        }
        else
        {
            return false;
        }
    }

    public UserLogin GetUsersLoginByUsername(string username)
    {
        MongoDBActions mongoInstance = new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();
        if (ahkdb != null)
        {
            var nameFieldDefinition = new ExpressionFieldDefinition<UserLogin, string>(x => x.username);

            FilterDefinition<UserLogin> nameFilter = Builders<UserLogin>.Filter.Eq(nameFieldDefinition, username);

            var UsersCollection = ahkdb.GetCollection<UserLogin>("user_login");
            List<UserLogin> documents = UsersCollection.Find<UserLogin>(nameFilter).ToList();
            return documents.Count>0?documents[0]:null;
        }
        else
        {
            return null;
        }
    }

    public UserContext GetUserConttextByUsername(string username)
    {
        MongoDBActions mongoInstance = new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();
        if (ahkdb != null)
        {
            var nameFieldDefinition = new ExpressionFieldDefinition<UserContext, string>(x => x.username);

            FilterDefinition<UserContext> nameFilter = Builders<UserContext>.Filter.Eq(nameFieldDefinition, username);

            var UsersCollection = ahkdb.GetCollection<UserContext>("users");
            List<UserContext> documents = UsersCollection.Find<UserContext>(nameFilter).ToList();
            return documents.Count > 0 ? documents[0] : null;
        }
        else
        {
            return null;
        }
    }
}