using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using Castle.ActiveRecord;
using Castle.ActiveRecord.Framework.Config;
using WsdlGenerator.Database;

namespace WsdlGenerator.Helper
{
    public static class DatabaseWrapper
    {
        private static void TestConnection()
        {
            try
            {
                using (var session = ActiveRecordMediator.GetSessionFactoryHolder().CreateSession(typeof(ActiveRecordBase)))
                    session.Close();
            }
            catch (Exception exception)
            {
                throw new Exception("Andmebaasi ühenduse proovimine ebaõnnestus.", exception);
            }
        }

        public static void Initialize()
        {
            var value = System.Configuration.ConfigurationManager.AppSettings["database"];

            var sectionName = Equals(value, "local") ? "dblocal" : "dbremote";

            var databaseSettings = System.Configuration.ConfigurationManager.GetSection(sectionName) as NameValueCollection;
            if (databaseSettings == null)
                throw new Exception(string.Format("{0} andmebaasi seadistused puuduvad konfiguratsioonifailist.", Equals(sectionName, "dblocal") ? "Lokaalse" : "Keskse"));

            var source = new InPlaceConfigurationSource();
            source.Add(
                typeof(ActiveRecordBase),
                new Dictionary<string, string>
                {
                    { "connection.driver_class", databaseSettings["connection.driver_class"] },
                    { "dialect", databaseSettings["dialect"] },
                    { "connection.provider", databaseSettings["connection.provider"] },
                    { "connection.connection_string", databaseSettings["connection.connection_string"] },
                    { "proxyfactory.factory_class", databaseSettings["proxyfactory.factory_class"] },
                });

            ActiveRecordStarter.Initialize(
                source,
                typeof(Configuration),
                typeof(WebService),
                typeof(SimpleType),
                typeof(ServiceParameter),
                typeof(Property));

            TestConnection();
        }

        public static void ReInitialize()
        {
            ActiveRecordStarter.ResetInitializationFlag();
            Initialize();
        }
    }
}