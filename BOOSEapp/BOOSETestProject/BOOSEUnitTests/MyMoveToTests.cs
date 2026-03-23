using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for the <see cref="MyMoveTo"/> class.
    /// </summary>
    [TestClass]
    public class MyMoveToTests : TestBase
    {
        /// <summary>
        /// Verifies that valid coordinates correctly move the pen
        /// to the expected position on the canvas.
        /// </summary>
        [TestMethod]
        public void MoveTo_Command_SetsPenToCorrectPosition()
        {
            var canvas = new AppCanvas(640, 480);
            var parser = new MyParser(new AppCommandFactory(), new MyStoredProgram(canvas));

            parser.ParseProgram("moveto 200, 150");
            ((MyStoredProgram)parser.GetType()
                .GetField("_program", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
                .GetValue(parser)!).Run();

            Assert.AreEqual(200, canvas.Xpos, "Pen X position should be 200 after MoveTo command.");
            Assert.AreEqual(150, canvas.Ypos, "Pen Y position should be 150 after MoveTo command.");
        }

        /// <summary>
        /// Verifies that negative coordinates cause an exception.
        /// </summary>
        /// <exception cref="CommandException">
        /// Thrown when either coordinate is below zero.
        /// </exception>
        [TestMethod]
        public void MoveTo_Command_WithNegativeCoordinates_ThrowsCommandException()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(new AppCommandFactory(), program);

            parser.ParseProgram("moveto -50, -50");

            Assert.ThrowsException<CommandException>(() => program.Run());
        }

        /// <summary>
        /// Verifies that double (decimal) values cause an exception.
        /// </summary>
        /// <exception cref="CommandException">
        /// Thrown when a double (decimal) parameter is supplied.
        /// </exception>
        [TestMethod]
        public void MoveTo_Command_WithDoubleCoordinates_ThrowsCommandException()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(new AppCommandFactory(), program);

            parser.ParseProgram("moveto 150.5, 100.2");

            Assert.ThrowsException<CommandException>(() => program.Run());
        }

        /// <summary>
        /// Verifies that coordinates outside the canvas boundaries
        /// cause an exception.
        /// </summary>
        /// <exception cref="CommandException">
        /// Thrown when the coordinates exceed the bitmap width or height.
        /// </exception>
        [TestMethod]
        public void MoveTo_Command_OutOfBounds_ThrowsCommandException()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(new AppCommandFactory(), program);

            parser.ParseProgram("moveto 650, 500");

            Assert.ThrowsException<CommandException>(() => program.Run());
        }
    }
}
