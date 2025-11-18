using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSETestProject.CommandsTests
{
    /// <summary>
    /// Unit tests for the MyMoveTo class.
    /// </summary>
    [TestClass]
    public class MoveToTests
    {
        /// <summary>
        /// Verifies that valid coordinates correctly move the pen to the expected position.
        /// </summary>
        [TestMethod]
        public void MoveTo_Command_SetsPenToCorrectPosition()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new MyParser(factory, program);
            parser.ParseProgram("moveto 200, 150");
            program.Run();

            // Assert the pen was moved to the correct coordinates
            Assert.AreEqual(200, canvas.Xpos, "Pen X position should be 200 after MoveTo command.");
            Assert.AreEqual(150, canvas.Ypos, "Pen Y position should be 150 after MoveTo command.");
        }


        /// <summary>
        /// Verifies that non-numerical coordinates in the MoveTo command throw an exception.
        /// </summary>
        [TestMethod]
        public void MoveTo_Command_NonNumericalCoordinates()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("MoveTo a, b");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that negative coordinates in the MoveTo command throw an exception.
        /// </summary>
        [TestMethod]
        public void MoveTo_Command_WithNegativeCoordinates()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("MoveTo -50, -50");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that zero coordinates in the MoveTo command throw an exception.
        /// </summary>
        [TestMethod]
        public void MoveTo_Command_WithZeroCoordinates()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("MoveTo 0, 0");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that double (floating-point) coordinates in the MoveTo command throw an exception.
        /// </summary>
        [TestMethod]
        public void MoveTo_Command_WithDoubleCoordinates()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("MoveTo 150.5, 100.2");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that coordinates exceeding the canvas boundaries in the MoveTo command throw an exception.
        /// </summary>
        [TestMethod]
        public void MoveTo_Command_ExceedingCanvasBoundaries()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("MoveTo 650, 500");
                program.Run();
            });
        }
    }
}
