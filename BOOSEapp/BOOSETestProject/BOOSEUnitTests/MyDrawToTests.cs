using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for the <see cref="MyDrawTo"/> command, ensuring that drawing
    /// and coordinate validation behave as expected.
    /// </summary>
    [TestClass]
    public class MyDrawToTests : TestBase
    {
        /// <summary>
        /// Checks that a valid DrawTo command updates the pen position
        /// to the expected X and Y values.
        /// </summary>
        [TestMethod]
        public void DrawTo_Command_SetsPenToCorrectPosition()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(new AppCommandFactory(), program);

            parser.ParseProgram("drawto 200, 150");
            program.Run();

            Assert.AreEqual(200, canvas.Xpos, "Pen X position should be 200 after MoveTo command.");
            Assert.AreEqual(150, canvas.Ypos, "Pen Y position should be 150 after MoveTo command.");
        }

        /// <summary>
        /// Ensures that a valid DrawTo command runs without errors
        /// and produces a drawable bitmap.
        /// </summary>
        [TestMethod]
        public void DrawTo_Command_Draws_Correctly()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(new AppCommandFactory(), program);

            parser.ParseProgram("drawto 150, 100");
            program.Run();

            Assert.IsNotNull(canvas.getBitmap(), "Bitmap should exist after drawing.");
        }

        /// <summary>
        /// Ensures that negative Y coordinates cause the command to fail.
        /// </summary>
        /// <exception cref="StoredProgramException">
        /// Thrown when the Y coordinate is below zero.
        /// </exception>
        [TestMethod]
        public void DrawTo_Command_WithNegativeY_ThrowsCanvasException()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(new AppCommandFactory(), program);

            parser.ParseProgram("drawto 150, -50");

            Assert.ThrowsException<CanvasException>(() => program.Run());
        }

        /// <summary>
        /// Ensures that coordinates outside the drawable area
        /// correctly trigger an out-of-bounds exception.
        /// </summary>
        /// <exception cref="StoredProgramException">
        /// Thrown when the X coordinate exceeds the canvas width.
        /// </exception>
        [TestMethod]
        public void DrawTo_Command_WithOutOfBoundsX_ThrowsStoredProgramException()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(new AppCommandFactory(), program);

            parser.ParseProgram("drawto 650, 100");

            Assert.ThrowsException<StoredProgramException>(() => program.Run());
        }
    }
}
