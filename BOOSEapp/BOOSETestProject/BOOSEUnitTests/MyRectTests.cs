using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for the <see cref="MyRect"/> command.
    /// These tests check that rectangles are drawn correctly
    /// and that invalid input produces the expected exceptions.
    /// </summary>
    [TestClass]
    public class MyRectTests
    {
        /// <summary>
        /// Verifies that a valid <see cref="MyRect"/> command runs without errors
        /// and results in a valid bitmap being produced.
        /// </summary>
        [TestMethod]
        public void Rect_Command_Draws_Correctly()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            parser.ParseProgram("Rect 150, 100");
            program.Run();

            Assert.IsNotNull(canvas.getBitmap(), "Bitmap should exist after drawing.");
        }

        /// <summary>
        /// Verifies that using width = 0 throws an exception,
        /// as rectangle dimensions must be positive.
        /// </summary>
        /// <exception cref="StoredProgramException">
        /// Thrown when an invalid width is supplied.
        /// </exception>
        [TestMethod]
        public void Rect_Command_WithZeroWidth()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("Rect 0, 100");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that using height = 0 throws an exception,
        /// as rectangle dimensions must be positive.
        /// </summary>
        /// <exception cref="StoredProgramException">
        /// Thrown when width is zero.
        /// </exception>
        [TestMethod]
        public void Rect_Command_WithZeroHeight()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("Rect 150, 0");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that a negative height value throws an exception.
        /// </summary>
        /// <exception cref="StoredProgramException">
        /// Thrown when height is negative.
        /// </exception>
        [TestMethod]
        public void Rect_Command_WithNegativeHeight()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("Rect 150, -100");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that a negative width value throws an exception.
        /// </summary>
        /// <exception cref="StoredProgramException">
        /// Thrown when width is negative.
        /// </exception>
        [TestMethod]
        public void Rect_Command_WithNegativeWidth()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("Rect -150, 100");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that double (decimal) values throws an exception.
        /// </summary>
        /// <exception cref="StoredProgramException">
        /// Thrown when a double (decimal) parameter is supplied.
        /// </exception>
        [TestMethod]
        public void Rect_Command_WithDoubleParameters()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("Rect 150.5, 100.2");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that missing a parameter throws an exception>.
        /// </summary>
        /// <exception cref="CommandException">
        /// Thrown when only one parameter is provided.
        /// </exception>
        [TestMethod]
        public void Rect_Command_With_One_Parameter()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<CommandException>(() =>
            {
                parser.ParseProgram("Rect 150");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that more than two parameters throws an exception.
        /// </summary>
        /// <exception cref="CommandException">
        /// Thrown when too many parameters are supplied.
        /// </exception>
        [TestMethod]
        public void Rect_Command_With_Three_Parameters()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<CommandException>(() =>
            {
                parser.ParseProgram("Rect 150, 100, 50");
                program.Run();
            });
        }
    }
}
