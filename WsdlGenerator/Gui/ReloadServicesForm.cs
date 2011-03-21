using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using Castle.ActiveRecord;
using Microsoft.Office.Interop.Excel;
using WsdlGenerator.Database;
using WsdlGenerator.Excel;
using WsdlGenerator.Tasks;

namespace WsdlGenerator.Gui
{
    public partial class ReloadServicesForm : Form
    {
        private readonly Microsoft.Office.Interop.Excel.Application application = new ApplicationClass();
        private readonly IDictionary<string, string> serviceNameList = new Dictionary<string, string>();
        private readonly TreeNode servicesNode;
        private readonly TreeNode hyperlinksNode;
        private readonly CultureInfo currentCulture;
        
        private string defaultTitle;
        private Workbook workbook;

        public bool RunUpdate { private get; set; }
        public string ExcelFileName { private get; set; }

        public ReloadServicesForm()
        {
            currentCulture = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-us");

            InitializeComponent();

            servicesNode = new TreeNode("Veebiteenused");
            serviceTreeView.Nodes.Add(servicesNode);

            hyperlinksNode = new TreeNode("Hüperlingid");
            serviceTreeView.Nodes.Add(hyperlinksNode);
        }

        private void ReloadServicesFormLoad(object sender, EventArgs e)
        {
            if (!RunUpdate && openFileDialog.ShowDialog(this) != DialogResult.OK)
            {
                Close();
                return;
            }

            CloseCurrentDocument();

            var task = new LoadServiceListTask(application, RunUpdate ? ExcelFileName : openFileDialog.FileName);
            var form = new LoadingForm(task);
            form.TaskCompleted += LoadingCompleted;
            form.ShowDialog(this);

            if (!task.IsFinished)
            {
                Close();
                return;
            }

            var hyperlinks = ServiceParameter.GetHyperlinks();

            servicesNode.Nodes.Clear();
            hyperlinksNode.Nodes.Clear();
            
            foreach (var webService in serviceNameList)
                servicesNode.Nodes.Add(new TreeNode(webService.Key) { Tag = webService });

            foreach (var hyperlink in hyperlinks)
                hyperlinksNode.Nodes.Add(new TreeNode(hyperlink.ToString()) { Tag = hyperlink });

            serviceTreeView.Sort();
        }

        private void LoadingCompleted(Task task)
        {
            if (!task.IsFinished)
            {
                MessageBox.Show(@"Tööd ei tehtud lõpuni!");
                return;
            }

            var serviceListTask = task as LoadServiceListTask;
            if (serviceListTask == null)
                return;

            workbook = serviceListTask.Workbook;

            UpdateTitle(serviceListTask.FileName);

            serviceNameList.Clear();
            foreach (var serviceItem in serviceListTask.ServiceList)
                serviceNameList.Add(serviceItem);
        }

        private bool locked;
        private void ServiceTreeViewAfterCheck(object sender, TreeViewEventArgs e)
        {
            if (locked) return;
            locked = true;

            if (e.Node.Level == 0)
                foreach (TreeNode childNode in e.Node.Nodes)
                    childNode.Checked = e.Node.Checked;

            var noneSelected = true;
            foreach (TreeNode parentNode in serviceTreeView.Nodes)
            {
                var allChildsSelected = true;
                foreach (TreeNode node in parentNode.Nodes)
                {
                    if (!node.Checked)
                        allChildsSelected = false;
                    else noneSelected = false;
                    if (!allChildsSelected && !noneSelected)
                        break;
                }
                if (allChildsSelected && !parentNode.Checked)
                    parentNode.Checked = true;
                if (!allChildsSelected && parentNode.Checked)
                    parentNode.Checked = false;
            }
            reloadButton.Enabled = !noneSelected;

            locked = false;
        }

        private void ReloadButtonClick(object sender, EventArgs e)
        {
            ReloadServices();
        }

        private void ReloadAllButtonClick(object sender, EventArgs e)
        {
            using (new SessionScope())
                ServiceParameter.DeleteAll();

            servicesNode.Checked = true;
            hyperlinksNode.Checked = false;

            ReloadServices();
        }

        private void ReloadServices()
        {
            var selectedHyperlinkNameList = (from TreeNode hyperlinkNode in hyperlinksNode.Nodes where hyperlinkNode.Checked select (ServiceParameterPair)hyperlinkNode.Tag).ToList();
            var selectedServiceNameList = (from TreeNode serviceNode in servicesNode.Nodes where serviceNode.Checked select (KeyValuePair<string, string>)serviceNode.Tag).ToDictionary(serviceInfo => serviceInfo.Key, serviceInfo => serviceInfo.Value);

            var hyperlinkManager = new HyperlinkManager(application);
            var form = new LoadingForm(new ReloadServicesTask(hyperlinkManager)
            {
                ServiceNameList = selectedServiceNameList,
                HyperlinkNameList = selectedHyperlinkNameList,
            });
            form.TaskCompleted += task => MessageBox.Show(task.IsFinished ? @"Teenused uuendatud" : @"Tööd ei tehtud lõpuni!");
            form.ShowDialog(this);

            Close();
        }

        private void ReloadServicesFormFormClosed(object sender, FormClosedEventArgs e)
        {
            CloseCurrentDocument();

            application.Quit();
            ComUtil.Release(application);

            Thread.CurrentThread.CurrentCulture = currentCulture;
        }

        private void CloseCurrentDocument()
        {
            if (workbook != null)
                workbook.Close(false, Missing.Value, Missing.Value);

            ComUtil.Release(workbook);

            workbook = null;

            UpdateTitle(null);
        }

        private void UpdateTitle(string fileName)
        {
            if (defaultTitle == null)
                defaultTitle = Text;
            Text = !string.IsNullOrEmpty(fileName) ? string.Format("{0} > {1}", defaultTitle, fileName) : defaultTitle;
        }
    }
}
