using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Main window for running BOOSE programs.
    /// </summary>
    public partial class BooseRunner : Form
    {
        private readonly AppCanvas canvas;
        private readonly AppCommandFactory Factory;
        private readonly MyStoredProgram Program;
        private readonly MyParser Parser;

        /// <summary>
        /// Constructor creates ALL BOOSE objects.
        /// </summary>
        public BooseRunner()
        {
            InitializeComponent();

            // Get the canvas size from the PictureBox
            int w = CanvasBox.Width;
            int h = CanvasBox.Height;

            // Create BOOSE objects ONCE ONLY
            canvas = new AppCanvas(w, h);
            Factory = new AppCommandFactory();
            Program = new MyStoredProgram(canvas);
            Parser = new MyParser(Factory, Program);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Only display BOOSE version, no object creation here
            Debug.WriteLine(AboutBOOSE.about());
        }

        private void RunButton_Click(object sender, EventArgs e)
        {
            try
            {
                RunBooseProgram(ProgramBox.Text);
            }
            catch (StoredProgramException ex)
            {
                OutputBox.Text = $"Error: {ex.Message}";
            }
        }

        /// <summary>
        /// Runs  BOOSE program using existing BOOSE runtime (not recreated).
        /// </summary>
        private void RunBooseProgram(string sourceCode)
        {
            OutputBox.Clear();
            CanvasBox.Image = null;

            try
            {
                // Resize canvas if PictureBox changed since startup
                int w = CanvasBox.Width;
                int h = CanvasBox.Height;

                if (canvas.Width != w || canvas.Height != h)
                    canvas.Set(w, h);
                else
                    canvas.Reset();

                // Clear previous commands from program
                Program.ClearAll();
                MyVariables.Clear();

                // Parse & run
                Parser.ParseProgram(sourceCode);
                Program.Run();

                // Show drawing
                CanvasBox.Image = (Image)canvas.getBitmap();
                OutputBox.Text = Program.GetOutputText();
                if (string.IsNullOrWhiteSpace(OutputBox.Text))
                    OutputBox.Text = "Program ran successfully!";
            }
            catch (CanvasException ex) { OutputBox.Text = $"Drawing Error: {ex.Message}"; }
            catch (CommandException ex) { OutputBox.Text = $"Command Error: {ex.Message}"; }
            catch (ParserException ex) { OutputBox.Text = $"Parser Error: {ex.Message}"; }
            catch (StoredProgramException ex) { OutputBox.Text = $"Runtime Error: {ex.Message}"; }
            catch (Exception ex) { OutputBox.Text = $"Unexpected Error: {ex.Message}"; }
        }

        private void CanvasBox_Click(object sender, EventArgs e) { }
    }
}
