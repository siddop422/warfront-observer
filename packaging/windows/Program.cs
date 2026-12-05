using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System.Reflection;
using System.Diagnostics;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var window = new Form
        {
            Text = "WARFRONT OBSERVER",
            StartPosition = FormStartPosition.CenterScreen,
            WindowState = FormWindowState.Maximized,
            MinimumSize = new Size(960, 600),
            BackColor = Color.FromArgb(9, 19, 31)
        };

        var browser = new WebView2
        {
            Dock = DockStyle.Fill,
            DefaultBackgroundColor = Color.FromArgb(9, 19, 31)
        };
        window.Controls.Add(browser);

        window.Shown += async (_, _) =>
        {
            try
            {
                var appFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "WarfrontObserver");
                Directory.CreateDirectory(appFolder);

                using (var resource = Assembly.GetExecutingAssembly()
                    .GetManifestResourceStream("WarfrontObserver.Game.html")
                    ?? throw new FileNotFoundException("The embedded game HTML was not found."))
                using (var output = File.Create(Path.Combine(appFolder, "index.html")))
                {
                    await resource.CopyToAsync(output);
                }

                await browser.EnsureCoreWebView2Async();
                browser.CoreWebView2.Settings.AreDevToolsEnabled = false;
                browser.CoreWebView2.Settings.IsStatusBarEnabled = false;
                browser.CoreWebView2.Settings.IsZoomControlEnabled = true;
                browser.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;

                browser.CoreWebView2.SetVirtualHostNameToFolderMapping(
                    "warfront.local",
                    appFolder,
                    CoreWebView2HostResourceAccessKind.Allow);

                browser.Source = new Uri("https://warfront.local/index.html");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    window,
                    "Warfront Observer could not start.\n\n" +
                    "Make sure Microsoft Edge WebView2 Runtime is installed, then try again.\n\n" +
                    "Download: https://developer.microsoft.com/microsoft-edge/webview2/\n\n" +
                    ex.Message,
                    "Warfront Observer — startup error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        };

        Application.Run(window);
    }
}
