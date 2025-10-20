using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using BOOSE;

namespace BOOSEAppFinal
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Debug.WriteLine(AboutBOOSE.about());
        }

        private void runButton_Click(object sender, EventArgs e)
        {
            try
            {
                RunBooseProgram(programBox.Text);
            }
                catch (Exception ex)
            {
               outputBox.Text = $"Error: {ex.Message}";
               Debug.WriteLine(ex);
            }
        }


        private void RunBooseProgram(string sourceCode)
        {
            // Clear previous output and drawing
            outputBox.Clear();
            canvasBox.Refresh();

            // Compiles and runs BOOSE code
            var factory = new CommandFactory();         // Factory that makes commands
            var canvas = new Canvas();                  // Drawing surface
            var program = new StoredProgram(canvas);    // Holds all commands
            var parser = new Parser(factory, program);  // Builds commands into the program

            // Parse the BOOSE code
            parser.ParseProgram(sourceCode);            // Correct method from docs

            // Run the program and execute all commands
            program.Run();

            // Notify successful run to outputBox
            outputBox.Text = "Program ran successfully!";
            Debug.WriteLine("Program ran successfully.");
        }



       
        private void programBox_TextChanged(object sender, EventArgs e) { }
        private void canvasBox_Click(object sender, EventArgs e) { }
        private void outputBox_TextChanged(object sender, EventArgs e) { }
        private void programLabel_Click(object sender, EventArgs e) { }

        private void outputBox_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void OutputBox_TextChanged_2(object sender, EventArgs e)
        {

        }
    }
}
