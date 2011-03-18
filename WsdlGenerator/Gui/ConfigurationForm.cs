using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Castle.ActiveRecord;
using NHibernate.Criterion;
using WsdlGenerator.Database;

namespace WsdlGenerator.Gui
{
    public partial class ConfigurationForm : Form
    {
        private readonly TransactionScope transactionScope = new TransactionScope(TransactionMode.New);
        private readonly BindingSource bindingSource;

        private bool saveChanges;

        public ConfigurationForm()
        {
            InitializeComponent();

            bindingSource = new BindingSource
            {
                DataSource = new BindingList<Configuration>(
                    new List<Configuration>(
                        Configuration.FindAll(Order.Asc("Name"), Restrictions.Eq("IsSystemValue", false))))
            };

            bindingSource.AddingNew += delegate(object sender, AddingNewEventArgs e)
            {
                e.NewObject = new Configuration();
            };

            dataGridView1.DataSource = bindingSource;
            dataGridView1.UserDeletingRow += delegate(object sender, DataGridViewRowCancelEventArgs e)
            {
                var configuration = e.Row.DataBoundItem as Configuration;
                if (configuration != null)
                    configuration.Delete();
            };

            dataGridView1.DataBindingComplete += delegate
            {
                foreach (DataGridViewColumn column in dataGridView1.Columns)
                {
                    switch (column.Name)
                    {
                        case "Name":
                            column.HeaderText = "Nimi";
                            break;
                        case "Value":
                            column.HeaderText = "Väärtus";
                            break;
                        default:
                            column.Visible = false;
                            break;
                    }
                }
            };
        }

        private void ConfigureSimpleTypesFormFormClosed(object sender, FormClosedEventArgs e)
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

            bindingSource.DataSource = new BindingList<Configuration>(
                new List<Configuration>(
                    !string.IsNullOrEmpty(textBox1.Text)
                        ? Configuration.FindAll(Order.Asc("Name"), Restrictions.Eq("IsSystemValue", false), Restrictions.Like("Name", string.Format("%{0}%", textBox1.Text)))
                        : Configuration.FindAll(Order.Asc("Name"))
                    )
                );
        }

        private void SaveChanges()
        {
            foreach (Configuration simpleType in bindingSource)
                simpleType.Save();
        }
    }
}
