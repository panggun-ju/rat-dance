using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace DancingRat
{
    internal sealed class RatOverlayForm : Form
    {
        private const int FrameIntervalMs = 500;
        private static readonly Color TransparencyColor = Color.FromArgb(255, 255, 0, 255);
        private static readonly float[] ScaleOptions = new[] { 0.5f, 0.75f, 1.0f, 1.5f, 2.0f, 3.0f };

        private readonly MemoryStream _gifStream;
        private readonly Image _gif;
        private readonly FrameDimension _frameDimension;
        private readonly int _frameCount;
        private readonly System.Windows.Forms.Timer _timer;
        private readonly ContextMenuStrip _menu;
        private readonly GlobalKeyboardHook _keyboardHook;

        private int _frameIndex;
        private float _scale = 1.0f;
        private bool _dragging;
        private Point _dragOffset;

        public RatOverlayForm()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            BackColor = TransparencyColor;
            TransparencyKey = TransparencyColor;
            StartPosition = FormStartPosition.Manual;
            DoubleBuffered = true;

            _gifStream = LoadEmbeddedGif();
            _gif = Image.FromStream(_gifStream);
            _frameDimension = new FrameDimension(_gif.FrameDimensionsList[0]);
            _frameCount = _gif.GetFrameCount(_frameDimension);

            _menu = BuildContextMenu();
            ContextMenuStrip = _menu;

            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = FrameIntervalMs;
            _timer.Tick += delegate { AdvanceFrame(); };

            _keyboardHook = new GlobalKeyboardHook();
            _keyboardHook.KeyPressed += delegate { BeginInvoke((MethodInvoker)AdvanceFrame); };

            UpdateSizeFromScale();
            CenterOnPrimaryScreen();
        }

        protected override CreateParams CreateParams
        {
            get
            {
                const int wsExToolWindow = 0x00000080;

                CreateParams createParams = base.CreateParams;
                createParams.ExStyle |= wsExToolWindow;
                return createParams;
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _keyboardHook.Start();
            _timer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.Clear(TransparencyColor);
            e.Graphics.CompositingMode = CompositingMode.SourceOver;
            e.Graphics.CompositingQuality = CompositingQuality.HighSpeed;
            e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;

            _gif.SelectActiveFrame(_frameDimension, _frameIndex);
            e.Graphics.DrawImage(_gif, ClientRectangle);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (e.Button == MouseButtons.Left)
            {
                _dragging = true;
                _dragOffset = e.Location;
                Cursor = Cursors.SizeAll;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (!_dragging)
            {
                return;
            }

            Location = new Point(Location.X + e.X - _dragOffset.X, Location.Y + e.Y - _dragOffset.Y);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            if (e.Button == MouseButtons.Left)
            {
                _dragging = false;
                Cursor = Cursors.Default;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _keyboardHook.Dispose();
                _timer.Dispose();
                _menu.Dispose();
                _gif.Dispose();
                _gifStream.Dispose();
            }

            base.Dispose(disposing);
        }

        private static MemoryStream LoadEmbeddedGif()
        {
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("DancingRat.rat-dance.gif"))
            {
                MemoryStream memoryStream = new MemoryStream();
                stream.CopyTo(memoryStream);
                memoryStream.Position = 0;
                return memoryStream;
            }
        }

        private ContextMenuStrip BuildContextMenu()
        {
            ContextMenuStrip menu = new ContextMenuStrip();

            foreach (float scale in ScaleOptions)
            {
                ToolStripMenuItem item = new ToolStripMenuItem(string.Format("{0:0}%", scale * 100));
                item.Tag = scale;
                item.Checked = Math.Abs(scale - _scale) < 0.001f;

                item.Click += delegate
                {
                    _scale = (float)item.Tag;
                    UpdateSizeFromScale();
                    UpdateScaleMenuChecks();
                };

                menu.Items.Add(item);
            }

            menu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem exitItem = new ToolStripMenuItem("Exit");
            exitItem.Click += delegate { Close(); };
            menu.Items.Add(exitItem);

            return menu;
        }

        private void UpdateScaleMenuChecks()
        {
            foreach (ToolStripItem item in _menu.Items)
            {
                ToolStripMenuItem menuItem = item as ToolStripMenuItem;

                if (menuItem != null && menuItem.Tag != null && menuItem.Tag.GetType() == typeof(float))
                {
                    float scale = (float)menuItem.Tag;
                    menuItem.Checked = Math.Abs(scale - _scale) < 0.001f;
                }
            }
        }

        private void UpdateSizeFromScale()
        {
            Size = new Size(
                Math.Max(1, (int)Math.Round(_gif.Width * _scale)),
                Math.Max(1, (int)Math.Round(_gif.Height * _scale)));
            Invalidate();
        }

        private void CenterOnPrimaryScreen()
        {
            Rectangle area = Screen.PrimaryScreen != null ? Screen.PrimaryScreen.WorkingArea : Screen.AllScreens[0].WorkingArea;
            Location = new Point(
                area.Left + (area.Width - Width) / 2,
                area.Top + (area.Height - Height) / 2);
        }

        private void AdvanceFrame()
        {
            if (_frameCount <= 1)
            {
                return;
            }

            _frameIndex = (_frameIndex + 1) % _frameCount;
            Invalidate();
        }
    }
}
