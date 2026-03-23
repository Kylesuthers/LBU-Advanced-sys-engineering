using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for the <see cref="AppCommandFactory"/> class.
    /// Ensures that supported command names produce
    /// the correct object.
    /// </summary>
    [TestClass]
    public class MyCommandFactoryTests : TestBase
    {
        /// <summary>
        /// Verifies that the factory correctly creates objects
        /// for commands: MoveTo, DrawTo, Rect, and Circle.
        /// </summary>
        /// <exception cref="CommandException">
        /// Thrown if the factory is unable to create a valid object.
        /// </exception>
        [TestMethod]
        public void CommandFactory_Creates_Commands_Correctly()
        {
            var factory = new AppCommandFactory();

            var moveToCommand = factory.MakeCommand("moveto");
            Assert.IsInstanceOfType(moveToCommand, typeof(MyMoveTo));

            var drawToCommand = factory.MakeCommand("drawto");
            Assert.IsInstanceOfType(drawToCommand, typeof(MyDrawTo));

            var rectCommand = factory.MakeCommand("rect");
            Assert.IsInstanceOfType(rectCommand, typeof(MyRect));

            var circleCommand = factory.MakeCommand("circle");
            Assert.IsInstanceOfType(circleCommand, typeof(MyCircle));
        }
    }
}
