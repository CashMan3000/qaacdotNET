using System;
using System.Globalization;
using System.Windows.Forms;

namespace qaacdotNET
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void inputButton_Click(object sender, EventArgs e)
        {
            if (inputFileDialog.ShowDialog() == DialogResult.OK)
            {
                inputTextBox.Text = "\"" + inputFileDialog.FileName + "\"";
            }
        }

        private void outputButton_Click(object sender, EventArgs e)
        {
            if (outputFileDialog.ShowDialog() == DialogResult.OK)
            {
                outputTextBox.Text = "\"" + outputFileDialog.FileName + "\"";
            }

        }

        private void resampleCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (resamplingTextBox.Enabled == false)
            {
                resamplingTextBox.Enabled = true;
                resamplingLabel.Enabled = true;
                Program.Resample = true;
            }
            else
            {
                resamplingTextBox.Enabled = false;
                resamplingLabel.Enabled = false;
                Program.Resample = false;
            }
        }

        private void channelCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (channelTextBox.Enabled == false)
            {
                channelTextBox.Enabled = true;
                channelLabel.Enabled = true;
                Program.ChangeChannels = true;
            }
            else
            {
                channelTextBox.Enabled = false;
                channelLabel.Enabled = false;
                Program.ChangeChannels = false;
            }
        }

        private void constrainedVbrRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            bitrateLabel.Text = "Target Bitrate:";
            if (constrainedVbrRadioButton.Checked == true)
            {
                Program.EncodingMode = "cvbr";
            }
        }

        private void abrRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            bitrateLabel.Text = "Target Bitrate:";
            if (abrRadioButton.Checked == true)
            {
                Program.EncodingMode = "abr";
            }
        }

        private void cbrRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            bitrateLabel.Text = "Bitrate:";
            if (cbrRadioButton.Checked == true)
            {
                Program.EncodingMode = "cbr";
            }

        }

        private void TrueVbrRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            bitrateLabel.Text = "Target Quality:";
            if (TrueVbrRadioButton.Checked == true)
            {
                Program.EncodingMode = "tvbr";
            }
        }

        private void coverSelectButton_Click(object sender, EventArgs e)
        {
            if (coverFileDialog.ShowDialog() == DialogResult.OK)
            {
                coverPictureBox.ImageLocation = coverFileDialog.FileName;
                Program.CoverPath = "\"" + coverFileDialog.FileName + "\"";
            }
        }

        private void alacRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (alacRadioButton.Checked == true)
            {
                bitrateGroupBox.Enabled = false;
                encodingModeGroupBox.Enabled = false;
                Program.Codec = "alac";
            }
            else
            {
                bitrateGroupBox.Enabled = true;
                encodingModeGroupBox.Enabled = true;
            }
        }

        private void lcRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (lcRadioButton.Checked == true)
            {
                Program.Codec = "";
            }
        }

        private void heRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (heRadioButton.Checked == true)
            {
                Program.Codec = "he";
            }
        }

        private void rawRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (rawRadioButton.Checked == true)
            {
                Program.Codec = "adts";
            }
        }

        private void bitrateTextBox_TextChanged(object sender, EventArgs e)
        {
            if ((Int32.TryParse(bitrateTextBox.Text, out Program.Bitrate)) == false)
            {
                MessageBox.Show("Integer numbers only", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lowQualityRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (lowQualityRadioButton.Checked == true)
            {
                Program.EncodingQuality = 0;
            }
        }

        private void mediumQualityRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (mediumQualityRadioButton.Checked == true)
            {
                Program.EncodingQuality = 1;
            }
        }

        private void highQualityRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (highQualityRadioButton.Checked == true)
            {
                Program.EncodingQuality = 2;
                Console.WriteLine("sdfsdfsdf");
            }
        }

        private void resamplingTextBox_TextChanged(object sender, EventArgs e)
        {
            if ((Int32.TryParse(resamplingTextBox.Text, out Program.ResampleFrequency)) == false)
            {
                MessageBox.Show("Integer numbers only", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void channelTextBox_TextChanged(object sender, EventArgs e)
        {
            if ((Int32.TryParse(channelTextBox.Text, out Program.ChannelCount)) == false)
            {
                MessageBox.Show("Integer numbers only", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void keepMetadataCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (keepMetadataCheckBox.Checked == true)
            {
                Program.KeepMetadata = true;
            }
            else
            {
                Program.KeepMetadata = false;
            }
        }

        private void keepCoverCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (keepCoverCheckBox.Checked == true)
            {
                Program.KeepCover = true;
            }
            else
            {
                Program.KeepCover = false;
            }
        }

        private void titleMetadataTextBox_TextChanged(object sender, EventArgs e)
        {
            Program.Title = titleMetadataTextBox.Text;
        }

        private void artistMetadataTextBox_TextChanged(object sender, EventArgs e)
        {
            Program.Artist = artistMetadataTextBox.Text;
        }

        private void albumMetadataTextBox_TextChanged(object sender, EventArgs e)
        {
            Program.Album = albumMetadataTextBox.Text;
        }

        private void trackMetadataTextBox_TextChanged(object sender, EventArgs e)
        {
            if ((Int32.TryParse(trackMetadataTextBox.Text, out Program.Track)) == false)
            {
                MessageBox.Show("Integer numbers only", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void genreMetadataTextBox_TextChanged(object sender, EventArgs e)
        {
            Program.Genre = genreMetadataTextBox.Text;
        }

        private void inputTextBox_TextChanged(object sender, EventArgs e)
        {
            Program.InputFile = inputTextBox.Text;
        }

        private void outputTextBox_TextChanged(object sender, EventArgs e)
        {
            Program.OutputFile = outputTextBox.Text;
        }

        private void getCommandButton_Click(object sender, EventArgs e)
        {
            if (Program.Validate() == false)
            {
                MessageBox.Show("Failed to generate command", "Command Line", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("qaac " + Program.GetArgs(), "Command Line", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            if (Program.Validate() == false)
            {
                MessageBox.Show("Failed to execute", "Command Line", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                Program.Execute();
            }
        }
    }
}