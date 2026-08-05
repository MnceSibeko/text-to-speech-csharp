
namespace text_to_speech_csharp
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
            btnSpeak = new Button();
            btnPause = new Button();
            btnResume = new Button();
            txtInput = new TextBox();
            btnSave = new Button();
            btnClearText = new Button();
            SuspendLayout();
            // 
            // btnSpeak
            // 
            btnSpeak.Location = new Point(179, 270);
            btnSpeak.Name = "btnSpeak";
            btnSpeak.Size = new Size(94, 29);
            btnSpeak.TabIndex = 1;
            btnSpeak.Text = "Speak";
            btnSpeak.UseVisualStyleBackColor = true;
            btnSpeak.Click += btnSpeak_Click;
            // 
            // btnPause
            // 
            btnPause.Location = new Point(320, 270);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(94, 29);
            btnPause.TabIndex = 2;
            btnPause.Text = "Pause";
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Click += btnPause_Click;
            // 
            // btnResume
            // 
            btnResume.Location = new Point(460, 270);
            btnResume.Name = "btnResume";
            btnResume.Size = new Size(94, 29);
            btnResume.TabIndex = 3;
            btnResume.Text = "Resume";
            btnResume.UseVisualStyleBackColor = true;
            btnResume.Click += btnResume_Click;
            // 
            // txtInput
            // 
            txtInput.Location = new Point(166, 48);
            txtInput.Multiline = true;
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(397, 195);
            txtInput.TabIndex = 4;
            txtInput.TextChanged += txtInput_TextChanged;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(179, 325);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 5;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClearText
            // 
            btnClearText.Location = new Point(320, 325);
            btnClearText.Name = "btnClearText";
            btnClearText.Size = new Size(94, 29);
            btnClearText.TabIndex = 6;
            btnClearText.Text = "Clear";
            btnClearText.UseVisualStyleBackColor = true;
            btnClearText.Click += btnClearText_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnClearText);
            Controls.Add(btnSave);
            Controls.Add(txtInput);
            Controls.Add(btnResume);
            Controls.Add(btnPause);
            Controls.Add(btnSpeak);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion
        private Button btnSpeak;
        private Button btnPause;
        private Button btnResume;
        private TextBox txtInput;
        private Button btnSave;
        private Button btnClearText;
    }
}
