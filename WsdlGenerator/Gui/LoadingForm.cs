using System.ComponentModel;
using System.Windows.Forms;
using WsdlGenerator.Workers;

namespace WsdlGenerator.Gui
{
    public delegate void TaskCompletedEventHandler(Worker worker);

    public partial class LoadingForm : Form
    {
        private readonly Worker worker;

        public event TaskCompletedEventHandler TaskCompleted;

        public LoadingForm(string workerName, Worker worker)
        {
            this.worker = worker;

            InitializeComponent();

            worker.WorkerProgress += UpdateProgress;

            taskNameLabel.Text = workerName;

            backgroundWorker1.DoWork += OnDoWork;
            backgroundWorker1.RunWorkerCompleted += OnRunWorkerCompleted;
        }

        private void OnDoWork(object sender, DoWorkEventArgs e)
        {
            worker.Run();
        }

        private void OnRunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (!worker.Cancelled && TaskCompleted != null)
                TaskCompleted(worker);
            Close();
        }

        private void LoadingFormShown(object sender, System.EventArgs e)
        {
            backgroundWorker1.RunWorkerAsync();
        }

        private void CancelButtonClick(object sender, System.EventArgs e)
        {
            worker.Cancelled = true;
        }

        private void UpdateProgress(string taskName, decimal progress)
        {
            if (worker.Cancelled)
                return;

            Invoke((MethodInvoker)delegate
            {
                currentStateLabel.Text = taskName;
                progressBar1.Value = (int)progress;
            });
        }
    }
}
