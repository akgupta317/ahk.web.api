using System;
using System.Collections.Generic;

using MongoDB.Bson;
using MongoDB.Driver;
using AHKAPIs;

class AppointmentsDB
{
    public List<Appointments> GetAllAppointments()
    {
        MongoDBActions mongoInstance=new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();

        if(ahkdb !=null)
        {
            var appointmentsCollection = ahkdb.GetCollection<Appointments>("appointments") ;
            List<Appointments> documents = appointmentsCollection.Find<Appointments>(new BsonDocument{}).ToList();
            return documents;
        }
        else
        {
            return null;
        }
    }

    public List<Appointments> GetAppointmentsById(string loginId)
    {
        MongoDBActions mongoInstance=new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();
        if(ahkdb !=null)
        {
            var nameFieldDefinition = new ExpressionFieldDefinition<Appointments, string>(x => x.loginid);

            FilterDefinition<Appointments> nameFilter = Builders<Appointments>.Filter.Eq(nameFieldDefinition, loginId);

            var appointmentsCollection = ahkdb.GetCollection<Appointments>("appointments") ;
            List<Appointments> documents = appointmentsCollection.Find<Appointments>(nameFilter).ToList();
            return documents;
        }
        else
        {
            return null;
        }
    }


    public Boolean AddAppointments(Appointments appointment)
    {
        
        MongoDBActions mongoInstance=new MongoDBActions();
        MongoDatabaseBase ahkdb = mongoInstance.GetDatabase();
        if(ahkdb != null)
        {
            var appointmentsCollection = ahkdb.GetCollection<Appointments>("appointments");
            appointmentsCollection.InsertOne(appointment);
            return true;    
        }
        else
        {
            return false;
        }
    }
}