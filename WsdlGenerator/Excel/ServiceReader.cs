using System;
using System.Collections.Generic;
using Microsoft.Office.Interop.Excel;

namespace WsdlGenerator.Excel
{
    public class ServiceReader
    {
        private const int NameColumnIndex = 2;
        private const int TypeColumnIndex = 6;
        private const int InputColumnOffset = 0;
        private const int OutputColumnOffset = 6;

        private readonly HyperlinkManager hyperlinkManager;
        private readonly Range range;

        public ServiceType[] Input { get; private set; }
        public ServiceType[] Output { get; private set; }

        public ServiceReader(Range range, HyperlinkManager hyperlinkManager)
        {
            this.hyperlinkManager = hyperlinkManager;
            this.range = range;
        }

        public void ReadAll()
        {
            var inputColumnIndex = range.Column + InputColumnOffset;
            var outputColumnIndex = range.Column + OutputColumnOffset;

            IDictionary<string, IList<string[]>> simpleInputData = new Dictionary<string, IList<string[]>>();
            IDictionary<string, string[]> complexInputData = new Dictionary<string, string[]>();
            IDictionary<string, IList<string[]>> simpleOutputData = new Dictionary<string, IList<string[]>>();
            IDictionary<string, string[]> complexOutputData = new Dictionary<string, string[]>();

            var typeManager = new TypeManager();
            var parentType = string.Empty;
            var insideType = false;

            for (var i = 6; i <= range.Worksheet.UsedRange.Rows.Count; i++)
            {
                var cells = range.Worksheet.GetCells(i, 2);
                if (!insideType && !cells.IsEmpty())
                {
                    insideType = true;
                    parentType = Util.FixName(cells.GetValue().Trim());

                    var inheritsCells = range.Worksheet.GetCells(i, 6);
                    if (!inheritsCells.IsEmpty())
                    {
                        var value = inheritsCells.GetValue().Trim();
                        if (value.StartsWith("inherits "))
                        {
                            value = value.Substring("inherits ".Length);
                            typeManager.AddConnection(parentType, value);
                        }
                    }
                }
                if (insideType && cells.IsEmpty())
                    insideType = false;

                ReadData(range.Worksheet.GetCells(i, inputColumnIndex), i, simpleInputData, complexInputData, parentType);
                ReadData(range.Worksheet.GetCells(i, outputColumnIndex), i, simpleOutputData, complexOutputData, parentType);
            }

            Input = BuildWorkbookTypes(complexInputData, simpleInputData, true, typeManager);
            Output = BuildWorkbookTypes(complexOutputData, simpleOutputData, false, typeManager);
        }

        private static void ReadData(Range cell, int rowIndex, IDictionary<string, IList<string[]>> simpleData, IDictionary<string, string[]> complexData, string parentType)
        {
            if (cell.IsEmpty())
                return;

            if (cell.Row != rowIndex && (bool)cell.MergeCells)
                return;

            var typeValue = cell.Worksheet.GetCells(rowIndex, TypeColumnIndex).GetValue();
            if (typeValue != null)
                typeValue = typeValue.Trim().Replace(" ", "");

            var data = new[]
            {
                cell.Worksheet.GetCells(rowIndex, NameColumnIndex).GetValue(),
                typeValue,
                cell.Hyperlinks.Count > 0 ? cell.Hyperlinks[1].SubAddress : null,
                cell.Worksheet.GetCells(rowIndex, cell.Column + 1).GetValue(),
                parentType
            };

            foreach (var position in GetPositions(cell.GetValue()))
            {
                if (position.EndsWith(".*"))
                {
                    if (!string.IsNullOrEmpty(data[2]))
                        throw new Exception(string.Format("Lihtväli {0} on antud lingina [{1}:{2}{3}]", position, cell.Worksheet.Name, cell.Column, rowIndex));

                    var realPosition = position.Remove(position.Length - 2);
                    if (!simpleData.ContainsKey(realPosition))
                        simpleData.Add(realPosition, new List<string[]>());
                    simpleData[realPosition].Add(data);
                    continue;
                }
                if (complexData.ContainsKey(position))
                    throw new Exception(string.Format("Sama indeks {0} on korduvalt kasutuses [{1}:{2}/{3}]", position, cell.Worksheet.Name, cell.Column, rowIndex));
                complexData.Add(position, data);
            }
        }

        private static IEnumerable<string> GetPositions(string value)
        {
            if (!value.Contains("{"))
                yield return (value.Split(':')[0] ?? string.Empty).Trim().Trim('.');

            while (value.Length > 0)
            {
                var start = value.IndexOf('{') + 1;
                if (start < 1)
                    break;

                var end = value.IndexOf('}', start);
                yield return (value.Substring(start, (end < 0 ? value.Length : end) - start).Split(':')[0] ?? string.Empty).Trim();

                value = end < 0 || end >= value.Length ? string.Empty : value.Substring(end + 1).Trim();
            }
        }

        private ServiceType[] BuildWorkbookTypes(IDictionary<string, string[]> complexData, IEnumerable<KeyValuePair<string, IList<string[]>>> simpleData, bool input, TypeManager typeManager)
        {
            var workbookTypes = new Dictionary<int, ServiceType>();

            ServiceType workbookType = null;
            foreach (var key in Util.GetKeysSorted(complexData))
            {
                ServiceType hyperlinkType = null;

                var hyperlinkAddress = complexData[key][2];
                if (!string.IsNullOrEmpty(hyperlinkAddress))
                    hyperlinkType = hyperlinkManager.GetServiceType(hyperlinkAddress, input);

                var index = Util.GetIndex(key);
                if (hyperlinkType != null)
                    hyperlinkType.Position = index[index.Length - 1];

                if (index.Length == 1)
                {
                    if (workbookTypes.ContainsKey(index[0]))
                        throw new Exception(string.Format("Antud positsioon on juba kasutuses {0} [{1}:{2}]", index[0], range.Worksheet.Name, range.Column));

                    var data = complexData[key];
                    workbookType = hyperlinkType ?? new ServiceType(index[0], data[0], data[1], data[3], data[4]);
                    workbookTypes.Add(index[0], workbookType);
                    continue;
                }

                if (workbookType == null || index[0] != workbookType.Position)
                    throw new Exception(string.Format("Puudub tüüp positsiooniga {0} [{1}:{2}]", index[0], range.Worksheet.Name, range.Column));

                if (!workbookType.AddComplex(index, 1, complexData[key], hyperlinkType, typeManager))
                    throw new Exception(string.Format("Viga alamtüübi lisamisel positsiooniga {0} [{1}:{2}]", key, range.Worksheet.Name, range.Column));
            }

            foreach (var simpleKeyValue in simpleData)
            {
                var index = Util.GetIndex(simpleKeyValue.Key);
                if (!workbookTypes.ContainsKey(index[0]))
                    throw new Exception(string.Format("Puudub tüüp positsiooniga {0} [{1}:{2}]", index[0], range.Worksheet.Name, range.Column));

                workbookType = workbookTypes[index[0]];
                foreach (var value in simpleKeyValue.Value)
                    workbookType.AddSimple(index, 1, value, typeManager);
            }

            return new List<ServiceType>(workbookTypes.Values).ToArray();
        }
    }
}