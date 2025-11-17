using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSETestProject.CommandsTests
{
    /// <summary>
    /// Unit tests for the MyCircle class.
    /// </summary>
    [TestClass]
    public class CircleTests
    {
        /// <summary>
        /// A valid circle radius should run without errors and draw something.
        /// </summary>
        [TestMethod]
        public void Circle_Command_Draws_Correctly()
        {
            var canvas = new AppCanvas(300, 300);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new Parser(factory, program);

            parser.ParseProgram("circle 50");
            program.Run();

            Assert.IsNotNull(canvas.getBitmap(), "Bitmap should exist after drawing.");
        }

        /// <summary>
        /// radius = 0 should throw a CanvasException 
        /// /// because Execute() checks radius < 1
        /// </summary>
        [TestMethod]
        public void Circle_Command_Fails_WithZeroRadius()
        {
            var canvas = new AppCanvas(300, 300);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new Parser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("circle 0");
                program.Run();
            });
        }

        /// <summary>
        /// Negative radius should also fail the radius < 1 check.
        /// </summary>
        [TestMethod]
        public void Circle_Command_Fails_WithNegativeRadius()
        {
            var canvas = new AppCanvas(300, 300);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new Parser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("circle -10");
                program.Run();
            });
        }

        /// <summary>
        /// fails if there a double is used.
        /// </summary>
        [TestMethod]
        public void Circle_Command_Fails_WithDoubleRadius()
        {
            var canvas = new AppCanvas(300, 300);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new Parser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("circle 10.5");
                program.Run();
            });
        }

        /// <summary>
        /// Missing parameter: "circle" should fail because CheckParameters() requires exactly 1 param.
        /// </summary>
        [TestMethod]
        public void Circle_Command_Fails_WithMissingParameter()
        {
            var cmd = new MyCircle();

            Assert.ThrowsException<CommandException>(() =>
            {
                cmd.CheckParameters(new string[] { });
            });
        }
    }
}
