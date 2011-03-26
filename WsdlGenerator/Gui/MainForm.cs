using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using Castle.ActiveRecord;
using SharpSvn;
using SharpSvn.Security;
using WinControls;
using WsdlGenerator.Database;
using WsdlGenerator.Helper;
using WsdlGenerator.Workers;

namespace WsdlGenerator.Gui
{
    public partial class MainForm : Form
    {
        private const string WebServicesItem = "Web services";
        private const string HyperlinksItem = "Hyperlinks";

        private readonly SessionScopeWrapper currentSessionScope = new SessionScopeWrapper();
        private readonly Font linkFont;
        
        private WebService currentWebService;
        private ServiceParameterPair currentHyperlink;
        private string defaultDialogText;
        private long revision;

        private readonly NotificationBar notificationBar;

        public MainForm()
        {
            InitializeComponent();

            contentTypeComboBox.Items.Add(WebServicesItem);
            contentTypeComboBox.Items.Add(HyperlinksItem);

            var regularFont = new Font(structureTreeView.Font, FontStyle.Bold);
            linkFont = new Font(structureTreeView.Font, FontStyle.Regular);

            structureTreeView.Font = regularFont;

            var imageList = new ImageList();
            imageList.Images.Add(SystemIcons.Information);

            notificationBar = new NotificationBar
            {
                Name = "Notification Bar",
                Size = new Size(100, 0),
                Dock = DockStyle.Top,
                SmallImageList = imageList,
            };
            Controls.Add(notificationBar);

            var button = new LinkLabel
            {
                Visible = true,
                Name = "notificationBarButton",
                Text = "Uuenda",
                Anchor = AnchorStyles.Left | AnchorStyles.Top,
                Location = new Point(480, 4),
            };
            button.Click += OnNotificationBarUpdateClick;
            notificationBar.Controls.Add(button);

            revisionLoader.RunWorkerAsync();
        }

        private void ExitToolStripMenuItemClick(object sender, EventArgs e)
        {
            Close();
        }

        private void WebServicesToolStripMenuItemClick(object sender, EventArgs e)
        {
            using (new MySessionScope(currentSessionScope))
                new ConfigureWebServicesForm().ShowDialog(this);
        }

        private void SimpleTypesToolStripMenuItemClick(object sender, EventArgs e)
        {
            using (new MySessionScope(currentSessionScope))
                new ConfigureSimpleTypesForm().ShowDialog(this);
        }

        private void PreferencesToolStripMenuItemClick(object sender, EventArgs e)
        {
            using (new MySessionScope(currentSessionScope))
                new ConfigurationForm().ShowDialog(this);
        }

        private void ImportDataFromExcelFileToolStripMenuItemClick(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
                new ReloadServicesForm { FileName = openFileDialog.FileName }.ShowDialog(this);
        }

        private void ContentTypeComboBoxSelectedIndexChanged(object sender, EventArgs e)
        {
            using (new MySessionScope(currentSessionScope))
            {
                ResetOnContentTypeChange();

                if (defaultDialogText == null)
                    defaultDialogText = Text;

                if (Equals(contentTypeComboBox.SelectedItem, WebServicesItem))
                    contentNameComboBox.Items.AddRange(WebService.GetLoadedWebServices());

                if (Equals(contentTypeComboBox.SelectedItem, HyperlinksItem))
                    contentNameComboBox.Items.AddRange(ServiceParameter.GetHyperlinks());

                contentNameComboBox.Enabled = contentNameComboBox.Items.Count > 0;

                UpdateDialogText();
            }
        }

        private void ContentNameComboBoxSelectedIndexChanged(object sender, EventArgs e)
        {
            using (new MySessionScope(currentSessionScope))
            {
                ResetOnContentNameChange();

                if (Equals(contentTypeComboBox.SelectedItem, WebServicesItem))
                    UpdateWebServiceDisplay();

                if (Equals(contentTypeComboBox.SelectedItem, HyperlinksItem))
                    UpdateHyperlinkDisplay();

                UpdateDialogText();
            }
        }

        private void UpdateWebServiceDisplay()
        {
            currentWebService = contentNameComboBox.SelectedItem as WebService;
            if (currentWebService == null)
                return;

            currentWebService.Refresh();

            var inputNode = new TreeNode("input");
            structureTreeView.Nodes.Add(inputNode);

            foreach (var parameter in currentWebService.InputParameters)
                AddWebServiceNodes(inputNode, parameter, true);

            var outputNode = new TreeNode("output");
            structureTreeView.Nodes.Add(outputNode);

            foreach (var parameter in currentWebService.OutputParameters)
                AddWebServiceNodes(outputNode, parameter, false);
        }

        private void AddWebServiceNodes(TreeNode rootNode, ServiceParameter parameter, bool isInput)
        {
            var parameterNode = new TreeNode(parameter.Name) { Tag = new object[] { parameter.Property, null } };
            rootNode.Nodes.Add(parameterNode);

            AddSubProperties(parameterNode, parameter.Property, null, isInput);
        }

        private void AddProperty(TreeNode rootNode, Property property, ServiceParameter hyperlink, bool isInput)
        {
            var color = Color.Black;
            if (isInput && !property.Position.HasValue)
                color = Color.ForestGreen;
            if (hyperlink != null)
                color = Color.Gray;
            if (isInput && property.Position.HasValue && property.SubProperties.Count == 0 && property.Hyperlink == null)
                color = Color.Red;

            var propertyNode = new TreeNode(property.Name)
            {
                Tag = new object[] { property, hyperlink },
                ForeColor = color,
                NodeFont = hyperlink != null ? linkFont : structureTreeView.Font,
            };
            rootNode.Nodes.Add(propertyNode);

            AddSubProperties(propertyNode, property, hyperlink, isInput);
        }

        private void AddSubProperties(TreeNode rootNode, Property property, ServiceParameter hyperlink, bool isInput)
        {
            if (property.Hyperlink != null)
                foreach (var subProperty in property.Hyperlink.Property.SubProperties)
                    AddProperty(rootNode, subProperty, property.Hyperlink, isInput);

            foreach (var subProperty in property.SubProperties)
                AddProperty(rootNode, subProperty, hyperlink, isInput);
        }

        private void UpdateHyperlinkDisplay()
        {
            currentHyperlink = contentNameComboBox.SelectedItem as ServiceParameterPair;
            if (currentHyperlink == null)
                return;

            currentHyperlink.Refresh();

            if (currentHyperlink.Item1 != null)
            {
                var inputNode = new TreeNode("input");
                structureTreeView.Nodes.Add(inputNode);

                var propertyNode = new TreeNode(currentHyperlink.Item1.Name) { Tag = new object[] { currentHyperlink.Item1.Property, null } };
                inputNode.Nodes.Add(propertyNode);

                AddSubProperties(propertyNode, currentHyperlink.Item1.Property, null, true);
            }

            if (currentHyperlink.Item2 != null)
            {
                var outputNode = new TreeNode("output");
                structureTreeView.Nodes.Add(outputNode);

                var propertyNode = new TreeNode(currentHyperlink.Item2.Name) { Tag = new object[] { currentHyperlink.Item2.Property, null } };
                outputNode.Nodes.Add(propertyNode);

                AddSubProperties(propertyNode, currentHyperlink.Item2.Property, null, false);
            }
        }

        private void ResetOnContentTypeChange()
        {
            contentNameComboBox.Items.Clear();

            ResetOnContentNameChange();
        }

        private void ResetOnContentNameChange()
        {
            structureTreeView.Nodes.Clear();
            currentWebService = null;
            currentHyperlink = null;
        }

        private void UpdateDialogText()
        {
            var stringBuilder = new StringBuilder(defaultDialogText);
            if (contentTypeComboBox.SelectedItem != null)
                stringBuilder.AppendFormat(" > {0}", contentTypeComboBox.SelectedItem);
            if (contentNameComboBox.SelectedItem != null)
                stringBuilder.AppendFormat(" > {0}", contentNameComboBox.SelectedItem);
            Text = stringBuilder.ToString();
        }

        private void StructureTreeViewNodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            var values = e.Node.Tag as object[];
            if (values == null)
                return;

            var property = values[0] as Property;
            var hyperlink = values[1] as ServiceParameter;
            if (hyperlink == null)
                return;

            using (new MySessionScope(currentSessionScope))
            {
                hyperlink.Refresh();

                if (property != null)
                    property.Refresh();

                contentTypeComboBox.SelectedItem = null;
                contentTypeComboBox.SelectedItem = HyperlinksItem;

                foreach (ServiceParameterPair pair in contentNameComboBox.Items)
                {
                    pair.Refresh();
                    if (!hyperlink.IsSame(pair.Item1) && !hyperlink.IsSame(pair.Item2))
                        continue;
                    contentNameComboBox.SelectedItem = pair;
                    break;
                }

                SelectProperty(property);
            }
        }

        private void SelectProperty(Property property)
        {
            var node = FindNode(property, structureTreeView.Nodes);
            if (node == null)
                return;

            structureTreeView.SelectedNode = node;

            while (node.Parent != null)
            {
                node = node.Parent;
                node.Expand();
            }

            structureTreeView.SelectedNode.EnsureVisible();
        }

        private static TreeNode FindNode(Property property, TreeNodeCollection nodes)
        {
            foreach (TreeNode node in nodes)
            {
                var values = node.Tag as object[];
                if (values != null && property.IsSame(values[0] as Property))
                    return node;

                var foundNode = FindNode(property, node.Nodes);
                if (foundNode != null)
                    return foundNode;
            }
            return null;
        }

        private void CreateInputXmlClick(object sender, EventArgs e)
        {
            using (new MySessionScope(currentSessionScope))
            {
                currentWebService.Refresh();
                textBox1.Text = CreateXml(currentWebService, true).Replace("\t", "    ");
            }
        }

        private void CreateOutputXmlClick(object sender, EventArgs e)
        {
            using (new MySessionScope(currentSessionScope))
            {
                currentWebService.Refresh();
                textBox1.Text = CreateXml(currentWebService, false).Replace("\t", "    ");
            }
        }

        private static string CreateXml(WebService webService, bool isInput)
        {
            if (webService == null)
                return string.Empty;

            using (var stream = new MemoryStream())
            {
                using (var writer = XmlWriter.Create(stream, new XmlWriterSettings { Indent = true, IndentChars = "\t", NewLineChars = "\r\n" }))
                {
                    var parameters = new List<ServiceParameter>(isInput ? webService.InputParameters : webService.OutputParameters);
                    if (isInput)
                        writer.WriteStartElement("keha");

                    foreach (var parameter in parameters)
                        WriteElement(writer, parameter.Property.AsOutputProperty());

                    if (isInput)
                        writer.WriteEndElement();
                }

                var sb = new StringBuilder()
                    .AppendFormat("-- {0}", webService.Name)
                    .AppendLine()
                    .AppendLine("DECLARE")
                    .AppendLine("   MY_VALUE VARCHAR2(32767 CHAR) :=")
                    .Append("'");

                stream.Position = 0;
                using (var reader = new StreamReader(stream))
                    sb.Append(reader.ReadToEnd());

                sb.AppendLine("';")
                    .AppendLine("BEGIN")
                    .AppendFormat("   INSERT INTO VALIDAATORID (ID, SISEND, XML) VALUES ({0}, {1}, MY_VALUE);", isInput ? webService.InputId : webService.OutputId, isInput ? 1 : 0)
                    .AppendLine()
                    .AppendLine("END;")
                    .AppendLine("/");

                return sb.ToString();
            }
        }

        private static void WriteElement(XmlWriter writer, Property property)
        {
            writer.WriteStartElement(property.Name);

            if (property.Hyperlink != null)
                foreach (var subProperty in property.Hyperlink.Property.SubProperties)
                    WriteElement(writer, subProperty);

            foreach (var subProperty in property.SubProperties)
                WriteElement(writer, subProperty);

            writer.WriteEndElement();
        }

        private void ExportOutputSqlToolStripMenuItemClick(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog(this) != DialogResult.OK)
                return;

            using (var writer = new StreamWriter(new FileStream(saveFileDialog1.FileName, FileMode.Create)))
            {
                writer.WriteLine("DELETE FROM VALIDAATORID WHERE SISEND = 0;");
                writer.WriteLine();

                using (new MySessionScope(currentSessionScope))
                {
                    foreach (var webService in WebService.GetLoadedWebServicesWithOutput())
                        writer.WriteLine(CreateXml(webService, false));
                }

                writer.WriteLine("EXIT;");
            }
        }

        private void ExportInputToSqlToolStripMenuItemClick(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog(this) != DialogResult.OK)
                return;

            using (var writer = new StreamWriter(new FileStream(saveFileDialog1.FileName, FileMode.Create)))
            {
                writer.WriteLine("DELETE FROM VALIDAATORID WHERE SISEND = 1;");
                writer.WriteLine();

                using (new MySessionScope(currentSessionScope))
                {
                    foreach (var webService in WebService.GetLoadedWebServicesWithInput())
                        writer.WriteLine(CreateXml(webService, true));
                }

                writer.WriteLine("EXIT;");
            }
        }

        private void ExportAllToSqlToolStripMenuItemClick(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog(this) != DialogResult.OK)
                return;

            using (var writer = new StreamWriter(new FileStream(saveFileDialog1.FileName, FileMode.Create)))
            {
                writer.WriteLine("DELETE FROM VALIDAATORID;");
                writer.WriteLine();

                using (new MySessionScope(currentSessionScope))
                {
                    foreach (var webService in WebService.GetLoadedWebServicesWithInput())
                        writer.WriteLine(CreateXml(webService, true));
                    foreach (var webService in WebService.GetLoadedWebServicesWithOutput())
                        writer.WriteLine(CreateXml(webService, false));
                }

                writer.WriteLine("EXIT;");
            }
        }

        private void GetCurrentRevisionNumber(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            try
            {
                int currentRevision;
                string svnFileName;
                using (new SessionScope())
                {
                    int.TryParse(Configuration.GetSystemValue("system.excel.revision", "0"), out currentRevision);
                    svnFileName = Configuration.GetOptionValue("svn.file_name");
                }

                revision = 0L;
                //var uri = new Uri("https://svn.just.ee:442/svn/riksvn/etoimik/trunk/doc/analüüs/ET-Dokumentatsioon/TeenusteSpetsifikatsioonid.xls");
                var uri = new Uri(svnFileName);

                using (var svnClient = new SvnClient())
                {
                    svnClient.Authentication.UserNamePasswordHandlers += SvnUserNamePasswordEventHandler;
                    svnClient.Info(new SvnUriTarget(uri), (s, a) => revision = a.LastChangeRevision);
                }

                if (revision > currentRevision)
                {
                    notificationBar.Invoke((MethodInvoker)delegate
                    {
                        notificationBar.Text = string.Format("Teenuste sisend-väljund spetsifikatsiooni on muudetud. Võimalik uuendada r{0} versioonile r{1}.", currentRevision, revision);
                        notificationBar.ImageIndex = 0;
                        notificationBar.Size = new Size(100, 20);
                        notificationBar.Show();
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("Ei õnnestunud kontrollida, kas Exceli failis on tehtud muudatusi: {0}", ex), "Muudatuste kontrollimine", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OnNotificationBarUpdateClick(object sender, EventArgs e)
        {
            notificationBar.Hide();

            string svnFileName;
            using (new SessionScope())
                svnFileName = Configuration.GetOptionValue("svn.file_name");
            
            //var uri = new Uri("https://svn.just.ee:442/svn/riksvn/etoimik/trunk/doc/analüüs/ET-Dokumentatsioon/TeenusteSpetsifikatsioonid.xls");
            var uri = new Uri(svnFileName);

            var tempPath = string.Format("{0}TeenusteSpetsifikatsioonid.xls", Path.GetTempPath());
            if (File.Exists(tempPath))
                File.Delete(tempPath);

            using (var svnClient = new SvnClient())
            {
                svnClient.Authentication.UserNamePasswordHandlers += SvnUserNamePasswordEventHandler;
                svnClient.Export(new SvnUriTarget(uri), tempPath, new SvnExportArgs { Revision = revision });
            }

            var worker = new LoadServiceListWorker { FileName = tempPath };
            new LoadingForm("Teenuste nimekirja lugemine", worker).ShowDialog(this);

            if (worker.Cancelled)
            {
                notificationBar.Show();
                return;
            }

            using (new SessionScope())
                ServiceParameter.DeleteAll();

            var worker2 = new ReloadServicesWorker
            {
                FileName = tempPath,
                ServiceNameList = worker.ServiceNames,
            };
            new LoadingForm("Teenuste uuendamine", worker2).ShowDialog(this);

            if (worker2.Cancelled)
            {
                notificationBar.Show();
                return;
            }

            using (new SessionScope())
                Configuration.SetSystemValue("system.excel.revision", revision.ToString());
        }

        private static void SvnUserNamePasswordEventHandler(object sender, SvnUserNamePasswordEventArgs args)
        {
            using (new SessionScope())
            {
                args.UserName = Configuration.GetOptionValue("svn.username");
                args.Password = Configuration.GetOptionValue("svn.password");
                args.Save = false;
            }
        }
    }
}