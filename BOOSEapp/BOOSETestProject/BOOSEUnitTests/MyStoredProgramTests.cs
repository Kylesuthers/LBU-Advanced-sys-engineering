using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyStoredProgram"/>.
    /// </summary>
    [TestClass]
    public class MyStoredProgramTests : TestBase
    {
        /// <summary>
        /// Clears global variables before each test.
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            MyVariables.Clear();
        }

        /// <summary>
        /// Verifies that adding a command stores it in the command collection.
        /// </summary>
        [TestMethod]
        public void Add_AddsCommandToCollection()
        {
            var program = new MyStoredProgram(new AppCanvas(640, 480));
            var command = new MyAssign();
            command.Set(program, "x = 10");

            program.Add(command);

            Assert.AreEqual(1, program.Commands.Count);
            Assert.IsInstanceOfType(program.Commands[0], typeof(MyAssign));
        }

        /// <summary>
        /// Verifies that commands run in sequence and produce expected variable values.
        /// </summary>
        [TestMethod]
        public void Run_ExecutesCommandsInOrder()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);

            var cmd1 = new MyAssign();
            cmd1.Set(program, "x = 5");

            var cmd2 = new MyAssign();
            cmd2.Set(program, "y = x + 2");

            program.Add(cmd1);
            program.Add(cmd2);

            program.Run();

            Assert.AreEqual(5d, MyVariables.Get("x"));
            Assert.AreEqual(7d, MyVariables.Get("y"));
        }

        /// <summary>
        /// Verifies that clearing resets commands, output, and program counter.
        /// </summary>
        [TestMethod]
        public void ClearAll_ClearsCommandsAndOutput_AndResetsProgramCounter()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);

            var cmd = new MyAssign();
            cmd.Set(program, "x = 1");
            program.Add(cmd);
            program.Output("line");
            program.Jump(1);

            program.ClearAll();

            Assert.AreEqual(0, program.Commands.Count);
            Assert.AreEqual(string.Empty, program.GetOutputText());
            Assert.AreEqual(0, program.PC);
        }
    }
}