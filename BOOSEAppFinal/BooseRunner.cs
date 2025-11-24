using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using BOOSE;

namespace BOOSEAppFinal
{
    public partial class BooseRunner : Form
    {
        // BOOSE components
        AppCanvas canvas;
        CommandFactory Factory;
        StoredProgram Program;
        private IParser Parser;
        /// <summary>
        /// Initializes a new instance of the <see cref="BooseRunner"/> class.
        /// </summary>
        public BooseRunner()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Display BOOSE version info
            Debug.WriteLine(AboutBOOSE.about());

            canvas = new AppCanvas(640, 480); // create canvas
            canvas.Circle(50, true);
            canvas.Rect(50, 100, false);

            Factory = new AppCommandFactory(); // use your custom factory
            Program = new StoredProgram(canvas); // create stored program with canvas
            Parser = new MyParser(Factory, Program); // create parser with factory and program

        }

        private void runButton_Click(object sender, EventArgs e)
        {
            
            try
            {
                RunBooseProgram(programBox.Text); // pass the source code from the textbox
            }
            catch (Exception ex)
            {
                outputBox.Text = $"Error: {ex.Message}"; // display error in output box
                Debug.WriteLine(ex); // log error to debug output
            }
        }


        private void RunBooseProgram(string sourceCode)
        {
            outputBox.Clear();
            canvasBox.Image = null;

            try
            {
                // Fresh canvas for every run
                canvas = new AppCanvas(640, 480);

                // Build the BOOSE runtime
                Factory = new AppCommandFactory();
                Program = new StoredProgram(canvas);
                Parser = new MyParser(Factory, Program);

                // Parse and execute the program
                Parser.ParseProgram(sourceCode);
                Program.Run();

                // Display final drawing
                canvasBox.Image = (Image)canvas.getBitmap();
                outputBox.Text = "Program ran successfully!";
            }
            catch (CanvasException ex)
            {
                outputBox.Text = $"Drawing Error: {ex.Message}";
            }
            catch (CommandException ex)
            {
                outputBox.Text = $"Command Error: {ex.Message}";
            }
            catch (ParserException ex)
            {
                outputBox.Text = $"Parser Error: {ex.Message}";
            }
            catch (StoredProgramException ex)
            {
                outputBox.Text = $"Runtime Error: {ex.Message}";
            }
            catch (Exception ex)
            {
                outputBox.Text = $"Unexpected Error: {ex.Message}";
            }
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

        private void canvasBox_Click_1(object sender, EventArgs e)
        {

        }

        private void Form1_Paint(object sender, PaintEventArgs e) // to redraw the canvas when the form is repainted
        {
        }
    }
}
