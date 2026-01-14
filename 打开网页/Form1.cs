using System.Net;
using System.Security.Policy;
namespace 打开网页
{
    //打开网页（新版已放弃WebBrowser，改用WebView2。在解决方案资源管理器 → 右键项目 → 管理NuGet程序包，搜索 Microsoft.Web.WebView2，安装最新稳定版）
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 打开指定的网址,显示到webView21中
            webView21.Source = new Uri(textBox1.Text.Trim());
        }
    }
}
