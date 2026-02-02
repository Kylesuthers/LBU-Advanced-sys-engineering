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
    public class MyDrawToTests
    {
        /// <summary>
        /// Checks that a valid DrawTo command updates the pen position
        /// to the expected X and Y values.
        /// </summary>
        [TestMethod]
        public void DrawTo_Command_SetsPenToCorrectPosition()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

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
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new Parser(factory, program);

            parser.ParseProgram("DrawTo 150, 100");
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
        public void DrawTo_Command_WithNegativeY()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new Parser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("DrawTo 150, -50");
                program.Run();
            });
        }

        /// <summary>
        /// Ensures that coordinates outside the drawable area
        /// correctly trigger an out-of-bounds exception.
        /// </summary>
        /// <exception cref="StoredProgramException">
        /// Thrown when the X coordinate exceeds the canvas width.
        /// </exception>
        [TestMethod]
        public void DrawTo_Command_WithOutOfBoundsX()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new Parser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("DrawTo (650, 500)");
                program.Run();
            });
        }

        /// <summary>
        /// Ensures that non-numeric input fails as expected.
        /// </summary>
        /// <exception cref="StoredProgramException">
        /// Thrown when the command contains invalid text instead of numbers.
        /// </exception>
        [TestMethod]
        public void DrawTo_Command_WithNonNumericInput()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new Parser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("DrawTo abc, 100");
                program.Run();
            });
        }

        /// <summary>
        /// Ensures that the command fails when not enough parameters are supplied.
        /// </summary>
        /// <exception cref="CommandException">
        /// Thrown when the parameter list does not contain two values.
        /// </exception>
        [TestMethod]
        public void DrawTo_Command_WithMissingParameters()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<CommandException>(() =>
            {
                parser.ParseProgram("DrawTo 150");
                program.Run();
            });
        }

        /// <summary>
        /// Ensures that supplying too many parameters causes a failure.
        /// </summary>
        /// <exception cref="CommandException">
        /// Thrown when the user provides more than two parameters.
        /// </exception>
        [TestMethod]
        public void DrawTo_Command_WithExtraParameters()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<CommandException>(() =>
            {
                parser.ParseProgram("DrawTo 150, 100, 50");
                program.Run();
            });
        }
    }
}
