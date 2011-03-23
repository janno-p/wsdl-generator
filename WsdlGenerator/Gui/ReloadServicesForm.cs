using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Castle.ActiveRecord;
using WsdlGenerator.Database;
using WsdlGenerator.Workers;

namespace WsdlGenerator.Gui
{
    public partial class ReloadServicesForm : Form
    {
        private readonly IDictionary<string, string> serviceNameList = new Dictionary<string, string>();
        private readonly TreeNode servicesNode;
        private readonly TreeNode hyperlinksNode;

        public string FileName { private get; set; }

        public ReloadServicesForm()
        {
            InitializeComponent();

            servicesNode = new TreeNode("Veebiteenused");
            serviceTreeView.Nodes.Add(servicesNode);

            hyperlinksNode = new TreeNode("Hüperlingid");
            serviceTreeView.Nodes.Add(hyperlinksNode);
        }

        private void ReloadServicesFormLoad(object sender, EventArgs e)
        {
            var worker = new LoadServiceListWorker { FileName = FileName };
            var form = new LoadingForm("Teenuste nimekirja lugemine", worker);
            form.TaskCompleted += LoadingCompleted;
            form.ShowDialog(this);

            if (worker.Cancelled)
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

        private void LoadingCompleted(Worker worker)
        {
            if (worker.Cancelled)
            {
                MessageBox.Show(@"Tööd ei tehtud lõpuni!");
                return;
            }

            var serviceListTask = worker as LoadServiceListWorker;
            if (serviceListTask == null)
                return;

            Invoke((MethodInvoker)delegate { Text = FileName; });

            serviceNameList.Clear();
            foreach (var serviceItem in serviceListTask.ServiceNames)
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

            var form = new LoadingForm("Teenuste uuendamine", new ReloadServicesWorker
            {
                FileName = FileName,
                ServiceNameList = selectedServiceNameList,
                HyperlinkNameList = selectedHyperlinkNameList,
            });

            form.ShowDialog(this);

            Close();
        }
    }
}
