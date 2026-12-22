using System;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Ipc;
using System.Windows.Forms;

namespace com.clearunit
{
    public class SingletonApplication
    {
        private SingletonApplication()
        {
        }

        public static SingletonApplication GetInstance(string version, string[] args)
        {
            if (SingletonApplication._instance == null)
            {
                lock (SingletonApplication.lockObj)
                {
                    if (SingletonApplication._instance == null)
                    {
                        SingletonApplication._instance = new SingletonApplication();
                    }
                }
            }
            SingletonApplication._instance._args = args;
            SingletonApplication._instance._version = version;
            return SingletonApplication._instance;
        }

        public void AddSingletonFormListener(ISingletonForm implement)
        {
            SingletonAppRemoteObject.Event = (SingletonAppRemoteObject.StartupDelegate)Delegate.Combine(SingletonAppRemoteObject.Event, new SingletonAppRemoteObject.StartupDelegate(implement.DetectExternalStartup));
        }

        public bool Register()
        {
            if (CreateServer())
            {
                return true;
            }
            CreateClient();
            return false;
        }

        private bool CreateServer()
        {
            bool result;
            try
            {
                var productName = Application.ProductName;
                var chnl = new IpcChannel(productName);
                ChannelServices.RegisterChannel(chnl, true);
                RemotingConfiguration.RegisterWellKnownServiceType(typeof(SingletonAppRemoteObject), productName + "RemoteObject.rem", WellKnownObjectMode.Singleton);
                result = true;
            }
            catch
            {
                result = false;
            }
            return result;
        }

        private void CreateClient()
        {
            try
            {
                var productName = Application.ProductName;
                var ipcChannel = new IpcChannel();
                ChannelServices.RegisterChannel(ipcChannel, true);
                var text = string.Concat(new string[]
                {
                    ipcChannel.ChannelName,
                    "://",
                    productName,
                    "/",
                    productName,
                    "RemoteObject.rem"
                });
                var entry = new WellKnownClientTypeEntry(typeof(SingletonAppRemoteObject), text);
                RemotingConfiguration.RegisterWellKnownClientType(entry);
                ipcChannel.CreateMessageSink(text, null, out var text2);
                var singletonAppRemoteObject = new SingletonAppRemoteObject();
                singletonAppRemoteObject.Startup(_version, _args);
            }
            catch
            {
                Console.WriteLine("CreateClient Error");
            }
        }

        private static volatile SingletonApplication _instance = null;

        private static object lockObj = new object();

        private string[] _args;

        private string _version;
    }
}
