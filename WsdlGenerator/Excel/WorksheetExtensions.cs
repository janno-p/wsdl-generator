using System;
using System.Reflection;
using Microsoft.Office.Interop.Excel;

namespace WsdlGenerator.Excel
{
    public static class WorksheetExtensions
    {
        public static Range GetCells(this Worksheet worksheet, int rowIndex, int columnIndex)
        {
            var range = (Range)worksheet.Cells[rowIndex, columnIndex];
            if ((bool)range.MergeCells)
                range = (Range)worksheet.Cells[range.MergeArea.Row, columnIndex];
            return range;
        }

        public static bool IsEmpty(this Range range)
        {
            return string.IsNullOrEmpty(Convert.ToString(range.Value2).Trim());
        }

        public static string GetValue(this Range range)
        {
            return Convert.ToString(range.Value2).Trim();
        }

        public static string GetHyperlink(this Range range)
        {
            return range.Hyperlinks.Count > 0 ? range.Hyperlinks[1].SubAddress : null;
        }

        public static Range GetHyperlinkRange(this Application application, string hyperlinkName)
        {
            try
            {
                return application.Range[hyperlinkName, Missing.Value];
            }
            catch
            {
                throw new Exception(string.Format("Hüperlink nimega {0} ei tööta!", hyperlinkName));
            }
        }
    }
}
