using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Windows.Forms;

namespace WsdlGenerator.Gui
{
    public partial class NotificationBar : UserControl
    {
        private readonly Color warningColor = Color.FromArgb(255, 255, 192);
        private readonly Color errorColor = Color.FromArgb(255, 192, 192);

        private readonly object animationLock = new object();
        private readonly int requiredHeight;

        private BackgroundWorker animationWorker;
        private bool closing = false;
        private Color currentColor;

        public event LinkLabelLinkClickedEventHandler UpdateClicked { add { linkLabel1.LinkClicked += value; } remove { linkLabel1.LinkClicked -= value; } }

        public override string Text { get { return label1.Text; } set { label1.Text = value; } }

        public NotificationBar()
        {
            InitializeComponent();
            SetWarningIcon();

            requiredHeight = SystemInformation.SmallIconSize.Height + 10;
        }

        public void Open()
        {
            lock (animationLock)
            {
                closing = false;
                RunAnimationWorker();
            }
        }

        public void Close()
        {
            lock (animationLock)
            {
                closing = true;
                RunAnimationWorker();
            }
        }

        private void RunAnimationWorker()
        {
            if (animationWorker != null)
                return;

            animationWorker = new BackgroundWorker();
            animationWorker.DoWork += NotificationBarAnimation;
            animationWorker.RunWorkerAsync();
        }

        private void NotificationBarAnimation(object sender, EventArgs e)
        {
            while (true)
            {
                Thread.Sleep(33);

                Invoke((MethodInvoker)delegate { Height = closing ? Math.Max(0, Height - 1) : Math.Min(requiredHeight, Height + 1); });

                lock (animationLock)
                {
                    if ((!closing || Height > 0) && (closing || Height < requiredHeight))
                        continue;

                    animationWorker = null;
                    break;
                }
            }
        }

        private void NotificationBarMouseEnter(object sender, System.EventArgs e)
        {
            BackColor = SystemColors.Highlight;
        }

        private void NotificationBarMouseLeave(object sender, System.EventArgs e)
        {
            BackColor = currentColor;
        }

        private static Bitmap GetSmallIcon(Icon icon)
        {
            var bitmap = new Bitmap(SystemInformation.SmallIconSize.Width, SystemInformation.SmallIconSize.Height);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawIcon(icon, new Rectangle(Point.Empty, SystemInformation.SmallIconSize));
            }
            return bitmap;
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            AttachToControl(e.Control);
            base.OnControlAdded(e);
        }

        protected override void OnControlRemoved(ControlEventArgs e)
        {
            DetachFromControl(e.Control);
            base.OnControlRemoved(e);
        }

        private void AttachToControl(Control control)
        {
            control.MouseEnter += NotificationBarMouseEnter;
            control.MouseLeave += NotificationBarMouseLeave;
            AttachToChildren(control);
        }
        private void AttachToChildren(Control parent)
        {
            foreach (Control child in parent.Controls)
                AttachToControl(child);
        }
        private void DetachFromControl(Control control)
        {
            DetachFromChildren(control);
            control.MouseLeave -= NotificationBarMouseLeave;
            control.MouseEnter -= NotificationBarMouseEnter;
        }
        private void DetachFromChildren(Control parent)
        {
            foreach (Control child in parent.Controls)
                DetachFromControl(child);
        }

        public void SetWarningIcon()
        {
            BackColor = currentColor = warningColor;
            linkLabel1.Visible = true;
            pictureBox1.Image = GetSmallIcon(SystemIcons.Warning);
        }

        public void SetErrorIcon()
        {
            BackColor = currentColor = errorColor;
            linkLabel1.Visible = false;
            pictureBox1.Image = GetSmallIcon(SystemIcons.Error);
        }
    }
}
