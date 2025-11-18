using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSETestProject.CommandsTests
{
    /// <summary>
    /// Unit tests for the AppCommandFactory class.
    /// </summary>
    [TestClass]
    public class CommandFactoryTests
    {
        /// <summary>
        /// Verifies that the AppCommandFactory correctly creates command objects
        /// for supported command types such as MoveTo, DrawTo, Rect, and Circle.
        /// </summary>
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
