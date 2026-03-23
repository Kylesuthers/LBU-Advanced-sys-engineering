using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    [TestClass]
    public class MyRectTests : TestBase
    {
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

        [TestMethod]
        public void Rect_Command_WithZeroWidth_ThrowsCanvasException()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(new AppCommandFactory(), program);

            parser.ParseProgram("rect 0, 100");

            Assert.ThrowsException<CanvasException>(() => program.Run());
        }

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
