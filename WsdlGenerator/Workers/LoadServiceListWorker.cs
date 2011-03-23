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

        public string FileName { get; set; }
        public IDictionary<string, string> ServiceNames { get; private set; }

        public override void Run()
        {
            var currentCulture = Thread.CurrentThread.CurrentCulture;

            var worksheetName = Database.Configuration.GetOptionValue(ServiceListWorksheetNameKey, "KIIRLINGID kõikidele teenustele");
            var firstItemLocation = Database.Configuration.GetOptionValue(ServiceListFirstItemKey, "A2");

            Application application = null;
            Workbook workbook = null;

            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo("en-us");
                application = new ApplicationClass();

                workbook = application.Workbooks.Open(FileName, false, true, 5, string.Empty, string.Empty, true, XlPlatform.xlWindows, string.Empty, false, false, 0, true, true, false);

                var worksheet = GetServiceListWorksheet(workbook, worksheetName);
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
                if (workbook != null)
                    workbook.Close(false, Missing.Value, Missing.Value);
                ComUtil.Release(workbook);

                if (application != null)
                    application.Quit();
                ComUtil.Release(application);

                Thread.CurrentThread.CurrentCulture = currentCulture;
            }
        }

        private Worksheet GetServiceListWorksheet(_Workbook workbook, string worksheetName)
        {
            const string taskName = "Searching for service list worksheet ...";

            var total = workbook.Worksheets.Count + 1;
            ReportProgress(taskName, 1m / total * 100);

            for (var i = 1; !Cancelled && i < total; i++)
            {
                ReportProgress(taskName, (decimal)i / total * 100);

                var worksheet = (Worksheet)workbook.Worksheets[i];
                if (!Equals(worksheetName, worksheet.Name))
                    continue;

                return worksheet;
            }

            return null;
        }

        private void ReadServiceNames(Worksheet worksheet, string firstItemLocation)
        {
            const string taskName = "Reading service list ...";

            ServiceNames = new Dictionary<string, string>();

            var total = 1 + worksheet.UsedRange.Rows.Count;
            ReportProgress(taskName, 1m / total * 100);

            var firstItemRange = worksheet.Range[firstItemLocation];
            var firstItemColumn = firstItemRange.Column;

            for (var i = firstItemRange.Row; !Cancelled && i <= worksheet.UsedRange.Rows.Count; i++)
            {
                var cell = worksheet.GetCells(i, firstItemColumn);
                ReportProgress(taskName, (decimal)(i + 1) / total * 100);

                var serviceName = cell.GetValue();
                if (string.IsNullOrEmpty(serviceName))
                    continue;

                if (ServiceNames.ContainsKey(serviceName))
                    throw new Exception(string.Format("Duplicate service name {0}", serviceName));

                ServiceNames.Add(serviceName, cell.GetHyperlink());
            }
        }
    }
}