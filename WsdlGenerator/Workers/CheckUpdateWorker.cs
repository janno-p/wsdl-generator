using System;
using Castle.ActiveRecord;
using WsdlGenerator.Database;
using WsdlGenerator.Helper;

namespace WsdlGenerator.Workers
{
    public delegate void OnErrorDelegate(Exception e);
    public delegate void UpdateAvailableDelegate(long oldRevision, long newRevision);

    public class CheckUpdateWorker : Worker
    {
        public event OnErrorDelegate OnError;
        public event UpdateAvailableDelegate UpdateAvailable;

        public override void Run()
        {
            try
            {
                int currentRevision;
                string svnFileName;

                using (new SessionScope())
                {
                    int.TryParse(Configuration.GetSystemValue("system.excel.revision", "0"), out currentRevision);
                    svnFileName = Configuration.GetOptionValue("svn.file_name");
                }

                var revision = SubversionWrapper.GetFileCurrentRevision(svnFileName);

                if (revision > currentRevision && UpdateAvailable != null)
                    UpdateAvailable(currentRevision, revision);
            }
            catch (Exception exception)
            {
                if (OnError != null)
                    OnError(exception);
            }
        }
    }
}