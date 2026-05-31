namespace qaacdotNET
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.inputFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.startButton = new System.Windows.Forms.Button();
            this.titleLabel = new System.Windows.Forms.Label();
            this.copyrightLabel = new System.Windows.Forms.Label();
            this.inputTextBox = new System.Windows.Forms.TextBox();
            this.inputLabel = new System.Windows.Forms.Label();
            this.inputButton = new System.Windows.Forms.Button();
            this.outputLabel = new System.Windows.Forms.Label();
            this.outputTextBox = new System.Windows.Forms.TextBox();
            this.outputButton = new System.Windows.Forms.Button();
            this.outputFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.encodingModeGroupBox = new System.Windows.Forms.GroupBox();
            this.cbrRadioButton = new System.Windows.Forms.RadioButton();
            this.abrRadioButton = new System.Windows.Forms.RadioButton();
            this.constrainedVbrRadioButton = new System.Windows.Forms.RadioButton();
            this.TrueVbrRadioButton = new System.Windows.Forms.RadioButton();
            this.codecGroupBox = new System.Windows.Forms.GroupBox();
            this.rawRadioButton = new System.Windows.Forms.RadioButton();
            this.alacRadioButton = new System.Windows.Forms.RadioButton();
            this.heRadioButton = new System.Windows.Forms.RadioButton();
            this.lcRadioButton = new System.Windows.Forms.RadioButton();
            this.processingGroupBox = new System.Windows.Forms.GroupBox();
            this.channelTextBox = new System.Windows.Forms.TextBox();
            this.channelLabel = new System.Windows.Forms.Label();
            this.channelCheckBox = new System.Windows.Forms.CheckBox();
            this.resampleCheckBox = new System.Windows.Forms.CheckBox();
            this.resamplingTextBox = new System.Windows.Forms.TextBox();
            this.resamplingLabel = new System.Windows.Forms.Label();
            this.bitrateGroupBox = new System.Windows.Forms.GroupBox();
            this.highQualityRadioButton = new System.Windows.Forms.RadioButton();
            this.mediumQualityRadioButton = new System.Windows.Forms.RadioButton();
            this.lowQualityRadioButton = new System.Windows.Forms.RadioButton();
            this.qualityLabel = new System.Windows.Forms.Label();
            this.bitrateTextBox = new System.Windows.Forms.TextBox();
            this.bitrateLabel = new System.Windows.Forms.Label();
            this.metadataGroupBox = new System.Windows.Forms.GroupBox();
            this.newMetadataGroupBox = new System.Windows.Forms.GroupBox();
            this.coverSelectButton = new System.Windows.Forms.Button();
            this.coverMetadataLabel = new System.Windows.Forms.Label();
            this.coverPictureBox = new System.Windows.Forms.PictureBox();
            this.genreMetadataTextBox = new System.Windows.Forms.TextBox();
            this.trackMetadataTextBox = new System.Windows.Forms.TextBox();
            this.titleMetadataTextBox = new System.Windows.Forms.TextBox();
            this.artistMetadataTextBox = new System.Windows.Forms.TextBox();
            this.albumMetadataTextBox = new System.Windows.Forms.TextBox();
            this.genreMetadataLabel = new System.Windows.Forms.Label();
            this.trackMetadataLabel = new System.Windows.Forms.Label();
            this.albumMetadataLabel = new System.Windows.Forms.Label();
            this.artistMetadataLabel = new System.Windows.Forms.Label();
            this.titleMetadataLabel = new System.Windows.Forms.Label();
            this.keepCoverCheckBox = new System.Windows.Forms.CheckBox();
            this.keepMetadataCheckBox = new System.Windows.Forms.CheckBox();
            this.coverFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.getCommandButton = new System.Windows.Forms.Button();
            this.encodingModeGroupBox.SuspendLayout();
            this.codecGroupBox.SuspendLayout();
            this.processingGroupBox.SuspendLayout();
            this.bitrateGroupBox.SuspendLayout();
            this.metadataGroupBox.SuspendLayout();
            this.newMetadataGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.coverPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // inputFileDialog
            // 
            this.inputFileDialog.InitialDirectory = "%USERPROFILE%";
            // 
            // startButton
            // 
            this.startButton.Location = new System.Drawing.Point(501, 345);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(75, 23);
            this.startButton.TabIndex = 0;
            this.startButton.Text = "Start";
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Click += new System.EventHandler(this.startButton_Click);
            // 
            // titleLabel
            // 
            this.titleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.Location = new System.Drawing.Point(12, 9);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(115, 27);
            this.titleLabel.TabIndex = 1;
            this.titleLabel.Text = "qaac.NET";
            // 
            // copyrightLabel
            // 
            this.copyrightLabel.Location = new System.Drawing.Point(18, 350);
            this.copyrightLabel.Name = "copyrightLabel";
            this.copyrightLabel.Size = new System.Drawing.Size(115, 23);
            this.copyrightLabel.TabIndex = 2;
            this.copyrightLabel.Text = "© Thomas Cash 2026";
            // 
            // inputTextBox
            // 
            this.inputTextBox.Location = new System.Drawing.Point(79, 39);
            this.inputTextBox.Name = "inputTextBox";
            this.inputTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.inputTextBox.Size = new System.Drawing.Size(416, 20);
            this.inputTextBox.TabIndex = 3;
            this.inputTextBox.Text = "Enter path or select with explorer...";
            this.inputTextBox.TextChanged += new System.EventHandler(this.inputTextBox_TextChanged);
            // 
            // inputLabel
            // 
            this.inputLabel.Location = new System.Drawing.Point(12, 42);
            this.inputLabel.Name = "inputLabel";
            this.inputLabel.Size = new System.Drawing.Size(51, 23);
            this.inputLabel.TabIndex = 4;
            this.inputLabel.Text = "Input File";
            // 
            // inputButton
            // 
            this.inputButton.Location = new System.Drawing.Point(501, 37);
            this.inputButton.Name = "inputButton";
            this.inputButton.Size = new System.Drawing.Size(75, 23);
            this.inputButton.TabIndex = 5;
            this.inputButton.Text = "Select";
            this.inputButton.UseVisualStyleBackColor = true;
            this.inputButton.Click += new System.EventHandler(this.inputButton_Click);
            // 
            // outputLabel
            // 
            this.outputLabel.Location = new System.Drawing.Point(12, 65);
            this.outputLabel.Name = "outputLabel";
            this.outputLabel.Size = new System.Drawing.Size(61, 23);
            this.outputLabel.TabIndex = 6;
            this.outputLabel.Text = "Output File";
            // 
            // outputTextBox
            // 
            this.outputTextBox.Location = new System.Drawing.Point(79, 62);
            this.outputTextBox.Name = "outputTextBox";
            this.outputTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.outputTextBox.Size = new System.Drawing.Size(416, 20);
            this.outputTextBox.TabIndex = 7;
            this.outputTextBox.Text = "Enter path or select with explorer...";
            this.outputTextBox.TextChanged += new System.EventHandler(this.outputTextBox_TextChanged);
            // 
            // outputButton
            // 
            this.outputButton.Location = new System.Drawing.Point(501, 60);
            this.outputButton.Name = "outputButton";
            this.outputButton.Size = new System.Drawing.Size(75, 23);
            this.outputButton.TabIndex = 8;
            this.outputButton.Text = "Select";
            this.outputButton.UseVisualStyleBackColor = true;
            this.outputButton.Click += new System.EventHandler(this.outputButton_Click);
            // 
            // outputFileDialog
            // 
            this.outputFileDialog.DefaultExt = "m4a";
            this.outputFileDialog.Filter = resources.GetString("outputFileDialog.Filter");
            // 
            // encodingModeGroupBox
            // 
            this.encodingModeGroupBox.Controls.Add(this.cbrRadioButton);
            this.encodingModeGroupBox.Controls.Add(this.abrRadioButton);
            this.encodingModeGroupBox.Controls.Add(this.constrainedVbrRadioButton);
            this.encodingModeGroupBox.Controls.Add(this.TrueVbrRadioButton);
            this.encodingModeGroupBox.Location = new System.Drawing.Point(107, 91);
            this.encodingModeGroupBox.Name = "encodingModeGroupBox";
            this.encodingModeGroupBox.Size = new System.Drawing.Size(115, 136);
            this.encodingModeGroupBox.TabIndex = 9;
            this.encodingModeGroupBox.TabStop = false;
            this.encodingModeGroupBox.Text = "Encoding Mode";
            // 
            // cbrRadioButton
            // 
            this.cbrRadioButton.Location = new System.Drawing.Point(6, 79);
            this.cbrRadioButton.Name = "cbrRadioButton";
            this.cbrRadioButton.Size = new System.Drawing.Size(88, 24);
            this.cbrRadioButton.TabIndex = 3;
            this.cbrRadioButton.Text = "CBR";
            this.cbrRadioButton.UseVisualStyleBackColor = true;
            this.cbrRadioButton.CheckedChanged += new System.EventHandler(this.cbrRadioButton_CheckedChanged);
            // 
            // abrRadioButton
            // 
            this.abrRadioButton.Location = new System.Drawing.Point(6, 106);
            this.abrRadioButton.Name = "abrRadioButton";
            this.abrRadioButton.Size = new System.Drawing.Size(88, 24);
            this.abrRadioButton.TabIndex = 2;
            this.abrRadioButton.Text = "ABR";
            this.abrRadioButton.UseVisualStyleBackColor = true;
            this.abrRadioButton.CheckedChanged += new System.EventHandler(this.abrRadioButton_CheckedChanged);
            // 
            // constrainedVbrRadioButton
            // 
            this.constrainedVbrRadioButton.Checked = true;
            this.constrainedVbrRadioButton.Location = new System.Drawing.Point(6, 19);
            this.constrainedVbrRadioButton.Name = "constrainedVbrRadioButton";
            this.constrainedVbrRadioButton.Size = new System.Drawing.Size(106, 24);
            this.constrainedVbrRadioButton.TabIndex = 1;
            this.constrainedVbrRadioButton.TabStop = true;
            this.constrainedVbrRadioButton.Text = "Constrained VBR";
            this.constrainedVbrRadioButton.UseVisualStyleBackColor = true;
            this.constrainedVbrRadioButton.CheckedChanged += new System.EventHandler(this.constrainedVbrRadioButton_CheckedChanged);
            // 
            // TrueVbrRadioButton
            // 
            this.TrueVbrRadioButton.Location = new System.Drawing.Point(6, 49);
            this.TrueVbrRadioButton.Name = "TrueVbrRadioButton";
            this.TrueVbrRadioButton.Size = new System.Drawing.Size(88, 24);
            this.TrueVbrRadioButton.TabIndex = 0;
            this.TrueVbrRadioButton.Text = "True VBR";
            this.TrueVbrRadioButton.UseVisualStyleBackColor = true;
            this.TrueVbrRadioButton.CheckedChanged += new System.EventHandler(this.TrueVbrRadioButton_CheckedChanged);
            // 
            // codecGroupBox
            // 
            this.codecGroupBox.Controls.Add(this.rawRadioButton);
            this.codecGroupBox.Controls.Add(this.alacRadioButton);
            this.codecGroupBox.Controls.Add(this.heRadioButton);
            this.codecGroupBox.Controls.Add(this.lcRadioButton);
            this.codecGroupBox.Location = new System.Drawing.Point(12, 91);
            this.codecGroupBox.Name = "codecGroupBox";
            this.codecGroupBox.Size = new System.Drawing.Size(89, 136);
            this.codecGroupBox.TabIndex = 10;
            this.codecGroupBox.TabStop = false;
            this.codecGroupBox.Text = "Codec";
            // 
            // rawRadioButton
            // 
            this.rawRadioButton.Location = new System.Drawing.Point(6, 106);
            this.rawRadioButton.Name = "rawRadioButton";
            this.rawRadioButton.Size = new System.Drawing.Size(77, 24);
            this.rawRadioButton.TabIndex = 3;
            this.rawRadioButton.TabStop = true;
            this.rawRadioButton.Text = "Raw AAC";
            this.rawRadioButton.UseVisualStyleBackColor = true;
            this.rawRadioButton.CheckedChanged += new System.EventHandler(this.rawRadioButton_CheckedChanged);
            // 
            // alacRadioButton
            // 
            this.alacRadioButton.Location = new System.Drawing.Point(6, 79);
            this.alacRadioButton.Name = "alacRadioButton";
            this.alacRadioButton.Size = new System.Drawing.Size(64, 24);
            this.alacRadioButton.TabIndex = 2;
            this.alacRadioButton.TabStop = true;
            this.alacRadioButton.Text = "ALAC";
            this.alacRadioButton.UseVisualStyleBackColor = true;
            this.alacRadioButton.CheckedChanged += new System.EventHandler(this.alacRadioButton_CheckedChanged);
            // 
            // heRadioButton
            // 
            this.heRadioButton.Location = new System.Drawing.Point(6, 49);
            this.heRadioButton.Name = "heRadioButton";
            this.heRadioButton.Size = new System.Drawing.Size(77, 24);
            this.heRadioButton.TabIndex = 1;
            this.heRadioButton.TabStop = true;
            this.heRadioButton.Text = "HE-AAC";
            this.heRadioButton.UseVisualStyleBackColor = true;
            this.heRadioButton.CheckedChanged += new System.EventHandler(this.heRadioButton_CheckedChanged);
            // 
            // lcRadioButton
            // 
            this.lcRadioButton.Checked = true;
            this.lcRadioButton.Location = new System.Drawing.Point(6, 19);
            this.lcRadioButton.Name = "lcRadioButton";
            this.lcRadioButton.Size = new System.Drawing.Size(77, 24);
            this.lcRadioButton.TabIndex = 0;
            this.lcRadioButton.TabStop = true;
            this.lcRadioButton.Text = "LC-AAC";
            this.lcRadioButton.UseVisualStyleBackColor = true;
            this.lcRadioButton.CheckedChanged += new System.EventHandler(this.lcRadioButton_CheckedChanged);
            // 
            // processingGroupBox
            // 
            this.processingGroupBox.Controls.Add(this.channelTextBox);
            this.processingGroupBox.Controls.Add(this.channelLabel);
            this.processingGroupBox.Controls.Add(this.channelCheckBox);
            this.processingGroupBox.Controls.Add(this.resampleCheckBox);
            this.processingGroupBox.Controls.Add(this.resamplingTextBox);
            this.processingGroupBox.Controls.Add(this.resamplingLabel);
            this.processingGroupBox.Location = new System.Drawing.Point(406, 91);
            this.processingGroupBox.Name = "processingGroupBox";
            this.processingGroupBox.Size = new System.Drawing.Size(170, 136);
            this.processingGroupBox.TabIndex = 11;
            this.processingGroupBox.TabStop = false;
            this.processingGroupBox.Text = "Processing";
            // 
            // channelTextBox
            // 
            this.channelTextBox.Enabled = false;
            this.channelTextBox.Location = new System.Drawing.Point(106, 109);
            this.channelTextBox.Name = "channelTextBox";
            this.channelTextBox.Size = new System.Drawing.Size(58, 20);
            this.channelTextBox.TabIndex = 6;
            this.channelTextBox.TextChanged += new System.EventHandler(this.channelTextBox_TextChanged);
            // 
            // channelLabel
            // 
            this.channelLabel.Enabled = false;
            this.channelLabel.Location = new System.Drawing.Point(6, 112);
            this.channelLabel.Name = "channelLabel";
            this.channelLabel.Size = new System.Drawing.Size(110, 15);
            this.channelLabel.TabIndex = 5;
            this.channelLabel.Text = "Number of Channels";
            // 
            // channelCheckBox
            // 
            this.channelCheckBox.Location = new System.Drawing.Point(6, 80);
            this.channelCheckBox.Name = "channelCheckBox";
            this.channelCheckBox.Size = new System.Drawing.Size(146, 24);
            this.channelCheckBox.TabIndex = 4;
            this.channelCheckBox.Text = "Change Channels";
            this.channelCheckBox.UseVisualStyleBackColor = true;
            this.channelCheckBox.CheckedChanged += new System.EventHandler(this.channelCheckBox_CheckedChanged);
            // 
            // resampleCheckBox
            // 
            this.resampleCheckBox.Location = new System.Drawing.Point(6, 20);
            this.resampleCheckBox.Name = "resampleCheckBox";
            this.resampleCheckBox.Size = new System.Drawing.Size(104, 24);
            this.resampleCheckBox.TabIndex = 3;
            this.resampleCheckBox.Text = "Resample";
            this.resampleCheckBox.UseVisualStyleBackColor = true;
            this.resampleCheckBox.CheckedChanged += new System.EventHandler(this.resampleCheckBox_CheckedChanged);
            // 
            // resamplingTextBox
            // 
            this.resamplingTextBox.Enabled = false;
            this.resamplingTextBox.Location = new System.Drawing.Point(72, 52);
            this.resamplingTextBox.Name = "resamplingTextBox";
            this.resamplingTextBox.Size = new System.Drawing.Size(92, 20);
            this.resamplingTextBox.TabIndex = 2;
            this.resamplingTextBox.TextChanged += new System.EventHandler(this.resamplingTextBox_TextChanged);
            // 
            // resamplingLabel
            // 
            this.resamplingLabel.Enabled = false;
            this.resamplingLabel.Location = new System.Drawing.Point(0, 55);
            this.resamplingLabel.Name = "resamplingLabel";
            this.resamplingLabel.Size = new System.Drawing.Size(100, 15);
            this.resamplingLabel.TabIndex = 1;
            this.resamplingLabel.Text = "Sample Rate";
            // 
            // bitrateGroupBox
            // 
            this.bitrateGroupBox.Controls.Add(this.highQualityRadioButton);
            this.bitrateGroupBox.Controls.Add(this.mediumQualityRadioButton);
            this.bitrateGroupBox.Controls.Add(this.lowQualityRadioButton);
            this.bitrateGroupBox.Controls.Add(this.qualityLabel);
            this.bitrateGroupBox.Controls.Add(this.bitrateTextBox);
            this.bitrateGroupBox.Controls.Add(this.bitrateLabel);
            this.bitrateGroupBox.Location = new System.Drawing.Point(228, 91);
            this.bitrateGroupBox.Name = "bitrateGroupBox";
            this.bitrateGroupBox.Size = new System.Drawing.Size(172, 136);
            this.bitrateGroupBox.TabIndex = 12;
            this.bitrateGroupBox.TabStop = false;
            this.bitrateGroupBox.Text = "Bitrate";
            // 
            // highQualityRadioButton
            // 
            this.highQualityRadioButton.Checked = true;
            this.highQualityRadioButton.Location = new System.Drawing.Point(97, 106);
            this.highQualityRadioButton.Name = "highQualityRadioButton";
            this.highQualityRadioButton.Size = new System.Drawing.Size(55, 24);
            this.highQualityRadioButton.TabIndex = 5;
            this.highQualityRadioButton.TabStop = true;
            this.highQualityRadioButton.Text = "High";
            this.highQualityRadioButton.UseVisualStyleBackColor = true;
            this.highQualityRadioButton.CheckedChanged += new System.EventHandler(this.highQualityRadioButton_CheckedChanged);
            // 
            // mediumQualityRadioButton
            // 
            this.mediumQualityRadioButton.Location = new System.Drawing.Point(97, 79);
            this.mediumQualityRadioButton.Name = "mediumQualityRadioButton";
            this.mediumQualityRadioButton.Size = new System.Drawing.Size(70, 24);
            this.mediumQualityRadioButton.TabIndex = 4;
            this.mediumQualityRadioButton.Text = "Medium";
            this.mediumQualityRadioButton.UseVisualStyleBackColor = true;
            this.mediumQualityRadioButton.CheckedChanged += new System.EventHandler(this.mediumQualityRadioButton_CheckedChanged);
            // 
            // lowQualityRadioButton
            // 
            this.lowQualityRadioButton.Location = new System.Drawing.Point(97, 49);
            this.lowQualityRadioButton.Name = "lowQualityRadioButton";
            this.lowQualityRadioButton.Size = new System.Drawing.Size(47, 24);
            this.lowQualityRadioButton.TabIndex = 3;
            this.lowQualityRadioButton.Text = "Low";
            this.lowQualityRadioButton.UseVisualStyleBackColor = true;
            this.lowQualityRadioButton.CheckedChanged += new System.EventHandler(this.lowQualityRadioButton_CheckedChanged);
            // 
            // qualityLabel
            // 
            this.qualityLabel.Location = new System.Drawing.Point(6, 55);
            this.qualityLabel.Name = "qualityLabel";
            this.qualityLabel.Size = new System.Drawing.Size(100, 23);
            this.qualityLabel.TabIndex = 2;
            this.qualityLabel.Text = "Encoding Quality:";
            // 
            // bitrateTextBox
            // 
            this.bitrateTextBox.Location = new System.Drawing.Point(79, 22);
            this.bitrateTextBox.Name = "bitrateTextBox";
            this.bitrateTextBox.Size = new System.Drawing.Size(87, 20);
            this.bitrateTextBox.TabIndex = 1;
            this.bitrateTextBox.TextChanged += new System.EventHandler(this.bitrateTextBox_TextChanged);
            // 
            // bitrateLabel
            // 
            this.bitrateLabel.Location = new System.Drawing.Point(6, 25);
            this.bitrateLabel.Name = "bitrateLabel";
            this.bitrateLabel.Size = new System.Drawing.Size(100, 23);
            this.bitrateLabel.TabIndex = 0;
            this.bitrateLabel.Text = "Target Bitrate:";
            // 
            // metadataGroupBox
            // 
            this.metadataGroupBox.Controls.Add(this.newMetadataGroupBox);
            this.metadataGroupBox.Controls.Add(this.keepCoverCheckBox);
            this.metadataGroupBox.Controls.Add(this.keepMetadataCheckBox);
            this.metadataGroupBox.Location = new System.Drawing.Point(12, 233);
            this.metadataGroupBox.Name = "metadataGroupBox";
            this.metadataGroupBox.Size = new System.Drawing.Size(564, 106);
            this.metadataGroupBox.TabIndex = 13;
            this.metadataGroupBox.TabStop = false;
            this.metadataGroupBox.Text = "Metadata/Tags";
            // 
            // newMetadataGroupBox
            // 
            this.newMetadataGroupBox.Controls.Add(this.coverSelectButton);
            this.newMetadataGroupBox.Controls.Add(this.coverMetadataLabel);
            this.newMetadataGroupBox.Controls.Add(this.coverPictureBox);
            this.newMetadataGroupBox.Controls.Add(this.genreMetadataTextBox);
            this.newMetadataGroupBox.Controls.Add(this.trackMetadataTextBox);
            this.newMetadataGroupBox.Controls.Add(this.titleMetadataTextBox);
            this.newMetadataGroupBox.Controls.Add(this.artistMetadataTextBox);
            this.newMetadataGroupBox.Controls.Add(this.albumMetadataTextBox);
            this.newMetadataGroupBox.Controls.Add(this.genreMetadataLabel);
            this.newMetadataGroupBox.Controls.Add(this.trackMetadataLabel);
            this.newMetadataGroupBox.Controls.Add(this.albumMetadataLabel);
            this.newMetadataGroupBox.Controls.Add(this.artistMetadataLabel);
            this.newMetadataGroupBox.Controls.Add(this.titleMetadataLabel);
            this.newMetadataGroupBox.Location = new System.Drawing.Point(116, 19);
            this.newMetadataGroupBox.Name = "newMetadataGroupBox";
            this.newMetadataGroupBox.Size = new System.Drawing.Size(442, 83);
            this.newMetadataGroupBox.TabIndex = 2;
            this.newMetadataGroupBox.TabStop = false;
            this.newMetadataGroupBox.Text = "New Metadata (WILL OVERWRITE)";
            // 
            // coverSelectButton
            // 
            this.coverSelectButton.Location = new System.Drawing.Point(303, 37);
            this.coverSelectButton.Name = "coverSelectButton";
            this.coverSelectButton.Size = new System.Drawing.Size(64, 23);
            this.coverSelectButton.TabIndex = 12;
            this.coverSelectButton.Text = "Select";
            this.coverSelectButton.UseVisualStyleBackColor = true;
            this.coverSelectButton.Click += new System.EventHandler(this.coverSelectButton_Click);
            // 
            // coverMetadataLabel
            // 
            this.coverMetadataLabel.Location = new System.Drawing.Point(303, 22);
            this.coverMetadataLabel.Name = "coverMetadataLabel";
            this.coverMetadataLabel.Size = new System.Drawing.Size(39, 17);
            this.coverMetadataLabel.TabIndex = 11;
            this.coverMetadataLabel.Text = "Cover";
            // 
            // coverPictureBox
            // 
            this.coverPictureBox.Location = new System.Drawing.Point(373, 13);
            this.coverPictureBox.Name = "coverPictureBox";
            this.coverPictureBox.Size = new System.Drawing.Size(64, 64);
            this.coverPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.coverPictureBox.TabIndex = 10;
            this.coverPictureBox.TabStop = false;
            // 
            // genreMetadataTextBox
            // 
            this.genreMetadataTextBox.Location = new System.Drawing.Point(197, 39);
            this.genreMetadataTextBox.Name = "genreMetadataTextBox";
            this.genreMetadataTextBox.Size = new System.Drawing.Size(100, 20);
            this.genreMetadataTextBox.TabIndex = 9;
            this.genreMetadataTextBox.TextChanged += new System.EventHandler(this.genreMetadataTextBox_TextChanged);
            // 
            // trackMetadataTextBox
            // 
            this.trackMetadataTextBox.Location = new System.Drawing.Point(197, 19);
            this.trackMetadataTextBox.Name = "trackMetadataTextBox";
            this.trackMetadataTextBox.Size = new System.Drawing.Size(100, 20);
            this.trackMetadataTextBox.TabIndex = 8;
            this.trackMetadataTextBox.TextChanged += new System.EventHandler(this.trackMetadataTextBox_TextChanged);
            // 
            // titleMetadataTextBox
            // 
            this.titleMetadataTextBox.Location = new System.Drawing.Point(56, 19);
            this.titleMetadataTextBox.Name = "titleMetadataTextBox";
            this.titleMetadataTextBox.Size = new System.Drawing.Size(100, 20);
            this.titleMetadataTextBox.TabIndex = 7;
            this.titleMetadataTextBox.TextChanged += new System.EventHandler(this.titleMetadataTextBox_TextChanged);
            // 
            // artistMetadataTextBox
            // 
            this.artistMetadataTextBox.Location = new System.Drawing.Point(56, 39);
            this.artistMetadataTextBox.Name = "artistMetadataTextBox";
            this.artistMetadataTextBox.Size = new System.Drawing.Size(100, 20);
            this.artistMetadataTextBox.TabIndex = 6;
            this.artistMetadataTextBox.TextChanged += new System.EventHandler(this.artistMetadataTextBox_TextChanged);
            // 
            // albumMetadataTextBox
            // 
            this.albumMetadataTextBox.Location = new System.Drawing.Point(56, 59);
            this.albumMetadataTextBox.Name = "albumMetadataTextBox";
            this.albumMetadataTextBox.Size = new System.Drawing.Size(100, 20);
            this.albumMetadataTextBox.TabIndex = 5;
            this.albumMetadataTextBox.TextChanged += new System.EventHandler(this.albumMetadataTextBox_TextChanged);
            // 
            // genreMetadataLabel
            // 
            this.genreMetadataLabel.Location = new System.Drawing.Point(162, 42);
            this.genreMetadataLabel.Name = "genreMetadataLabel";
            this.genreMetadataLabel.Size = new System.Drawing.Size(73, 23);
            this.genreMetadataLabel.TabIndex = 4;
            this.genreMetadataLabel.Text = "Genre";
            // 
            // trackMetadataLabel
            // 
            this.trackMetadataLabel.Location = new System.Drawing.Point(162, 22);
            this.trackMetadataLabel.Name = "trackMetadataLabel";
            this.trackMetadataLabel.Size = new System.Drawing.Size(100, 23);
            this.trackMetadataLabel.TabIndex = 3;
            this.trackMetadataLabel.Text = "Track";
            // 
            // albumMetadataLabel
            // 
            this.albumMetadataLabel.Location = new System.Drawing.Point(11, 62);
            this.albumMetadataLabel.Name = "albumMetadataLabel";
            this.albumMetadataLabel.Size = new System.Drawing.Size(39, 17);
            this.albumMetadataLabel.TabIndex = 2;
            this.albumMetadataLabel.Text = "Album";
            // 
            // artistMetadataLabel
            // 
            this.artistMetadataLabel.Location = new System.Drawing.Point(11, 42);
            this.artistMetadataLabel.Name = "artistMetadataLabel";
            this.artistMetadataLabel.Size = new System.Drawing.Size(39, 23);
            this.artistMetadataLabel.TabIndex = 1;
            this.artistMetadataLabel.Text = "Artist";
            // 
            // titleMetadataLabel
            // 
            this.titleMetadataLabel.Location = new System.Drawing.Point(11, 22);
            this.titleMetadataLabel.Name = "titleMetadataLabel";
            this.titleMetadataLabel.Size = new System.Drawing.Size(100, 23);
            this.titleMetadataLabel.TabIndex = 0;
            this.titleMetadataLabel.Text = "Title";
            // 
            // keepCoverCheckBox
            // 
            this.keepCoverCheckBox.Location = new System.Drawing.Point(6, 49);
            this.keepCoverCheckBox.Name = "keepCoverCheckBox";
            this.keepCoverCheckBox.Size = new System.Drawing.Size(104, 24);
            this.keepCoverCheckBox.TabIndex = 1;
            this.keepCoverCheckBox.Text = "Keep Cover";
            this.keepCoverCheckBox.UseVisualStyleBackColor = true;
            this.keepCoverCheckBox.CheckedChanged += new System.EventHandler(this.keepCoverCheckBox_CheckedChanged);
            // 
            // keepMetadataCheckBox
            // 
            this.keepMetadataCheckBox.Checked = true;
            this.keepMetadataCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.keepMetadataCheckBox.Location = new System.Drawing.Point(6, 19);
            this.keepMetadataCheckBox.Name = "keepMetadataCheckBox";
            this.keepMetadataCheckBox.Size = new System.Drawing.Size(104, 24);
            this.keepMetadataCheckBox.TabIndex = 0;
            this.keepMetadataCheckBox.Text = "Keep Metadata";
            this.keepMetadataCheckBox.UseVisualStyleBackColor = true;
            this.keepMetadataCheckBox.CheckedChanged += new System.EventHandler(this.keepMetadataCheckBox_CheckedChanged);
            // 
            // coverFileDialog
            // 
            this.coverFileDialog.InitialDirectory = "%USERPROFILE%";
            // 
            // getCommandButton
            // 
            this.getCommandButton.Location = new System.Drawing.Point(406, 345);
            this.getCommandButton.Name = "getCommandButton";
            this.getCommandButton.Size = new System.Drawing.Size(89, 23);
            this.getCommandButton.TabIndex = 14;
            this.getCommandButton.Text = "Get Command";
            this.getCommandButton.UseVisualStyleBackColor = true;
            this.getCommandButton.Click += new System.EventHandler(this.getCommandButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(588, 377);
            this.Controls.Add(this.getCommandButton);
            this.Controls.Add(this.metadataGroupBox);
            this.Controls.Add(this.bitrateGroupBox);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.processingGroupBox);
            this.Controls.Add(this.encodingModeGroupBox);
            this.Controls.Add(this.codecGroupBox);
            this.Controls.Add(this.outputButton);
            this.Controls.Add(this.outputTextBox);
            this.Controls.Add(this.outputLabel);
            this.Controls.Add(this.inputButton);
            this.Controls.Add(this.inputLabel);
            this.Controls.Add(this.inputTextBox);
            this.Controls.Add(this.copyrightLabel);
            this.Controls.Add(this.startButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "qaac.NET";
            this.encodingModeGroupBox.ResumeLayout(false);
            this.codecGroupBox.ResumeLayout(false);
            this.processingGroupBox.ResumeLayout(false);
            this.processingGroupBox.PerformLayout();
            this.bitrateGroupBox.ResumeLayout(false);
            this.bitrateGroupBox.PerformLayout();
            this.metadataGroupBox.ResumeLayout(false);
            this.newMetadataGroupBox.ResumeLayout(false);
            this.newMetadataGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.coverPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button getCommandButton;

        private System.Windows.Forms.OpenFileDialog inputFileDialog;

        private System.Windows.Forms.TextBox albumMetadataTextBox;
        private System.Windows.Forms.TextBox artistMetadataTextBox;
        private System.Windows.Forms.TextBox titleMetadataTextBox;
        private System.Windows.Forms.TextBox trackMetadataTextBox;
        private System.Windows.Forms.TextBox genreMetadataTextBox;
        private System.Windows.Forms.PictureBox coverPictureBox;
        private System.Windows.Forms.Label coverMetadataLabel;
        private System.Windows.Forms.Button coverSelectButton;
        private System.Windows.Forms.OpenFileDialog coverFileDialog;

        private System.Windows.Forms.Label genreMetadataLabel;

        private System.Windows.Forms.Label trackMetadataLabel;

        private System.Windows.Forms.Label albumMetadataLabel;

        private System.Windows.Forms.Label titleMetadataLabel;

        private System.Windows.Forms.Label artistMetadataLabel;

        private System.Windows.Forms.GroupBox newMetadataGroupBox;

        private System.Windows.Forms.GroupBox metadataGroupBox;
        private System.Windows.Forms.CheckBox keepMetadataCheckBox;
        private System.Windows.Forms.CheckBox keepCoverCheckBox;

        private System.Windows.Forms.RadioButton mediumQualityRadioButton;

        private System.Windows.Forms.Label qualityLabel;
        private System.Windows.Forms.RadioButton lowQualityRadioButton;
        private System.Windows.Forms.RadioButton highQualityRadioButton;

        private System.Windows.Forms.GroupBox bitrateGroupBox;
        private System.Windows.Forms.Label bitrateLabel;
        private System.Windows.Forms.TextBox bitrateTextBox;

        private System.Windows.Forms.CheckBox channelCheckBox;
        private System.Windows.Forms.Label channelLabel;
        private System.Windows.Forms.TextBox channelTextBox;

        private System.Windows.Forms.CheckBox resampleCheckBox;

        private System.Windows.Forms.Label resamplingLabel;
        private System.Windows.Forms.TextBox resamplingTextBox;

        private System.Windows.Forms.GroupBox processingGroupBox;

        private System.Windows.Forms.RadioButton alacRadioButton;

        private System.Windows.Forms.RadioButton lcRadioButton;

        private System.Windows.Forms.RadioButton heRadioButton;
        
        private System.Windows.Forms.RadioButton rawRadioButton;

        private System.Windows.Forms.GroupBox codecGroupBox;

        private System.Windows.Forms.RadioButton constrainedVbrRadioButton;
        private System.Windows.Forms.RadioButton abrRadioButton;
        private System.Windows.Forms.RadioButton cbrRadioButton;

        private System.Windows.Forms.RadioButton TrueVbrRadioButton;

        private System.Windows.Forms.GroupBox encodingModeGroupBox;

        private System.Windows.Forms.SaveFileDialog outputFileDialog;

        private System.Windows.Forms.Button outputButton;

        private System.Windows.Forms.Label outputLabel;
        private System.Windows.Forms.TextBox outputTextBox;

        private System.Windows.Forms.Label inputLabel;
        private System.Windows.Forms.Button inputButton;

        private System.Windows.Forms.TextBox inputTextBox;

        private System.Windows.Forms.Label copyrightLabel;

        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.Label titleLabel;

        #endregion
    }
}