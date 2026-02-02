using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for the command <see cref="MyCircle"/>, thus ensuring radius handling works as expected.
    /// </summary>
    [TestClass]
    public class MyCircleTests
    {
        /// <summary>
        /// A valid radius should work and draws the circle.
        /// </summary>
        [TestMethod]
        public void Circle_Command_Draws_Correctly()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            parser.ParseProgram("circle 50");
            program.Run();

            Assert.IsNotNull(canvas.getBitmap(), "Bitmap should exist after drawing.");
        }

        /// <summary>
        /// Using a radius of zero should fail validation.
        /// </summary>
        /// <exception cref="StoredProgramException">
        /// Thrown when the radius value is not valid during execution.
        /// </exception>
        [TestMethod]
        public void Circle_Command_WithZeroRadius()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("circle 0");
                program.Run();
            });
        }

        /// <summary>
        /// Negative radius values should be rejected.
        /// </summary>
        /// <exception cref="StoredProgramException">
        /// Thrown when the radius is below zero.
        /// </exception>
        [TestMethod]
        public void Circle_Command_WithNegativeRadius()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("circle -10");
                program.Run();
            });
        }

        /// <summary>
        /// Circle should only accept an integer – no doubles.
        /// </summary>
        /// <exception cref="StoredProgramException">
        /// Thrown when a double parameter is supplied.
        /// </exception>
        [TestMethod]
        public void Circle_Command_WithDoubleRadius()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                parser.ParseProgram("circle 10.5");
                program.Run();
            });
        }

        /// <summary>
        /// Ensures that missing parameters cause the CommandException error to be thrown.
        /// </summary>
        /// <param name="parameterList">The parameter list supplied or not by the user.</param>
        /// <exception cref="CommandException">
        /// Thrown when no parameter is supplied.
        /// </exception>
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
