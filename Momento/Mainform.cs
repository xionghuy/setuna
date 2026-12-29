using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using System.Xml.Serialization;
using com.clearunit;
using Momento.Main;
using Momento.Main.KeyItems;
using Momento.Main.Option;
using Momento.Main.Style;

namespace Momento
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
            momentoIcon.Icon = trayIcon;
            Disposed += (s, e) => trayIcon.Dispose();
            scrapBook = new ScrapBook(this);
            scrapBook.addKeyPressListener(this);
            optMomento = new MomentoOption();
            dustbox = new Queue<ScrapBase>();
            scrapBook.DustBox = dustbox;
            scrapBook.DustBoxCapacity = 5;
            keyBook = optMomento.GetKeyItemBook();
            _imgpool = new List<ScrapSource>();
            countdownTimer = new Timer(components) { Interval = 1000 };
            countdownTimer.Tick += CountdownTick;
            Disposed += (s, e) => countdownReminder?.Dispose();
            SetSubMenu();

            Text = $"Momento {Application.ProductVersion}";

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
            momentoIconMenu.Scrap = scrapBook.GetDummyScrap();
            momentoIconMenu.Items.Clear();
            var menu = new ToolStripMenuItem("倒计时");
            var startDefault = menu.DropDownItems.Add("默认", null, (s, e) => StartCountdown(optMomento.CountdownMinutes));
            menu.DropDownItems.Add(new ToolStripSeparator());
            foreach (var minutes in new[] { 10, 30, 60, 120 })
            {
                menu.DropDownItems.Add($"{minutes} 分钟", null, (s, e) =>
                {
                    StartCountdown(minutes);
                    if (optMomento.CountdownMinutes != minutes)
                    {
                        optMomento.CountdownMinutes = minutes;
                        SaveOption();
                    }
                });
            }
            menu.DropDownItems.Add(new ToolStripSeparator());
            var stop = menu.DropDownItems.Add("停止倒计时", null, (s, e) => StopCountdown());
            momentoIconMenu.Opening += (s, e) =>
            {
                startDefault.Text = $"默认（{optMomento.CountdownMinutes} 分钟）";
                stop.Enabled = countdownTimer.Enabled || countdownReminder != null;
                var seconds = Math.Max(0, countdownDuration * 60 - (int)countdownElapsed.Elapsed.TotalSeconds);
                menu.Text = countdownTimer.Enabled ? $"倒计时（剩余 {seconds / 60:D2}:{seconds % 60:D2}）"
                    : countdownReminder != null ? "倒计时（时间到）" : "倒计时";
            };
            momentoIconMenu.Items.Add(menu);
            momentoIconMenu.Items.Add(new ToolStripSeparator());
            momentoIconMenu.Items.Add(new CScrapListStyle().GetToolStrip(scrapBook));
            momentoIconMenu.Items.Add(new CDustBoxStyle().GetToolStrip(scrapBook));
            momentoIconMenu.Items.Add(new CDustEraseStyle().GetToolStrip());
            momentoIconMenu.Items.Add(new CDustScrapStyle().GetToolStrip());
            momentoIconMenu.Items.Add(new ToolStripSeparator());
            momentoIconMenu.Items.Add(new CCaptureStyle().GetToolStrip());
            momentoIconMenu.Items.Add(new CPasteStyle().GetToolStrip());
            momentoIconMenu.Items.Add(new ToolStripSeparator());
            momentoIconMenu.Items.Add(new COptionStyle().GetToolStrip());
            momentoIconMenu.Items.Add(new ToolStripSeparator());
            momentoIconMenu.Items.Add(new CShutDownStyle().GetToolStrip());
            MenuAppearance.StyleTray(momentoIconMenu);
        }

        private readonly Timer countdownTimer;
        private readonly System.Diagnostics.Stopwatch countdownElapsed = new System.Diagnostics.Stopwatch();
        private int countdownDuration;
        private Form countdownReminder;

        private void StartCountdown(int minutes)
        {
            StopCountdown();
            countdownDuration = Math.Max(1, Math.Min(1440, minutes));
            countdownElapsed.Restart();
            countdownTimer.Start();
        }

        private void StopCountdown()
        {
            countdownTimer.Stop();
            countdownElapsed.Reset();
            // 先解除关联，避免替换计时时旧提醒的关闭事件再次启动循环。
            var reminder = countdownReminder;
            countdownReminder = null;
            reminder?.Close();
        }

        private void CountdownTick(object sender, EventArgs e)
        {
            if (countdownElapsed.Elapsed < TimeSpan.FromMinutes(countdownDuration))
            {
                return;
            }
            countdownTimer.Stop();
            countdownElapsed.Reset();
            var reminder = new Form
            {
                Text = "Momento · 倒计时提醒",
                StartPosition = FormStartPosition.Manual,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                TopMost = true,
                ShowIcon = false,
                BackColor = Color.White
            };
            countdownReminder = reminder;
            int unit = reminder.Font.Height;
            reminder.ClientSize = new Size(23 * unit, 8 * unit);
            reminder.Controls.Add(new Label
            {
                Text = $"{countdownDuration} 分钟倒计时已结束。",
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 0, 23 * unit, 5 * unit)
            });
            var close = new Button { Text = "关闭", Bounds = new Rectangle(15 * unit, 5 * unit, 7 * unit, 2 * unit) };
            close.Click += (s, args) => reminder.Close();
            reminder.Controls.Add(close);
            reminder.AcceptButton = close;
            reminder.CancelButton = close;
            var area = Screen.PrimaryScreen.WorkingArea;
            reminder.Location = new Point(area.Right - reminder.Width - unit, area.Bottom - reminder.Height - unit);
            reminder.FormClosed += (s, args) =>
            {
                if (countdownReminder != reminder)
                {
                    return;
                }
                countdownReminder = null;
                if (args.CloseReason == CloseReason.UserClosing && optMomento.CountdownRepeat)
                {
                    StartCountdown(countdownDuration);
                }
            };
            reminder.Show();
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
                Mainform.cap_form.ShowCapture(optMomento.Momento);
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
            var opt = (MomentoOption)optMomento.Clone();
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
                    optMomento = optionForm.Option;
                    if (optionForm.StartCountdown)
                    {
                        StartCountdown(optMomento.CountdownMinutes);
                    }
                    OptionApply();
                }
                if (!optMomento.RegistHotKey(base.Handle, HotKeyID.Capture))
                {
                    optMomento.ScrapHotKeyEnable = false;
                    new HotkeyMsg
                    {
                        HotKey = optMomento.ScrapHotKeys[(int)HotKeyID.Capture]
                    }.ShowDialog();
                }
                if (!optMomento.RegistHotKey(base.Handle, HotKeyID.Function1))
                {
                    optMomento.ScrapHotKeyEnable = false;
                    new HotkeyMsg
                    {
                        HotKey = optMomento.ScrapHotKeys[(int)HotKeyID.Function1]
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
                keyBook = optMomento.GetKeyItemBook();
                if (optMomento.Momento.DustBoxEnable)
                {
                    scrapBook.DustBoxCapacity = (short)optMomento.Momento.DustBoxCapacity;
                }
                else
                {
                    scrapBook.DustBoxCapacity = 0;
                }
                if (!optMomento.RegistHotKey(base.Handle, HotKeyID.Capture))
                {
                    optMomento.ScrapHotKeyEnable = false;
                    new HotkeyMsg
                    {
                        HotKey = optMomento.ScrapHotKeys[(int)HotKeyID.Capture]
                    }.ShowDialog();
                }
                if (!optMomento.RegistHotKey(base.Handle, HotKeyID.Function1))
                {
                    optMomento.ScrapHotKeyEnable = false;
                    new HotkeyMsg
                    {
                        HotKey = optMomento.ScrapHotKeys[(int)HotKeyID.Function1]
                    }.ShowDialog();
                }
                if (optMomento.Momento.AppType == MomentoOption.MomentoOptionData.ApplicationType.ApplicationMode)
                {
                    base.ShowInTaskbar = true;
                    momentoIcon.Visible = false;
                    base.MinimizeBox = true;
                    base.Visible = true;
                }
                else
                {
                    momentoIcon.Visible = true;
                    base.ShowInTaskbar = false;
                    base.MinimizeBox = false;
                    base.WindowState = FormWindowState.Normal;
                    base.Visible = optMomento.Momento.ShowMainWindow;
                }
                subMenu.Items.Clear();
                foreach (var num in optMomento.Scrap.SubMenuStyles)
                {
                    if (num >= 0)
                    {
                        using (var enumerator2 = optMomento.Styles.GetEnumerator())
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
                if (optMomento.Momento.ClickCapture)
                {
                    if (frmClickCapture == null)
                    {
                        frmClickCapture = new ClickCapture(optMomento.Momento.ClickCaptureValue);
                        frmClickCapture.ClickCaptureEvent += frmClickCapture_ClickCaptureEvent;
                        frmClickCapture.Show();
                    }
                    else
                    {
                        frmClickCapture.ClickFlags = optMomento.Momento.ClickCaptureValue;
                        frmClickCapture.Restart();
                    }
                }
                else if (frmClickCapture != null)
                {
                    frmClickCapture.Close();
                    frmClickCapture.Dispose();
                    frmClickCapture = null;
                }

                windowTimer.Enabled = optMomento.Momento.TopMostEnabled;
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
            var configFile = MomentoOption.ConfigFile;
            var allType = MomentoOption.GetAllType();
            try
            {
                var xmlSerializer = new XmlSerializer(optMomento.GetType(), allType);
                var fileStream = new FileStream(configFile, FileMode.Create);
                xmlSerializer.Serialize(fileStream, optMomento);
                fileStream.Close();
            }
            catch
            {
                MessageBox.Show("无法保存配置文件。", "Momento", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
        }

        private void LoadOption()
        {
            var configFile = MomentoOption.ConfigFile;
            try
            {
                if (!File.Exists(configFile))
                {
                    configFile = Path.Combine(Application.StartupPath, "SetunaConfig.xml");
                }
                if (!File.Exists(configFile))
                {
                    optMomento = MomentoOption.GetDefaultOption();
                }
                else
                {
                    var allType = MomentoOption.GetAllType();
                    var xmlSerializer = new XmlSerializer(typeof(MomentoOption), allType);
                    var fileStream = new FileStream(configFile, FileMode.Open);
                    optMomento = (MomentoOption)xmlSerializer.Deserialize(fileStream);
                    fileStream.Close();
                }
            }
            catch
            {
                optMomento = MomentoOption.GetDefaultOption();
                MessageBox.Show("无法读取配置文件。\n使用默认设置。", "Momento", MessageBoxButtons.OK, MessageBoxIcon.Hand);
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
            var cstyle = optMomento.FindStyle(optMomento.Scrap.CreateStyleID);
            if (cstyle != null)
            {
                cstyle.Apply(ref e.scrap);
            }
        }

        public void ScrapInactived(object sender, ScrapEventArgs e)
        {
            if (optMomento.Scrap.InactiveAlphaChange)
            {
                e.scrap.InactiveOpacity = 1.0 - optMomento.Scrap.InactiveAlphaValue / 100.0;
            }
            else
            {
                e.scrap.InactiveOpacity = e.scrap.ActiveOpacity;
            }
        }

        public void ScrapInactiveMouseOver(object sender, ScrapEventArgs e)
        {
            if (optMomento.Scrap.MouseOverAlphaChange)
            {
                e.scrap.RollOverOpacity = 1.0 - optMomento.Scrap.MouseOverAlphaValue / 100.0;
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
                optMomento.UnregistHotKey(Handle, item);
            }
        }

        private void Mainform_Load(object sender, EventArgs e)
        {
            base.Visible = false;
            LoadOption();
            if (optMomento.CountdownOnStartup)
            {
                StartCountdown(optMomento.CountdownMinutes);
            }
            OptionApply();
            SaveOption();
            timPool.Start();
            Mainform.cap_form = new CaptureForm(optMomento.Momento);
            IsStart = true;

            Momento.Main.Layer.LayerManager.Instance.Init();
            Momento.Main.Cache.CacheManager.Instance.Init();
            delayInitTimer.Start();
        }

        private void momentoIcon_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                base.Activate();
                Momento.Main.Layer.LayerManager.Instance.RefreshLayer();
            }
        }

        private void momentoIcon_MouseDoubleClick(object sender, EventArgs e)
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
                MessageBox.Show("Momento 已经运行在不同的版本。", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                return;
            }
            if (args.Length > 0)
            {
                CommandRun(args);
                return;
            }
            if (optMomento.Momento.DupType == MomentoOption.MomentoOptionData.OpeningType.Capture)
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
            Momento.Main.WindowManager.Instance.Update();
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
            if (Momento.Main.Cache.CacheManager.Instance.IsInit)
            {
                delayInitTimer.Enabled = false;
                Momento.Main.Layer.LayerManager.Instance.RefreshLayer();
                Momento.Main.Layer.LayerManager.Instance.DelayInit();
            }
        }

        public ScrapBook scrapBook;

        public MomentoOption optMomento;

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
