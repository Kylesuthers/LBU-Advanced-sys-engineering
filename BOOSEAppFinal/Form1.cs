using BOOSE;
using System.Diagnostics;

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
            // Confirms the BOOSE DLL is correctly referenced
            Debug.WriteLine(AboutBOOSE.about());
        }
    }
}
