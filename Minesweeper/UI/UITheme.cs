using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Minesweeper.UI
{
    /// <summary>
    /// Modern flat design theme for Minesweeper UI
    /// </summary>
    public static class UITheme
    {
        // Main palette - Modern dark theme with accent colors
        public static readonly Color BackgroundDark = Color.FromArgb(30, 30, 35);
        public static readonly Color BackgroundMedium = Color.FromArgb(45, 45, 52);
        public static readonly Color BackgroundLight = Color.FromArgb(60, 60, 70);

        // Cell colors
        public static readonly Color CellUnrevealed = Color.FromArgb(70, 130, 180);  // Steel blue
        public static readonly Color CellUnrevealedHover = Color.FromArgb(100, 149, 200);
        public static readonly Color CellRevealed = Color.FromArgb(240, 240, 245);
        public static readonly Color CellRevealedAlt = Color.FromArgb(230, 230, 235);
        public static readonly Color CellMine = Color.FromArgb(220, 60, 60);
        public static readonly Color CellFlag = Color.FromArgb(255, 193, 7);  // Amber

        // Text colors
        public static readonly Color TextPrimary = Color.FromArgb(250, 250, 252);
        public static readonly Color TextSecondary = Color.FromArgb(180, 180, 190);
        public static readonly Color TextDark = Color.FromArgb(40, 40, 50);

        // Number colors (1-8) - Vibrant modern palette
        public static readonly Color[] NumberColors = new Color[]
        {
            Color.Empty,                           // 0 - no number
            Color.FromArgb(66, 133, 244),         // 1 - Blue
            Color.FromArgb(52, 168, 83),          // 2 - Green
            Color.FromArgb(234, 67, 53),          // 3 - Red
            Color.FromArgb(103, 58, 183),         // 4 - Deep Purple
            Color.FromArgb(255, 87, 34),          // 5 - Deep Orange
            Color.FromArgb(0, 150, 136),          // 6 - Teal
            Color.FromArgb(33, 33, 33),           // 7 - Almost Black
            Color.FromArgb(158, 158, 158)         // 8 - Gray
        };

        // Accent colors
        public static readonly Color AccentPrimary = Color.FromArgb(66, 133, 244);
        public static readonly Color AccentSuccess = Color.FromArgb(52, 168, 83);
        public static readonly Color AccentWarning = Color.FromArgb(251, 188, 4);
        public static readonly Color AccentDanger = Color.FromArgb(234, 67, 53);

        // Border colors
        public static readonly Color BorderLight = Color.FromArgb(80, 80, 90);
        public static readonly Color BorderDark = Color.FromArgb(50, 50, 60);

        // Fonts
        public static readonly Font FontRegular = new Font("Segoe UI", 9F, FontStyle.Regular);
        public static readonly Font FontBold = new Font("Segoe UI", 9F, FontStyle.Bold);
        public static readonly Font FontLarge = new Font("Segoe UI", 12F, FontStyle.Bold);
        public static readonly Font FontCell = new Font("Segoe UI", 11F, FontStyle.Bold);
        public static readonly Font FontTitle = new Font("Segoe UI", 16F, FontStyle.Bold);

        // Sizes
        public const int CellSize = 40;
        public const int CellMargin = 2;
        public const int BorderRadius = 6;
        public const int MenuHeight = 50;

        /// <summary>
        /// Apply modern styling to a Form
        /// </summary>
        public static void ApplyFormStyle(Form form)
        {
            form.BackColor = BackgroundDark;
            form.ForeColor = TextPrimary;
            form.Font = FontRegular;
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        /// <summary>
        /// Apply modern styling to a Button
        /// </summary>
        public static void ApplyButtonStyle(Button button, bool isPrimary = false)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = isPrimary ? AccentPrimary : BackgroundMedium;
            button.ForeColor = TextPrimary;
            button.Font = FontBold;
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.MouseOverBackColor = isPrimary
                ? Color.FromArgb(90, 150, 255)
                : BackgroundLight;
        }

        /// <summary>
        /// Apply modern styling to a Label
        /// </summary>
        public static void ApplyLabelStyle(Label label, bool isTitle = false)
        {
            label.ForeColor = TextPrimary;
            label.Font = isTitle ? FontTitle : FontRegular;
            label.BackColor = Color.Transparent;
        }

        /// <summary>
        /// Apply modern styling to a TextBox
        /// </summary>
        public static void ApplyTextBoxStyle(TextBox textBox)
        {
            textBox.BackColor = BackgroundMedium;
            textBox.ForeColor = TextPrimary;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.Font = FontRegular;
        }

        /// <summary>
        /// Apply modern styling to a Panel
        /// </summary>
        public static void ApplyPanelStyle(Panel panel)
        {
            panel.BackColor = BackgroundMedium;
        }

        /// <summary>
        /// Draw a rounded rectangle
        /// </summary>
        public static GraphicsPath CreateRoundedRectangle(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            GraphicsPath path = new GraphicsPath();

            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }

        /// <summary>
        /// Draw a subtle shadow effect
        /// </summary>
        public static void DrawShadow(Graphics g, Rectangle bounds, int shadowDepth = 3)
        {
            for (int i = 0; i < shadowDepth; i++)
            {
                using (Pen shadowPen = new Pen(Color.FromArgb(20 - i * 5, 0, 0, 0)))
                {
                    Rectangle shadowRect = new Rectangle(
                        bounds.X + i,
                        bounds.Y + i,
                        bounds.Width,
                        bounds.Height);
                    using (GraphicsPath path = CreateRoundedRectangle(shadowRect, BorderRadius))
                    {
                        g.DrawPath(shadowPen, path);
                    }
                }
            }
        }
    }
}
