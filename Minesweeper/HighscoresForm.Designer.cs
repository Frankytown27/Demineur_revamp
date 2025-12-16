using Minesweeper.UI;

namespace Minesweeper
{
    partial class HighscoresForm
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
            this.highscoresListView = new System.Windows.Forms.ListView();
            this.rankHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.nickHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.timeHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.boardSizeHeader = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.closeButton = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // titleLabel
            this.titleLabel.Text = "LEADERBOARD";
            this.titleLabel.Font = UITheme.FontTitle;
            this.titleLabel.ForeColor = UITheme.TextPrimary;
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.titleLabel.Location = new System.Drawing.Point(20, 15);
            this.titleLabel.Size = new System.Drawing.Size(200, 35);

            // highscoresListView
            this.highscoresListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.rankHeader,
                this.nickHeader,
                this.timeHeader,
                this.boardSizeHeader});
            this.highscoresListView.Location = new System.Drawing.Point(20, 55);
            this.highscoresListView.Size = new System.Drawing.Size(440, 320);
            this.highscoresListView.View = System.Windows.Forms.View.Details;
            this.highscoresListView.FullRowSelect = true;
            this.highscoresListView.GridLines = false;
            this.highscoresListView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.highscoresListView.BackColor = UITheme.BackgroundMedium;
            this.highscoresListView.ForeColor = UITheme.TextPrimary;
            this.highscoresListView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.highscoresListView.Font = UITheme.FontRegular;

            // rankHeader
            this.rankHeader.Text = "#";
            this.rankHeader.Width = 40;

            // nickHeader
            this.nickHeader.Text = "Player";
            this.nickHeader.Width = 150;

            // timeHeader
            this.timeHeader.Text = "Time (sec)";
            this.timeHeader.Width = 100;

            // boardSizeHeader
            this.boardSizeHeader.Text = "Grid Size";
            this.boardSizeHeader.Width = 140;

            // closeButton
            this.closeButton.Text = "Close";
            this.closeButton.Location = new System.Drawing.Point(180, 390);
            this.closeButton.Size = new System.Drawing.Size(120, 40);
            this.closeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.closeButton.FlatAppearance.BorderSize = 0;
            this.closeButton.BackColor = UITheme.BackgroundLight;
            this.closeButton.ForeColor = UITheme.TextPrimary;
            this.closeButton.Font = UITheme.FontBold;
            this.closeButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);

            // HighscoresForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = UITheme.BackgroundDark;
            this.ClientSize = new System.Drawing.Size(480, 450);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.highscoresListView);
            this.Controls.Add(this.closeButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "HighscoresForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Leaderboard";
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.ListView highscoresListView;
        private System.Windows.Forms.ColumnHeader rankHeader;
        private System.Windows.Forms.ColumnHeader nickHeader;
        private System.Windows.Forms.ColumnHeader timeHeader;
        private System.Windows.Forms.ColumnHeader boardSizeHeader;
        private System.Windows.Forms.Button closeButton;
    }
}
