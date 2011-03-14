using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Castle.ActiveRecord;
using NHibernate.Criterion;
using WsdlGenerator.Database;

namespace WsdlGenerator.Gui
{
    public partial class ConfigureSimpleTypesForm : Form
    {
        private readonly TransactionScope transactionScope = new TransactionScope(TransactionMode.New);
        private readonly BindingSource bindingSource;

        private bool saveChanges;

        public ConfigureSimpleTypesForm()
        {
            InitializeComponent();

            bindingSource = new BindingSource
            {
                DataSource = new BindingList<SimpleType>(
                    new List<SimpleType>(SimpleType.FindAll(Order.Asc("Name")))
                    )
            };

            bindingSource.AddingNew += delegate(object sender, AddingNewEventArgs e)
            {
                e.NewObject = new SimpleType();
            };

            dataGridView1.DataSource = bindingSource;
            dataGridView1.UserDeletingRow += delegate(object sender, DataGridViewRowCancelEventArgs e)
            {
                var simpleType = e.Row.DataBoundItem as SimpleType;
                if (simpleType != null)
                    simpleType.Delete();
            };

            UpdateDataGridColumnNames();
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

            bindingSource.DataSource = new BindingList<SimpleType>(
                new List<SimpleType>(
                    !string.IsNullOrEmpty(textBox1.Text)
                        ? SimpleType.FindAll(Order.Asc("Name"), Restrictions.Like("Name", string.Format("%{0}%", textBox1.Text)))
                        : SimpleType.FindAll(Order.Asc("Name"))
                    )
                );

            UpdateDataGridColumnNames();
        }

        private void SaveChanges()
        {
            foreach (SimpleType simpleType in bindingSource)
                simpleType.Save();
        }

        private void UpdateDataGridColumnNames()
        {
            dataGridView1.Columns["Name"].HeaderText = "Nimi";
            dataGridView1.Columns["TypeName"].HeaderText = "Tüüp";
            dataGridView1.Columns["TypeDimension"].HeaderText = "Tüübi suurus";
        }
    }
}
