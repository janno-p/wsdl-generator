using System;
using System.IO;
using Castle.ActiveRecord;
using SharpSvn;
using SharpSvn.Security;
using WsdlGenerator.Database;

namespace WsdlGenerator.Helper
{
    public static class SubversionWrapper
    {
        public static long GetFileCurrentRevision(string fileName)
        {
            var revision = 0L;

            var targetUri = new Uri(fileName);
            using (var svnClient = new SvnClient())
            {
                svnClient.Authentication.UserNamePasswordHandlers += SvnUserNamePasswordEventHandler;
                svnClient.Info(new SvnUriTarget(targetUri), (s, a) => revision = a.LastChangeRevision);
            }

            return revision;
        }

        public static string ExportFile(string fileName, long revision)
        {
            var uri = new Uri(fileName);

            var tempPath = string.Format("{0}TeenusteSpetsifikatsioonid.xls", Path.GetTempPath());
            if (File.Exists(tempPath))
                File.Delete(tempPath);

            using (var svnClient = new SvnClient())
            {
                svnClient.Authentication.UserNamePasswordHandlers += SvnUserNamePasswordEventHandler;
                svnClient.Export(new SvnUriTarget(uri), tempPath, new SvnExportArgs { Revision = revision });
            }

            return tempPath;
        }

        private static void SvnUserNamePasswordEventHandler(object sender, SvnUserNamePasswordEventArgs args)
        {
            using (new SessionScope())
            {
                args.UserName = Configuration.GetOptionValue("svn.username");
                args.Password = Configuration.GetOptionValue("svn.password");
                args.Save = false;
            }
        }
    }
}