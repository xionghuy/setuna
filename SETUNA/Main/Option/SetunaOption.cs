using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using SETUNA.Main.KeyItems;
using SETUNA.Main.Style;
using SETUNA.Main.StyleItems;

namespace SETUNA.Main.Option
{
    public class SetunaOption : ICloneable
    {
        public static SetunaOption GetDefaultOption()
        {
            var setunaOption = new SetunaOption();
            var num = 1;
            setunaOption.Setuna.AppType = SetunaOption.SetunaOptionData.ApplicationType.ApplicationMode;
            setunaOption.Setuna.ShowMainWindow = true;
            setunaOption.Setuna.DupType = SetunaOption.SetunaOptionData.OpeningType.Normal;
            setunaOption.Setuna.DustBoxCapacity = 5;
            setunaOption.Setuna.DustBoxEnable = true;
            setunaOption.Setuna.SelectAreaTransparent = 80;
            setunaOption.Setuna.SelectBackColorR = Color.DarkBlue.R;
            setunaOption.Setuna.SelectBackColorG = Color.DarkBlue.G;
            setunaOption.Setuna.SelectBackColorB = Color.DarkBlue.B;
            setunaOption.Setuna.SelectLineColorR = Color.Blue.R;
            setunaOption.Setuna.SelectLineColorG = Color.Blue.G;
            setunaOption.Setuna.SelectLineColorB = Color.Blue.B;
            setunaOption.Setuna.SelectLineSolid = false;
            setunaOption.ScrapHotKeyDatas = new Keys[(int)HotKeyID.__Count__] { Keys.Control | Keys.D1, Keys.Control | Keys.D2 };
            setunaOption.ScrapHotKeyEnable = true;
            setunaOption.Scrap.InactiveAlphaChange = true;
            setunaOption.Scrap.InactiveAlphaValue = 10;
            setunaOption.Scrap.MouseOverAlphaChange = true;
            setunaOption.Scrap.MouseOverAlphaValue = 90;

            setunaOption.Setuna.TopMostEnabled = false;
            setunaOption.Setuna.CursorEnabled = false;
            setunaOption.Setuna.FullscreenCursor = false;
            setunaOption.Setuna.MagnifierEnabled = false;
            setunaOption.Setuna.FullscreenCursorSolid = true;
            setunaOption.Setuna.FullscreenCursorColorR = Color.Orange.R;
            setunaOption.Setuna.FullscreenCursorColorG = Color.Orange.G;
            setunaOption.Setuna.FullscreenCursorColorB = Color.Orange.B;
            setunaOption.Setuna.BackgroundTransparentEnabled = false;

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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "粘贴"
            };
            var newCi = new CPasteStyleItem();
            cstyle.AddStyle(newCi);
            cstyle.AddKeyItem((Keys)131158);
            var styleID3 = cstyle.StyleID;
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "关闭"
            };
            var newCi2 = new CCloseStyleItem();
            cstyle.AddStyle(newCi2);
            cstyle.AddKeyItem(Keys.Q);
            var styleID13 = cstyle.StyleID;
            setunaOption.Styles.Add(cstyle);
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
            setunaOption.Styles.Add(cstyle);
            setunaOption.Scrap.CreateStyleID = cstyle.StyleID;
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
            setunaOption.Styles.Add(cstyle);
            setunaOption.Scrap.WClickStyleID = cstyle.StyleID;
            cstyle = new CStyle
            {
                StyleID = num++,
                StyleName = "修剪"
            };
            var newCi3 = new CTrimStyleItem();
            cstyle.AddStyle(newCi3);
            cstyle.AddKeyItem(Keys.T);
            setunaOption.Styles.Add(cstyle);
            setunaOption.Scrap.SubMenuStyles.Add(styleID13);
            setunaOption.Scrap.SubMenuStyles.Add(new CSeparatorStyle().StyleID);
            setunaOption.Scrap.SubMenuStyles.Add(new CScrapListStyle().StyleID);
            setunaOption.Scrap.SubMenuStyles.Add(new CDustBoxStyle().StyleID);
            setunaOption.Scrap.SubMenuStyles.Add(new CDustEraseStyle().StyleID);
            setunaOption.Scrap.SubMenuStyles.Add(new COptionStyle().StyleID);
            setunaOption.Scrap.SubMenuStyles.Add(new CSeparatorStyle().StyleID);
            setunaOption.Scrap.SubMenuStyles.Add(styleID);
            setunaOption.Scrap.SubMenuStyles.Add(styleID2);
            setunaOption.Scrap.SubMenuStyles.Add(styleID3);
            setunaOption.Scrap.SubMenuStyles.Add(styleID4);
            setunaOption.Scrap.SubMenuStyles.Add(new CSeparatorStyle().StyleID);
            setunaOption.Scrap.SubMenuStyles.Add(styleID10);
            setunaOption.Scrap.SubMenuStyles.Add(styleID11);
            setunaOption.Scrap.SubMenuStyles.Add(styleID12);
            setunaOption.Scrap.SubMenuStyles.Add(styleID9);
            setunaOption.Scrap.SubMenuStyles.Add(styleID8);
            setunaOption.Scrap.SubMenuStyles.Add(new CSeparatorStyle().StyleID);
            setunaOption.Scrap.SubMenuStyles.Add(styleID5);
            setunaOption.Scrap.SubMenuStyles.Add(styleID6);
            setunaOption.Scrap.SubMenuStyles.Add(styleID7);
            return setunaOption;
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
                return Path.Combine(text, "SetunaConfig.xml");
            }
        }

        public SetunaOption()
        {
            Difficult = false;
            hkScrap = new Keys[(int)HotKeyID.__Count__] { Keys.None, Keys.None };
            blHotKey = false;
            Styles = new List<CStyle>();
            Setuna = new SetunaOption.SetunaOptionData();
            Scrap = new SetunaOption.ScrapOptionData();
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
                typeof(SetunaOption),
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
                if (SetunaOption.RegisterHotKey(handle, (int)keyID, num, (int)key) == 0)
                {
                    return false;
                }
            }
            return true;
        }

        public void UnregistHotKey(IntPtr handle, HotKeyID keyID)
        {
            SetunaOption.UnregisterHotKey(handle, (int)keyID);
        }

        [DllImport("user32.dll")]
        private static extern int RegisterHotKey(IntPtr hWnd, int ID, int MOD_KEY, int KEY);

        [DllImport("user32.dll")]
        private static extern int UnregisterHotKey(IntPtr hWnd, int ID);

        public object Clone()
        {
            var setunaOption = new SetunaOption
            {
                Difficult = Difficult,
                hkScrap = hkScrap,
                blHotKey = blHotKey,
                Setuna = Setuna,
                Scrap = Scrap
            };
            for (var i = 0; i < Styles.Count; i++)
            {
                setunaOption.Styles.Add(Styles[i].DeepCopy());
            }
            return setunaOption;
        }

        public bool Difficult;

        protected Keys[] hkScrap;

        protected bool blHotKey;

        public SetunaOption.SetunaOptionData Setuna;

        public SetunaOption.ScrapOptionData Scrap;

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

        public class SetunaOptionData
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

            public SetunaOptionData()
            {
                AppType = SetunaOption.SetunaOptionData.ApplicationType.ApplicationMode;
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

            public SetunaOption.SetunaOptionData.ApplicationType AppType;

            public bool ShowMainWindow;

            public SetunaOption.SetunaOptionData.OpeningType DupType;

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
