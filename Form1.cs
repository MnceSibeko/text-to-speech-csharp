using System;
using System.Windows.Forms;
using System.Speech.Synthesis;

namespace text_to_speech_csharp
{
    public partial class Form1 : Form
    {
        private SpeechSynthesizer synth = new SpeechSynthesizer();
        public Form1()
        {
            InitializeComponent();

            btnSpeak.Click += btnSpeak_Click;
            btnPause.Click += btnPause_Click;
            btnResume.Click += btnResume_Click;
        }

        private void btnSpeak_Click(object sender, EventArgs e)
        {
            synth.SpeakAsyncCancelAll();

            if (!string.IsNullOrWhiteSpace(txtInput.Text))
            {
                synth.SpeakAsync(txtInput.Text);
            }
            else
            {
                MessageBox.Show("Please enter some text to speak.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (synth.State == SynthesizerState.Speaking)
            {
                synth.Pause();
            }
        }

        private void btnResume_Click(object sender, EventArgs e)
        {
            if (synth.State == SynthesizerState.Paused)
            {
                synth.Resume();
            }
        }

        private void txtInput_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
