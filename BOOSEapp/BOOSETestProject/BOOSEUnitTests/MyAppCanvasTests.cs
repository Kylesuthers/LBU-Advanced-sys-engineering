using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Contains unit tests for checking that the <see cref="AppCanvas"/> behaves as expected.
    /// </summary>
    [TestClass]
    public class MyAppCanvasTests : TestBase
    {
        /// <summary>
        /// Checks that the canvas is created with the width and height.
        /// </summary>
        [TestMethod]
        public void AppCanvas_Initialization_Works_Correctly()
        {
            var canvas = new AppCanvas(640, 480);

            Assert.AreEqual(640, canvas.Width, "Canvas width should be initialised correctly.");
            Assert.AreEqual(480, canvas.Height, "Canvas height should be initialised correctly.");
        }

        /// <summary>
        /// Checks that calling Clear, clears the canvas while leaving a blank bitmap behind.
        /// </summary>
        [TestMethod]
        public void AppCanvas_Clear_Works_Correctly()
        {
            var canvas = new AppCanvas(640, 480);
            canvas.Clear();

            Assert.IsNotNull(canvas.getBitmap(), "Bitmap should still exist after clearing.");
        }

        /// <summary>
        /// Checks that getBitmap returns a the bitmap and the size is the same as the canvas.
        /// </summary>
        /// <exception cref="System.InvalidCastException">
        /// Thrown if the returned object cannot be cast to a Bitmap.
        /// </exception>
        [TestMethod]
        public void AppCanvas_GetBitmap_Works_Correctly()
        {
            var canvas = new AppCanvas(640, 480);

            var bitmap = canvas.getBitmap();
            /// Assert that the bitmap is not null and has the correct dimensions.
            Assert.IsNotNull(bitmap, "Bitmap should be retrievable from the canvas.");
            /// Assert width matches canvas size.
            Assert.AreEqual(640, ((System.Drawing.Bitmap)bitmap).Width, "Bitmap width should match the canvas.");
            /// Assert height matches canvas size.
            Assert.AreEqual(480, ((System.Drawing.Bitmap)bitmap).Height, "Bitmap height should match the canvas.");
        }
    }
}
