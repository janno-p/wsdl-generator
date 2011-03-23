namespace WsdlGenerator.Workers
{
    public delegate void WorkerProgressDelegate(string taskName, decimal progress);

    public abstract class Worker
    {
        public bool Cancelled { get; set; }

        public event WorkerProgressDelegate WorkerProgress;

        public abstract void Run();

        protected void ReportProgress(string taskName, decimal progress)
        {
            if (WorkerProgress != null)
                WorkerProgress(taskName, progress);
        }
    }
}