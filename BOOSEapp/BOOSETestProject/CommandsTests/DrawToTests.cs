using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSETestProject.CommandsTests
{
    /// <summary>
    /// Unit tests for the MyDrawTo class.
    /// </summary>
    [TestClass]
    public class MyDrawToTests
    {

        /// <summary>
        /// Verifies that valid coordinates correctly move the pen to the expected position.
        /// </summary>
        [TestMethod]
        public void DrawTo_Command_SetsPenToCorrectPosition()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new MyParser(factory, program);

            // Parse and run a valid MoveTo command
            parser.ParseProgram("drawto 200, 150");
            program.Run();

            // Assert the pen was moved to the correct coordinates
            Assert.AreEqual(200, canvas.Xpos, "Pen X position should be 200 after MoveTo command.");
            Assert.AreEqual(150, canvas.Ypos, "Pen Y position should be 150 after MoveTo command.");
        }

        /// <summary>
        /// Verifies that a valid DrawTo command runs without errors and draws on the canvas.
        /// </summary>
        [TestMethod]
        public void DrawTo_Command_Draws_Correctly()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new Parser(factory, program);

            parser.ParseProgram("DrawTo 150, 100");
            program.Run();

            Assert.IsNotNull(canvas.getBitmap(), "Bitmap should exist after drawing.");
        }

        /// <summary>
        /// Verifies that using a negative Y coordinate in the DrawTo command throws an exception.
        /// </summary>
        [TestMethod]
        public void DrawTo_Command_WithNegativeY()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new Parser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("DrawTo 150, -50");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that using an X coordinate outside the canvas bounds throws an exception.
        /// </summary>
        [TestMethod]
        public void DrawTo_Command_WithOutOfBoundsX()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new Parser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("DrawTo (650, 500)");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that using non-numeric input for coordinates throws an exception.
        /// </summary>
        [TestMethod]
        public void DrawTo_Command_WithNonNumericInput()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new Parser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("DrawTo abc, 100");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that missing parameters in the DrawTo command throws an exception.
        /// </summary>
        [TestMethod]
        public void DrawTo_Command_WithMissingParameters()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<CommandException>(() =>
            {
                parser.ParseProgram("DrawTo 150");
                program.Run();
            });
        }

        /// <summary>
        /// Verifies that providing extra parameters in the DrawTo command throws an exception.
        /// </summary>
        [TestMethod]
        public void DrawTo_Command_WithExtraParameters()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<CommandException>(() =>
            {
                parser.ParseProgram("DrawTo 150, 100, 50");
                program.Run();
            });
        }
    }
}
