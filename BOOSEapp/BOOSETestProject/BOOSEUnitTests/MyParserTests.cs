using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for the <see cref="MyParser"/> class.
    /// </summary>
    [TestClass]
    public class MyParserTests : TestBase
    {
        /// <summary>
        /// Verifies that null input is treated as empty input and produces no commands.
        /// </summary>
        [TestMethod]
        public void ParseProgram_NullInput_AddsNoCommands()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            parser.ParseProgram(null);

            Assert.AreEqual(0, program.Commands.Count, "Null input should not add any commands.");
        }

        /// <summary>
        /// Verifies that blank lines and comment lines are ignored.
        /// </summary>
        [TestMethod]
        public void ParseProgram_IgnoresBlankLinesAndComments()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            parser.ParseProgram("\n   \n* this is a comment\ncircle 20\n* another comment");

            Assert.AreEqual(1, program.Commands.Count, "Only one executable command should be parsed.");
            Assert.IsInstanceOfType(program.Commands[0], typeof(MyCircle), "The parsed command should be MyCircle.");
        }

        /// <summary>
        /// Verifies that assignment syntax produces a <see cref="MyAssign"/> command.
        /// </summary>
        [TestMethod]
        public void ParseProgram_AssignmentLine_CreatesMyAssignCommand()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            parser.ParseProgram("x = 10");

            Assert.AreEqual(1, program.Commands.Count, "One assignment command should be parsed.");
            Assert.IsInstanceOfType(program.Commands[0], typeof(MyAssign), "The parsed command should be MyAssign.");
        }

        /// <summary>
        /// Verifies that a leading BOM character is ignored during parsing.
        /// </summary>
        [TestMethod]
        public void ParseProgram_LeadingBom_IsIgnored()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            parser.ParseProgram("\uFEFFcircle 25");

            Assert.AreEqual(1, program.Commands.Count, "Parser should ignore BOM and parse the command.");
            Assert.IsInstanceOfType(program.Commands[0], typeof(MyCircle), "The parsed command should be MyCircle.");
        }

        /// <summary>
        /// Verifies that a FOR block is parsed as a single <see cref="MyFor"/> command.
        /// </summary>
        [TestMethod]
        public void ParseProgram_ForBlock_CreatesMyForCommand()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            parser.ParseProgram("for i = 1 to 2\ncircle 10\nend for");

            Assert.AreEqual(1, program.Commands.Count, "FOR block should be stored as one command.");
            Assert.IsInstanceOfType(program.Commands[0], typeof(MyFor), "The parsed command should be MyFor.");
        }

        /// <summary>
        /// Verifies that an assignment line is executed and stores the expected value.
        /// </summary>
        [TestMethod]
        public void ParseProgram_AssignmentLine_RunsAndStoresAssignedValue()
        {
            MyVariables.Clear();

            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            parser.ParseProgram("x = 10");
            program.Run();

            Assert.IsTrue(MyVariables.Exists("x"), "Variable 'x' should exist after program execution.");
            Assert.AreEqual(10d, MyVariables.Get("x"), "Variable 'x' should be assigned the value 10.");
        }

        /// <summary>
        /// Verifies that REAL declaration syntax creates a <see cref="MyReal"/> command.
        /// </summary>
        [TestMethod]
        public void ParseProgram_RealLine_CreatesMyRealCommand()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            parser.ParseProgram("real x = 1.5");

            Assert.AreEqual(1, program.Commands.Count);
            Assert.IsInstanceOfType(program.Commands[0], typeof(MyReal));
        }

        /// <summary>
        /// Verifies that ARRAY declaration syntax creates a <see cref="MyArrayCommand"/> command.
        /// </summary>
        [TestMethod]
        public void ParseProgram_ArrayLine_CreatesMyArrayCommand()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            parser.ParseProgram("array nums 5");

            Assert.AreEqual(1, program.Commands.Count);
            Assert.IsInstanceOfType(program.Commands[0], typeof(MyArrayCommand));
        }

        /// <summary>
        /// Verifies that PEN command syntax creates a <see cref="MyPenColour"/> command.
        /// </summary>
        [TestMethod]
        public void ParseProgram_PenLine_CreatesMyPenColourCommand()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            parser.ParseProgram("pen 10,20,30");

            Assert.AreEqual(1, program.Commands.Count);
            Assert.IsInstanceOfType(program.Commands[0], typeof(MyPenColour));
        }

        [TestMethod]
        public void ParseProgram_PenLineWithInvalidParameterCount_ThrowsCommandException()
        {
            var canvas = new AppCanvas(640, 480);
            var factory = new AppCommandFactory();
            var program = new MyStoredProgram(canvas);
            var parser = new MyParser(factory, program);

            Assert.ThrowsException<CommandException>(() =>
            {
                parser.ParseProgram("pen 10,20");
            });
        }
    }
}