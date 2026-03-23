using System.Drawing;
using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyPenColour"/>.
    /// </summary>
    [TestClass]
    public class MyPenColourTests : TestBase
    {
        [TestMethod]
        public void Execute_SetsCanvasPenColour_WhenValuesAreValid()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            parser.ParseProgram("pen 10,20,30");
            program.Run();

            Assert.AreEqual(Color.FromArgb(10, 20, 30), canvas.PenColour);
        }

        [TestMethod]
        public void Execute_ThrowsCanvasException_WhenColourValuesAreOutOfRange()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            parser.ParseProgram("pen 300,0,0");

            Assert.ThrowsException<CanvasException>(() =>
            {
                program.Run();
            });
        }

        [TestMethod]
        public void ParseProgram_ThrowsCommandException_WhenParameterCountIsInvalid()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<CommandException>(() =>
            {
                parser.ParseProgram("pen 10,20");
            });
        }
    }
}