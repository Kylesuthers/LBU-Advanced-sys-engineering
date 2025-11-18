using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSETestProject.CommandsTests
{
    /// <summary>
    /// Contains unit tests for verifying the behavior of the AppCanvas class.
    /// </summary>
    [TestClass]
    public class AppCanvasTests
    {
        /// <summary>
        /// Verifies that the AppCanvas constructor correctly initializes
        /// the canvas with the specified width and height values.
        /// </summary>
        [TestMethod]
        public void AppCanvas_Initialization_Works_Correctly()
        {
            var canvas = new AppCanvas(640, 480);

            // Assert that the width is correctly initialized.
            Assert.AreEqual(640, canvas.Width, "Canvas width should be initialized correctly.");

            // Assert that the height is correctly initialized.
            Assert.AreEqual(480, canvas.Height, "Canvas height should be initialized correctly.");
        }

        /// <summary>
        /// Verifies that the Clear method resets the canvas
        /// and ensures a valid bitmap object still exists afterward.
        /// </summary>
        [TestMethod]
        public void AppCanvas_Clear_Works_Correctly()
        {
            var canvas = new AppCanvas(640, 480);

            // Clear the canvas.
            canvas.Clear();

            // Assert that a bitmap object is still available after clearing.
            Assert.IsNotNull(canvas.getBitmap(), "Bitmap should exist after clearing the canvas.");
        }

        /// <summary>
        /// Verifies that the getBitmap method returns a valid bitmap object
        /// and that its dimensions match the canvas width and height.
        /// </summary>
        [TestMethod]
        public void AppCanvas_GetBitmap_Works_Correctly()
        {
            var canvas = new AppCanvas(640, 480);

            // Retrieve the bitmap from the canvas.
            var bitmap = canvas.getBitmap();

            // Assert that the bitmap is not null.
            Assert.IsNotNull(bitmap, "Bitmap should be retrievable from the canvas.");

            // Assert that the bitmap dimensions match the canvas dimensions.
            Assert.AreEqual(640, ((System.Drawing.Bitmap)bitmap).Width, "Bitmap width should match canvas width.");
            Assert.AreEqual(480, ((System.Drawing.Bitmap)bitmap).Height, "Bitmap height should match canvas height.");
        }
    }
}
