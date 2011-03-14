using System;
using Castle.ActiveRecord;

namespace WsdlGenerator.Helper
{
    public class MySessionScope : IDisposable
    {
        private readonly bool cleanUp;
        private readonly SessionScopeWrapper sessionScopeWrapper;

        public MySessionScope(SessionScopeWrapper sessionScopeWrapper)
        {
            this.sessionScopeWrapper = sessionScopeWrapper;
            if (sessionScopeWrapper.SessionScope != null)
                return;

            cleanUp = true;
            sessionScopeWrapper.SessionScope = new SessionScope();
        }

        public void Dispose()
        {
            if (!cleanUp)
                return;

            sessionScopeWrapper.SessionScope.Dispose();
            sessionScopeWrapper.SessionScope = null;
        }
    }
}