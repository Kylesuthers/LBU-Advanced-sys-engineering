using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Security.Cryptography.X509Certificates;

namespace BOOSETestProject.CommandsTests
{
    /// <summary>
    /// Unit tests for the MyRect class.
    /// </summary>
    [TestClass]
    public class RectTests
    {
        /// <summary>
        /// Verifies that a valid Rect command runs without errors and draws on the canvas.
        /// </summary>
        [TestMethod]
        public void Rect_Command_Draws_Correctly()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new MyParser(factory, program);

            parser.ParseProgram("Rect 150, 100");
            program.Run();

            Assert.IsNotNull(canvas.getBitmap(), "Bitmap should exist after drawing.");
        }

        /// <summary>
        /// Verifies that a Rect command with zero width throws an exception.
        /// </summary>
        [TestMethod]
        public void Rect_Command_WithZeroWidth()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("Rect 0, 100");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that a Rect command with zero height throws an exception.
        /// </summary>
        [TestMethod]
        public void Rect_Command_WithZeroHeight()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("Rect 150, 0");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that a Rect command with negative height throws an exception.
        /// </summary>
        [TestMethod]
        public void Rect_Command_WithNegativeHeight()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("Rect 150, -100");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that a Rect command with negative width throws an exception.
        /// </summary>
        [TestMethod]
        public void Rect_Command_WithNegativeWidth()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("Rect 150, -50");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that a Rect command with double (floating-point) parameters throws an exception.
        /// </summary>
        [TestMethod]
        public void Rect_Command_WithDoubleParameters()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("Rect 150.5, 100.2");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that a Rect command with only one parameter throws an exception.
        /// </summary>
        [TestMethod]
        public void Rect_Command_With_One_Parameter()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<CommandException>(() =>
            {
                parser.ParseProgram("Rect 150");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that a Rect command with three parameters throws an exception.
        /// </summary>
        [TestMethod]
        public void Rect_Command_With_Three_Parameters()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<CommandException>(() =>
            {
                parser.ParseProgram("Rect 150, 100, 50");
                program.Run();
            });
        }
    }
}
