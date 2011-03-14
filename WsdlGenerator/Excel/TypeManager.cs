using System;
using System.Collections.Generic;

namespace WsdlGenerator.Excel
{
    public class TypeManager
    {
        private readonly IDictionary<string, string> inheritance = new Dictionary<string, string>();

        public void AddConnection(string typeName, string parentTypeName)
        {
            if (!inheritance.ContainsKey(typeName))
            {
                inheritance.Add(typeName, parentTypeName);
                return;
            }

            if (inheritance[typeName] != parentTypeName)
                throw new Exception(string.Format("Pärinevusseos juba kirjeldatud {0} ja {1} vahel, üritati {2}-ga", typeName, inheritance[typeName], parentTypeName));
        }

        public bool IsA(string typeName, string otherTypeName)
        {
            if (Equals(typeName, otherTypeName))
                return true;

            while (inheritance.ContainsKey(typeName))
            {
                if (Equals(inheritance[typeName], otherTypeName))
                    return true;
                typeName = inheritance[typeName];
            }

            return false;
        }
    }
}