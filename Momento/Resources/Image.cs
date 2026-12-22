using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Momento.Resources
{
    [CompilerGenerated]
    [GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
    [DebuggerNonUserCode]
    internal class Image
    {
        internal Image()
        {
        }

        [EditorBrowsable(EditorBrowsableState.Advanced)]
        internal static ResourceManager ResourceManager
        {
            get
            {
                if (object.ReferenceEquals(Image.resourceMan, null))
                {
                    ResourceManager resourceManager = new ResourceManager("Momento.Resources.Image", typeof(Image).Assembly);
                    Image.resourceMan = resourceManager;
                }
                return Image.resourceMan;
            }
        }

        [EditorBrowsable(EditorBrowsableState.Advanced)]
        internal static CultureInfo Culture
        {
            get
            {
                return Image.resourceCulture;
            }
            set
            {
                Image.resourceCulture = value;
            }
        }

        internal static Bitmap Crypt
        {
            get
            {
                object @object = Image.ResourceManager.GetObject("Crypt", Image.resourceCulture);
                return (Bitmap)@object;
            }
        }

        internal static Bitmap SampleImage
        {
            get
            {
                object @object = Image.ResourceManager.GetObject("SampleImage", Image.resourceCulture);
                return (Bitmap)@object;
            }
        }

        private static ResourceManager resourceMan;

        private static CultureInfo resourceCulture;
    }
}
