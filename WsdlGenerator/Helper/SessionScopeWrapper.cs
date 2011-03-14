using System;
using Castle.ActiveRecord;

namespace WsdlGenerator.Helper
{
    public class SessionScopeWrapper : IDisposable
    {
        public ISessionScope SessionScope { get; set; }

        public void Dispose()
        {
            if (SessionScope != null)
                SessionScope.Dispose();
        }
    }
}