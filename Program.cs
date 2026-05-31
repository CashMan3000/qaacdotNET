using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Windows.Forms;

namespace qaacdotNET
{
    static class Program
    {
        public static String InputFile = "";
        public static String OutputFile = "";
        public static String EncodingMode = "cvbr";
        public static String Codec = "";
        public static int Bitrate = 0;
        public static int EncodingQuality = 2;
        public static Boolean Resample = false;
        public static int ResampleFrequency = 0;
        public static Boolean ChangeChannels = false;
        public static int ChannelCount;
        public static Boolean KeepMetadata = true;
        public static Boolean KeepCover = false;
        public static String Title = "";
        public static String Artist = "";
        public static String Album = "";
        public static int Track = 0;
        public static String Genre = "";
        public static String CoverPath = "";
        private static String _command = "";

        private static void ExtractDepends()
        {
            var assembly = Assembly.GetExecutingAssembly();
            string resourceName = "qaacdotNET.depend.zip";
            string targetPath = Environment.ExpandEnvironmentVariables(@"%USERPROFILE%\AppData\Local\Temp\qaac.NET\");

            using (Stream stream = assembly.GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                    throw new FileNotFoundException($"Could not find the embedded resource: {resourceName}");
                
                Directory.CreateDirectory(targetPath);
                
                using (ZipArchive archive = new ZipArchive(stream))
                {
                    foreach (ZipArchiveEntry entry in archive.Entries)
                    {
                        string destinationPath = Path.Combine(targetPath, entry.FullName);
                        
                        if (string.IsNullOrEmpty(entry.Name))
                        {
                            Directory.CreateDirectory(destinationPath);
                            continue;
                        }

                        var dependsDirectory = Path.GetDirectoryName(destinationPath);
                        if (dependsDirectory == null)
                        {
                            dependsDirectory = "C:\\qaacdotNET";
                        }

                        Directory.CreateDirectory(dependsDirectory);
                        entry.ExtractToFile(destinationPath, overwrite: true);
                    }
                }
            }
        }
        
        public static String GetArgs()
        {
            // Input File
            _command = InputFile + " ";
            
            // Codec
            if (Codec != "")
            {
                _command = _command + "--" + Codec + " ";
            }
            
            // Encoding Mode + Bitrate/Quality
            if (Codec != "alac")
            {
                _command = _command + "--" + EncodingMode + " " + Bitrate + " ";
            }
            
            // Resampling
            if (Resample)
            {
                _command = _command + "--rate " + ResampleFrequency + " ";
            }
            
            // Channel Editing
            if (ChangeChannels)
            {
                _command = _command + "--channels " + ChannelCount + " ";
            }
            
            // Encoder Quality
            if (Codec != "alac")
            {
                _command = _command + "--quality " + EncodingQuality + " ";
            }
            
            // Output File
            _command = _command + "-o " + OutputFile + " ";
            
            // Metadata
            if (KeepMetadata)
            {
                if (Title != "") {_command = _command + "--title \"" + Title + "\" ";}
                if (Artist != "") {_command = _command + "--artist \"" + Artist + "\" ";}
                if (Album != "") {_command = _command + "--album \"" + Album + "\" ";}
                if (Track != 0) {_command = _command + "--track " + Track + " ";}
                if (Genre != "") {_command = _command + "--genre \"" + Genre + "\" ";}
            }
            else
            {
                _command = _command + "--title \"" + Title + "\" --artist \"" + Artist + "\" --album \"" + Album + "\" --track \"" + Track + "\" --genre \"" + Genre + "\" ";
            }
            
            // Cover
            if (KeepCover)
            {
                _command = _command + "--copy-artwork ";
            }
            else if (CoverPath != "")
            {
                _command = _command + "--artwork " + CoverPath + " ";
            }


            return _command;
        }

        public static bool Validate()
        {
            if (InputFile == "")
            {
                MessageBox.Show("Enter a path for the input file", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            
            if (OutputFile == "")
            {
                MessageBox.Show("Enter a path for the output file", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (Codec != "alac" & Bitrate == 0)
            {
                MessageBox.Show("Enter a valid bitrate", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        public static bool Execute()
        {
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = Environment.ExpandEnvironmentVariables(@"%USERPROFILE%\AppData\Local\Temp\qaac.NET\qaac.exe"),
                Arguments = GetArgs(),
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = Environment.ExpandEnvironmentVariables(@"%USERPROFILE%\AppData\Local\Temp\qaac.NET\")
            };
            
            using (Process process = new Process())
            {
                process.StartInfo = startInfo;
                process.Start();

                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();

                process.WaitForExit();

                if (process.ExitCode != 0)
                {
                    throw new Exception($"Command failed. Error: {error}");
                }
                
                MessageBox.Show("Command executed successfully","qaac.NET", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
        }
        
        [STAThread]
        static void Main()
        {
            ExtractDepends();
            Console.WriteLine("Extracted dependencies.");
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}