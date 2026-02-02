using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for the <see cref="MyMoveTo"/> class.
    /// </summary>
    [TestClass]
    public class MyMoveToTests
    {
        /// <summary>
        /// Verifies that valid coordinates correctly move the pen
        /// to the expected position on the canvas.
        /// </summary>
        [TestMethod]
        public void MoveTo_Command_SetsPenToCorrectPosition()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);
            parser.ParseProgram("moveto 200, 150");
            program.Run();

            Assert.AreEqual(200, canvas.Xpos, "Pen X position should be 200 after MoveTo command.");
            Assert.AreEqual(150, canvas.Ypos, "Pen Y position should be 150 after MoveTo command.");
        }

        /// <summary>
        /// Verifies that non-numerical coordinates cause an exception.
        /// </summary>
        /// <exception cref="StoredProgramException">
        /// Thrown when parameters cannot be parsed into integers.
        /// </exception>
        [TestMethod]
        public void MoveTo_Command_NonNumericalCoordinates()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("MoveTo a, b");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that negative coordinates cause an exception.
        /// </summary>
        /// <exception cref="StoredProgramException">
        /// Thrown when either coordinate is below zero.
        /// </exception>
        [TestMethod]
        public void MoveTo_Command_WithNegativeCoordinates()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("MoveTo -50, -50");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that zero coordinates cause an exception,
        /// as MoveTo requires positive integers.
        /// </summary>
        /// <exception cref="StoredProgramException">
        /// Thrown when x and y equals zero.
        /// </exception>
        [TestMethod]
        public void MoveTo_Command_WithNoCoordinates()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("MoveTo , ");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that double (decimal) values cause an exception.
        /// </summary>
        /// <exception cref="StoredProgramException">
        /// Thrown when a double (decimal) parameter is supplied.
        /// </exception>
        [TestMethod]
        public void MoveTo_Command_WithDoubleCoordinates()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("MoveTo 150.5, 100.2");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that coordinates outside the canvas boundaries
        /// cause an exception.
        /// </summary>
        /// <exception cref="StoredProgramException">
        /// Thrown when the coordinates exceed the bitmap width or height.
        /// </exception>
        [TestMethod]
        public void MoveTo_Command_ExceedingCanvasBoundaries()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("MoveTo 650, 500");
                program.Run();
            });
        }
    }
}
