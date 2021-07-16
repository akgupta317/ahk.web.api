using System;
using System.Collections.Generic;

using MongoDB.Bson;
using MongoDB.Driver;
using AHKAPIs;

class MongoDBActions
{
    //MongoUrlBuilder _connectionString = new MongoUrlBuilder("mongodb+srv://ahksandbox.e8jml.mongodb.net/myFirstDatabase");
   
   // MongoUrlBuilder _connectionString = new MongoUrlBuilder("mongodb+srv://AHK:Password123@cluster0.jhgi3.mongodb.net/test");
    public bool ConnectDB()
    {
        
        MongoDatabaseBase ahkDB = GetDatabase();
        if(ahkDB != null)
        {
            var logins = ahkDB.GetCollection<BsonDocument>("logins") ;
            logins.InsertOne(new BsonDocument{});
            logins=null;
            ahkDB=null;
            return true;
        }
        else
        {
            return false;
        }
    }

    public string GetDBNames()
    {
        //_connectionString.Username = "ajay26581";
        //_connectionString.Password = "Sunil@123";
        //_connectionString.Username = "AHK";
        //_connectionString.Password = "Password123";
        var settings = MongoClientSettings.FromConnectionString("mongodb+srv://AHKApplicationUser:Password123@cluster0.jhgi3.mongodb.net/AHK?retryWrites=true&w=majority");
        var client = new MongoClient(settings);
        var database = client.GetDatabase("AHK");
        //MongoClient dbClient = new MongoClient(_connectionString.ToMongoUrl());
        var dbs = client.ListDatabaseNames() ;
        return dbs.ToString();
    }

    public MongoDatabaseBase GetDatabase()
    {
        //_connectionString.Username = "ajay26581";
        //_connectionString.Password = "Sunil@123";
        //_connectionString.Username = "AHK";
        //_connectionString.Password = "Password123";
        //MongoClient dbClient = new MongoClient(_connectionString.ToMongoUrl());
        var settings = MongoClientSettings.FromConnectionString("mongodb+srv://AHKApplicationUser:Password123@cluster0.jhgi3.mongodb.net/AHK?retryWrites=true&w=majority");
        var client = new MongoClient(settings);
        //MongoClient dbClient = new MongoClient(_connectionString.ToMongoUrl());
        var dbs = client.ListDatabaseNames();
        return client.GetDatabase("AHK") as MongoDatabaseBase;
    }

    public void FreeDBConnection()
    {
        //dispose all connections here
    }

    

    #region Brands
    public List<Brands> GetBrands()
    {
        
        MongoDatabaseBase ahkdb = GetDatabase();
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

    public Boolean AddLogins(Brands brands)
    {
        
        MongoDatabaseBase ahkdb = GetDatabase();
        if(ahkdb != null)
        {
            var brandsCollection = ahkdb.GetCollection<Brands>("brands");
            brandsCollection.InsertOne(brands);
            return true;    
        }
        else
        {
            return false;
        }
    }
        
    #endregion

    #region Users
    public List<Users> GetUsers()
    {
        
        MongoDatabaseBase ahkdb = GetDatabase();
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

    public Boolean AddUser(Users user)
    {
        
        MongoDatabaseBase ahkdb = GetDatabase();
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
        
    #endregion

    #region Connects
    public List<Connects> GetConnect()
    {
        
        MongoDatabaseBase ahkdb = GetDatabase();
        if(ahkdb !=null)
        {
            var connectCollection = ahkdb.GetCollection<Connects>("connects") ;
            List<Connects> documents = connectCollection.Find<Connects>(new BsonDocument{}).ToList();
            return documents;
        }
        else
        {
            return null;
        }
    }

    public Boolean AddConnect(Connects connect)
    {
        
        MongoDatabaseBase ahkdb = GetDatabase();
        if(ahkdb != null)
        {
            var connectCollection = ahkdb.GetCollection<Connects>("connects");
            connectCollection.InsertOne(connect);
            return true;    
        }
        else
        {
            return false;
        }
    }
        
    #endregion

    #region Appointments
    public List<Appointments> GetAppointments()
    {
        
        MongoDatabaseBase ahkdb = GetDatabase();
        if(ahkdb !=null)
        {
            var appointmentCollection = ahkdb.GetCollection<Appointments>("appointments") ;
            List<Appointments> documents = appointmentCollection.Find<Appointments>(new BsonDocument{}).ToList();
            return documents;
        }
        else
        {
            return null;
        }
    }

    public Boolean AddAppointment(Appointments appointment)
    {
        
        MongoDatabaseBase ahkdb = GetDatabase();
        if(ahkdb != null)
        {
            var appointmentCollection = ahkdb.GetCollection<Appointments>("appointments");
            appointmentCollection.InsertOne(appointment);
            return true;    
        }
        else
        {
            return false;
        }
    }
        
    #endregion

    #region  Stores
    public List<Stores> GetStores()
    {
        
        MongoDatabaseBase ahkdb = GetDatabase();
        if(ahkdb !=null)
        {
            var storesCollection = ahkdb.GetCollection<Stores>("stores") ;
            List<Stores> documents = storesCollection.Find<Stores>(new BsonDocument{}).ToList();
            return documents;
        }
        else
        {
            return null;
        }
    }

    public Boolean AddStore(Stores store)
    {
        
        MongoDatabaseBase ahkdb = GetDatabase();
        if(ahkdb != null)
        {
            var storesCollection = ahkdb.GetCollection<Stores>("stores");
            storesCollection.InsertOne(store);
            return true;    
        }
        else
        {
            return false;
        }
    }
        
    #endregion
}