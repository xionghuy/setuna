using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Momento.Main.StyleItems;

namespace Momento.Main.Layer
{
    public class LayerManager
    {
        public static readonly LayerManager Instance = new LayerManager();

        // 缓存所有已打开的窗体
        private Dictionary<IntPtr, FormData> formDic;

        // 层级排序相关
        private List<FormData> sortingFormDatas;
        private int maxSortingOrder;

        // 置顶窗体
        private FormData topMostFormData;

        // 层级刷新 挂起开关
        private int isSuspendCount = 0;

        // 窗体过滤器
        private IWindowFilter windowFilter;


        public void Init()
        {
            formDic = new Dictionary<IntPtr, FormData>(50);
            sortingFormDatas = new List<FormData>(50);
            windowFilter = new WindowsFilter();

            WindowManager.WindowActived += WindowManager_WindowActived;
            WindowManager.TopMostChanged += WindowManager_TopMostChanged;
            FormManager.Showed += FormManager_Showed;
            FormManager.Closed += FormManager_Closed;
        }

        public void DelayInit()
        {
            FormManager.Activated += FormManager_Activated;
        }


        public void SuspendRefresh()
        {
            isSuspendCount++;
        }

        public void ResumeRefresh()
        {
            isSuspendCount = Math.Max(0, isSuspendCount - 1);
        }

        public int GetNextSortingOrder()
        {
            if (maxSortingOrder > 1000)
            {
                maxSortingOrder = OptimizeLayerCounter(formDic.Values);
            }

            return ++maxSortingOrder;
        }

        public void RefreshLayer()
        {

            sortingFormDatas.Clear();
            sortingFormDatas.AddRange(formDic.Values);
            sortingFormDatas.Sort((x, y) => x.SortingOrder.CompareTo(y.SortingOrder));

            foreach (var item in sortingFormDatas)
            {
                if (!item.Visible)
                {
                    continue;
                }

                item.TopMost = true;
            }
        }

        internal static int OptimizeLayerCounter(IEnumerable<FormData> values)
        {
            var forms = new List<FormData>(values);
            forms.Sort((x, y) => x.SortingOrder.CompareTo(y.SortingOrder));

            // 相同层级的窗口仍在同一层，只去掉层级间的空隙。
            var rank = -1;
            var previous = 0;
            foreach (var form in forms)
            {
                if (rank < 0 || form.SortingOrder != previous)
                {
                    previous = form.SortingOrder;
                    rank++;
                }
                form.SortingOrder = rank;
            }
            return rank;
        }

        void WindowManager_WindowActived(object sender, WindowInfo windowInfo)
        {
            CheckRefreshLayer(windowInfo);
        }

        void WindowManager_TopMostChanged(object sender, WindowInfo windowInfo)
        {
            CheckRefreshLayer(windowInfo);
        }

        void CheckRefreshLayer(WindowInfo windowInfo)
        {
            // 是否挂起
            if (isSuspendCount > 0)
            {
                return;
            }

            // 是否当前项目的窗体
            if (formDic.ContainsKey(windowInfo.Handle))
            {
                return;
            }

            // 是否过滤
            if ((windowFilter?.IsFilter(windowInfo) ?? false == true))
            {
                return;
            }

#if DEBUG
            Console.WriteLine($"Opened:{windowInfo}");
#endif

            var topMostInfo = topMostFormData?.WindowInfo ?? WindowInfo.Empty;
            if (topMostInfo != WindowInfo.Empty)
            {
                // 当前项目的顶级窗体 与 其他Windows程序的 比较 排序值
                if (topMostInfo.ZOrder >= windowInfo.ZOrder)
                {
                    return;
                }

                var hasIntersect = false;
                foreach (var item in formDic.Values)
                {
                    var childInfo = item.WindowInfo;

                    // 当前项目的所有打开的窗体 与 其他Windows程序 比较 相交性
                    if (childInfo.Rect.IntersectsWith(windowInfo.Rect))
                    {
                        hasIntersect = true;
                        break;
                    }
                }

                if (!hasIntersect)
                {
                    return;
                }

#if DEBUG
                Console.WriteLine($"TopMost: {topMostInfo}");
#endif
            }

            RefreshLayer();

        }

        void FormManager_Showed(Form form)
        {

            if (form != null)
            {
                var sortingOrder = 0;
                ScrapBase scrapBase = null;

                if (form is ScrapBase scrap)
                {
                    scrapBase = scrap;
                }
                else if (form is CompactScrap compact)
                {
                    scrapBase = compact.scrap;
                }

                if (scrapBase != null)
                {
                    sortingOrder = scrapBase.CacheItem.SortingOrder;
                    maxSortingOrder = Math.Max(sortingOrder, maxSortingOrder);
                    scrapBase.CacheItem.SaveInfo();
                }

                if (sortingOrder == 0)
                {
                    sortingOrder = GetNextSortingOrder();

                    if (scrapBase != null)
                    {
                        scrapBase.CacheItem.SortingOrder = sortingOrder;
                        scrapBase.CacheItem.SaveInfo();
                    }
                }

                formDic.Add(form.Handle, new FormData(form, sortingOrder));
            }
        }

        void FormManager_Closed(Form form)
        {

            if (form != null)
            {
                formDic.Remove(form.Handle);
            }
        }

        void FormManager_Activated(Form form)
        {

            if (formDic.TryGetValue(form.Handle, out var formData))
            {
                var sortingOrder = GetNextSortingOrder();
                formData.SortingOrder = sortingOrder;

                ScrapBase scrapBase = null;

                if (form is ScrapBase scrap)
                {
                    scrapBase = scrap;
                }
                else if (form is CompactScrap compact)
                {
                    scrapBase = compact.scrap;
                }

                if (scrapBase != null)
                {
                    scrapBase.CacheItem.SortingOrder = sortingOrder;
                    scrapBase.CacheItem.SaveInfo();
                }

                topMostFormData = formData;
            }
        }

    }

    public class FormData
    {
        public Form Form { set; get; }
        public int SortingOrder { set; get; }

        public bool Visible => Form.Visible;

        public bool TopMost
        {
            set => Form.TopMost = value;
            get => Form.TopMost;
        }

        public WindowInfo WindowInfo
        {
            get
            {
                if (Form == null || Form.IsDisposed)
                {
                    return WindowInfo.Empty;
                }

                return WindowManager.Instance.GetWindowInfo(Form.Handle);
            }
        }


        public FormData(Form form, int sortingOrder)
        {
            Form = form;
            SortingOrder = sortingOrder;
        }


        public override string ToString()
        {
            return WindowInfo.ToString();
        }
    }
}
