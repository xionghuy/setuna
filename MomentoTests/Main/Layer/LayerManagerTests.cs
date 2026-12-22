using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Momento.Main.Layer.Tests
{
    [TestClass]
    public class LayerManagerTests
    {
        [TestMethod]
        public void EmptyLayerListHasNoHighestLayer()
        {
            Assert.AreEqual(-1, LayerManager.OptimizeLayerCounter(Array.Empty<FormData>()));
        }

        [TestMethod]
        public void CompactionPreservesOrderAndTies()
        {
            var forms = new[] { 1010, 2, 50, 2, 1010, 0 }
                .Select(order => new FormData(null, order)).ToArray();
            var expected = new[] { 3, 1, 2, 1, 3, 0 };

            Assert.AreEqual(3, LayerManager.OptimizeLayerCounter(forms));
            CollectionAssert.AreEqual(expected, forms.Select(form => form.SortingOrder).ToArray());
            Assert.AreEqual(3, LayerManager.OptimizeLayerCounter(forms));
            CollectionAssert.AreEqual(expected, forms.Select(form => form.SortingOrder).ToArray());
        }

        [TestMethod]
        public void IdenticalLayersShareOneRank()
        {
            var forms = new[] { new FormData(null, 1001), new FormData(null, 1001) };
            Assert.AreEqual(0, LayerManager.OptimizeLayerCounter(forms));
            Assert.IsTrue(forms.All(form => form.SortingOrder == 0));
        }
    }
}
