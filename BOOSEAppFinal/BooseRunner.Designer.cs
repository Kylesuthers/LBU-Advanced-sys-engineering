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
            outputLabel = new Label();
            programBox = new TextBox();
            outputBox = new TextBox();
            runButton = new Button();
            canvasBox = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)canvasBox).BeginInit();
            SuspendLayout();
            // 
            // programLabel
            // 
            programLabel.AutoSize = true;
            programLabel.Dock = DockStyle.Top;
            programLabel.Location = new Point(0, 0);
            programLabel.Name = "programLabel";
            programLabel.Size = new Size(84, 15);
            programLabel.TabIndex = 0;
            programLabel.Text = "Program Label";
            programLabel.Click += programLabel_Click;
            // 
            // outputLabel
            // 
            outputLabel.AutoSize = true;
            outputLabel.Location = new Point(695, 405);
            outputLabel.Name = "outputLabel";
            outputLabel.Size = new Size(80, 15);
            outputLabel.TabIndex = 1;
            outputLabel.Text = "Output/Errors";
            // 
            // programBox
            // 
            programBox.Anchor = AnchorStyles.None;
            programBox.BorderStyle = BorderStyle.FixedSingle;
            programBox.Location = new Point(12, 64);
            programBox.Multiline = true;
            programBox.Name = "programBox";
            programBox.ScrollBars = ScrollBars.Vertical;
            programBox.Size = new Size(137, 324);
            programBox.TabIndex = 2;
            programBox.Text = "Enter Commands Here!";
            programBox.TextAlign = HorizontalAlignment.Center;
            // 
            // outputBox
            // 
            outputBox.Anchor = AnchorStyles.None;
            outputBox.BackColor = Color.White;
            outputBox.BorderStyle = BorderStyle.FixedSingle;
            outputBox.Location = new Point(12, 405);
            outputBox.Multiline = true;
            outputBox.Name = "outputBox";
            outputBox.ReadOnly = true;
            outputBox.ScrollBars = ScrollBars.Vertical;
            outputBox.Size = new Size(779, 39);
            outputBox.TabIndex = 3;
            outputBox.Text = "OutPut Messages";
            outputBox.TextAlign = HorizontalAlignment.Center;
            outputBox.TextChanged += OutputBox_TextChanged_2;
            // 
            // runButton
            // 
            runButton.Anchor = AnchorStyles.None;
            runButton.BackColor = Color.Red;
            runButton.Location = new Point(12, 18);
            runButton.Name = "runButton";
            runButton.Size = new Size(137, 31);
            runButton.TabIndex = 4;
            runButton.Text = "RUN";
            runButton.UseVisualStyleBackColor = false;
            runButton.Click += runButton_Click;
            // 
            // canvasBox
            // 
            canvasBox.BackColor = Color.White;
            canvasBox.BorderStyle = BorderStyle.FixedSingle;
            canvasBox.Location = new Point(174, 18);
            canvasBox.Name = "canvasBox";
            canvasBox.Size = new Size(601, 370);
            canvasBox.TabIndex = 5;
            canvasBox.TabStop = false;
            canvasBox.Click += canvasBox_Click_1;
            // 
            // BooseRunner
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(814, 450);
            Controls.Add(canvasBox);
            Controls.Add(runButton);
            Controls.Add(outputBox);
            Controls.Add(programBox);
            Controls.Add(outputLabel);
            Controls.Add(programLabel);
            Name = "BooseRunner";
            SizeGripStyle = SizeGripStyle.Hide;
            Text = "Form1";
            Load += Form1_Load;
            Paint += Form1_Paint;
            ((System.ComponentModel.ISupportInitialize)canvasBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label programLabel;
        private Label outputLabel;
        private TextBox programBox;
        private TextBox outputBox;
        private Button runButton;
        private PictureBox canvasBox;
    }
}
