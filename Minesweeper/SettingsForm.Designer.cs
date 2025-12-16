using Minesweeper.UI;

namespace Minesweeper
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.mainPanel = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.contentPanel = new System.Windows.Forms.Panel();

            // Grid settings section
            this.gridSectionLabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.rowsUpDown = new System.Windows.Forms.NumericUpDown();
            this.columnsUpDown = new System.Windows.Forms.NumericUpDown();

            // Difficulty section
            this.difficultySectionLabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.probabilityTrackBar = new System.Windows.Forms.TrackBar();
            this.probabilityValueLabel = new System.Windows.Forms.Label();

            // Save button
            this.saveSettingsButton = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.rowsUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.columnsUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.probabilityTrackBar)).BeginInit();
            this.SuspendLayout();

            // mainPanel
            this.mainPanel.BackColor = UITheme.BackgroundDark;
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Padding = new System.Windows.Forms.Padding(20);

            // titleLabel
            this.titleLabel.Text = "SETTINGS";
            this.titleLabel.Font = UITheme.FontTitle;
            this.titleLabel.ForeColor = UITheme.TextPrimary;
            this.titleLabel.Location = new System.Drawing.Point(20, 20);
            this.titleLabel.Size = new System.Drawing.Size(200, 30);

            // gridSectionLabel
            this.gridSectionLabel.Text = "Grid Size";
            this.gridSectionLabel.Font = UITheme.FontBold;
            this.gridSectionLabel.ForeColor = UITheme.AccentPrimary;
            this.gridSectionLabel.Location = new System.Drawing.Point(20, 60);
            this.gridSectionLabel.Size = new System.Drawing.Size(150, 20);

            // label1 (Rows)
            this.label1.Text = "Rows";
            this.label1.ForeColor = UITheme.TextPrimary;
            this.label1.Font = UITheme.FontRegular;
            this.label1.Location = new System.Drawing.Point(20, 90);
            this.label1.Size = new System.Drawing.Size(100, 25);
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // rowsUpDown
            this.rowsUpDown.Location = new System.Drawing.Point(180, 90);
            this.rowsUpDown.Size = new System.Drawing.Size(120, 25);
            this.rowsUpDown.Minimum = 4;
            this.rowsUpDown.Maximum = 16;
            this.rowsUpDown.Value = 8;
            this.rowsUpDown.BackColor = UITheme.BackgroundMedium;
            this.rowsUpDown.ForeColor = UITheme.TextPrimary;
            this.rowsUpDown.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // label2 (Columns)
            this.label2.Text = "Columns";
            this.label2.ForeColor = UITheme.TextPrimary;
            this.label2.Font = UITheme.FontRegular;
            this.label2.Location = new System.Drawing.Point(20, 125);
            this.label2.Size = new System.Drawing.Size(100, 25);
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // columnsUpDown
            this.columnsUpDown.Location = new System.Drawing.Point(180, 125);
            this.columnsUpDown.Size = new System.Drawing.Size(120, 25);
            this.columnsUpDown.Minimum = 4;
            this.columnsUpDown.Maximum = 16;
            this.columnsUpDown.Value = 8;
            this.columnsUpDown.BackColor = UITheme.BackgroundMedium;
            this.columnsUpDown.ForeColor = UITheme.TextPrimary;
            this.columnsUpDown.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // difficultySectionLabel
            this.difficultySectionLabel.Text = "Difficulty";
            this.difficultySectionLabel.Font = UITheme.FontBold;
            this.difficultySectionLabel.ForeColor = UITheme.AccentPrimary;
            this.difficultySectionLabel.Location = new System.Drawing.Point(20, 170);
            this.difficultySectionLabel.Size = new System.Drawing.Size(150, 20);

            // label3 (Mine Probability)
            this.label3.Text = "Mine Probability";
            this.label3.ForeColor = UITheme.TextPrimary;
            this.label3.Font = UITheme.FontRegular;
            this.label3.Location = new System.Drawing.Point(20, 200);
            this.label3.Size = new System.Drawing.Size(120, 25);
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // probabilityTrackBar
            this.probabilityTrackBar.Location = new System.Drawing.Point(20, 230);
            this.probabilityTrackBar.Size = new System.Drawing.Size(230, 45);
            this.probabilityTrackBar.Minimum = 1;
            this.probabilityTrackBar.Maximum = 9;
            this.probabilityTrackBar.Value = 4;
            this.probabilityTrackBar.TickStyle = System.Windows.Forms.TickStyle.Both;
            this.probabilityTrackBar.BackColor = UITheme.BackgroundDark;
            this.probabilityTrackBar.ValueChanged += new System.EventHandler(this.probabilityTrackBar_ValueChanged);

            // probabilityValueLabel
            this.probabilityValueLabel.Text = "40%";
            this.probabilityValueLabel.ForeColor = UITheme.TextSecondary;
            this.probabilityValueLabel.Font = UITheme.FontBold;
            this.probabilityValueLabel.Location = new System.Drawing.Point(260, 230);
            this.probabilityValueLabel.Size = new System.Drawing.Size(50, 30);
            this.probabilityValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // saveSettingsButton
            this.saveSettingsButton.Text = "Save Settings";
            this.saveSettingsButton.Location = new System.Drawing.Point(100, 290);
            this.saveSettingsButton.Size = new System.Drawing.Size(130, 40);
            this.saveSettingsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveSettingsButton.FlatAppearance.BorderSize = 0;
            this.saveSettingsButton.BackColor = UITheme.AccentPrimary;
            this.saveSettingsButton.ForeColor = UITheme.TextPrimary;
            this.saveSettingsButton.Font = UITheme.FontBold;
            this.saveSettingsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.saveSettingsButton.Click += new System.EventHandler(this.saveSettingsButton_Click);

            // SettingsForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = UITheme.BackgroundDark;
            this.ClientSize = new System.Drawing.Size(330, 350);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.gridSectionLabel);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.rowsUpDown);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.columnsUpDown);
            this.Controls.Add(this.difficultySectionLabel);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.probabilityTrackBar);
            this.Controls.Add(this.probabilityValueLabel);
            this.Controls.Add(this.saveSettingsButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Settings";
            ((System.ComponentModel.ISupportInitialize)(this.rowsUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.columnsUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.probabilityTrackBar)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Label gridSectionLabel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown rowsUpDown;
        private System.Windows.Forms.NumericUpDown columnsUpDown;
        private System.Windows.Forms.Label difficultySectionLabel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TrackBar probabilityTrackBar;
        private System.Windows.Forms.Label probabilityValueLabel;
        private System.Windows.Forms.Button saveSettingsButton;
    }
}
