using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Windows.Forms;
using Castle.ActiveRecord;
using Castle.ActiveRecord.Framework.Config;
using WsdlGenerator.Gui;

namespace WsdlGenerator
{
    public static class Program
    {
        [STAThread]
        public static void Main()
        {
            var value = ConfigurationManager.AppSettings["database"];
            var localDatabase = Equals(value, "local");
            var sectionName = localDatabase ? "dblocal" : "dbremote";

            var databaseSettings = ConfigurationManager.GetSection(sectionName) as NameValueCollection;
            if (databaseSettings == null)
            {
                MessageBox.Show("Database settings missing from configuration file.", "Database connection", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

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
                typeof(Database.Configuration),
                typeof(Database.WebService),
                typeof(Database.SimpleType),
                typeof(Database.ServiceParameter),
                typeof(Database.Property));
            
            ActiveRecordStarter.UpdateSchema();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
