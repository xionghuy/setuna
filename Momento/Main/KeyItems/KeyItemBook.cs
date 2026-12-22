using System.Collections;
using System.Windows.Forms;

namespace Momento.Main.KeyItems
{
    public class KeyItemBook
    {
        public KeyItemBook()
        {
            _keys = new Hashtable();
        }

        public void AddKeyItem(KeyItem key)
        {
            _keys.Add(key._key, key);
        }

        public void AddKeyItem(KeyItem[] keys)
        {
            for (var i = 0; i < keys.Length; i++)
            {
                AddKeyItem(keys[i]);
            }
        }

        public KeyItem FindKeyItem(Keys key)
        {
            return (KeyItem)_keys[(int)key];
        }

        private Hashtable _keys;
    }
}
