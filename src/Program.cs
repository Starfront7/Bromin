using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new Browser());
    }
}

class Browser : Form
{
    readonly WebView2 web = new WebView2() { Dock = DockStyle.Fill };
    readonly ToolStrip bar = new ToolStrip() { GripStyle = ToolStripGripStyle.Hidden, Padding = new Padding(6, 4, 6, 4) };
    readonly ToolStripTextBox url = new ToolStripTextBox() { AutoSize = false, Width = 500 };

    public Browser()
    {
        Text = "Bromin";
        Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        Size = new Size(1100, 720);
        StartPosition = FormStartPosition.CenterScreen;

        Add("◀", () => { if (web.CanGoBack) web.GoBack(); });
        Add("▶", () => { if (web.CanGoForward) web.GoForward(); });
        Add("⟳", () => web.CoreWebView2?.Reload());
        bar.Items.Add(url);
        Add("Buka", () => Go(url.Text));
        Add("localhost", () => Go("localhost"));
        Add("phpMyAdmin", () => Go("localhost/phpmyadmin/"));

        url.KeyDown += (s, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            Go(url.Text);
        };

        // Ctrl+L saat fokus ada di halaman web
        web.KeyDown += (s, e) =>
        {
            if (!e.Control || e.KeyCode != Keys.L) return;
            e.Handled = e.SuppressKeyPress = true;
            BeginInvoke(new Action(FocusAddress));
        };

        Controls.Add(web);
        Controls.Add(bar);
        Load += async (s, e) => await Start();
    }

    // Ctrl+L saat fokus ada di toolbar atau kolom alamat
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData != (Keys.Control | Keys.L)) return base.ProcessCmdKey(ref msg, keyData);
        FocusAddress();
        return true;
    }

    void FocusAddress()
    {
        bar.Focus();
        url.Focus();
        url.SelectAll();
    }

    void Add(string label, Action action) => bar.Items.Add(label, null, (s, e) => action());

    async System.Threading.Tasks.Task Start()
    {
        try
        {
            // Profil disimpan supaya cookie/login tidak hilang
            var data = Path.Combine(Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData), "BrowserMini");
            var options = new CoreWebView2EnvironmentOptions("--disable-background-networking");
            var env = await CoreWebView2Environment.CreateAsync(null, data, options);
            await web.EnsureCoreWebView2Async(env);
        }
        catch (Exception ex)
        {
            MessageBox.Show("WebView2 gagal dijalankan:\n" + ex.Message);
            return;
        }

        web.CoreWebView2.SourceChanged += (s, e) => url.Text = web.Source.ToString();
        web.CoreWebView2.DocumentTitleChanged += (s, e) =>
            Text = web.CoreWebView2.DocumentTitle + " - Bromin";
        // Link "tab baru" dibuka di jendela yang sama agar hemat RAM
        web.CoreWebView2.NewWindowRequested += (s, e) =>
        {
            // Popup kosong dibiarkan, supaya halaman utama tidak jadi about:blank
            if (string.IsNullOrEmpty(e.Uri) || e.Uri.StartsWith("about:")) return;
            e.Handled = true;
            web.CoreWebView2.Navigate(e.Uri);
        };
        Go("localhost");
    }

    void Go(string address)
    {
        address = address.Trim();
        if (address.Length == 0 || web.CoreWebView2 == null) return;
        if (!address.Contains("://")) address = "http://" + address;
        try { web.CoreWebView2.Navigate(address); }
        catch (ArgumentException) { MessageBox.Show("Alamat tidak valid."); }
    }
}
