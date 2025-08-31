using Microsoft.Web.WebView2.Core;
using System.Runtime.InteropServices;

namespace webview2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // https://developer.microsoft.com/en-us/microsoft-edge/webview2/
            // https://learn.microsoft.com/en-us/microsoft-edge/webview2/concepts/working-with-local-content?tabs=dotnetcsharp
            // https://github.com/webview2/EdgeSharp

        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            this.webView21.Dock = DockStyle.Fill;
            this.webView21.Visible = true;
            await this.webView21.EnsureCoreWebView2Async();
            //this.webView21.CoreWebView2.Settings.IsScriptEnabled = true;
            this.webView21.CoreWebView2.Settings.IsWebMessageEnabled = true;
            this.webView21.CoreWebView2.Settings.IsZoomControlEnabled = false;
            this.webView21.CoreWebView2.Settings.IsBuiltInErrorPageEnabled = false;
            this.webView21.CoreWebView2.Settings.IsStatusBarEnabled = false;
            this.webView21.CoreWebView2.Settings.IsGeneralAutofillEnabled = false;
            this.webView21.CoreWebView2.Settings.IsPasswordAutosaveEnabled = false;
            this.webView21.CoreWebView2.Settings.IsPinchZoomEnabled = false;
            //this.webView21.CoreWebView2.Settings.IsReputationCheckingRequired = false;
            this.webView21.CoreWebView2.Settings.IsSwipeNavigationEnabled = false;

            this.webView21.CoreWebView2.Settings.AreDefaultScriptDialogsEnabled = false;
            this.webView21.CoreWebView2.Settings.AreDevToolsEnabled = false;
            this.webView21.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
            this.webView21.CoreWebView2.Settings.AreHostObjectsAllowed = false;
            this.webView21.CoreWebView2.Settings.AreBrowserAcceleratorKeysEnabled = false;
#if DEBUG
            this.webView21.CoreWebView2.OpenDevToolsWindow();
            this.webView21.CoreWebView2.Settings.AreDevToolsEnabled = true;
            this.webView21.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;
#endif
            this.webView21.CoreWebView2.SetVirtualHostNameToFolderMapping("ui.app.dev", Path.Combine(AppContext.BaseDirectory, "app"), CoreWebView2HostResourceAccessKind.DenyCors);
            //this.webView21.CoreWebView2.AddWebResourceRequestedFilter("http://ui.app.dev/*", CoreWebView2WebResourceContext.Script);
            //this.webView21.Source = new Uri("http://ui.app.dev/index.html");
            //this.webView21.Source = new Uri("http://www.baidu.com");
            //this.webView21.CoreWebView2.NavigateToString(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "app", "index.html")));
            //this.webView21.CoreWebView2.AddWebResourceRequestedFilter("https://ui.app.dev/*", CoreWebView2WebResourceContext.All);

            //this.webView21.CoreWebView2.WebResourceRequested += WebResourceRequestedHandler;

            this.webView21.CoreWebView2.WebMessageReceived += delegate(object sender, CoreWebView2WebMessageReceivedEventArgs args)
            {
            // window.chrome.webview.postMessage(window.document.URL);
            // window.chrome.webview.addEventListener("message", (event) => { alert(event.data) })
                var message = args.TryGetWebMessageAsString();
            };
            this.webView21.CoreWebView2.Navigate("http://ui.app.dev/index.html");

            // await this.webView21.ExecuteScriptAsync("windows[tt] = {  }");
            // await this.webView21.CoreWebView2.ExecuteScriptAsync("");
            // await this.webView21.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync("");
            /**
             * var hostObject = window.chrome.webview.hostObjects.CustomWebView2HostObject;
             * hostObject.TestCalcAddByCsharpMethod(1, 2, "32")
             */
            //this.webView21.CoreWebView2.AddHostObjectToScript("CustomWebView2HostObject", new CustomWebView2HostObject());
        }

        private void WebResourceRequestedHandler(object sender, CoreWebView2WebResourceRequestedEventArgs args)
        {
            var uri = new System.Uri(args.Request.Uri);
            string basePath = Path.Combine(AppContext.BaseDirectory, "app");
            string filePath = string.Empty;
            if (uri.AbsolutePath == "/")
            {
                filePath = Path.Combine(basePath, "index.html");
            }
            else
            {
                var x = Path.GetDirectoryName($".{uri.AbsolutePath}");
                filePath = Path.Combine(basePath, $".{uri.AbsolutePath}");
            }
            try
            {
                using FileStream fs = File.OpenRead(filePath);
                ManagedStream ms = new ManagedStream(fs);
                string headers = "";
                if (filePath.EndsWith(".html"))
                {
                    headers = "Content-Type: text/html";
                }
                else if (filePath.EndsWith(".jpg"))
                {
                    headers = "Content-Type: image/jpeg";
                }
                else if (filePath.EndsWith(".png"))
                {
                    headers = "Content-Type: image/png";
                }
                else if (filePath.EndsWith(".css"))
                {
                    headers = "Content-Type: text/css";
                }
                else if (filePath.EndsWith(".js"))
                {
                    headers = "Content-Type: application/javascript";
                }

                args.Response = this.webView21.CoreWebView2.Environment.CreateWebResourceResponse(
                                                                    ms, 200, "OK", headers);
            }
            catch (Exception)
            {
                args.Response = this.webView21.CoreWebView2.Environment.CreateWebResourceResponse(
                                                                null, 404, "Not found", "");
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [ComVisible(true)]
    public class CustomWebView2HostObject
    {
        public string TestCalcAddByCsharpMethod(int num1, int num2, string message)
        {
            MessageBox.Show($"C#方法接收到J传入的参数 num1={num1}，num2={num2}，message={message}", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);

            return "计算结果为:" + (num1 + num2);
        }
    }


    class ManagedStream : Stream
    {
        public ManagedStream(Stream s)
        {
            s_ = s;
        }

        public override bool CanRead => s_.CanRead;

        public override bool CanSeek => s_.CanSeek;

        public override bool CanWrite => s_.CanWrite;

        public override long Length => s_.Length;

        public override long Position { get => s_.Position; set => s_.Position = value; }

        public override void Flush()
        {
            throw new NotImplementedException();
        }

        public override long Seek(long offset, SeekOrigin origin)
        {
            return s_.Seek(offset, origin);
        }

        public override void SetLength(long value)
        {
            throw new NotImplementedException();
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            int read = 0;
            try
            {
                read = s_.Read(buffer, offset, count);
                if (read == 0)
                {
                    s_.Dispose();
                }
            }
            catch
            {
                s_.Dispose();
                throw;
            }
            return read;
        }

        public override void Write(byte[] buffer, int offset, int count)
        {
            throw new NotImplementedException();
        }

        private Stream s_;
    }
}