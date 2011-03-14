using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Castle.ActiveRecord;
using NHibernate.Criterion;
using WsdlGenerator.Database;

namespace WsdlGenerator.Gui
{
    public partial class ConfigureWebServicesForm : Form
    {
        private readonly TransactionScope transactionScope = new TransactionScope(TransactionMode.New);
        private readonly BindingSource bindingSource;

        private bool saveChanges;

        public ConfigureWebServicesForm()
        {
            InitializeComponent();

            bindingSource = new BindingSource
            {
                DataSource = new BindingList<WebService>(
                    new List<WebService>(WebService.FindAll(Order.Asc("Name")))
                    )
            };

            bindingSource.AddingNew += delegate(object sender, AddingNewEventArgs e)
            {
                e.NewObject = new WebService();
            };

            dataGridView1.DataSource = bindingSource;
            dataGridView1.UserDeletingRow += delegate(object sender, DataGridViewRowCancelEventArgs e)
            {
                var webService = e.Row.DataBoundItem as WebService;
                if (webService != null)
                    webService.Delete();
            };

            dataGridView1.DataBindingComplete += delegate
            {
                foreach (DataGridViewColumn column in dataGridView1.Columns)
                {
                    if (Equals(column.Name, "Name"))
                    {
                        column.HeaderText = @"Nimi";
                        continue;
                    }

                    if (Equals(column.Name, "ServiceId"))
                    {
                        column.HeaderText = @"E-toimiku ID";
                        continue;
                    }

                    if (Equals(column.Name, "InputId"))
                    {
                        column.HeaderText = @"Sisendi ID";
                        continue;
                    }

                    if (Equals(column.Name, "OutputId"))
                    {
                        column.HeaderText = @"Väljundi ID";
                        continue;
                    }
                    
                    column.Visible = false;
                }
            };
        }

        private void ConfigureWebServicesFormFormClosed(object sender, FormClosedEventArgs e)
        {
            if (!saveChanges)
                transactionScope.VoteRollBack();

            transactionScope.Dispose();
        }

        private void Button1Click(object sender, System.EventArgs e)
        {
            SaveChanges();
            saveChanges = true;
        }

        private void TextBox1TextChanged(object sender, System.EventArgs e)
        {
            SaveChanges();

            bindingSource.DataSource = new BindingList<WebService>(
                new List<WebService>(
                    !string.IsNullOrEmpty(textBox1.Text)
                        ? WebService.FindAll(Order.Asc("Name"), Restrictions.Like("Name", string.Format("%{0}%", textBox1.Text)))
                        : WebService.FindAll(Order.Asc("Name"))
                    )
                );
        }

        private void SaveChanges()
        {
            foreach (WebService webService in bindingSource)
                webService.Save();
        }
    }
}
