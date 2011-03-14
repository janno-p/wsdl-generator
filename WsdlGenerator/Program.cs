using System;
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
            ActiveRecordStarter.Initialize(ActiveRecordSectionHandler.Instance,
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
