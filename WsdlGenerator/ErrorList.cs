using System;
using System.Collections.Generic;

namespace WsdlGenerator
{
    public class ErrorList
    {
        private static readonly ErrorList errorList = new ErrorList();
        public static ErrorList Instance { get { return errorList; } }

        private readonly IList<Exception> exceptions = new List<Exception>();

        private ErrorList() {}

        public void Add(Exception exception)
        {
            lock (exceptions)
            {
                exceptions.Add(exception);
            }
        }

        public IEnumerable<Exception> ReadAll()
        {
            lock (exceptions)
            {
                foreach (var exception in exceptions)
                    yield return exception;
            }
        }

        public void Clear()
        {
            lock (exceptions)
            {
                exceptions.Clear();
            }
        }
    }
}