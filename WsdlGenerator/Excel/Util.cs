using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WsdlGenerator.Excel
{
    public static class Util
    {
        public static int[] GetIndex(string position)
        {
            var indices = new List<int>();
            foreach (var value in position.Split('.'))
            {
                int index;
                if (!int.TryParse(value, out index))
                    throw new Exception(string.Format("Elemendi indeks antud vigaselt: {0}", position));
                indices.Add(index);
            }

            if (indices.Count < 1)
                throw new Exception(string.Format("Elemendi indeks antud vigaselt: {0}", position));

            return indices.ToArray();
        }

        public static IEnumerable<string> GetKeysSorted(IDictionary<string, string[]> complexData)
        {
            var keys = new List<string>(complexData.Keys);
            keys.Sort();
            return keys;
        }

        public static string FixName(string type)
        {
            return type.StartsWith("abstract") ? type.Substring(8).Trim() : type;
        }

        public static string ToString(string[] list)
        {
            if (list == null || list.Length < 1)
                return string.Empty;
            var sb = new StringBuilder(list[0]);
            for (var i = 1; i < list.Length; i++)
                sb.AppendFormat(";{0}", list[i]);
            return sb.ToString();
        }

        public static bool Contains(string list, string item)
        {
            return list.Split(';').Contains(item);
        }
    }
}