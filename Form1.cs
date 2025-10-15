using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;
using System.Threading.Tasks;

namespace DeepSeekSticky
{
    public partial class Form1 : Form
    {
        private WebView2 webView;
        private const int resizeHandleSize = 5;
        private bool isResizing = false;
        private ResizeDirection resizeDirection = ResizeDirection.None;

        private enum ResizeDirection
        {
            None,
            Top,
            Bottom,
            Left,
            Right,
            TopLeft,
            TopRight,
            BottomLeft,
            BottomRight
        }

        public Form1()
        {    
            InitializeWebView();
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "DeepSeek Sticky";
            this.Size = new Size(400, 700);
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(Screen.PrimaryScreen.WorkingArea.Width - 420, 50);

            // Enable minimize/maximize
            this.MinimizeBox = true;
            this.MaximizeBox = true;
            this.FormBorderStyle = FormBorderStyle.Sizable;

            // Always on top - use both methods
            this.TopMost = true;
            this.TopLevel = true;

            // Double buffering to reduce flicker
            this.DoubleBuffered = true;

            // Use Windows Forms Timer explicitly
            var timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000; // 1 second
            timer.Tick += (s, e) =>
            {
                if (!this.Focused)
                {
                    this.TopMost = false;
                    this.TopMost = true;
                }
            };
            timer.Start();
        }

        private async void InitializeWebView()
        {
            webView = new WebView2();
            webView.Dock = DockStyle.Fill;
            this.Controls.Add(webView);

            // Set up user data folder for persistent cookies/sessions
            var userDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DeepSeekSticky");

            var environment = await Microsoft.Web.WebView2.Core.CoreWebView2Environment.CreateAsync(
                browserExecutableFolder: null,
                userDataFolder: userDataFolder
            );

            await webView.EnsureCoreWebView2Async(environment);

            // ADD THIS PART: Apply theme when page loads
            webView.NavigationCompleted += (s, e) =>
            {
                ApplyCustomTheme();
            };

            webView.Source = new Uri("https://chat.deepseek.com/a/chat/s/d5758c8a-e336-4745-a0c3-ea83cf05ba4d");
        }

private async void ApplyCustomTheme()
{
    // Wait for page to load
    await Task.Delay(3000);
    
    // Inject custom CSS for dark/gothic theme
    string customCss = @"
        <style>
        /* Dark Gothic Theme */
        body {
            background-color: #ccccccff !important;
            color: #77d538ff !important;
        }
        
        /* Chat container */
        .chat-container, .conversation, .message-list {
            background-color: #2d2d2d !important;
            border-color: #444 !important;
        }
        
        /* Messages */
        .message, .bubble {
            background-color: #3a3a3a !important;
            color: #cccccc !important;
            border: 1px solid #555 !important;
        }
        
        /* Input area */
        .input-area, .composer {
            background-color: #2d2d2d !important;
            border-color: #444 !important;
        }
        
        /* Buttons */
        button {
            background-color: #4a4a4a !important;
            color: #e0e0e0 !important;
            border: 1px solid #666 !important;
        }
        
        /* Headers and titles */
        .header, .title {
            background-color: #222 !important;
            color: #ccc !important;
            border-bottom: 2px solid #444 !important;
        }
        
        /* Scrollbars */
        ::-webkit-scrollbar {
            width: 8px;
        }
        ::-webkit-scrollbar-track {
            background: #2d2d2d;
        }
        ::-webkit-scrollbar-thumb {
            background: #555;
            border-radius: 4px;
        }
        </style>
    ";
    
    // Inject the CSS
    await webView.ExecuteScriptAsync($"document.head.innerHTML += `{customCss}`;");
}

        // Mouse down event for resize handling
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                resizeDirection = GetResizeDirection(e.Location);
                if (resizeDirection != ResizeDirection.None)
                {
                    isResizing = true;
                    this.Capture = true;
                }
            }
        }

        // Mouse move event for resize handling and cursor changes
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            
            if (isResizing)
            {
                ResizeForm(e.Location);
            }
            else
            {
                var direction = GetResizeDirection(e.Location);
                UpdateCursor(direction);
            }
        }

        // Mouse up event to stop resizing
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left && isResizing)
            {
                isResizing = false;
                this.Capture = false;
                resizeDirection = ResizeDirection.None;
                Cursor = Cursors.Default;
            }
        }

        private ResizeDirection GetResizeDirection(Point mousePos)
        {
            if (mousePos.X <= resizeHandleSize && mousePos.Y <= resizeHandleSize)
                return ResizeDirection.TopLeft;
            if (mousePos.X >= Width - resizeHandleSize && mousePos.Y <= resizeHandleSize)
                return ResizeDirection.TopRight;
            if (mousePos.X <= resizeHandleSize && mousePos.Y >= Height - resizeHandleSize)
                return ResizeDirection.BottomLeft;
            if (mousePos.X >= Width - resizeHandleSize && mousePos.Y >= Height - resizeHandleSize)
                return ResizeDirection.BottomRight;
            if (mousePos.X <= resizeHandleSize)
                return ResizeDirection.Left;
            if (mousePos.X >= Width - resizeHandleSize)
                return ResizeDirection.Right;
            if (mousePos.Y <= resizeHandleSize)
                return ResizeDirection.Top;
            if (mousePos.Y >= Height - resizeHandleSize)
                return ResizeDirection.Bottom;
            
            return ResizeDirection.None;
        }

        private void UpdateCursor(ResizeDirection direction)
        {
            switch (direction)
            {
                case ResizeDirection.Top:
                case ResizeDirection.Bottom:
                    Cursor = Cursors.SizeNS;
                    break;
                case ResizeDirection.Left:
                case ResizeDirection.Right:
                    Cursor = Cursors.SizeWE;
                    break;
                case ResizeDirection.TopLeft:
                case ResizeDirection.BottomRight:
                    Cursor = Cursors.SizeNWSE;
                    break;
                case ResizeDirection.TopRight:
                case ResizeDirection.BottomLeft:
                    Cursor = Cursors.SizeNESW;
                    break;
                default:
                    Cursor = Cursors.Default;
                    break;
            }
        }

        private void ResizeForm(Point mousePos)
        {
            int newX = this.Left;
            int newY = this.Top;
            int newWidth = this.Width;
            int newHeight = this.Height;

            switch (resizeDirection)
            {
                case ResizeDirection.Left:
                    newX = mousePos.X + this.Left;
                    newWidth = this.Width - mousePos.X;
                    break;
                case ResizeDirection.Right:
                    newWidth = mousePos.X;
                    break;
                case ResizeDirection.Top:
                    newY = mousePos.Y + this.Top;
                    newHeight = this.Height - mousePos.Y;
                    break;
                case ResizeDirection.Bottom:
                    newHeight = mousePos.Y;
                    break;
                case ResizeDirection.TopLeft:
                    newX = mousePos.X + this.Left;
                    newY = mousePos.Y + this.Top;
                    newWidth = this.Width - mousePos.X;
                    newHeight = this.Height - mousePos.Y;
                    break;
                case ResizeDirection.TopRight:
                    newY = mousePos.Y + this.Top;
                    newWidth = mousePos.X;
                    newHeight = this.Height - mousePos.Y;
                    break;
                case ResizeDirection.BottomLeft:
                    newX = mousePos.X + this.Left;
                    newWidth = this.Width - mousePos.X;
                    newHeight = mousePos.Y;
                    break;
                case ResizeDirection.BottomRight:
                    newWidth = mousePos.X;
                    newHeight = mousePos.Y;
                    break;
            }

            // Set minimum size
            if (newWidth < 200) newWidth = 200;
            if (newHeight < 150) newHeight = 150;

            this.SetBounds(newX, newY, newWidth, newHeight);
        }

        // Override the resize event to handle WebView2 properly
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            webView?.Invalidate();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            webView?.Dispose();
            base.OnFormClosing(e);
        }
    }
}