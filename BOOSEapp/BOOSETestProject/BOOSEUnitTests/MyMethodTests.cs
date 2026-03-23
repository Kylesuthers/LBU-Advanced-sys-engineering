using System;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyMethod"/>.
    /// </summary>
    [TestClass]
    public class MyMethodTests : TestBase
    {
        [TestMethod]
        public void Constructor_CreatesInstance_Successfully()
        {
            var obj = new MyMethod();

            Assert.IsNotNull(obj);
        }

        [TestMethod]
        public void Execute_StoresMethodInProgramDictionary_WhenNameIsSet()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var cmd = new MyMethod();

            cmd.Set(program, "");
            cmd.Name = "testMethod";
            cmd.Execute();

            Assert.IsTrue(program.methods.ContainsKey("testMethod"));
            Assert.AreSame(cmd, program.methods["testMethod"]);
        }

        [TestMethod]
        public void CheckParameters_ThrowsNotImplementedException()
        {
            var cmd = new MyMethod();

            Assert.ThrowsException<NotImplementedException>(() =>
            {
                cmd.CheckParameters([]);
            });
        }
    }
}