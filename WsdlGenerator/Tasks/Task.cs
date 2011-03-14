using System.ComponentModel;

namespace WsdlGenerator.Tasks
{
    public abstract class Task
    {
        public bool IsFinished { get; protected set; }
        public string Name { get; private set; }
        public string SubtaskName { get; protected set; }

        protected Task(string name, string subtaskName)
        {
            IsFinished = false;
            Name = name;
            SubtaskName = subtaskName;
        }

        public abstract void Run(BackgroundWorker worker);
    }
}