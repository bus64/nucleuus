// In Master/NucleusCoopTool/Forms/ArkSettingsForm.cs
using System;
using System.Windows.Forms;
using Nucleus.Gaming.Coop; // For UserGameInfo and ArkGameUserSettings
using Nucleus.Gaming;      // For GameManager (potentially)
using System.IO;           // Required for Path, Directory
using Newtonsoft.Json;     // For JSON serialization

namespace Nucleus.Coop.Forms
{
    public partial class ArkSettingsForm : Form // Or BaseForm
    {
        private UserGameInfo arkGameInfo;
        private ArkGameUserSettings currentSettings;
        private string settingsFilePath;

        // UI Controls (declarations remain the same)
        private TextBox txtCustomGameInstallDir;
        private Button btnBrowseGameInstallDir;
        private TextBox txtCustomModDir;
        private Button btnBrowseModDir;
        private TextBox txtCustomSavePath;
        private Button btnBrowseSavePath;
        private TextBox txtPersistentLaunchArgs;
        private CheckBox chkDisableBattlEye;
        private CheckBox chkForceNoSound;
        private TextBox txtModNamesManifestPath;
        private Button btnBrowseModNamesManifestPath;

        private Button btnSave;
        private Button btnCancel;
        private Label lblGameInstallDir;
        private Label lblModDir;
        private Label lblCustomSavePath;
        private Label lblPersistentLaunchArgs;
        private Label lblModNamesManifestPath;

        public ArkSettingsForm(UserGameInfo gameInfo)
        {
            this.arkGameInfo = gameInfo;
            InitializeComponent(); // Designer-managed or programmatic
            this.Text = $"ARK: Survival Evolved Settings ({arkGameInfo.Game.GameName})";

            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string nucleusCoopDataPath = Path.Combine(appDataPath, "Nucleus Coop");
            Directory.CreateDirectory(nucleusCoopDataPath);
            settingsFilePath = Path.Combine(nucleusCoopDataPath, arkGameInfo.Game.GUID + "_arksettings.json");

            LoadSettings();
            InitializeControlsWithSettings(); // Populate controls
            WireUpEventHandlers(); // Connect button clicks
        }

        private void InitializeComponent()
        {
            // ... (Programmatic UI setup from previous step remains here) ...
            // This method is usually managed by the Windows Forms designer.
            // We'll define the controls programmatically for now for clarity in this subtask.
            // In a real scenario, you'd use the designer.

            this.lblGameInstallDir = new System.Windows.Forms.Label();
            this.txtCustomGameInstallDir = new System.Windows.Forms.TextBox();
            this.btnBrowseGameInstallDir = new System.Windows.Forms.Button();

            this.lblModDir = new System.Windows.Forms.Label();
            this.txtCustomModDir = new System.Windows.Forms.TextBox();
            this.btnBrowseModDir = new System.Windows.Forms.Button();

            this.lblCustomSavePath = new System.Windows.Forms.Label();
            this.txtCustomSavePath = new System.Windows.Forms.TextBox();
            this.btnBrowseSavePath = new System.Windows.Forms.Button();

            this.lblPersistentLaunchArgs = new System.Windows.Forms.Label();
            this.txtPersistentLaunchArgs = new System.Windows.Forms.TextBox();

            this.chkDisableBattlEye = new System.Windows.Forms.CheckBox();
            this.chkForceNoSound = new System.Windows.Forms.CheckBox();

            this.lblModNamesManifestPath = new System.Windows.Forms.Label();
            this.txtModNamesManifestPath = new System.Windows.Forms.TextBox();
            this.btnBrowseModNamesManifestPath = new System.Windows.Forms.Button();

            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            // Layout and properties for lblGameInstallDir
            this.lblGameInstallDir.AutoSize = true;
            this.lblGameInstallDir.Location = new System.Drawing.Point(12, 15);
            this.lblGameInstallDir.Name = "lblGameInstallDir";
            this.lblGameInstallDir.Size = new System.Drawing.Size(130, 13);
            this.lblGameInstallDir.Text = "Custom Game Install Dir:";

            this.txtCustomGameInstallDir.Location = new System.Drawing.Point(150, 12);
            this.txtCustomGameInstallDir.Name = "txtCustomGameInstallDir";
            this.txtCustomGameInstallDir.Size = new System.Drawing.Size(250, 20);
            this.txtCustomGameInstallDir.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));

            this.btnBrowseGameInstallDir.Location = new System.Drawing.Point(406, 10);
            this.btnBrowseGameInstallDir.Name = "btnBrowseGameInstallDir";
            this.btnBrowseGameInstallDir.Size = new System.Drawing.Size(75, 23);
            this.btnBrowseGameInstallDir.Text = "Browse...";
            this.btnBrowseGameInstallDir.UseVisualStyleBackColor = true;
            this.btnBrowseGameInstallDir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));

            // Mod Dir
            this.lblModDir.AutoSize = true;
            this.lblModDir.Location = new System.Drawing.Point(12, 45);
            this.lblModDir.Text = "Custom Mod Dir:";
            this.txtCustomModDir.Location = new System.Drawing.Point(150, 42);
            this.txtCustomModDir.Size = new System.Drawing.Size(250, 20);
            this.txtCustomModDir.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseModDir.Location = new System.Drawing.Point(406, 40);
            this.btnBrowseModDir.Name = "btnBrowseModDir";
            this.btnBrowseModDir.Size = new System.Drawing.Size(75, 23);
            this.btnBrowseModDir.Text = "Browse...";
            this.btnBrowseModDir.UseVisualStyleBackColor = true;
            this.btnBrowseModDir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));

            // Custom Save Path
            this.lblCustomSavePath.AutoSize = true;
            this.lblCustomSavePath.Location = new System.Drawing.Point(12, 75);
            this.lblCustomSavePath.Text = "Custom Save Path (Adv.):";
            this.txtCustomSavePath.Location = new System.Drawing.Point(150, 72);
            this.txtCustomSavePath.Size = new System.Drawing.Size(250, 20);
            this.txtCustomSavePath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseSavePath.Location = new System.Drawing.Point(406, 70);
            this.btnBrowseSavePath.Name = "btnBrowseSavePath";
            this.btnBrowseSavePath.Size = new System.Drawing.Size(75, 23);
            this.btnBrowseSavePath.Text = "Browse...";
            this.btnBrowseSavePath.UseVisualStyleBackColor = true;
            this.btnBrowseSavePath.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));

            // Persistent Launch Arguments
            this.lblPersistentLaunchArgs.AutoSize = true;
            this.lblPersistentLaunchArgs.Location = new System.Drawing.Point(12, 105);
            this.lblPersistentLaunchArgs.Text = "Persistent Launch Args:";
            this.txtPersistentLaunchArgs.Location = new System.Drawing.Point(150, 102);
            this.txtPersistentLaunchArgs.Size = new System.Drawing.Size(331, 20);
            this.txtPersistentLaunchArgs.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));

            // Checkboxes
            this.chkDisableBattlEye.AutoSize = true;
            this.chkDisableBattlEye.Location = new System.Drawing.Point(150, 132);
            this.chkDisableBattlEye.Name = "chkDisableBattlEye";
            this.chkDisableBattlEye.Size = new System.Drawing.Size(175, 17);
            this.chkDisableBattlEye.Text = "Disable BattlEye (for mods/local)";
            this.chkDisableBattlEye.UseVisualStyleBackColor = true;

            this.chkForceNoSound.AutoSize = true;
            this.chkForceNoSound.Location = new System.Drawing.Point(150, 152);
            this.chkForceNoSound.Name = "chkForceNoSound";
            this.chkForceNoSound.Size = new System.Drawing.Size(163, 17);
            this.chkForceNoSound.Text = "Force No Sound (Global for ARK)";
            this.chkForceNoSound.UseVisualStyleBackColor = true;

            // Mod Names Manifest Path (Placeholder)
            this.lblModNamesManifestPath.AutoSize = true;
            this.lblModNamesManifestPath.Location = new System.Drawing.Point(12, 185);
            this.lblModNamesManifestPath.Text = "Mod Names Manifest Path:";
            this.txtModNamesManifestPath.Location = new System.Drawing.Point(150, 182);
            this.txtModNamesManifestPath.Size = new System.Drawing.Size(250, 20);
            this.txtModNamesManifestPath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowseModNamesManifestPath.Location = new System.Drawing.Point(406, 180);
            this.btnBrowseModNamesManifestPath.Name = "btnBrowseModNamesManifestPath";
            this.btnBrowseModNamesManifestPath.Size = new System.Drawing.Size(75, 23);
            this.btnBrowseModNamesManifestPath.Text = "Browse...";
            this.btnBrowseModNamesManifestPath.UseVisualStyleBackColor = true;
            this.btnBrowseModNamesManifestPath.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));

            // Save and Cancel Buttons
            this.btnSave.Location = new System.Drawing.Point(325, 220);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));

            this.btnCancel.Location = new System.Drawing.Point(406, 220);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(493, 255);
            this.Controls.Add(this.lblGameInstallDir);
            this.Controls.Add(this.txtCustomGameInstallDir);
            this.Controls.Add(this.btnBrowseGameInstallDir);
            this.Controls.Add(this.lblModDir);
            this.Controls.Add(this.txtCustomModDir);
            this.Controls.Add(this.btnBrowseModDir);
            this.Controls.Add(this.lblCustomSavePath);
            this.Controls.Add(this.txtCustomSavePath);
            this.Controls.Add(this.btnBrowseSavePath);
            this.Controls.Add(this.lblPersistentLaunchArgs);
            this.Controls.Add(this.txtPersistentLaunchArgs);
            this.Controls.Add(this.chkDisableBattlEye);
            this.Controls.Add(this.chkForceNoSound);
            this.Controls.Add(this.lblModNamesManifestPath);
            this.Controls.Add(this.txtModNamesManifestPath);
            this.Controls.Add(this.btnBrowseModNamesManifestPath);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ArkSettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void WireUpEventHandlers()
        {
            this.btnBrowseGameInstallDir.Click += new System.EventHandler(this.BtnBrowseGameInstallDir_Click);
            this.btnBrowseModDir.Click += new System.EventHandler(this.BtnBrowseModDir_Click);
            this.btnBrowseSavePath.Click += new System.EventHandler(this.BtnBrowseSavePath_Click);
            this.btnBrowseModNamesManifestPath.Click += new System.EventHandler(this.BtnBrowseModNamesManifestPath_Click);
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
        }

        private void LoadSettings()
        {
            try
            {
                if (File.Exists(settingsFilePath))
                {
                    string json = File.ReadAllText(settingsFilePath);
                    this.currentSettings = JsonConvert.DeserializeObject<ArkGameUserSettings>(json);
                    if (this.currentSettings == null) // Handle case where file is empty or corrupt JSON
                    {
                        this.currentSettings = new ArkGameUserSettings();
                    }
                }
                else
                {
                    this.currentSettings = new ArkGameUserSettings();
                }
            }
            catch (Exception ex)
            {
                // Log exception or show a message to the user
                Console.WriteLine($"Error loading ARK settings: {ex.Message}");
                this.currentSettings = new ArkGameUserSettings(); // Fallback to defaults
            }
        }

        private void InitializeControlsWithSettings()
        {
            txtCustomGameInstallDir.Text = currentSettings.CustomGameInstallDirectory;
            txtCustomModDir.Text = currentSettings.CustomModDirectory;
            txtCustomSavePath.Text = currentSettings.CustomSaveGamePath;
            txtPersistentLaunchArgs.Text = currentSettings.PersistentLaunchArguments;
            chkDisableBattlEye.Checked = currentSettings.DisableBattlEye;
            chkForceNoSound.Checked = currentSettings.ForceNoSound;
            txtModNamesManifestPath.Text = currentSettings.ModNamesManifestPath;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            currentSettings.CustomGameInstallDirectory = txtCustomGameInstallDir.Text;
            currentSettings.CustomModDirectory = txtCustomModDir.Text;
            currentSettings.CustomSaveGamePath = txtCustomSavePath.Text;
            currentSettings.PersistentLaunchArguments = txtPersistentLaunchArgs.Text;
            currentSettings.DisableBattlEye = chkDisableBattlEye.Checked;
            currentSettings.ForceNoSound = chkForceNoSound.Checked;
            currentSettings.ModNamesManifestPath = txtModNamesManifestPath.Text;

            try
            {
                string json = JsonConvert.SerializeObject(currentSettings, Formatting.Indented);
                File.WriteAllText(settingsFilePath, json);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving ARK settings: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.None; // Indicate save failed
            }
            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void BtnBrowseGameInstallDir_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Select ARK: Survival Evolved Installation Directory";
                dialog.SelectedPath = txtCustomGameInstallDir.Text; // Start from current if set
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtCustomGameInstallDir.Text = dialog.SelectedPath;
                }
            }
        }

        private void BtnBrowseModDir_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Select Custom Mod Directory for ARK";
                dialog.SelectedPath = txtCustomModDir.Text;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtCustomModDir.Text = dialog.SelectedPath;
                }
            }
        }

        private void BtnBrowseSavePath_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Select Custom Save Path (Advanced - leave empty to use Nucleus defaults)";
                dialog.SelectedPath = txtCustomSavePath.Text;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtCustomSavePath.Text = dialog.SelectedPath;
                }
            }
        }

        private void BtnBrowseModNamesManifestPath_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Select Mod Names Manifest File (Optional)";
                dialog.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
                dialog.InitialDirectory = string.IsNullOrEmpty(txtModNamesManifestPath.Text) ? Environment.CurrentDirectory : Path.GetDirectoryName(txtModNamesManifestPath.Text);
                dialog.FileName = string.IsNullOrEmpty(txtModNamesManifestPath.Text) ? "" : Path.GetFileName(txtModNamesManifestPath.Text);
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtModNamesManifestPath.Text = dialog.FileName;
                }
            }
        }
    }
}
