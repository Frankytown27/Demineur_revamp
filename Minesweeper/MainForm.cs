using System;
using System.Drawing;
using System.Windows.Forms;
using Minesweeper.Properties;
using Minesweeper.Serialization;
using Minesweeper.UI;

namespace Minesweeper
{
    public partial class MainForm : Form, IMainView
    {
        private readonly IMainPresenter presenter;

        public MainForm()
        {
            InitializeComponent();
            presenter = new MainPresenter(this, new BinaryGameSerializer());

            // Apply modern form styling
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.DoubleBuffer, true);
        }

        public int Rows { get; set; }
        public int Columns { get; set; }

        public void ShowBoard()
        {
            ResetTableStyles();
            CreateCells();
            AdjustFormSize();
        }

        public void ShowFlag(int row, int col)
        {
            var cell = (ModernCellControl)boardPanel.GetControlFromPosition(col, row);
            cell.State = ModernCellControl.CellState.Flagged;
        }

        public void ShowUnrevealed(int row, int col)
        {
            var cell = (ModernCellControl)boardPanel.GetControlFromPosition(col, row);
            cell.State = ModernCellControl.CellState.Unrevealed;
        }

        public void ShowMine(int row, int col)
        {
            var cell = (ModernCellControl)boardPanel.GetControlFromPosition(col, row);
            cell.State = ModernCellControl.CellState.Mine;
        }

        public void ShowRevealed(int row, int col, int adjacentMines)
        {
            var cell = (ModernCellControl)boardPanel.GetControlFromPosition(col, row);
            cell.AdjacentMines = adjacentMines;
            cell.State = ModernCellControl.CellState.Revealed;
        }

        private void ResetTableStyles()
        {
            boardPanel.Controls.Clear();
            boardPanel.RowStyles.Clear();
            boardPanel.ColumnStyles.Clear();

            boardPanel.RowCount = Rows;
            boardPanel.ColumnCount = Columns;

            for (int i = 0; i < Rows; i++)
            {
                boardPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, UITheme.CellSize));
            }
            for (int j = 0; j < Columns; j++)
            {
                boardPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, UITheme.CellSize));
            }
        }

        private void CreateCells()
        {
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    var cell = new ModernCellControl
                    {
                        Dock = DockStyle.Fill,
                        Margin = Padding.Empty,
                        CellLocation = new Point(i, j)
                    };
                    cell.MouseDown += Cell_MouseDown;
                    boardPanel.Controls.Add(cell, j, i);
                }
            }
        }

        private void AdjustFormSize()
        {
            int boardWidth = Columns * UITheme.CellSize + boardPanel.Padding.Horizontal;
            int boardHeight = Rows * UITheme.CellSize + boardPanel.Padding.Vertical;
            int headerHeight = headerPanel.Height + menuStrip1.Height;

            this.ClientSize = new Size(
                Math.Max(400, boardWidth),
                headerHeight + boardHeight
            );
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            var result = ShowModernMessageBox(
                "Are you sure you want to quit?",
                "Confirm Exit",
                MessageBoxButtons.OKCancel);

            if (result == DialogResult.Cancel)
                e.Cancel = true;
        }

        private void Cell_MouseDown(object sender, MouseEventArgs e)
        {
            ModernCellControl cell = (ModernCellControl)sender;
            Point location = cell.CellLocation;

            if (e.Button == MouseButtons.Left)
            {
                presenter.RevealSquare(location.X, location.Y);
            }
            else if (e.Button == MouseButtons.Right)
            {
                presenter.FlagSquare(location.X, location.Y);
            }
        }

        private void newGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            presenter.NewGame();
        }

        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            presenter.ShowSettings();
        }

        private void highscoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            presenter.ShowHighscores();
        }

        private void saveGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            presenter.SaveGame();
        }

        private void loadGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            presenter.LoadGame();
        }

        /// <summary>
        /// Show a modern styled message box
        /// </summary>
        private DialogResult ShowModernMessageBox(string message, string title, MessageBoxButtons buttons)
        {
            using (var msgForm = new Form())
            {
                msgForm.Text = title;
                msgForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                msgForm.StartPosition = FormStartPosition.CenterParent;
                msgForm.MaximizeBox = false;
                msgForm.MinimizeBox = false;
                msgForm.BackColor = UITheme.BackgroundDark;
                msgForm.ForeColor = UITheme.TextPrimary;
                msgForm.Size = new Size(350, 150);
                msgForm.Font = UITheme.FontRegular;

                var messageLabel = new Label
                {
                    Text = message,
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Top,
                    Height = 60,
                    ForeColor = UITheme.TextPrimary,
                    Padding = new Padding(20, 20, 20, 10)
                };

                var buttonPanel = new FlowLayoutPanel
                {
                    FlowDirection = FlowDirection.RightToLeft,
                    Dock = DockStyle.Bottom,
                    Height = 50,
                    Padding = new Padding(10),
                    BackColor = UITheme.BackgroundMedium
                };

                if (buttons == MessageBoxButtons.OKCancel || buttons == MessageBoxButtons.OK)
                {
                    var okButton = new Button
                    {
                        Text = "OK",
                        Size = new Size(80, 30),
                        DialogResult = DialogResult.OK
                    };
                    UITheme.ApplyButtonStyle(okButton, true);
                    buttonPanel.Controls.Add(okButton);
                    msgForm.AcceptButton = okButton;
                }

                if (buttons == MessageBoxButtons.OKCancel)
                {
                    var cancelButton = new Button
                    {
                        Text = "Cancel",
                        Size = new Size(80, 30),
                        DialogResult = DialogResult.Cancel,
                        Margin = new Padding(0, 0, 10, 0)
                    };
                    UITheme.ApplyButtonStyle(cancelButton, false);
                    buttonPanel.Controls.Add(cancelButton);
                    msgForm.CancelButton = cancelButton;
                }

                msgForm.Controls.Add(messageLabel);
                msgForm.Controls.Add(buttonPanel);

                return msgForm.ShowDialog(this);
            }
        }
    }
}
