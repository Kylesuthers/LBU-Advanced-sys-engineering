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
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new MyParser(factory, program);

            parser.ParseProgram("circle 50");
            program.Run();

            Assert.IsNotNull(canvas.getBitmap(), "Bitmap should exist after drawing.");
        }

        /// <summary>
        /// Radius = 0 should throw an exception because the check requires radius greater than 0.
        /// </summary>
        [TestMethod]
        public void Circle_Command_WithZeroRadius()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("circle 0");
                program.Run();
            });
        }

        /// <summary>
        /// Negative radius should fail because the check requires radius is not a negative number.
        /// </summary>
        [TestMethod]
        public void Circle_Command_WithNegativeRadius()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("circle -10");
                program.Run();
            });
        }

        /// <summary>
        /// Using a double value for radius should fail because only integers are valid.
        /// </summary>
        [TestMethod]
        public void Circle_Command_WithDoubleRadius()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("circle 10.5");
                program.Run();
            });
        }

        /// <summary>
        /// Missing parameter should fail because exactly one parameter is required.
        /// </summary>
        [TestMethod]
        public void Circle_Command_WithMissingParameter()
        {
            var cmd = new MyCircle();

            Assert.ThrowsException<CommandException>(() =>
            {
                cmd.CheckParameters(new string[] { });
            });
        }
    }
}
