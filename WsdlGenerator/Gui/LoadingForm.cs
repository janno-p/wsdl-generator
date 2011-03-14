using System.ComponentModel;
using System.Windows.Forms;
using WsdlGenerator.Tasks;

namespace WsdlGenerator.Gui
{
    public delegate void TaskCompletedEventHandler(Task task);

    public partial class LoadingForm : Form
    {
        private readonly Task task;

        public event TaskCompletedEventHandler TaskCompleted;

        public LoadingForm(Task task)
        {
            this.task = task;

            InitializeComponent();

            taskNameLabel.Text = task.Name;
            currentStateLabel.Text = task.SubtaskName;

            backgroundWorker1.DoWork += OnDoWork;
            backgroundWorker1.RunWorkerCompleted += OnRunWorkerCompleted;
            backgroundWorker1.ProgressChanged += OnProgressChanged;
        }

        private void OnDoWork(object sender, DoWorkEventArgs e)
        {
            task.Run(sender as BackgroundWorker);
        }

        private void OnRunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (TaskCompleted != null)
                TaskCompleted(task);
            Close();
        }

        private void OnProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            currentStateLabel.Text = task.SubtaskName;
            progressBar1.Value = e.ProgressPercentage;
        }

        private void LoadingForm_Shown(object sender, System.EventArgs e)
        {
            backgroundWorker1.RunWorkerAsync();
        }

        private void button1_Click(object sender, System.EventArgs e)
        {
            backgroundWorker1.CancelAsync();
        }
    }
}
