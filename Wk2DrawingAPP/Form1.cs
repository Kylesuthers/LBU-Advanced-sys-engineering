using System.Diagnostics;

namespace Wk2DrawingAPP
{
    public partial class Form1 : Form
    {
        Bitmap myBitmap;
        bool mouseDown = false;
        public Form1()
        {
            InitializeComponent();
            myBitmap = new Bitmap(640, 480);
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            Debug.WriteLine("Mouse Down");
            mouseDown = true;
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            Debug.WriteLine("Mouse Up");
            mouseDown = false;

        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (mouseDown == false)
                                return;
            Debug.WriteLine("mouse Move while mouse pressed");
            Graphics g = Graphics.FromImage(myBitmap);
            Pen p = new Pen(Color.Red, 10);
            g.DrawLine(p, e.X, e.Y, e.X + 1, e.Y + 1);
            p.Dispose();
            Refresh();


        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Pen p = new Pen(Color.MediumAquamarine, 10);   
            g.DrawEllipse(p, 10, 10, 100, 100);
            p.Dispose();
            g.DrawImageUnscaled(myBitmap, 0, 0);

        }
    }
}
