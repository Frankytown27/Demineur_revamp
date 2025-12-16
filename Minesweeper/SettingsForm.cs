using System;
using System.Windows.Forms;
using Minesweeper.Properties;
using Minesweeper.UI;

namespace Minesweeper
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
            LoadCurrentSettings();
        }

        private void LoadCurrentSettings()
        {
            this.rowsUpDown.Value = Settings.Default.Rows;
            this.columnsUpDown.Value = Settings.Default.Columns;
            this.probabilityTrackBar.Value = Settings.Default.MineProbability / 10;
            UpdateProbabilityLabel();
        }

        private void saveSettingsButton_Click(object sender, EventArgs e)
        {
            Settings.Default.MineProbability = this.probabilityTrackBar.Value * 10;
            Settings.Default.Rows = (int)this.rowsUpDown.Value;
            Settings.Default.Columns = (int)this.columnsUpDown.Value;
            Settings.Default.Save();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void probabilityTrackBar_ValueChanged(object sender, EventArgs e)
        {
            UpdateProbabilityLabel();
        }

        private void UpdateProbabilityLabel()
        {
            this.probabilityValueLabel.Text = $"{this.probabilityTrackBar.Value * 10}%";
        }
    }
}
