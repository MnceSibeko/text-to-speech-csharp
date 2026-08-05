using System;
using System.IO;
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
            btnSave.Click += btnSave_Click;
        }

        // Speak/Play the audio out loud through my computer speakers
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

        // Pause the audio
        private void btnPause_Click(object sender, EventArgs e)
        {
            if (synth.State == SynthesizerState.Speaking)
            {
                synth.Pause();
            }
        }

        // If there is a pause, resume the audio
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

        // Save the audio file
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtInput.Text))
            {
                MessageBox.Show("Please enter some text to save.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Open a SaveFileDialog to allow the user to choose where to save the audio file
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "WAV files (*.wav)|*.wav|All files (*.*)|*.*";
                saveFileDialog.Title = "Save Speech as WAV File";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        synth.SetOutputToWaveFile(saveFileDialog.FileName);
                        synth.Speak(txtInput.Text);
                        synth.SetOutputToDefaultAudioDevice();
                        MessageBox.Show("Speech saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred while saving the speech: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnClearText_Click(object sender, EventArgs e)
        {
            if (synth.State == SynthesizerState.Speaking)
            {
                synth.Pause();
            }
            txtInput.Clear();
            MessageBox.Show("Text cleared.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
