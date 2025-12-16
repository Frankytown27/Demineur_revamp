using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Minesweeper.UI
{
    /// <summary>
    /// Modern flat-design cell control for Minesweeper grid
    /// </summary>
    public class ModernCellControl : Control
    {
        private CellState _state = CellState.Unrevealed;
        private int _adjacentMines = 0;
        private bool _isHovered = false;
        private float _revealProgress = 0f;
        private Timer _animationTimer;

        public enum CellState
        {
            Unrevealed,
            Revealed,
            Flagged,
            Mine
        }

        public ModernCellControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.DoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            this.Size = new Size(UITheme.CellSize, UITheme.CellSize);
            this.Cursor = Cursors.Hand;

            _animationTimer = new Timer();
            _animationTimer.Interval = 16; // ~60 FPS
            _animationTimer.Tick += AnimationTimer_Tick;
        }

        public CellState State
        {
            get => _state;
            set
            {
                if (_state != value)
                {
                    CellState oldState = _state;
                    _state = value;

                    // Start reveal animation
                    if (oldState == CellState.Unrevealed &&
                        (value == CellState.Revealed || value == CellState.Mine))
                    {
                        _revealProgress = 0f;
                        _animationTimer.Start();
                    }
                    else
                    {
                        _revealProgress = 1f;
                    }

                    Invalidate();
                }
            }
        }

        public int AdjacentMines
        {
            get => _adjacentMines;
            set
            {
                _adjacentMines = value;
                Invalidate();
            }
        }

        public Point CellLocation { get; set; }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            _revealProgress += 0.15f;
            if (_revealProgress >= 1f)
            {
                _revealProgress = 1f;
                _animationTimer.Stop();
            }
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle cellRect = new Rectangle(
                UITheme.CellMargin,
                UITheme.CellMargin,
                Width - UITheme.CellMargin * 2,
                Height - UITheme.CellMargin * 2);

            switch (_state)
            {
                case CellState.Unrevealed:
                    DrawUnrevealedCell(g, cellRect);
                    break;
                case CellState.Revealed:
                    DrawRevealedCell(g, cellRect);
                    break;
                case CellState.Flagged:
                    DrawFlaggedCell(g, cellRect);
                    break;
                case CellState.Mine:
                    DrawMineCell(g, cellRect);
                    break;
            }
        }

        private void DrawUnrevealedCell(Graphics g, Rectangle rect)
        {
            Color bgColor = _isHovered ? UITheme.CellUnrevealedHover : UITheme.CellUnrevealed;

            using (GraphicsPath path = UITheme.CreateRoundedRectangle(rect, UITheme.BorderRadius))
            {
                // Background gradient
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    rect,
                    LightenColor(bgColor, 15),
                    bgColor,
                    LinearGradientMode.Vertical))
                {
                    g.FillPath(brush, path);
                }

                // Subtle border
                using (Pen borderPen = new Pen(Color.FromArgb(40, 255, 255, 255), 1))
                {
                    g.DrawPath(borderPen, path);
                }
            }

            // Inner highlight for 3D effect
            if (!_isHovered)
            {
                using (Pen highlightPen = new Pen(Color.FromArgb(30, 255, 255, 255)))
                {
                    Rectangle highlightRect = new Rectangle(rect.X + 1, rect.Y + 1, rect.Width - 3, rect.Height - 3);
                    using (GraphicsPath highlightPath = UITheme.CreateRoundedRectangle(highlightRect, UITheme.BorderRadius - 1))
                    {
                        g.DrawPath(highlightPen, highlightPath);
                    }
                }
            }
        }

        private void DrawRevealedCell(Graphics g, Rectangle rect)
        {
            // Checkerboard pattern for visual interest
            bool isAlternate = (CellLocation.X + CellLocation.Y) % 2 == 0;
            Color bgColor = isAlternate ? UITheme.CellRevealed : UITheme.CellRevealedAlt;

            // Apply reveal animation
            if (_revealProgress < 1f)
            {
                bgColor = InterpolateColor(UITheme.CellUnrevealed, bgColor, _revealProgress);
            }

            using (GraphicsPath path = UITheme.CreateRoundedRectangle(rect, UITheme.BorderRadius))
            {
                using (SolidBrush brush = new SolidBrush(bgColor))
                {
                    g.FillPath(brush, path);
                }

                // Subtle inset border
                using (Pen borderPen = new Pen(Color.FromArgb(30, 0, 0, 0), 1))
                {
                    g.DrawPath(borderPen, path);
                }
            }

            // Draw number if adjacent mines > 0
            if (_adjacentMines > 0 && _adjacentMines <= 8)
            {
                float alpha = _revealProgress;
                Color numColor = Color.FromArgb((int)(255 * alpha), UITheme.NumberColors[_adjacentMines]);

                using (Font font = new Font("Segoe UI", 14F, FontStyle.Bold))
                using (SolidBrush textBrush = new SolidBrush(numColor))
                {
                    StringFormat sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    g.DrawString(_adjacentMines.ToString(), font, textBrush, rect, sf);
                }
            }
        }

        private void DrawFlaggedCell(Graphics g, Rectangle rect)
        {
            // Draw unrevealed background first
            DrawUnrevealedCell(g, rect);

            // Draw flag icon
            int flagSize = Math.Min(rect.Width, rect.Height) / 2;
            int centerX = rect.X + rect.Width / 2;
            int centerY = rect.Y + rect.Height / 2;

            // Flag pole
            using (Pen polePen = new Pen(UITheme.TextDark, 2))
            {
                g.DrawLine(polePen,
                    centerX + 2, centerY - flagSize / 2,
                    centerX + 2, centerY + flagSize / 2 + 2);
            }

            // Flag triangle
            Point[] flagPoints = new Point[]
            {
                new Point(centerX + 2, centerY - flagSize / 2),
                new Point(centerX - flagSize / 2, centerY - 2),
                new Point(centerX + 2, centerY + 4)
            };

            using (SolidBrush flagBrush = new SolidBrush(UITheme.AccentDanger))
            {
                g.FillPolygon(flagBrush, flagPoints);
            }

            // Flag base
            using (SolidBrush baseBrush = new SolidBrush(UITheme.TextDark))
            {
                Rectangle baseRect = new Rectangle(
                    centerX - 4,
                    centerY + flagSize / 2 + 1,
                    12, 3);
                g.FillRectangle(baseBrush, baseRect);
            }
        }

        private void DrawMineCell(Graphics g, Rectangle rect)
        {
            // Red background with animation
            Color bgColor = UITheme.CellMine;
            if (_revealProgress < 1f)
            {
                bgColor = InterpolateColor(UITheme.CellUnrevealed, UITheme.CellMine, _revealProgress);
            }

            using (GraphicsPath path = UITheme.CreateRoundedRectangle(rect, UITheme.BorderRadius))
            {
                using (SolidBrush brush = new SolidBrush(bgColor))
                {
                    g.FillPath(brush, path);
                }
            }

            // Draw mine icon
            float alpha = _revealProgress;
            int mineRadius = Math.Min(rect.Width, rect.Height) / 4;
            Point center = new Point(rect.X + rect.Width / 2, rect.Y + rect.Height / 2);

            // Mine body
            using (SolidBrush mineBrush = new SolidBrush(Color.FromArgb((int)(255 * alpha), 30, 30, 30)))
            {
                g.FillEllipse(mineBrush,
                    center.X - mineRadius,
                    center.Y - mineRadius,
                    mineRadius * 2,
                    mineRadius * 2);
            }

            // Mine spikes
            using (Pen spikePen = new Pen(Color.FromArgb((int)(255 * alpha), 30, 30, 30), 3))
            {
                for (int i = 0; i < 8; i++)
                {
                    double angle = i * Math.PI / 4;
                    int startX = center.X + (int)(Math.Cos(angle) * mineRadius * 0.7);
                    int startY = center.Y + (int)(Math.Sin(angle) * mineRadius * 0.7);
                    int endX = center.X + (int)(Math.Cos(angle) * mineRadius * 1.5);
                    int endY = center.Y + (int)(Math.Sin(angle) * mineRadius * 1.5);
                    g.DrawLine(spikePen, startX, startY, endX, endY);
                }
            }

            // Highlight on mine
            using (SolidBrush highlightBrush = new SolidBrush(Color.FromArgb((int)(180 * alpha), 255, 255, 255)))
            {
                g.FillEllipse(highlightBrush,
                    center.X - mineRadius / 3,
                    center.Y - mineRadius / 3,
                    mineRadius / 2,
                    mineRadius / 2);
            }
        }

        private Color LightenColor(Color color, int amount)
        {
            return Color.FromArgb(
                color.A,
                Math.Min(255, color.R + amount),
                Math.Min(255, color.G + amount),
                Math.Min(255, color.B + amount));
        }

        private Color InterpolateColor(Color from, Color to, float progress)
        {
            return Color.FromArgb(
                (int)(from.A + (to.A - from.A) * progress),
                (int)(from.R + (to.R - from.R) * progress),
                (int)(from.G + (to.G - from.G) * progress),
                (int)(from.B + (to.B - from.B) * progress));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animationTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
