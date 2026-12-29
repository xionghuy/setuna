using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;
using Momento.Main.Style;
using Momento.Main.StyleItems;

namespace Momento.Main
{
    public sealed partial class ScrapBase : BaseForm
    {
        private ScrapTools tools;
        private ScrapBrush brush;

        private Rectangle ImageBounds => new Rectangle(Padding.Left, Padding.Top,
            Math.Max(1, ClientSize.Width - Padding.Horizontal), Math.Max(1, ClientSize.Height - Padding.Vertical));

        internal void BeginDrawing(DrawingTool tool)
        {
            brush = new ScrapBrush(imgView.Size, tool);
            Cursor = Cursors.Cross;
            tools.ShowDrawing(true);
            Activate();
        }

        internal void UndoStroke()
        {
            brush?.Undo();
            Invalidate();
            Activate();
        }

        internal bool CanMosaicAll => brush?.IsMosaic == true;

        internal void MosaicAll()
        {
            brush?.SelectAll();
            Invalidate();
            Activate();
        }

        internal void EndDrawing(bool apply)
        {
            var drawing = brush;
            if (drawing == null)
            {
                return;
            }
            drawing.End();
            brush = null;
            Cursor = Cursors.Default;
            tools.ShowDrawing(false);
            using (drawing)
            {
                if (apply && drawing.HasStrokes)
                {
                    using (var result = drawing.Render(imgView))
                    {
                        Image = result;
                    }
                }
            }
            Invalidate();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (brush != null)
            {
                switch (keyData)
                {
                    case Keys.Control | Keys.A when CanMosaicAll:
                        MosaicAll();
                        return true;
                    case Keys.Control | Keys.Z:
                        UndoStroke();
                        return true;
                    case Keys.Enter:
                    case Keys.Escape:
                        EndDrawing(keyData == Keys.Enter);
                        return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        public event ScrapBase.ScrapEventHandler ScrapCloseEvent;

        public event ScrapBase.ScrapEventHandler ScrapCreateEvent;

        public event ScrapBase.ScrapEventHandler ScrapInactiveEvent;

        public event ScrapBase.ScrapEventHandler ScrapInactiveEnterEvent;

        public event ScrapBase.ScrapEventHandler ScrapInactiveOutEvent;

        public event ScrapBase.ScrapEventHandler ScrapSubMenuOpening;

        public event ScrapBase.ScrapEventHandler ScrapLocationChangedEvent;

        public event ScrapBase.ScrapEventHandler ScrapImageChangedEvent;

        public event ScrapBase.ScrapEventHandler ScrapStyleAppliedEvent;

        public event ScrapBase.ScrapEventHandler ScrapStyleRemovedEvent;

        public double ActiveOpacity
        {
            get => _activeOpacity;
            set
            {
                _activeOpacity = value;
                if (ActiveForm == this)
                {
                    Opacity = _activeOpacity;
                }
            }
        }

        public double InactiveOpacity
        {
            get => _inactiveOpacity;
            set
            {
                _inactiveOpacity = value;
                if (ActiveForm != this && !_isMouseEnter)
                {
                    Opacity = _inactiveOpacity;
                }
            }
        }

        public double RollOverOpacity
        {
            get => _rolloverOpacity;
            set
            {
                _rolloverOpacity = value;
                if (ActiveForm != this && _isMouseEnter)
                {
                    Opacity = _rolloverOpacity;
                }
            }
        }

        public int ActiveMargin
        {
            get => _activeMargin;
            set
            {
                _activeMargin = value;
                Padding = new Padding(_activeMargin);
            }
        }

        public ScrapBase()
        {
            InitializeComponent();
            base.KeyPreview = true;
            closePrepare = false;
            _dragmode = false;
            _scale = 100;
            _opacity = base.Opacity;
            _blTargetSet = false;
            _ptTarget = default(Point);
            _solidframe = true;
            _inactiveOpacity = Opacity;
            _activeOpacity = Opacity;
            _rolloverOpacity = Opacity;
            DateTime = System.DateTime.Now;
            Name = DateTime.ToCustomString();
            _interpolationmode = InterpolationMode.HighQualityBicubic;
        }

        ~ScrapBase()
        {
            ImageAllDispose();
        }

        private void ImageAllDispose()
        {
            brush?.Dispose();
            ImageDispose(ref imgView);
        }

        public new double Opacity
        {
            get => _opacity;
            set
            {
                _opacity = value;
                if (_opacity != base.Opacity)
                {
                    timOpacity.Enabled = true;
                }
            }
        }

        public bool SolidFrame
        {
            get => _solidframe;
            set => _solidframe = value;
        }

        private void timOpacity_Tick(object sender, EventArgs e)
        {
            try
            {
                if (base.Opacity != _opacity)
                {
                    if (_err_opac)
                    {
                        try
                        {
                            _opacity = 1.0;
                            base.Opacity = 1.0;
                            goto IL_166;
                        }
                        catch
                        {
                            Console.WriteLine("ScrapBase timOpacity_Tick Exception2:---");
                            goto IL_166;
                        }
                    }
                    var num = base.Opacity - _opacity;
                    if (Math.Abs(num) < 0.10000000149011612)
                    {
                        try
                        {
                            if (base.Opacity != _opacity)
                            {
                                base.Opacity = _opacity;
                            }
                            goto IL_166;
                        }
                        catch (Win32Exception ex)
                        {
                            timOpacity.Stop();
                            _err_opac = true;
                            Opacity = 1.0;
                            Console.WriteLine("ScrapBase timOpacity_Tick Exception: " + ex.Message + ", Opaque True");
                            goto IL_166;
                        }
                        catch (Exception ex2)
                        {
                            Console.WriteLine(string.Concat(new string[]
                            {
                                "ScrapBase timOpacity_Tick Exception: ",
                                ex2.Message,
                                ", ",
                                base.Opacity.ToString(),
                                ", ",
                                _opacity.ToString()
                            }));
                            goto IL_166;
                        }
                    }
                    if (num < 0.0)
                    {
                        base.Opacity += 0.10000000149011612;
                    }
                    else
                    {
                        base.Opacity -= 0.10000000149011612;
                    }
                }
            IL_166:
                if (_blTargetSet)
                {
                    var num2 = base.Top - _ptTarget.Y;
                    int num3;
                    if (num2 > 0)
                    {
                        num3 = -(Math.Abs(num2) / 3);
                    }
                    else
                    {
                        num3 = Math.Abs(num2) / 3;
                    }
                    if (num3 == 0)
                    {
                        base.Top = _ptTarget.Y;
                    }
                    else
                    {
                        base.Top += num3;
                    }
                    var num4 = base.Left - _ptTarget.X;
                    int num5;
                    if (num4 > 0)
                    {
                        num5 = -(Math.Abs(num4) / 2);
                    }
                    else
                    {
                        num5 = Math.Abs(num4) / 2;
                    }
                    if (num5 == 0)
                    {
                        base.Left = _ptTarget.X;
                    }
                    else
                    {
                        base.Left += num5;
                    }
                    if (base.Top == _ptTarget.Y && base.Left == _ptTarget.X)
                    {
                        _blTargetSet = false;
                    }
                    else
                    {
                        Refresh();
                    }
                }
                if (base.Opacity == _opacity && !_blTargetSet)
                {
                    timOpacity.Enabled = false;
                }
            }
            catch (Exception ex3)
            {
                Console.WriteLine("ScrapBase timOpacity_Tick Exception:" + ex3.Message);
            }
        }

        public Point TargetLocation
        {
            get
            {
                if (_blTargetSet)
                {
                    return _ptTarget;
                }
                return base.Location;
            }
            set
            {
                _ptTarget = value;
                if (_ptTarget != base.Location)
                {
                    _blTargetSet = true;
                    timOpacity.Enabled = true;
                }
            }
        }

        private void ImageDispose(ref Image img)
        {
            if (img != null)
            {
                img.Dispose();
                img = null;
            }
        }

        private void ScrapBase_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Escape))
            {
                base.Close();
            }
        }

        public Image Image
        {
            get => imgView;
            set
            {
                ImageAllDispose();
                imgView = (Image)value.Clone();
                if (imgView == null)
                {
                    Console.WriteLine("ScrapBase Image : unll");
                }
                Scale = Scale;
                Refresh();

                if (ScrapImageChangedEvent != null)
                {
                    ScrapImageChangedEvent(this, new ScrapEventArgs(this));
                }
            }
        }

        public Image GetViewImage()
        {
            var bitmap = new Bitmap(base.Width, base.Height, PixelFormat.Format24bppRgb);
            base.DrawToBitmap(bitmap, new Rectangle(0, 0, base.Width, base.Height));
            return bitmap;
        }

        public Image GetThumbnail()
        {
            var bitmap = new Bitmap(230, 150, PixelFormat.Format24bppRgb);
            var graphics = Graphics.FromImage(bitmap);
            graphics.FillRectangle(Brushes.DarkGray, 0, 0, bitmap.Width, bitmap.Height);
            if (imgView.Width <= bitmap.Width - 1 || imgView.Height <= bitmap.Height - 1)
            {
                graphics.DrawImageUnscaled(imgView, 1, 1);
            }
            else
            {
                var size = new Size(imgView.Width - 1, imgView.Height - 1);
                double num;
                if (size.Width - bitmap.Width - 1 <= size.Height - bitmap.Height - 1)
                {
                    num = (bitmap.Width - 1) / (double)(size.Width - 1);
                }
                else
                {
                    num = (bitmap.Height - 1) / (double)(size.Height - 1);
                }
                size.Width = (int)(size.Width * num);
                size.Height = (int)(size.Height * num);
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.DrawImage(imgView, 1, 1, size.Width, size.Height);
            }
            graphics.DrawRectangle(Pens.Black, 0, 0, bitmap.Width - 1, bitmap.Height - 1);
            return bitmap;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.InterpolationMode = _interpolationmode;
            if (Mainform.Instance.optMomento.Momento.BackgroundTransparentEnabled)
            {
                e.Graphics.Clear(Color.Green);
                TransparencyKey = Color.Green;
            }
            else
            {
                e.Graphics.Clear(Color.White);
            }
            if (brush == null)
            {
                e.Graphics.DrawImage(imgView, ImageBounds);
            }
            else
            {
                brush.Draw(e.Graphics, ImageBounds, imgView);
            }

            if (!_solidframe)
            {
                var pen = new Pen(Color.FromArgb(243, 243, 243));
                e.Graphics.DrawLine(pen, 0, 0, Width, 0);
                e.Graphics.DrawLine(pen, 0, 0, 0, Height);
                pen.Dispose();
            }
        }

        public InterpolationMode InterpolationMode
        {
            get => _interpolationmode;
            set => _interpolationmode = value;
        }

        public new Padding Padding
        {
            get => base.Padding;
            set
            {
                base.Padding = value;

                var x = Left - value.All;
                var y = Top - value.All;
                var num = (int)(imgView.Width * (_scale / 100f)) + value.All * 2;
                var num2 = (int)(imgView.Height * (_scale / 100f)) + value.All * 2;
                SetBoundsCore(x, y, num, num2, BoundsSpecified.Location);
                base.ClientSize = new Size(num, num2);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            var styleForm = StyleForm;
            StyleForm = null;
            if (styleForm != null)
            {
                styleForm.Close();
            }

            if (e.CloseReason == CloseReason.ApplicationExitCall || e.CloseReason == CloseReason.TaskManagerClosing || e.CloseReason == CloseReason.WindowsShutDown)
            {
                Console.WriteLine("由系统结束");
            }
            else if (!closePrepare)
            {
                e.Cancel = true;
                OnScrapClose(new ScrapEventArgs(this));
            }
            base.OnFormClosing(e);
        }

        protected override void OnClosed(EventArgs e)
        {
            ImageAllDispose();
            _applyFinished = null;

            base.OnClosed(e);
        }

        public void OnScrapClose(ScrapEventArgs e)
        {
            if (ScrapCloseEvent != null)
            {
                ScrapCloseEvent(this, e);
            }
        }

        public void ScrapClose()
        {
            closePrepare = true;
            base.Close();
            GC.Collect();
        }

        public ScrapBook Manager
        {
            get => _parent;
            set
            {
                _parent = value;
                if (ScrapCloseEvent == null)
                {
                    ScrapCloseEvent += _parent.ScrapClose;
                    base.KeyDown += _parent.OnKeyUp;
                }
            }
        }

        public new string Name
        {
            get => _name;
            set
            {
                _name = value;
                Text = _name;
            }
        }

        public DateTime DateTime
        {
            get => _datetime;
            set => _datetime = value;
        }

        public new int Scale
        {
            get => _scale;
            set
            {
                _scale = value;
                if (_scale < -200)
                {
                    _scale = -200;
                }
                if (_scale > 200)
                {
                    _scale = 200;
                }
                base.Width = (int)(imgView.Width * (_scale / 100f)) + Padding.All * 2;
                base.Height = (int)(imgView.Height * (_scale / 100f)) + Padding.All * 2;
                Refresh();
            }
        }

        public int StyleID => _styleID;

        public Point StyleClickPoint => _styleClickPoint;

        public Cache.CacheItem CacheItem
        {
            set => _cacheItem = value;
            get => _cacheItem;
        }

        public Form StyleForm { set; get; }

        private void DragStart(Point pt)
        {
            _dragmode = true;
            _dragpoint = pt;
            _saveopacity = Opacity;
            base.SuspendLayout();
            Opacity = 0.5;
            base.ResumeLayout();
        }

        private void DragEnd()
        {
            _dragmode = false;
            base.SuspendLayout();
            Opacity = _saveopacity;
            base.ResumeLayout();
        }

        private void DragMove(Point pt)
        {
            if (_dragmode)
            {
                base.Left += pt.X - _dragpoint.X;
                base.Top += pt.Y - _dragpoint.Y;
            }
        }

        private void pnlImg_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (brush != null)
                {
                    brush.Start(e.Location, ImageBounds);
                    Invalidate();
                    return;
                }
                DragStart(e.Location);
            }
        }

        private void pnlImg_MouseMove(object sender, MouseEventArgs e)
        {
            if (brush != null)
            {
                if (e.Button == MouseButtons.Left && brush.Move(e.Location, ImageBounds, (ModifierKeys & Keys.Shift) != 0))
                {
                    Invalidate();
                }
                return;
            }
            DragMove(e.Location);
        }

        private void pnlImg_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (brush != null)
                {
                    brush.Move(e.Location, ImageBounds, (ModifierKeys & Keys.Shift) != 0);
                    brush.End();
                    Invalidate();
                }
                else if (_dragmode)
                {
                    DragEnd();
                }
            }
        }

        public void addScrapStyleEvent(IScrapStyleListener listener)
        {
            ScrapCreateEvent += listener.ScrapCreated;
            ScrapInactiveEvent += listener.ScrapInactived;
            ScrapInactiveEnterEvent += listener.ScrapInactiveMouseOver;
            ScrapInactiveOutEvent += listener.ScrapInactiveMouseOut;
        }

        public void OnScrapCreated()
        {
            if (ScrapCreateEvent != null)
            {
                ScrapCreateEvent(this, new ScrapEventArgs(this));
            }
        }

        private void ScrapBase_Activated(object sender, EventArgs e)
        {
            ActiveForm = this;
            Opacity = ActiveOpacity;
        }

        private void ScrapBase_Deactivate(object sender, EventArgs e)
        {
            if (ScrapInactiveEvent != null)
            {
                ScrapInactiveEvent(sender, new ScrapEventArgs(this));
            }
            if (!_isMouseEnter)
            {
                Opacity = InactiveOpacity;
            }
        }

        private void ScrapBase_MouseEnter(object sender, EventArgs e)
        {
            _isMouseEnter = true;
            if (!Focused && ScrapInactiveEnterEvent != null)
            {
                ScrapInactiveEnterEvent(sender, new ScrapEventArgs(this));
            }
            if (ActiveForm != this)
            {
                Opacity = RollOverOpacity;
            }
        }

        private void ScrapBase_MouseLeave(object sender, EventArgs e)
        {
            _isMouseEnter = false;
            if (!Focused && ScrapInactiveOutEvent != null)
            {
                ScrapInactiveOutEvent(sender, new ScrapEventArgs(this));
            }
            if (ActiveForm != this)
            {
                Opacity = InactiveOpacity;
            }
        }

        public void addScrapMenuEvent(IScrapMenuListener listener)
        {
            ScrapSubMenuOpening += listener.ScrapMenuOpening;
        }

        public void addScrapLocationChangedEvent(IScrapLocationChangedListener listener)
        {
            ScrapLocationChangedEvent += listener.ScrapLocationChanged;
        }

        public void fireScrapLocationChangedEvent()
        {
            if (ScrapLocationChangedEvent != null)
            {
                ScrapLocationChangedEvent(this, new ScrapEventArgs(this));
            }
        }

        public void addScrapImageChangedEvent(IScrapImageChangedListener listener)
        {
            ScrapImageChangedEvent += listener.ScrapImageChanged;
        }

        public void addScrapStyleAppliedEvent(IScrapStyleAppliedListener listener)
        {
            ScrapStyleAppliedEvent += listener.ScrapStyleApplied;
        }

        public void addScrapStyleRemovedEvent(IScrapStyleRemovedListener listener)
        {
            ScrapStyleRemovedEvent += listener.ScrapStyleRemoved;
        }

        private void ScrapBase_MouseClick(object sender, MouseEventArgs e)
        {
            if (brush == null && e.Button == MouseButtons.Right && ScrapSubMenuOpening != null)
            {
                ScrapSubMenuOpening(sender, new ScrapEventArgs(this));
            }
        }

        public new bool Visible
        {
            get => base.Visible;
            set
            {
                if (!value && base.FormBorderStyle != FormBorderStyle.None)
                {
                    base.ShowInTaskbar = false;
                }
                else if (value && base.FormBorderStyle != FormBorderStyle.None)
                {
                    base.ShowInTaskbar = true;
                }
                base.Visible = value;

                _visible = value;
            }
        }

        public new void SetBounds(int x, int y, int width, int height, BoundsSpecified specified)
        {
            SetBoundsCore(x, y, width, height, specified);
        }

        public void ApplyStylesFromCache(CStyle style, Point clickpoint, Action applyFinished = null)
        {
            var styleItems = new List<CStyleItem>(style.Items);
            styleItems.RemoveAll(x => !StyleItemDictionary.CanRestore(x.GetType()));

            _applyFinished = applyFinished;
            ApplyStyles(style.StyleID, styleItems.ToArray(), clickpoint);
        }

        public void ApplyStyles(int styleID, CStyleItem[] styleItems, Point clickpoint)
        {
            if (IsStyleApply)
            {
                return;
            }
            // 复制、保存或变换图片前先合并当前笔迹。
            EndDrawing(true);
            _styleClickPoint = clickpoint;
            IsStyleApply = true;
            StyleAppliIndex = 0;
            _styleID = styleID;
            _styleItems = styleItems.ToList();
            if (StyleApplyTimer == null)
            {
                StyleApplyTimer = new Timer
                {
                    Enabled = false
                };
                StyleApplyTimer.Tick += ApplyStyleItem;
            }
            StyleApplyTimer.Interval = 1;
            StyleApplyTimer.Start();
        }

        public void ApplyStyleItem(object sender, EventArgs e)
        {
            StyleApplyTimer.Enabled = false;
            if (StyleAppliIndex < _styleItems.Count)
            {
                var scrapBase = this;
                try
                {
                    var cstyleItem = _styleItems[StyleAppliIndex];
                    if (Initialized || cstyleItem.IsInitApply)
                    {
                        cstyleItem.Apply(ref scrapBase, _styleClickPoint);
                    }
                    StyleAppliIndex++;
                    StyleApplyTimer.Enabled = true;
                    goto IL_AD;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("ScrapBase ApplyStyleItem Exception:" + ex.ToString());
                    IsStyleApply = false;
                    goto IL_AD;
                }
            }
            else
            {
                _applyFinished?.Invoke();
                _applyFinished = null;

                if (ScrapStyleAppliedEvent != null)
                {
                    ScrapStyleAppliedEvent(this, new ScrapEventArgs(this));
                }
            }
            IsStyleApply = false;
        IL_AD:
            if (!IsStyleApply && !Initialized)
            {
                Initialized = true;
            }
        }

        public void RemoveStyle(Type styleItemType)
        {
            if (_styleItems.Count > 0)
            {
                _styleItems.RemoveAll(x => x.GetType() == styleItemType);
            }

            if (_styleItems.Count == 0)
            {
                _styleID = 0;
                _styleClickPoint = Point.Empty;

                if (ScrapStyleRemovedEvent != null)
                {
                    ScrapStyleRemovedEvent(this, new ScrapEventArgs(this));
                }
            }
        }

        private void ScrapBase_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (brush == null)
            {
                Manager.WClickStyle(this, e.Location);
            }
        }

        private void ScrapBase_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                foreach (var path in (string[])e.Data.GetData(DataFormats.FileDrop))
                {
                    Manager.AddDragImageFileName(path);
                }
            }
            else if (e.Data.GetDataPresent(DataFormats.Html))
            {
                var htmlContent = e.Data.GetData(DataFormats.Html) as string;
                var match = System.Text.RegularExpressions.Regex.Match(htmlContent, "<img.*?(width=\"(?<width>.*?)\".*?)?(height=\"(?<height>.*?)\".*?)?src=\"(?<src>.*?)\"");
                if (match.Success)
                {
                    int.TryParse(match.Groups["width"].Value, out var width);
                    int.TryParse(match.Groups["height"].Value, out var height);
                    var url = match.Groups["src"].Value;
                    Manager.AddDragImageUrl(url);
                }
            }
        }

        private void ScrapBase_DragEnter(object sender, DragEventArgs e)
        {
            if (Manager.IsImageDrag)
            {
                e.Effect = DragDropEffects.All;
            }
        }

        protected override void OnLocationChanged(EventArgs e)
        {
            base.OnLocationChanged(e);
            tools?.FollowScrap();

            if (ScrapLocationChangedEvent != null)
            {
                ScrapLocationChangedEvent(e, new ScrapEventArgs(this));
            }
        }

        private void ScrapBase_SizeChanged(object sender, EventArgs e)
        {
            tools?.FollowScrap();
        }

        private void ScrapBase_VisibleChanged(object sender, EventArgs e)
        {
            _visible = Visible;
            if (_visible && imgView != null && Manager != null)
            {
                if (tools == null || tools.IsDisposed)
                {
                    tools = new ScrapTools(this);
                }
                tools.FollowScrap();
                if (!tools.Visible)
                {
                    tools.Show(this);
                }
            }
            else
            {
                tools?.Hide();
            }
        }

        public bool GetVisibleFlag()
        {
            return _visible;
        }

        public ScrapBook _parent;

        private Image imgView;

        private bool closePrepare;

        private string _name;

        private DateTime _datetime;

        private int _scale;

        private bool _solidframe;

        private bool _dragmode;

        private Point _dragpoint;

        private double _saveopacity;

        private bool _blTargetSet;

        private Point _ptTarget;

        private Timer StyleApplyTimer;

        private int StyleAppliIndex;

        private int _styleID;

        private List<CStyleItem> _styleItems;

        private bool IsStyleApply;

        private Point _styleClickPoint = Point.Empty;

        public bool Initialized;

        private bool _err_opac;

        private double _opacity;

        private bool _isMouseEnter;

        private double _activeOpacity;

        private double _inactiveOpacity;

        private double _rolloverOpacity;

        private int _activeMargin;

        private InterpolationMode _interpolationmode;

        private Cache.CacheItem _cacheItem;

        private Action _applyFinished;

        public delegate void ScrapEventHandler(object sender, ScrapEventArgs e);

        private bool _visible = true;
    }
}
