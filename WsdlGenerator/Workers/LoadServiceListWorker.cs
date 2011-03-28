using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using WsdlGenerator.Excel;
using Application = Microsoft.Office.Interop.Excel.Application;

namespace WsdlGenerator.Workers
{
    public class LoadServiceListWorker : Worker
    {
        private const string ServiceListWorksheetNameKey = "service_list.worksheet_name";
        private const string ServiceListFirstItemKey = "service_list.first_item";

        public string FileName { private get; set; }
        public IDictionary<string, string> ServiceNames { get; private set; }

        public override void Run()
        {
            var currentCulture = Thread.CurrentThread.CurrentCulture;

            var worksheetName = Database.Configuration.GetOptionValue(ServiceListWorksheetNameKey, "KIIRLINGID kõikidele teenustele");
            var firstItemLocation = Database.Configuration.GetOptionValue(ServiceListFirstItemKey, "A2");

            Application application = null;
            Workbooks workbooks = null;
            Workbook workbook = null;
            Sheets worksheets = null;
            Worksheet worksheet = null;

            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo("en-us");
                application = new ApplicationClass();
                workbooks = application.Workbooks;
                workbook = application.Workbooks.Open(FileName, false, true, 5, string.Empty, string.Empty, true, XlPlatform.xlWindows, string.Empty, false, false, 0, true, true, false);
                worksheets = workbook.Worksheets;

                worksheet = GetServiceListWorksheet(worksheets, worksheetName);
                if (!Cancelled && worksheet == null)
                    throw new Exception(string.Format("Ei leitud teenuste nimekirja <{0}:{1}>", worksheetName, firstItemLocation));

                ReadServiceNames(worksheet, firstItemLocation);

                if (Cancelled)
                    ServiceNames = null;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString(), GetType().Name, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ComUtil.ReleaseOnly(ref worksheet);
                ComUtil.ReleaseOnly(ref worksheets);

                if (workbook != null)
                    workbook.Close(XlSaveAction.xlDoNotSaveChanges, Missing.Value, Missing.Value);
                ComUtil.ReleaseOnly(ref workbook);

                if (workbooks != null)
                    workbooks.Close();
                ComUtil.ReleaseOnly(ref workbooks);

                if (application != null)
                    application.Quit();
                ComUtil.ReleaseOnly(ref application);

                GC.Collect();
                GC.WaitForPendingFinalizers();

                Thread.CurrentThread.CurrentCulture = currentCulture;
            }
        }

        private Worksheet GetServiceListWorksheet(Sheets worksheets, string worksheetName)
        {
            const string taskName = "Searching for service list worksheet ...";

            var total = worksheets.Count + 1;
            ReportProgress(taskName, 1m / total * 100);

            for (var i = 1; !Cancelled && i < total; i++)
            {
                ReportProgress(taskName, (decimal)i / total * 100);

                var worksheet = (Worksheet)worksheets.Item[i];
                if (!Equals(worksheetName, worksheet.Name))
                {
                    ComUtil.ReleaseOnly(ref worksheet);
                    continue;
                }

                return worksheet;
            }

            return null;
        }

        private void ReadServiceNames(Worksheet worksheet, string firstItemLocation)
        {
            const string taskName = "Reading service list ...";

            ServiceNames = new Dictionary<string, string>();

            var usedRange = worksheet.UsedRange;
            var usedRangeRows = usedRange.Rows;

            var total = 1 + usedRangeRows.Count;
            ReportProgress(taskName, 1m / total * 100);

            var firstItemRange = worksheet.Range[firstItemLocation];
            var firstItemColumn = firstItemRange.Column;

            for (var i = firstItemRange.Row; !Cancelled && i <= usedRangeRows.Count; i++)
            {
                var cell = worksheet.GetCells(i, firstItemColumn);
                ReportProgress(taskName, (decimal)(i + 1) / total * 100);

                var serviceName = cell.GetValue();
                if (!string.IsNullOrEmpty(serviceName))
                {
                    if (ServiceNames.ContainsKey(serviceName))
                        throw new Exception(string.Format("Duplicate service name {0}", serviceName));

                    ServiceNames.Add(serviceName, cell.GetHyperlink());
                }

                ComUtil.Release(cell);
            }

            ComUtil.ReleaseOnly(ref firstItemRange);
            ComUtil.ReleaseOnly(ref usedRangeRows);
            ComUtil.ReleaseOnly(ref usedRange);
        }
    }
}