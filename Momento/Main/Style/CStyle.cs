using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Momento.Main.KeyItems;
using Momento.Main.StyleItems;

namespace Momento.Main.Style
{
    public class CStyle : IKeyItemListener
    {
        public CStyleItem[] Items
        {
            get
            {
                var array = new CStyleItem[_styles.Count];
                for (var i = 0; i < _styles.Count; i++)
                {
                    array[i] = _styles[i];
                }
                return array;
            }
            set
            {
                _styles.Clear();
                for (var i = 0; i < value.Length; i++)
                {
                    _styles.Add(value[i]);
                }
            }
        }

        public KeyItem[] KeyItems
        {
            get
            {
                var array = new KeyItem[_keys.Count];
                for (var i = 0; i < _keys.Count; i++)
                {
                    array[i] = new KeyItem(_keys[i], this);
                }
                return array;
            }
            set
            {
                _keys.Clear();
                for (var i = 0; i < value.Length; i++)
                {
                    _keys.Add((Keys)value[i]._key);
                }
            }
        }

        public string StyleName
        {
            get => _stylename;
            set => _stylename = value;
        }

        public virtual int StyleID
        {
            get => _styleid;
            set
            {
                _styleid = value;
                if (CStyle.makestyleid < value)
                {
                    CStyle.makestyleid = value;
                }
            }
        }

        public CStyle()
        {
            _styles = new List<CStyleItem>();
            _keys = new List<Keys>();
        }

        public virtual void Apply(ref ScrapBase scrap)
        {
            try
            {
                scrap.ApplyStyles(StyleID, Items, Point.Empty);
            }
            catch (Exception ex)
            {
                Console.WriteLine("CStyle Apply Exception:" + ex.Message);
            }
        }

        public virtual void Apply(ref ScrapBase scrap, Point clickpoint)
        {
            try
            {
                scrap.ApplyStyles(StyleID, Items, clickpoint);
            }
            catch (Exception ex)
            {
                Console.WriteLine("CStyle Apply Exception:" + ex.Message);
            }
        }

        public string GetName()
        {
            return _stylename;
        }

        public string GetDisplayName()
        {
            return _stylename;
        }

        public override string ToString()
        {
            return _stylename;
        }

        public CStyle DeepCopy()
        {
            var cstyle = (CStyle)base.MemberwiseClone();
            cstyle._keys = new List<Keys>();
            cstyle._styles = new List<CStyleItem>();
            for (var i = 0; i < _keys.Count; i++)
            {
                cstyle._keys.Add(_keys[i]);
            }
            for (var j = 0; j < _styles.Count; j++)
            {
                cstyle._styles.Add((CStyleItem)_styles[j].Clone());
            }
            return cstyle;
        }

        public void MakeStyleID()
        {
            _styleid = ++CStyle.makestyleid;
        }

        public void AddStyle(CStyleItem newCi)
        {
            _styles.Add(newCi);
        }

        public void ClearStyle()
        {
            _styles.Clear();
        }

        public void AddKeyItem(Keys newKey)
        {
            _keys.Add(newKey);
        }

        public void ClearKey()
        {
            _keys.Clear();
        }

        public void ParentMove(object sender, EventArgs e)
        {
            _keys.Remove((Keys)sender);
        }

        public virtual ToolStripItem GetToolStrip()
        {
            return new ToolStripStyleButton(this);
        }

        public virtual ToolStripItem GetToolStrip(ScrapBook scrapbook)
        {
            return GetToolStrip();
        }

        protected List<CStyleItem> _styles;

        protected List<Keys> _keys;

        protected string _stylename;

        protected int _styleid;

        protected static int makestyleid;
    }
}
