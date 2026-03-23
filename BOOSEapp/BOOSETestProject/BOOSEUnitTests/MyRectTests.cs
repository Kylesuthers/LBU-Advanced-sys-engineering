using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for the <see cref="MyRect"/> command.
    /// </summary>
    [TestClass]
    public class MyRectTests : TestBase
    {
        /// <summary>
        /// Verifies that a valid rect command executes and produces a bitmap.
        /// </summary>
        [TestMethod]
        public void Rect_Command_Draws_Correctly()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(new AppCommandFactory(), program);

            parser.ParseProgram("rect 150, 100");
            program.Run();

            Assert.IsNotNull(canvas.getBitmap());
        }

        /// <summary>
        /// Verifies that a rectangle with zero width throws a <see cref="CanvasException"/>.
        /// </summary>
        [TestMethod]
        public void Rect_Command_WithZeroWidth_ThrowsCanvasException()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(new AppCommandFactory(), program);

            parser.ParseProgram("rect 0, 100");

            Assert.ThrowsException<CanvasException>(() => program.Run());
        }

        /// <summary>
        /// Verifies that decimal rectangle parameters throw a <see cref="CanvasException"/>.
        /// </summary>
        [TestMethod]
        public void Rect_Command_WithDoubleParameters_ThrowsCanvasException()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(new AppCommandFactory(), program);

            parser.ParseProgram("rect 150.5, 100.2");

            Assert.ThrowsException<CanvasException>(() => program.Run());
        }
    }
}
