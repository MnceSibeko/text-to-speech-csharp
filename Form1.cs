using System;
using System.IO;
using System.Speech.Synthesis;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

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

            LoadInstalledVoices();

            synth.Rate = trackSpeed.Value;
        }

        // Speak/Play the audio out loud through my computer speakers
        private void btnSpeak_Click(object sender, EventArgs e)
        {
            synth.SpeakAsyncCancelAll();

            if (!string.IsNullOrWhiteSpace(txtInput.Text))
            {
                synth.Resume();
                synth.Rate = trackSpeed.Value;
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
                synth.Rate = trackSpeed.Value;
            }
        }

        private void txtInput_TextChanged(object sender, EventArgs e)
        {
            Console.WriteLine("New Text: " + txtInput.Text);
        }

        // Save the audio file
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInput.Text))
                return;

            // Open a SaveFileDialog to allow the user to choose where to save the audio file
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "WAV files (*.wav)|*.wav|All files (*.*)|*.*";
                saveFileDialog.Title = "Save Speech as WAV File";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (SpeechSynthesizer fileSynth = new SpeechSynthesizer())
                    {
                        fileSynth.Rate = trackSpeed.Value;
                        if (cmbVoices.SelectedItem != null)
                        {
                            fileSynth.SelectVoice(cmbVoices.SelectedItem.ToString());
                        }

                        fileSynth.SetOutputToWaveFile(saveFileDialog.FileName);

                        fileSynth.Speak(txtInput.Text);

                        fileSynth.SetOutputToNull();
                    }

                    MessageBox.Show("Audio saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void trackSpeed_Scroll(object sender, EventArgs e)
        {
            synth.Rate = trackSpeed.Value;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            btnSpeak_Click(sender, e);
        }

        private void LoadInstalledVoices()
        {
            cmbVoices.Items.Clear();

            // Fetch installed voices from the system
            foreach (InstalledVoice voice in synth.GetInstalledVoices())
            {
                VoiceInfo info = voice.VoiceInfo;
                if (voice.Enabled)
                {
                    cmbVoices.Items.Add(info.Name);
                }
            }

            // Set default selected item to the first voice found
            if (cmbVoices.Items.Count > 0)
            {
                cmbVoices.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("No installed speech voices were found on this system.",
                                "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void cmbVoices_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cmbVoices.SelectedItem != null)
            {
                string voiceName = cmbVoices.SelectedItem.ToString();

                // Set the active voice for playback
                synth.SelectVoice(voiceName);
            }
        }
    }
}
