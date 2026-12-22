using System;
using System.Windows.Forms;
using Momento.Main.Style;

namespace Momento.Main.KeyItems
{
    public class KeyItem
    {
        public event KeyItem.ParentMoveHandler ParentMoveEvent;

        public KeyItem()
        {
            _keycode = Keys.None;
        }

        public KeyItem(Keys key)
        {
            _keycode = key;
        }

        public int _key
        {
            get => (int)_keycode;
            set => _keycode = (Keys)value;
        }

        public KeyItem(Keys key, CStyle parentStyle)
        {
            _keycode = key;
            _parent = parentStyle;
            addKeyItemListener(parentStyle);
        }

        public CStyle ParentStyle => _parent;

        public override string ToString()
        {
            var str = "";
            if ((_keycode & Keys.Control) == Keys.Control)
            {
                str += "Ctrl+";
            }
            if ((_keycode & Keys.Shift) == Keys.Shift)
            {
                str += "Shift+";
            }
            if ((_keycode & Keys.Alt) == Keys.Alt)
            {
                str += "Alt+";
            }
            return str + (_keycode & Keys.KeyCode).ToString();
        }

        public void addKeyItemListener(IKeyItemListener listener)
        {
            ParentMoveEvent = (KeyItem.ParentMoveHandler)Delegate.Combine(ParentMoveEvent, new KeyItem.ParentMoveHandler(listener.ParentMove));
        }

        protected void OnParentMove()
        {
            if (ParentMoveEvent != null)
            {
                ParentMoveEvent(_keycode, new EventArgs());
            }
        }

        public void Deparent()
        {
            OnParentMove();
        }

        protected Keys _keycode;

        protected CStyle _parent;

        public delegate void ParentMoveHandler(object sender, EventArgs e);
    }
}
