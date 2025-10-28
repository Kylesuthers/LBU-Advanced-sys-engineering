using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using BOOSE;

namespace BOOSEAppFinal
{
    public partial class Form1 : Form
    {

        AppCanvas canvas;
        CommandFactory Factory;
        StoredProgram Program;
        IParser Parser;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Debug.WriteLine(AboutBOOSE.about());

            canvas = new AppCanvas(640, 480);
            canvas.Circle(50, true);
            canvas.Rect(50, 100, false);
            
            Factory = new AppCommandFactory(); // use your custom factory
            Program = new StoredProgram(canvas);
            Parser = new Parser(Factory, Program);
            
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
            outputBox.Clear();

            try
            {
                // Create BOOSE components
                canvas = new AppCanvas(640, 480);
                Factory = new AppCommandFactory(); // use your custom factory
                Program = new StoredProgram(canvas);
                Parser = new Parser(Factory, Program);

                // Parse and run the program
                Parser.ParseProgram(sourceCode);
                Program.Run();

                // Show drawing on PictureBox
                canvasBox.Image = (Image)canvas.getBitmap(); // i believe this line is cause duplication issues in the drawing
                outputBox.Text = "Program ran successfully!";
                Debug.WriteLine("Program ran successfully.");
            }
            catch (Exception ex)
            {
                outputBox.Text = $"Error: {ex.Message}";
                Debug.WriteLine(ex);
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

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            //Graphics g = e.Graphics;
            //Bitmap b = (Bitmap)canvas.getBitmap();
            //g.DrawImage(b, 0, 0);
        }
    }
}
