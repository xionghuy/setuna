using System;

namespace com.clearunit
{
    internal class SingletonAppRemoteObject : MarshalByRefObject
    {
        public void Startup(string version, string[] args)
        {
            if (SingletonAppRemoteObject.Event != null)
            {
                SingletonAppRemoteObject.Event(version, args);
            }
        }

        public static SingletonAppRemoteObject.StartupDelegate Event;

        public delegate void StartupDelegate(string version, string[] args);
    }
}
