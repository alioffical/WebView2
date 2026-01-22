using Microsoft.Web.WebView2.Core;
using System;
using System.IO;
using System.Windows;

namespace OverlayGlow
{
    public partial class MainWindow : Window
    {
        private bool _isPlaying = true;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await Web.EnsureCoreWebView2Async();

            Web.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
            Web.CoreWebView2.Settings.IsStatusBarEnabled = false;
            Web.CoreWebView2.Settings.AreDevToolsEnabled = false;

            var assetsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");

            // Debug checks
            var iconPath = Path.Combine(assetsPath, "mic-icon.svg");
            var htmlPath = Path.Combine(assetsPath, "index.html");
            if (!File.Exists(iconPath) || !File.Exists(htmlPath))
            {
                MessageBox.Show(
                    "Missing file(s) in output folder:\n" +
                    (File.Exists(htmlPath) ? "" : "index.html missing\n") +
                    (File.Exists(iconPath) ? "" : "mic-icon.svg missing\n") +
                    "\nExpected folder:\n" + assetsPath
                );
                return;
            }

            Web.CoreWebView2.SetVirtualHostNameToFolderMapping(
                "appassets",
                assetsPath,
                CoreWebView2HostResourceAccessKind.Allow
            );

            // ✅ RECEIVE drag messages from HTML
            Web.CoreWebView2.WebMessageReceived += (s, args) =>
            {
                // Message expected: "drag" or "drop"
                var msg = args.TryGetWebMessageAsString();

                if (msg == "drag")
                {
                    Dispatcher.Invoke(() =>
                    {
                        try { DragMove(); } catch { /* ignore */ }
                    });
                }
                else if (msg == "drop")
                {
                    Dispatcher.Invoke(() => SnapToEdgeIfNear());
                }
            };

            Web.Source = new Uri("https://appassets/index.html");
        }

        private void SnapToEdgeIfNear()
        {
            const double threshold = 20;

            var screen = SystemParameters.WorkArea;
            double left = Left;
            double top = Top;

            if (Math.Abs(left - screen.Left) < threshold) left = screen.Left;
            if (Math.Abs((left + Width) - screen.Right) < threshold) left = screen.Right - Width;

            if (Math.Abs(top - screen.Top) < threshold) top = screen.Top;
            if (Math.Abs((top + Height) - screen.Bottom) < threshold) top = screen.Bottom - Height;

            Left = left;
            Top = top;
        }

       
    }
}
