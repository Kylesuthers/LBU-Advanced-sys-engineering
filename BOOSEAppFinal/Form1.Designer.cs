namespace BOOSEAppFinal
{
    partial class Form1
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
            programlabel = new Label();
            outputLabel = new Label();
            programBox = new TextBox();
            outputBox = new TextBox();
            runButton = new Button();
            canvasBox = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)canvasBox).BeginInit();
            SuspendLayout();
            // 
            // programlabel
            // 
            programlabel.AutoSize = true;
            programlabel.Dock = DockStyle.Top;
            programlabel.Location = new Point(0, 0);
            programlabel.Name = "programlabel";
            programlabel.Size = new Size(84, 15);
            programlabel.TabIndex = 0;
            programlabel.Text = "Program Label";
            programlabel.Click += programlabel_Click;
            // 
            // outputLabel
            // 
            outputLabel.AutoSize = true;
            outputLabel.Dock = DockStyle.Bottom;
            outputLabel.Location = new Point(0, 435);
            outputLabel.Name = "outputLabel";
            outputLabel.Size = new Size(80, 15);
            outputLabel.TabIndex = 1;
            outputLabel.Text = "Output/Errors";
            // 
            // programBox
            // 
            programBox.Anchor = AnchorStyles.None;
            programBox.Location = new Point(12, 44);
            programBox.Multiline = true;
            programBox.Name = "programBox";
            programBox.ScrollBars = ScrollBars.Vertical;
            programBox.Size = new Size(137, 51);
            programBox.TabIndex = 2;
            programBox.Text = "input text";
            // 
            // outputBox
            // 
            outputBox.Anchor = AnchorStyles.None;
            outputBox.Location = new Point(665, 394);
            outputBox.Multiline = true;
            outputBox.Name = "outputBox";
            outputBox.ScrollBars = ScrollBars.Vertical;
            outputBox.Size = new Size(137, 44);
            outputBox.TabIndex = 3;
            outputBox.Text = "output text";
            outputBox.TextChanged += textBox2_TextChanged;
            // 
            // runButton
            // 
            runButton.Dock = DockStyle.Top;
            runButton.Location = new Point(0, 15);
            runButton.Name = "runButton";
            runButton.Size = new Size(814, 23);
            runButton.TabIndex = 4;
            runButton.Text = "RUN";
            runButton.UseVisualStyleBackColor = true;
            runButton.Click += button1_Click;
            // 
            // canvasBox
            // 
            canvasBox.Location = new Point(12, 101);
            canvasBox.Name = "canvasBox";
            canvasBox.Size = new Size(790, 287);
            canvasBox.TabIndex = 5;
            canvasBox.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(814, 450);
            Controls.Add(canvasBox);
            Controls.Add(runButton);
            Controls.Add(outputBox);
            Controls.Add(programBox);
            Controls.Add(outputLabel);
            Controls.Add(programlabel);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)canvasBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label programlabel;
        private Label outputLabel;
        private TextBox programBox;
        private TextBox outputBox;
        private Button runButton;
        private PictureBox canvasBox;
    }
}
