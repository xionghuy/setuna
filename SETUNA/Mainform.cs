using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using System.Xml.Serialization;
using com.clearunit;
using SETUNA.Main;
using SETUNA.Main.KeyItems;
using SETUNA.Main.Option;
using SETUNA.Main.Style;

namespace SETUNA
{
    public sealed partial class Mainform : BaseForm, IScrapKeyPressEventListener, IScrapStyleListener, IScrapMenuListener, ISingletonForm
    {
        public static Mainform Instance { private set; get; }

        public Mainform()
        {
            Instance = this;

            InitializeComponent();
            // 直接选用 ICO 中匹配托盘大小的图层，避免系统缩放主窗口图标。
            var trayIcon = new Icon(Icon, SystemInformation.SmallIconSize);
            setunaIcon.Icon = trayIcon;
            Disposed += (s, e) => trayIcon.Dispose();
            scrapBook = new ScrapBook(this);
            scrapBook.addKeyPressListener(this);
            optSetuna = new SetunaOption();
            dustbox = new Queue<ScrapBase>();
            scrapBook.DustBox = dustbox;
            scrapBook.DustBoxCapacity = 5;
            keyBook = optSetuna.GetKeyItemBook();
            _imgpool = new List<ScrapSource>();
            SetSubMenu();

            Text = $"SETUNA {Application.ProductVersion}";

            NetUtils.Init();
        }

        public bool IsStart
        {
            get => _isstart;
            set
            {
                _isstart = value;
                if (value && _imgpool.Count > 0)
                {
                    timPool.Start();
                }
            }
        }

        public bool IsCapture
        {
            get => _iscapture;
            set
            {
                _iscapture = value;
                if (!value && _imgpool.Count > 0)
                {
                    timPool.Start();
                }
            }
        }

        public bool IsOption
        {
            get => _isoption;
            set
            {
                _isoption = value;
                if (!value && _imgpool.Count > 0)
                {
                    timPool.Start();
                }
            }
        }

        private void SetSubMenu()
        {
            setunaIconMenu.Scrap = scrapBook.GetDummyScrap();
            setunaIconMenu.Items.Clear();
            setunaIconMenu.Items.Add(new CScrapListStyle().GetToolStrip(scrapBook));
            setunaIconMenu.Items.Add(new CDustBoxStyle().GetToolStrip(scrapBook));
            setunaIconMenu.Items.Add(new CDustEraseStyle().GetToolStrip());
            setunaIconMenu.Items.Add(new CDustScrapStyle().GetToolStrip());
            setunaIconMenu.Items.Add(new ToolStripSeparator());
            setunaIconMenu.Items.Add(new CCaptureStyle().GetToolStrip());
            setunaIconMenu.Items.Add(new CPasteStyle().GetToolStrip());
            setunaIconMenu.Items.Add(new ToolStripSeparator());
            setunaIconMenu.Items.Add(new COptionStyle().GetToolStrip());
            setunaIconMenu.Items.Add(new ToolStripSeparator());
            setunaIconMenu.Items.Add(new CShutDownStyle().GetToolStrip());
        }

        public void StartCapture()
        {
            if (IsCapture || Mainform.cap_form == null || IsOption)
            {
                return;
            }
            try
            {
                if (frmClickCapture != null)
                {
                    frmClickCapture.Stop();
                }
                IsCapture = true;
                Mainform.cap_form.OnCaptureClose = new CaptureForm.CaptureClosedDelegate(EndCapture);
                Mainform.cap_form.ShowCapture(optSetuna.Setuna);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Mainform StartCapture Exception:" + ex.Message);
                IsCapture = false;
                if (Mainform.cap_form != null)
                {
                    Mainform.cap_form.DialogResult = DialogResult.Cancel;
                }
                EndCapture(Mainform.cap_form);
            }
        }

        private void EndCapture(CaptureForm cform)
        {
            try
            {
                if (cform.DialogResult == DialogResult.OK)
                {
                    using (var clipBitmap = cform.ClipBitmap)
                    {
                        if (clipBitmap != null)
                        {
                            scrapBook.AddScrap(clipBitmap, cform.ClipStart.X, cform.ClipStart.Y, cform.ClipSize.Width, cform.ClipSize.Height);
                        }
                    }
                }
                cform.Hide();
                Cursor.Clip = Rectangle.Empty;
            }
            catch (Exception ex)
            {
                Console.WriteLine("MainForm EndCapture Exception:" + ex.Message);
            }
            finally
            {
                IsCapture = false;
                if (frmClickCapture != null)
                {
                    frmClickCapture.Restart();
                }
            }
        }

        public void Option()
        {
            if (IsCapture)
            {
                return;
            }
            IsOption = true;
            var opt = (SetunaOption)optSetuna.Clone();
            var list = new List<ScrapBase>();
            try
            {
                foreach (var scrapBase in scrapBook)
                {
                    if (scrapBase.Visible && scrapBase.TopMost)
                    {
                        list.Add(scrapBase);
                    }
                }
                foreach (var scrapBase2 in list)
                {
                    scrapBase2.TopMost = false;
                }
                base.TopMost = false;
                if (frmClickCapture != null)
                {
                    frmClickCapture.Stop();
                }
                var optionForm = new OptionForm(opt)
                {
                    StartPosition = FormStartPosition.CenterScreen
                };
                optionForm.ShowDialog();
                if (optionForm.DialogResult == DialogResult.OK)
                {
                    optSetuna = optionForm.Option;
                    OptionApply();
                }
                if (!optSetuna.RegistHotKey(base.Handle, HotKeyID.Capture))
                {
                    optSetuna.ScrapHotKeyEnable = false;
                    new HotkeyMsg
                    {
                        HotKey = optSetuna.ScrapHotKeys[(int)HotKeyID.Capture]
                    }.ShowDialog();
                }
                if (!optSetuna.RegistHotKey(base.Handle, HotKeyID.Function1))
                {
                    optSetuna.ScrapHotKeyEnable = false;
                    new HotkeyMsg
                    {
                        HotKey = optSetuna.ScrapHotKeys[(int)HotKeyID.Function1]
                    }.ShowDialog();
                }
                if (optionForm.DialogResult == DialogResult.OK)
                {
                    SaveOption();
                }
            }
            finally
            {
                base.TopMost = true;
                foreach (var scrapBase3 in list)
                {
                    scrapBase3.TopMost = true;
                }
                IsOption = false;
            }
        }

        private void OptionApply()
        {
            try
            {
                keyBook = optSetuna.GetKeyItemBook();
                if (optSetuna.Setuna.DustBoxEnable)
                {
                    scrapBook.DustBoxCapacity = (short)optSetuna.Setuna.DustBoxCapacity;
                }
                else
                {
                    scrapBook.DustBoxCapacity = 0;
                }
                if (!optSetuna.RegistHotKey(base.Handle, HotKeyID.Capture))
                {
                    optSetuna.ScrapHotKeyEnable = false;
                    new HotkeyMsg
                    {
                        HotKey = optSetuna.ScrapHotKeys[(int)HotKeyID.Capture]
                    }.ShowDialog();
                }
                if (!optSetuna.RegistHotKey(base.Handle, HotKeyID.Function1))
                {
                    optSetuna.ScrapHotKeyEnable = false;
                    new HotkeyMsg
                    {
                        HotKey = optSetuna.ScrapHotKeys[(int)HotKeyID.Function1]
                    }.ShowDialog();
                }
                if (optSetuna.Setuna.AppType == SetunaOption.SetunaOptionData.ApplicationType.ApplicationMode)
                {
                    base.ShowInTaskbar = true;
                    setunaIcon.Visible = false;
                    base.MinimizeBox = true;
                    base.Visible = true;
                }
                else
                {
                    setunaIcon.Visible = true;
                    base.ShowInTaskbar = false;
                    base.MinimizeBox = false;
                    base.WindowState = FormWindowState.Normal;
                    base.Visible = optSetuna.Setuna.ShowMainWindow;
                }
                subMenu.Items.Clear();
                foreach (var num in optSetuna.Scrap.SubMenuStyles)
                {
                    if (num >= 0)
                    {
                        using (var enumerator2 = optSetuna.Styles.GetEnumerator())
                        {
                            while (enumerator2.MoveNext())
                            {
                                var cstyle = enumerator2.Current;
                                if (cstyle.StyleID == num)
                                {
                                    subMenu.Items.Add(cstyle.GetToolStrip(scrapBook));
                                }
                            }
                            continue;
                        }
                    }
                    var preStyle = CPreStyles.GetPreStyle(num);
                    if (preStyle != null)
                    {
                        subMenu.Items.Add(preStyle.GetToolStrip(scrapBook));
                    }
                }
                if (optSetuna.Setuna.ClickCapture)
                {
                    if (frmClickCapture == null)
                    {
                        frmClickCapture = new ClickCapture(optSetuna.Setuna.ClickCaptureValue);
                        frmClickCapture.ClickCaptureEvent += frmClickCapture_ClickCaptureEvent;
                        frmClickCapture.Show();
                    }
                    else
                    {
                        frmClickCapture.ClickFlags = optSetuna.Setuna.ClickCaptureValue;
                        frmClickCapture.Restart();
                    }
                }
                else if (frmClickCapture != null)
                {
                    frmClickCapture.Close();
                    frmClickCapture.Dispose();
                    frmClickCapture = null;
                }

                windowTimer.Enabled = optSetuna.Setuna.TopMostEnabled;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Mainform OptionApply Exception:" + ex.Message);
            }
        }

        private void frmClickCapture_ClickCaptureEvent(object sender, EventArgs e)
        {
            StartCapture();
        }

        public void ScrapKeyPress(object sender, ScrapKeyPressEventArgs e)
        {
            var keyItem = keyBook.FindKeyItem(e.key);
            if (keyItem != null)
            {
                var scrapBase = (ScrapBase)sender;
                keyItem.ParentStyle.Apply(ref scrapBase);
            }
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == 0x0312)
            {
                var id = (HotKeyID)m.WParam;
                switch (id)
                {
                    case HotKeyID.Capture:
                        StartCapture();
                        break;
                    case HotKeyID.Function1:
                        SetAllScrapsActive(!allScrapActive);
                        break;
                }
            }
        }

        private void SaveOption()
        {
            var configFile = SetunaOption.ConfigFile;
            var allType = SetunaOption.GetAllType();
            try
            {
                var xmlSerializer = new XmlSerializer(optSetuna.GetType(), allType);
                var fileStream = new FileStream(configFile, FileMode.Create);
                xmlSerializer.Serialize(fileStream, optSetuna);
                fileStream.Close();
            }
            catch
            {
                MessageBox.Show("无法保存配置文件。", "SETUNA2", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
        }

        private void LoadOption()
        {
            var configFile = SetunaOption.ConfigFile;
            try
            {
                if (!File.Exists(configFile))
                {
                    optSetuna = SetunaOption.GetDefaultOption();
                }
                else
                {
                    var allType = SetunaOption.GetAllType();
                    var xmlSerializer = new XmlSerializer(typeof(SetunaOption), allType);
                    var fileStream = new FileStream(configFile, FileMode.Open);
                    optSetuna = (SetunaOption)xmlSerializer.Deserialize(fileStream);
                    fileStream.Close();
                }
            }
            catch
            {
                optSetuna = SetunaOption.GetDefaultOption();
                MessageBox.Show("无法读取配置文件。\n使用默认设置。", "SETUNA2", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            finally
            {
                OptionApply();
            }
        }

        public void RestoreScrap(object sender, EventArgs e)
        {
            var toolStripMenuItem = (ToolStripMenuItem)sender;
            var list = new List<ScrapBase>();
            while (dustbox.Count > 0)
            {
                var scrapBase = dustbox.Dequeue();
                if (!scrapBase.Equals(toolStripMenuItem.Tag))
                {
                    list.Add(scrapBase);
                }
                else
                {
                    scrapBook.AddScrapThenDo(scrapBase);
                }
            }
            foreach (var item in list)
            {
                dustbox.Enqueue(item);
            }
        }

        public void OnActiveScrapInList(object sender, EventArgs e)
        {
            var toolStripMenuItem = (ToolStripMenuItem)sender;
            if (toolStripMenuItem.Tag != null)
            {
                var scrapBase = (ScrapBase)toolStripMenuItem.Tag;
                if (scrapBase.Visible)
                {
                    scrapBase.Activate();
                }
                else if (scrapBase.StyleForm is Main.StyleItems.CompactScrap compactScrap)
                {
                    compactScrap.Close();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            StartCapture();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Option();
        }

        public void ScrapCreated(object sender, ScrapEventArgs e)
        {
            var cstyle = optSetuna.FindStyle(optSetuna.Scrap.CreateStyleID);
            if (cstyle != null)
            {
                cstyle.Apply(ref e.scrap);
            }
        }

        public void ScrapInactived(object sender, ScrapEventArgs e)
        {
            if (optSetuna.Scrap.InactiveAlphaChange)
            {
                e.scrap.InactiveOpacity = 1.0 - optSetuna.Scrap.InactiveAlphaValue / 100.0;
            }
            else
            {
                e.scrap.InactiveOpacity = e.scrap.ActiveOpacity;
            }
        }

        public void ScrapInactiveMouseOver(object sender, ScrapEventArgs e)
        {
            if (optSetuna.Scrap.MouseOverAlphaChange)
            {
                e.scrap.RollOverOpacity = 1.0 - optSetuna.Scrap.MouseOverAlphaValue / 100.0;
            }
            else
            {
                e.scrap.RollOverOpacity = e.scrap.ActiveOpacity;
            }
        }

        public void ScrapInactiveMouseOut(object sender, ScrapEventArgs e)
        {
            ScrapInactived(sender, e);
        }

        private void Mainform_FormClosing(object sender, FormClosingEventArgs e)
        {
            foreach (HotKeyID item in Enum.GetValues(typeof(HotKeyID)))
            {
                optSetuna.UnregistHotKey(Handle, item);
            }
        }

        private void Mainform_Load(object sender, EventArgs e)
        {
            base.Visible = false;
            LoadOption();
            OptionApply();
            SaveOption();
            timPool.Start();
            Mainform.cap_form = new CaptureForm(optSetuna.Setuna);
            IsStart = true;

            SETUNA.Main.Layer.LayerManager.Instance.Init();
            SETUNA.Main.Cache.CacheManager.Instance.Init();
            delayInitTimer.Start();
        }

        private void setunaIcon_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                base.Activate();
                SETUNA.Main.Layer.LayerManager.Instance.RefreshLayer();
            }
        }

        private void setunaIcon_MouseDoubleClick(object sender, EventArgs e)
        {
            Option();
        }

        public void ScrapMenuOpening(object sender, ScrapEventArgs e)
        {
            subMenu.Scrap = e.scrap;
            subMenu.Show(e.scrap, e.scrap.PointToClient(Cursor.Position));

            subMenu.MouseWheel -= SubMenu_MouseWheel;
            subMenu.MouseWheel += SubMenu_MouseWheel;
        }

        private void SubMenu_MouseWheel(object sender, MouseEventArgs e)
        {
            if (MouseWheelCallbackEvent != null)
            {
                MouseWheelCallbackEvent(sender, e);
            }
        }

        private void timPool_Tick(object sender, EventArgs e)
        {
            if (_imgpool.Count == 0 || IsCapture || IsOption || !IsStart)
            {
                timPool.Stop();
                return;
            }

            for (var i = 0; i < _imgpool.Count; i++)
            {
                var scrap = _imgpool[i];
                if (scrap.IsDone)
                {
                    _imgpool.RemoveAt(i);

                    using (var scrapSource = scrap)
                    {
                        CreateScrapFromsource(scrapSource);
                    }

                    break;
                }
            }
        }

        public void AddImageList(ScrapSource src)
        {
            _imgpool.Add(src);
            timPool.Start();
        }

        public void CreateScrapFromImage(Image image, Point location)
        {
            if (image == null)
            {
                return;
            }
            using (var bitmap = (Bitmap)image.Clone())
            {
                if (location == Point.Empty)
                {
                    location = Cursor.Position;
                }
                var x = location.X;
                var y = location.Y;
                scrapBook.AddScrap((Bitmap)bitmap.Clone(), x, y, bitmap.Width, bitmap.Height);
            }
        }

        private void CreateScrapFromsource(ScrapSource src)
        {
            CreateScrapFromImage(src.GetImage(), src.GetPosition());
        }

        void ISingletonForm.DetectExternalStartup(string version, string[] args)
        {
            base.Invoke(new Mainform.ExternalStartupDelegate(ExternalStartup), new object[]
            {
                version,
                args
            });
        }

        private void ExternalStartup(string version, string[] args)
        {
            if (Application.ProductVersion != version)
            {
                MessageBox.Show("SETUNA已经运行在不同的版本。", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                return;
            }
            if (args.Length > 0)
            {
                CommandRun(args);
                return;
            }
            if (optSetuna.Setuna.DupType == SetunaOption.SetunaOptionData.OpeningType.Capture)
            {
                StartCapture();
            }
        }

        public void CommandRun(string[] args)
        {
            var num = 0;
            var rect = new Rectangle(0, 0, 0, 0);
            var fname = "";
            foreach (var text in args)
            {
                try
                {
                    var text2 = text;
                    var text3 = "";
                    if (text.Length > 3)
                    {
                        text3 = text2.Substring(0, 3);
                        if (text3.Substring(0, 1) == "/" && text3.Substring(2, 1) == ":")
                        {
                            text2 = text.Substring(text3.Length, text2.Length - text3.Length);
                        }
                        else
                        {
                            text3 = "";
                        }
                    }
                    if (text3.Length > 0)
                    {
                        if (text3 == "/R:")
                        {
                            var array = text2.Split(new char[]
                            {
                                ','
                            });
                            if (array.Length == 4)
                            {
                                rect = default(Rectangle);
                                rect.X = int.Parse(array[0]);
                                rect.Y = int.Parse(array[1]);
                                rect.Width = int.Parse(array[2]);
                                rect.Height = int.Parse(array[3]);
                                continue;
                            }
                        }
                        if (text3 == "/P:")
                        {
                            fname = text2;
                        }
                        if (text3 == "/C:")
                        {
                            if (text2.ToUpper() == "OPTION")
                            {
                                num = 1;
                                continue;
                            }
                            if (text2.ToUpper() == "CAPTURE")
                            {
                                num = 2;
                                continue;
                            }
                            if (text2.ToUpper() == "SUBMENU")
                            {
                                num = 3;
                                continue;
                            }
                        }
                    }
                    AddImageList(new ScrapSourcePath(text2));
                }
                catch
                {
                    Console.WriteLine("[Error]" + text);
                }
            }
            if (rect.Width >= 10 && rect.Height >= 10)
            {
                CommandCutRect(rect, fname);
                return;
            }
            if (num != 0 && IsStart)
            {
                switch (num)
                {
                    case 1:
                        if (!IsOption)
                        {
                            Option();
                            return;
                        }
                        break;
                    case 2:
                        if (!IsCapture)
                        {
                            StartCapture();
                        }
                        break;
                    default:
                        return;
                }
            }
        }

        private void CommandCutRect(Rectangle rect, string fname)
        {
            using (var bitmap = new Bitmap(rect.Width, rect.Height, PixelFormat.Format24bppRgb))
            {
                var point = new Point(rect.X, rect.Y);
                CaptureForm.CopyFromScreen(bitmap, point);
                if (fname == "")
                {
                    AddImageList(new ScrapSourceImage(bitmap, point));
                }
            }
        }

        private void window_Tick(object sender, EventArgs e)
        {
            SETUNA.Main.WindowManager.Instance.Update();
        }

        private void SetAllScrapsActive(bool active)
        {
            if (allScrapActive == active)
            {
                return;
            }

            allScrapActive = active;

            if (active)
            {
                forms.ForEach(x => x.Visible = active);
                forms.Clear();

                Main.Layer.LayerManager.Instance.ResumeRefresh();
            }
            else
            {
                foreach (var item in scrapBook)
                {
                    if (item.Visible)
                    {
                        forms.Add(item);
                    }
                    else if ((item.StyleForm?.Visible ?? false) == true)
                    {
                        forms.Add(item.StyleForm);
                    }
                }

                forms.ForEach(x => x.Visible = active);

                Main.Layer.LayerManager.Instance.SuspendRefresh();
            }
        }

        private void delayInitTimer_Tick(object sender, EventArgs e)
        {
            if (SETUNA.Main.Cache.CacheManager.Instance.IsInit)
            {
                delayInitTimer.Enabled = false;
                SETUNA.Main.Layer.LayerManager.Instance.RefreshLayer();
                SETUNA.Main.Layer.LayerManager.Instance.DelayInit();
            }
        }

        public ScrapBook scrapBook;

        public SetunaOption optSetuna;

        public KeyItemBook keyBook;

        public Queue<ScrapBase> dustbox;

        private ClickCapture frmClickCapture;

        private static CaptureForm cap_form;

        private List<ScrapSource> _imgpool;

        private bool _iscapture;

        private bool _isoption;

        private bool _isstart;

        private delegate void ExternalStartupDelegate(string version, string[] args);

        public delegate void MouseWheelCallback(object sender, MouseEventArgs e);
        public event MouseWheelCallback MouseWheelCallbackEvent;

        private List<Form> forms = new List<Form>();
        private bool allScrapActive = true;
    }
}
