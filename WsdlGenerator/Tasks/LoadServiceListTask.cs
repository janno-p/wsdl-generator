using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using WsdlGenerator.Excel;
using Application = Microsoft.Office.Interop.Excel.Application;

namespace WsdlGenerator.Tasks
{
    public class LoadServiceListTask : Task
    {
        private const string ServiceListWorksheetNameKey = "service_list.worksheet_name";
        private const string ServiceListFirstItemKey = "service_list.first_item";

        private readonly Dictionary<string, string> serviceList = new Dictionary<string, string>();
        private readonly Application excel;

        public IEnumerable<KeyValuePair<string, string>> ServiceList { get { return serviceList; } }
        public string FileName { get; private set; }
        public Workbook Workbook { get; private set; }

        public LoadServiceListTask(Application excel, string fileName) : base("Loading excel file ...", "Opening file ...")
        {
            this.excel = excel;
            FileName = fileName;
        }

        public override void Run(BackgroundWorker worker)
        {
            var worksheetName = Database.Configuration.GetOptionValue(ServiceListWorksheetNameKey, "KIIRLINGID kõikidele teenustele");
            var firstItemLocation = Database.Configuration.GetOptionValue(ServiceListFirstItemKey, "A2");

            try
            {
                Workbook = excel.Workbooks.Open(FileName, false, true, 5, string.Empty, string.Empty, true, XlPlatform.xlWindows, string.Empty, false, false, 0, true, true, false);

                Worksheet serviceListWorksheet = null;

                foreach (Worksheet worksheet in Workbook.Worksheets)
                {
                    SubtaskName = "Searching for service list ...";

                    if (worker.CancellationPending)
                    {
                        CleanUp();
                        return;
                    }

                    if (!Equals(worksheetName, worksheet.Name))
                        continue;

                    serviceListWorksheet = worksheet;
                    break;
                }

                if (serviceListWorksheet == null)
                {
                    CleanUp();
                    throw new Exception(string.Format("Ei leitud teenuste nimekirja <{0}:{1}>", worksheetName, firstItemLocation));
                }

                var total = 1 + serviceListWorksheet.UsedRange.Rows.Count;
                UpdateProgress(worker, 1, total);

                SubtaskName = "Reading service list ...";

                var firstItemRange = serviceListWorksheet.Range[firstItemLocation];
                var firstItemColumn = firstItemRange.Column;

                for (var i = firstItemRange.Row; i <= serviceListWorksheet.UsedRange.Rows.Count; i++)
                {
                    var cell = serviceListWorksheet.GetCells(i, firstItemColumn);
                    UpdateProgress(worker, i + 1, total);
                    
                    var serviceName = cell.GetValue();
                    if (string.IsNullOrEmpty(serviceName))
                        continue;

                    if (serviceList.ContainsKey(serviceName))
                        throw new Exception(string.Format("Duplicate service name {0}", serviceName));

                    serviceList.Add(serviceName, cell.GetHyperlink());
                }

                IsFinished = true;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
            }
        }

        private void CleanUp()
        {
            ComUtil.Release(Workbook);
            Workbook = null;
        }

        private static void UpdateProgress(BackgroundWorker worker, int current, int total)
        {
            worker.ReportProgress((int)((float)current / total * 100.0f), null);
        }
    }
}