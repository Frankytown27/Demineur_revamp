using Minesweeper.UI;

namespace Minesweeper
{
    partial class GameWonForm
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
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.nicknameLabel = new System.Windows.Forms.Label();
            this.nickTextBox = new System.Windows.Forms.TextBox();
            this.okButton = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // titleLabel
            this.titleLabel.Text = "VICTORY!";
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = UITheme.AccentSuccess;
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.titleLabel.Location = new System.Drawing.Point(0, 20);
            this.titleLabel.Size = new System.Drawing.Size(400, 50);

            // subtitleLabel
            this.subtitleLabel.Text = "Congratulations! You cleared the minefield!";
            this.subtitleLabel.Font = UITheme.FontRegular;
            this.subtitleLabel.ForeColor = UITheme.TextSecondary;
            this.subtitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.subtitleLabel.Location = new System.Drawing.Point(0, 70);
            this.subtitleLabel.Size = new System.Drawing.Size(400, 25);

            // nicknameLabel
            this.nicknameLabel.Text = "Enter your name for the leaderboard:";
            this.nicknameLabel.Font = UITheme.FontRegular;
            this.nicknameLabel.ForeColor = UITheme.TextPrimary;
            this.nicknameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.nicknameLabel.Location = new System.Drawing.Point(0, 110);
            this.nicknameLabel.Size = new System.Drawing.Size(400, 25);

            // nickTextBox
            this.nickTextBox.Location = new System.Drawing.Point(75, 145);
            this.nickTextBox.Size = new System.Drawing.Size(250, 30);
            this.nickTextBox.Font = UITheme.FontLarge;
            this.nickTextBox.BackColor = UITheme.BackgroundMedium;
            this.nickTextBox.ForeColor = UITheme.TextPrimary;
            this.nickTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nickTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            // okButton
            this.okButton.Text = "Save Score";
            this.okButton.Location = new System.Drawing.Point(125, 195);
            this.okButton.Size = new System.Drawing.Size(150, 45);
            this.okButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.okButton.FlatAppearance.BorderSize = 0;
            this.okButton.BackColor = UITheme.AccentSuccess;
            this.okButton.ForeColor = UITheme.TextPrimary;
            this.okButton.Font = UITheme.FontBold;
            this.okButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.okButton.Click += new System.EventHandler(this.okButton_Click);

            // GameWonForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = UITheme.BackgroundDark;
            this.ClientSize = new System.Drawing.Size(400, 260);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.subtitleLabel);
            this.Controls.Add(this.nicknameLabel);
            this.Controls.Add(this.nickTextBox);
            this.Controls.Add(this.okButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GameWonForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Victory!";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Label nicknameLabel;
        private System.Windows.Forms.TextBox nickTextBox;
        private System.Windows.Forms.Button okButton;
    }
}
