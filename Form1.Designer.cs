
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
            trackSpeed = new TrackBar();
            label1 = new Label();
            btnRefresh = new Button();
            listView1 = new ListView();
            cmbVoices = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)trackSpeed).BeginInit();
            SuspendLayout();
            // 
            // btnSpeak
            // 
            btnSpeak.Location = new Point(180, 405);
            btnSpeak.Name = "btnSpeak";
            btnSpeak.Size = new Size(94, 29);
            btnSpeak.TabIndex = 1;
            btnSpeak.Text = "Speak";
            btnSpeak.UseVisualStyleBackColor = true;
            btnSpeak.Click += btnSpeak_Click;
            // 
            // btnPause
            // 
            btnPause.Location = new Point(321, 405);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(94, 29);
            btnPause.TabIndex = 2;
            btnPause.Text = "Pause";
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Click += btnPause_Click;
            // 
            // btnResume
            // 
            btnResume.Location = new Point(461, 405);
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
            txtInput.Size = new Size(397, 326);
            txtInput.TabIndex = 4;
            txtInput.TextChanged += txtInput_TextChanged;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(180, 460);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 5;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClearText
            // 
            btnClearText.Location = new Point(321, 460);
            btnClearText.Name = "btnClearText";
            btnClearText.Size = new Size(94, 29);
            btnClearText.TabIndex = 6;
            btnClearText.Text = "Clear";
            btnClearText.UseVisualStyleBackColor = true;
            btnClearText.Click += btnClearText_Click;
            // 
            // trackSpeed
            // 
            trackSpeed.LargeChange = 2;
            trackSpeed.Location = new Point(602, 74);
            trackSpeed.Minimum = -10;
            trackSpeed.Name = "trackSpeed";
            trackSpeed.Size = new Size(202, 56);
            trackSpeed.TabIndex = 7;
            trackSpeed.Scroll += trackSpeed_Scroll;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(653, 48);
            label1.Name = "label1";
            label1.Size = new Size(100, 20);
            label1.TabIndex = 8;
            label1.Text = "Adjust Speed:";
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(917, 59);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(94, 56);
            btnRefresh.TabIndex = 9;
            btnRefresh.Text = "⟳";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // listView1
            // 
            listView1.Location = new Point(602, 171);
            listView1.Name = "listView1";
            listView1.Size = new Size(202, 203);
            listView1.TabIndex = 10;
            listView1.UseCompatibleStateImageBehavior = false;
            // 
            // cmbVoices
            // 
            cmbVoices.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVoices.FormattingEnabled = true;
            cmbVoices.Location = new Point(602, 126);
            cmbVoices.Name = "cmbVoices";
            cmbVoices.Size = new Size(202, 28);
            cmbVoices.TabIndex = 11;
            cmbVoices.SelectedIndexChanged += cmbVoices_SelectedIndexChanged_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1085, 539);
            Controls.Add(cmbVoices);
            Controls.Add(listView1);
            Controls.Add(btnRefresh);
            Controls.Add(label1);
            Controls.Add(trackSpeed);
            Controls.Add(btnClearText);
            Controls.Add(btnSave);
            Controls.Add(txtInput);
            Controls.Add(btnResume);
            Controls.Add(btnPause);
            Controls.Add(btnSpeak);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)trackSpeed).EndInit();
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
        private TrackBar trackSpeed;
        private Label label1;
        private Button btnRefresh;
        private ListView listView1;
        private ComboBox cmbVoices;
    }
}
