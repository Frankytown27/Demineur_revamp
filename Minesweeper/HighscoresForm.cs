using System;
using System.Linq;
using System.Windows.Forms;
using Minesweeper.Properties;
using Minesweeper.UI;

namespace Minesweeper
{
    public partial class HighscoresForm : Form
    {
        public HighscoresForm()
        {
            InitializeComponent();
            ShowHighscores();
        }

        private void ShowHighscores()
        {
            int rank = 1;
            foreach (var entry in Settings.Default.Highscores.OrderBy(e => e.Time))
            {
                var item = new ListViewItem(new[]
                {
                    rank.ToString(),
                    entry.Nickname,
                    entry.Time.ToString(),
                    entry.BoardSize
                });

                // Highlight top 3
                if (rank == 1)
                    item.ForeColor = UITheme.AccentWarning;
                else if (rank == 2)
                    item.ForeColor = UITheme.TextSecondary;
                else if (rank == 3)
                    item.ForeColor = UITheme.AccentPrimary;

                this.highscoresListView.Items.Add(item);
                rank++;
            }
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
