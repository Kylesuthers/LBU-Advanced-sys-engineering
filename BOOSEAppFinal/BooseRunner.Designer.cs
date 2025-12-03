namespace BOOSEAppFinal
{
    partial class BooseRunner
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            programLabel = new Label();
            ProgramBox = new TextBox();
            OutputBox = new TextBox();
            RunButton = new Button();
            CanvasBox = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)CanvasBox).BeginInit();
            SuspendLayout();
            // 
            // programLabel
            // 
            programLabel.AutoSize = true;
            programLabel.Dock = DockStyle.Top;
            programLabel.Location = new Point(0, 0);
            programLabel.Name = "programLabel";
            programLabel.Size = new Size(10, 15);
            programLabel.TabIndex = 0;
            programLabel.Text = " ";
            // 
            // ProgramBox
            // 
            ProgramBox.Anchor = AnchorStyles.None;
            ProgramBox.BorderStyle = BorderStyle.FixedSingle;
            ProgramBox.Location = new Point(16, 12);
            ProgramBox.Multiline = true;
            ProgramBox.Name = "ProgramBox";
            ProgramBox.ScrollBars = ScrollBars.Vertical;
            ProgramBox.Size = new Size(168, 386);
            ProgramBox.TabIndex = 2;
            ProgramBox.Text = "Enter Commands Here!";
            ProgramBox.TextAlign = HorizontalAlignment.Center;
            // 
            // OutputBox
            // 
            OutputBox.Anchor = AnchorStyles.None;
            OutputBox.BackColor = Color.White;
            OutputBox.BorderStyle = BorderStyle.FixedSingle;
            OutputBox.Location = new Point(650, 12);
            OutputBox.Multiline = true;
            OutputBox.Name = "OutputBox";
            OutputBox.ReadOnly = true;
            OutputBox.ScrollBars = ScrollBars.Vertical;
            OutputBox.Size = new Size(97, 386);
            OutputBox.TabIndex = 3;
            OutputBox.Text = "OutPut";
            OutputBox.TextAlign = HorizontalAlignment.Center;
            // 
            // RunButton
            // 
            RunButton.Anchor = AnchorStyles.None;
            RunButton.BackColor = Color.Red;
            RunButton.Location = new Point(12, 410);
            RunButton.Name = "RunButton";
            RunButton.Size = new Size(168, 56);
            RunButton.TabIndex = 4;
            RunButton.Text = "RUN";
            RunButton.UseVisualStyleBackColor = false;
            RunButton.Click += RunButton_Click;
            // 
            // CanvasBox
            // 
            CanvasBox.Anchor = AnchorStyles.None;
            CanvasBox.BackColor = Color.White;
            CanvasBox.BorderStyle = BorderStyle.FixedSingle;
            CanvasBox.Location = new Point(199, 12);
            CanvasBox.Name = "CanvasBox";
            CanvasBox.Size = new Size(428, 386);
            CanvasBox.TabIndex = 5;
            CanvasBox.TabStop = false;
            CanvasBox.Click += CanvasBox_Click;
            // 
            // BooseRunner
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(759, 478);
            Controls.Add(CanvasBox);
            Controls.Add(RunButton);
            Controls.Add(OutputBox);
            Controls.Add(ProgramBox);
            Controls.Add(programLabel);
            Name = "BooseRunner";
            SizeGripStyle = SizeGripStyle.Hide;
            Text = "C3682966_BOOSE";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)CanvasBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label programLabel;
        private TextBox ProgramBox;
        private TextBox OutputBox;
        private Button RunButton;
        private PictureBox CanvasBox;
    }
}
