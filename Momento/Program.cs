using System;
using System.Windows.Forms;
using com.clearunit;

namespace Momento
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            // 不是Win10周年更新版本及以上的，设置DPI感知
            var osVersion = Environment.OSVersion.Version;
            if (osVersion == null || osVersion.Major < 10 || osVersion.Build < 14393)
            {
                Momento.Main.WindowsAPI.SetProcessDPIAware();
            }

            var instance = SingletonApplication.GetInstance(Application.ProductVersion, args);
            if (instance.Register())
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                var mainform = new Mainform();
                instance.AddSingletonFormListener(mainform);
                mainform.CommandRun(args);
                Application.Run(mainform);
            }
        }
    }
}
