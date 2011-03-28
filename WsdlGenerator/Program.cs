using System;
using System.Windows.Forms;
using Castle.ActiveRecord;
using WsdlGenerator.Gui;
using WsdlGenerator.Helper;

namespace WsdlGenerator
{
    public static class Program
    {
        [STAThread]
        public static void Main()
        {
            AppDomain.CurrentDomain.UnhandledException += (s, e) => ErrorList.Instance.Add((Exception)e.ExceptionObject);

            DatabaseWrapper.Initialize();
            
            ActiveRecordStarter.UpdateSchema();
            
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
