using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Momento.Main.KeyItems;
using Momento.Main.Style;
using Momento.Main.StyleItems;

namespace Momento.Main.Option
{
    [System.Xml.Serialization.XmlRoot("SetunaOption")]
    public class MomentoOption : ICloneable
    {
        public static MomentoOption GetDefaultOption()
        {
            var momentoOption = new MomentoOption();
            var num = 1;
            momentoOption.Momento.AppType = MomentoOption.MomentoOptionData.ApplicationType.ApplicationMode;
            momentoOption.Momento.ShowMainWindow = true;
            momentoOption.Momento.DupType = MomentoOption.MomentoOptionData.OpeningType.Normal;
            momentoOption.Momento.DustBoxCapacity = 5;
            momentoOption.Momento.DustBoxEnable = true;
            momentoOption.Momento.SelectAreaTransparent = 80;
            momentoOption.Momento.SelectBackColorR = Color.DarkBlue.R;
            momentoOption.Momento.SelectBackColorG = Color.DarkBlue.G;
            momentoOption.Momento.SelectBackColorB = Color.DarkBlue.B;
            momentoOption.Momento.SelectLineColorR = Color.Blue.R;
            momentoOption.Momento.SelectLineColorG = Color.Blue.G;
            momentoOption.Momento.SelectLineColorB = Color.Blue.B;
            momentoOption.Momento.SelectLineSolid = false;
            momentoOption.ScrapHotKeyDatas = new Keys[(int)HotKeyID.__Count__] { Keys.Control | Keys.D1, Keys.Control | Keys.D2 };
            momentoOption.ScrapHotKeyEnable = true;
            momentoOption.Scrap.InactiveAlphaChange = true;
            momentoOption.Scrap.InactiveAlphaValue = 10;
            momentoOption.Scrap.MouseOverAlphaChange = true;
            momentoOption.Scrap.MouseOverAlphaValue = 90;

            momentoOption.Momento.TopMostEnabled = false;
            momentoOption.Momento.CursorEnabled = false;
            momentoOption.Momento.FullscreenCursor = false;
            momentoOption.Momento.MagnifierEnabled = false;
            momentoOption.Momento.FullscreenCursorSolid = true;
            momentoOption.Momento.FullscreenCursorColorR = Color.Orange.R;
            momentoOption.Momento.FullscreenCursorColorG = Color.Orange.G;
            momentoOption.Momento.FullscreenCursorColorB = Color.Orange.B;
            momentoOption.Momento.BackgroundTransparentEnabled = false;

            var cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "复制"
            };
            cstyle.AddStyle(new CCopyStyleItem
            {
                CopyFromSource = true
            });
            cstyle.AddKeyItem((Keys)131139);
            var styleID = cstyle.StyleID;
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "复制（有边框）"
            };
            cstyle.AddStyle(new CCopyStyleItem
            {
                CopyFromSource = false
            });
            cstyle.AddKeyItem((Keys)196675);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "剪切"
            };
            cstyle.AddStyle(new CCopyStyleItem
            {
                CopyFromSource = true
            });
            cstyle.AddStyle(new CCloseStyleItem());
            cstyle.AddKeyItem((Keys)131160);
            var styleID2 = cstyle.StyleID;
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "剪切（有边框）"
            };
            cstyle.AddStyle(new CCopyStyleItem
            {
                CopyFromSource = false
            });
            cstyle.AddStyle(new CCloseStyleItem());
            cstyle.AddKeyItem((Keys)196696);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "粘贴"
            };
            var newCi = new CPasteStyleItem();
            cstyle.AddStyle(newCi);
            cstyle.AddKeyItem((Keys)131158);
            var styleID3 = cstyle.StyleID;
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "保存"
            };
            cstyle.AddStyle(new CImagePngStyleItem
            {
                Quality = 100,
                ShowPreview = true,
                FileNameType = CImageStyleItem.EnumFileName.SaveAs,
                HaveMargin = false
            });
            cstyle.AddKeyItem((Keys)131155);
            var styleID4 = cstyle.StyleID;
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "保存（有边框）"
            };
            cstyle.AddStyle(new CImagePngStyleItem
            {
                Quality = 100,
                ShowPreview = true,
                FileNameType = CImageStyleItem.EnumFileName.SaveAs,
                HaveMargin = true
            });
            cstyle.AddKeyItem((Keys)196691);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "旋转90度"
            };
            cstyle.AddStyle(new CRotateStyleItem
            {
                Rotate = 90
            });
            cstyle.AddKeyItem(Keys.R);
            var styleID5 = cstyle.StyleID;
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "垂直翻转"
            };
            cstyle.AddStyle(new CRotateStyleItem
            {
                VerticalReflection = true
            });
            cstyle.AddKeyItem((Keys)262230);
            var styleID6 = cstyle.StyleID;
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "水平翻转"
            };
            cstyle.AddStyle(new CRotateStyleItem
            {
                HorizonReflection = true
            });
            cstyle.AddKeyItem((Keys)262216);
            var styleID7 = cstyle.StyleID;
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "扩大"
            };
            cstyle.AddStyle(new CScaleStyleItem
            {
                Value = 10,
                SetType = CScaleStyleItem.ScaleSetType.Increment
            });
            cstyle.AddKeyItem(Keys.RButton | Keys.MButton | Keys.Space | Keys.Alt);
            var styleID8 = cstyle.StyleID;
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "扩大（微调）"
            };
            cstyle.AddStyle(new CScaleStyleItem
            {
                Value = 1,
                SetType = CScaleStyleItem.ScaleSetType.Increment
            });
            cstyle.AddKeyItem(Keys.RButton | Keys.MButton | Keys.Space | Keys.Shift | Keys.Alt);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "缩小"
            };
            cstyle.AddStyle(new CScaleStyleItem
            {
                Value = -10,
                SetType = CScaleStyleItem.ScaleSetType.Increment
            });
            cstyle.AddKeyItem(Keys.Back | Keys.Space | Keys.Alt);
            var styleID9 = cstyle.StyleID;
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "缩小（微调）"
            };
            cstyle.AddStyle(new CScaleStyleItem
            {
                Value = -1,
                SetType = CScaleStyleItem.ScaleSetType.Increment
            });
            cstyle.AddKeyItem(Keys.Back | Keys.Space | Keys.Shift | Keys.Alt);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "增加透明度"
            };
            cstyle.AddStyle(new COpacityStyleItem
            {
                Absolute = false,
                Opacity = 10
            });
            cstyle.AddKeyItem(Keys.LButton | Keys.MButton | Keys.Space | Keys.Alt);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "增加透明度（微调）"
            };
            cstyle.AddStyle(new COpacityStyleItem
            {
                Absolute = false,
                Opacity = 1
            });
            cstyle.AddKeyItem(Keys.LButton | Keys.MButton | Keys.Space | Keys.Shift | Keys.Alt);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "降低透明度"
            };
            cstyle.AddStyle(new COpacityStyleItem
            {
                Absolute = false,
                Opacity = -10
            });
            cstyle.AddKeyItem(Keys.LButton | Keys.RButton | Keys.MButton | Keys.Space | Keys.Alt);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "降低透明度（微调）"
            };
            cstyle.AddStyle(new COpacityStyleItem
            {
                Absolute = false,
                Opacity = -1
            });
            cstyle.AddKeyItem(Keys.LButton | Keys.RButton | Keys.MButton | Keys.Space | Keys.Shift | Keys.Alt);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "向上移动"
            };
            cstyle.AddStyle(new CMoveStyleItem
            {
                Top = -50
            });
            cstyle.AddKeyItem(Keys.RButton | Keys.MButton | Keys.Space | Keys.Shift);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "向上移动（微调）"
            };
            cstyle.AddStyle(new CMoveStyleItem
            {
                Top = -1
            });
            cstyle.AddKeyItem(Keys.Up);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "向下移动"
            };
            cstyle.AddStyle(new CMoveStyleItem
            {
                Top = 50
            });
            cstyle.AddKeyItem(Keys.Back | Keys.Space | Keys.Shift);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "向下移动（微调）"
            };
            cstyle.AddStyle(new CMoveStyleItem
            {
                Top = 1
            });
            cstyle.AddKeyItem(Keys.Down);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "向左移动"
            };
            cstyle.AddStyle(new CMoveStyleItem
            {
                Left = -50
            });
            cstyle.AddKeyItem(Keys.LButton | Keys.MButton | Keys.Space | Keys.Shift);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "向左移动（微调）"
            };
            cstyle.AddStyle(new CMoveStyleItem
            {
                Left = -1
            });
            cstyle.AddKeyItem(Keys.Left);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "向右移动"
            };
            cstyle.AddStyle(new CMoveStyleItem
            {
                Left = 50
            });
            cstyle.AddKeyItem(Keys.LButton | Keys.RButton | Keys.MButton | Keys.Space | Keys.Shift);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "向右移动（微调）"
            };
            cstyle.AddStyle(new CMoveStyleItem
            {
                Left = 1
            });
            cstyle.AddKeyItem(Keys.Right);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "缩放为50%"
            };
            cstyle.AddStyle(new CScaleStyleItem
            {
                SetType = CScaleStyleItem.ScaleSetType.Fixed,
                Value = 50
            });
            cstyle.AddKeyItem(Keys.D5);
            var styleID10 = cstyle.StyleID;
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "缩放为60%"
            };
            cstyle.AddStyle(new CScaleStyleItem
            {
                SetType = CScaleStyleItem.ScaleSetType.Fixed,
                Value = 60
            });
            cstyle.AddKeyItem(Keys.D6);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "缩放为70%"
            };
            cstyle.AddStyle(new CScaleStyleItem
            {
                SetType = CScaleStyleItem.ScaleSetType.Fixed,
                Value = 70
            });
            cstyle.AddKeyItem(Keys.D7);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "缩放为80%"
            };
            cstyle.AddStyle(new CScaleStyleItem
            {
                SetType = CScaleStyleItem.ScaleSetType.Fixed,
                Value = 80
            });
            cstyle.AddKeyItem(Keys.D8);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "缩放为90%"
            };
            cstyle.AddStyle(new CScaleStyleItem
            {
                SetType = CScaleStyleItem.ScaleSetType.Fixed,
                Value = 90
            });
            cstyle.AddKeyItem(Keys.D9);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "缩放为100%"
            };
            cstyle.AddStyle(new CScaleStyleItem
            {
                SetType = CScaleStyleItem.ScaleSetType.Fixed,
                Value = 100
            });
            cstyle.AddKeyItem(Keys.D0);
            var styleID11 = cstyle.StyleID;
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "缩放为150%"
            };
            cstyle.AddStyle(new CScaleStyleItem
            {
                SetType = CScaleStyleItem.ScaleSetType.Fixed,
                Value = 150
            });
            var styleID12 = cstyle.StyleID;
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "立体边框"
            };
            cstyle.AddStyle(new CMarginStyleItem
            {
                BorderStyle = 0
            });
            cstyle.AddKeyItem(Keys.D1);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "单色边框"
            };
            cstyle.AddStyle(new CMarginStyleItem
            {
                BorderStyle = 1,
                MarginColorRed = byte.MaxValue,
                MarginColorGreen = 128,
                MarginColorBlue = 64,
                MarginSize = 1
            });
            cstyle.AddKeyItem(Keys.D2);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "窗口化"
            };
            cstyle.AddStyle(new CMarginStyleItem
            {
                BorderStyle = 2
            });
            cstyle.AddKeyItem(Keys.D3);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "无边框"
            };
            cstyle.AddStyle(new CMarginStyleItem
            {
                BorderStyle = 1,
                MarginSize = 0
            });
            cstyle.AddKeyItem(Keys.L);
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "关闭"
            };
            var newCi2 = new CCloseStyleItem();
            cstyle.AddStyle(newCi2);
            cstyle.AddKeyItem(Keys.Q);
            var styleID13 = cstyle.StyleID;
            momentoOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "基本自动操作"
            };
            cstyle.AddStyle(new CMarginStyleItem
            {
                BorderStyle = 0
            });
            cstyle.AddStyle(new COpacityStyleItem
            {
                Absolute = true,
                Opacity = 95
            });
            momentoOption.Styles.Add(cstyle);
            momentoOption.Scrap.CreateStyleID = cstyle.StyleID;
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "收缩"
            };
            cstyle.AddStyle(new CCompactStyleItem
            {
                Opacity = 80,
                SoldLine = false,
                LineColor = Color.Blue.ToArgb()
            });
            momentoOption.Styles.Add(cstyle);
            momentoOption.Scrap.WClickStyleID = cstyle.StyleID;
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "修剪"
            };
            var newCi3 = new CTrimStyleItem();
            cstyle.AddStyle(newCi3);
            cstyle.AddKeyItem(Keys.T);
            momentoOption.Styles.Add(cstyle);
            momentoOption.Scrap.SubMenuStyles.Add(styleID13);
            momentoOption.Scrap.SubMenuStyles.Add(new CSeparatorStyle().StyleID);
            momentoOption.Scrap.SubMenuStyles.Add(new CScrapListStyle().StyleID);
            momentoOption.Scrap.SubMenuStyles.Add(new CDustBoxStyle().StyleID);
            momentoOption.Scrap.SubMenuStyles.Add(new CDustEraseStyle().StyleID);
            momentoOption.Scrap.SubMenuStyles.Add(new COptionStyle().StyleID);
            momentoOption.Scrap.SubMenuStyles.Add(new CSeparatorStyle().StyleID);
            momentoOption.Scrap.SubMenuStyles.Add(styleID);
            momentoOption.Scrap.SubMenuStyles.Add(styleID2);
            momentoOption.Scrap.SubMenuStyles.Add(styleID3);
            momentoOption.Scrap.SubMenuStyles.Add(styleID4);
            momentoOption.Scrap.SubMenuStyles.Add(new CSeparatorStyle().StyleID);
            momentoOption.Scrap.SubMenuStyles.Add(styleID10);
            momentoOption.Scrap.SubMenuStyles.Add(styleID11);
            momentoOption.Scrap.SubMenuStyles.Add(styleID12);
            momentoOption.Scrap.SubMenuStyles.Add(styleID9);
            momentoOption.Scrap.SubMenuStyles.Add(styleID8);
            momentoOption.Scrap.SubMenuStyles.Add(new CSeparatorStyle().StyleID);
            momentoOption.Scrap.SubMenuStyles.Add(styleID5);
            momentoOption.Scrap.SubMenuStyles.Add(styleID6);
            momentoOption.Scrap.SubMenuStyles.Add(styleID7);
            return momentoOption;
        }

        public static string ConfigFile
        {
            get
            {
                var text = Application.StartupPath;
                text = Path.GetFullPath(Path.Combine(text, ""));
                if (!Directory.Exists(text))
                {
                    Directory.CreateDirectory(text);
                }
                return Path.Combine(text, "MomentoConfig.xml");
            }
        }

        public MomentoOption()
        {
            Difficult = false;
            hkScrap = new Keys[(int)HotKeyID.__Count__] { Keys.None, Keys.None };
            blHotKey = false;
            Styles = new List<CStyle>();
            Momento = new MomentoOption.MomentoOptionData();
            Scrap = new MomentoOption.ScrapOptionData();
        }

        // 保留公共 setter 以兼容已有 XML，运行时以当前程序的信息为准。
        public string ApplicationPath
        {
            get => Application.ExecutablePath;
            set { }
        }

        public string ApplicationVersion
        {
            get => Application.ProductVersion;
            set { }
        }

        public string OptionVersion
        {
            get => "1.0";
            set { }
        }

        public static Type[] GetAllType()
        {
            var styleType = StyleItemDictionary.GetStyleType();
            var arrayList = new ArrayList
            {
                typeof(MomentoOption),
                typeof(CStyle),
                typeof(Color)
            };
            for (var i = 0; i < styleType.Length; i++)
            {
                arrayList.Add(styleType[i]);
            }
            var array = new Type[arrayList.Count];
            for (var j = 0; j < arrayList.Count; j++)
            {
                array[j] = (Type)arrayList[j];
            }
            return array;
        }

        public Keys[] ScrapHotKeys
        {
            get => ScrapHotKeyDatas;
            set => ScrapHotKeyDatas = value;
        }

        protected Keys[] ScrapHotKeyDatas
        {
            get => hkScrap;
            set => hkScrap = value;
        }

        public bool ScrapHotKeyEnable
        {
            get => blHotKey;
            set => blHotKey = value;
        }

        public KeyItemBook GetKeyItemBook()
        {
            var keyItemBook = new KeyItemBook();
            for (var i = 0; i < Styles.Count; i++)
            {
                var cstyle = Styles[i];
                keyItemBook.AddKeyItem(cstyle.KeyItems);
            }
            return keyItemBook;
        }

        public CStyle FindStyle(int styleId)
        {
            CStyle result = null;
            if (styleId == 0)
            {
                return null;
            }
            foreach (var cstyle in Styles)
            {
                if (cstyle.StyleID == styleId)
                {
                    result = cstyle;
                    break;
                }
            }
            return result;
        }

        public bool RegistHotKey(IntPtr handle, HotKeyID keyID)
        {
            UnregistHotKey(handle, keyID);

            var hkScrap = this.hkScrap[(int)keyID];
            if (hkScrap != Keys.None && blHotKey)
            {
                var num = 0;
                if ((hkScrap & Keys.Shift) == Keys.Shift)
                {
                    num |= 4;
                }
                if ((hkScrap & Keys.Alt) == Keys.Alt)
                {
                    num |= 1;
                }
                if ((hkScrap & Keys.Control) == Keys.Control)
                {
                    num |= 2;
                }
                var key = hkScrap & Keys.KeyCode;
                if (MomentoOption.RegisterHotKey(handle, (int)keyID, num, (int)key) == 0)
                {
                    return false;
                }
            }
            return true;
        }

        public void UnregistHotKey(IntPtr handle, HotKeyID keyID)
        {
            MomentoOption.UnregisterHotKey(handle, (int)keyID);
        }

        [DllImport("user32.dll")]
        private static extern int RegisterHotKey(IntPtr hWnd, int ID, int MOD_KEY, int KEY);

        [DllImport("user32.dll")]
        private static extern int UnregisterHotKey(IntPtr hWnd, int ID);

        public object Clone()
        {
            var momentoOption = new MomentoOption
            {
                Difficult = Difficult,
                CountdownMinutes = CountdownMinutes,
                CountdownRepeat = CountdownRepeat,
                CountdownOnStartup = CountdownOnStartup,
                hkScrap = hkScrap,
                blHotKey = blHotKey,
                Momento = Momento,
                Scrap = Scrap
            };
            for (var i = 0; i < Styles.Count; i++)
            {
                momentoOption.Styles.Add(Styles[i].DeepCopy());
            }
            return momentoOption;
        }

        public int CountdownMinutes = 60;
        public bool CountdownRepeat;
        public bool CountdownOnStartup;

        public bool Difficult;

        protected Keys[] hkScrap;

        protected bool blHotKey;

        [System.Xml.Serialization.XmlElement("Setuna")]
        public MomentoOption.MomentoOptionData Momento;

        public MomentoOption.ScrapOptionData Scrap;

        public List<CStyle> Styles;

        public class ScrapOptionData
        {
            public sbyte InactiveAlphaValue
            {
                get
                {
                    if (_InactiveAlphaValue > 100)
                    {
                        return 100;
                    }
                    if (_InactiveAlphaValue < 1)
                    {
                        return 1;
                    }
                    return _InactiveAlphaValue;
                }
                set
                {
                    if (value > 100)
                    {
                        _InactiveAlphaValue = 100;
                        return;
                    }
                    if (value < 1)
                    {
                        _InactiveAlphaValue = 1;
                        return;
                    }
                    _InactiveAlphaValue = value;
                }
            }

            public sbyte InactiveLineValue
            {
                get
                {
                    if (_InactiveLineValue > 10)
                    {
                        return 10;
                    }
                    return _InactiveLineValue;
                }
                set
                {
                    if (value > 10)
                    {
                        _InactiveLineValue = 10;
                        return;
                    }
                    _InactiveLineValue = value;
                }
            }

            public sbyte MouseOverAlphaValue
            {
                get
                {
                    if (_MouseOverAlphaValue > 100)
                    {
                        return 100;
                    }
                    if (_MouseOverAlphaValue < 1)
                    {
                        return 1;
                    }
                    return _MouseOverAlphaValue;
                }
                set
                {
                    if (value > 100)
                    {
                        _MouseOverAlphaValue = 100;
                        return;
                    }
                    if (value < 1)
                    {
                        _MouseOverAlphaValue = 1;
                        return;
                    }
                    _MouseOverAlphaValue = value;
                }
            }

            public sbyte MouseOverLineValue
            {
                get
                {
                    if (_MouseOverLineValue > 10)
                    {
                        return 10;
                    }
                    return _MouseOverLineValue;
                }
                set
                {
                    if (value > 10)
                    {
                        _MouseOverLineValue = 10;
                        return;
                    }
                    _MouseOverLineValue = value;
                }
            }

            public ScrapOptionData()
            {
                CreateStyleID = 0;
                WClickStyleID = 0;
                ImageDrag = true;
                InactiveAlphaChange = true;
                InactiveAlphaValue = 90;
                InactiveLineChange = false;
                InactiveLineValue = 1;
                InactiveLineColor = new RGBColor(0, 0, 0);
                MouseOverAlphaChange = true;
                MouseOverAlphaValue = 10;
                MouseOverLineChange = false;
                MouseOverLineValue = 1;
                MouseOverLineColor = new RGBColor(0, 0, 0);
                SubMenuStyles = new List<int>();
            }

            public int CreateStyleID;

            public int WClickStyleID;

            public bool ImageDrag;

            public bool InactiveAlphaChange;

            private sbyte _InactiveAlphaValue;

            public bool InactiveLineChange;

            private sbyte _InactiveLineValue;

            public RGBColor InactiveLineColor;

            public bool MouseOverAlphaChange;

            private sbyte _MouseOverAlphaValue;

            public bool MouseOverLineChange;

            private sbyte _MouseOverLineValue;

            public RGBColor MouseOverLineColor;

            public List<int> SubMenuStyles;
        }

        public class MomentoOptionData
        {
            public bool ClickCapture => ClickCapture7 | ClickCapture8 | ClickCapture9 | ClickCapture4 | ClickCapture6 | ClickCapture1 | ClickCapture2 | ClickCapture3;

            public bool[] ClickCaptureValue => new bool[]
                    {
                        false,
                        ClickCapture1,
                        ClickCapture2,
                        ClickCapture3,
                        ClickCapture4,
                        false,
                        ClickCapture6,
                        ClickCapture7,
                        ClickCapture8,
                        ClickCapture9
                    };

            public MomentoOptionData()
            {
                AppType = MomentoOption.MomentoOptionData.ApplicationType.ApplicationMode;
                ShowMainWindow = true;
                SelectLineSolid = true;
                SelectLineColorR = Color.Blue.R;
                SelectLineColorG = Color.Blue.G;
                SelectLineColorB = Color.Blue.B;
                SelectBackColorR = Color.DarkBlue.R;
                SelectBackColorG = Color.DarkBlue.G;
                SelectBackColorB = Color.DarkBlue.B;
                SelectAreaTransparent = 80;
                DustBoxEnable = true;
                DustBoxCapacity = 5;
                ClickCapture7 = false;
                ClickCapture8 = false;
                ClickCapture9 = false;
                ClickCapture4 = false;
                ClickCapture6 = false;
                ClickCapture1 = false;
                ClickCapture2 = false;
                ClickCapture3 = false;

                TopMostEnabled = false;
                CursorEnabled = false;
                FullscreenCursor = false;
                MagnifierEnabled = false;

                FullscreenCursorSolid = true;
                FullscreenCursorColorR = Color.Orange.R;
                FullscreenCursorColorG = Color.Orange.G;
                FullscreenCursorColorB = Color.Orange.B;

                BackgroundTransparentEnabled = false;
            }

            public Color SelectLineColor => Color.FromArgb(SelectLineColorR, SelectLineColorG, SelectLineColorB);

            public Color SelectBackColor => Color.FromArgb(SelectBackColorR, SelectBackColorG, SelectBackColorB);

            public MomentoOption.MomentoOptionData.ApplicationType AppType;

            public bool ShowMainWindow;

            public MomentoOption.MomentoOptionData.OpeningType DupType;

            public bool SelectLineSolid;

            public byte SelectLineColorR;

            public byte SelectLineColorG;

            public byte SelectLineColorB;

            public byte SelectBackColorR;

            public byte SelectBackColorG;

            public byte SelectBackColorB;

            public int SelectAreaTransparent;

            public bool DustBoxEnable;

            public ushort DustBoxCapacity;

            public bool ClickCapture7;

            public bool ClickCapture8;

            public bool ClickCapture9;

            public bool ClickCapture4;

            public bool ClickCapture6;

            public bool ClickCapture1;

            public bool ClickCapture2;

            public bool ClickCapture3;

            public bool TopMostEnabled;

            public bool CursorEnabled;

            public bool FullscreenCursor;

            public bool MagnifierEnabled;

            public bool BackgroundTransparentEnabled;

            public Color FullscreenCursorLineColor => Color.FromArgb(FullscreenCursorColorR, FullscreenCursorColorG, FullscreenCursorColorB);
            public bool FullscreenCursorSolid;
            public byte FullscreenCursorColorR;
            public byte FullscreenCursorColorG;
            public byte FullscreenCursorColorB;

            public enum ApplicationType
            {
                ApplicationMode = 1,
                ResidentMode = 16
            }

            public enum OpeningType
            {
                Normal,
                Capture
            }
        }
    }
}
