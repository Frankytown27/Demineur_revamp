using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Minesweeper.UI
{
    /// <summary>
    /// Modern flat-design menu renderer for MenuStrip
    /// </summary>
    public class ModernMenuRenderer : ToolStripProfessionalRenderer
    {
        public ModernMenuRenderer() : base(new ModernMenuColors())
        {
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            Rectangle rc = new Rectangle(Point.Empty, e.Item.Size);

            if (e.Item.Selected || e.Item.Pressed)
            {
                using (SolidBrush brush = new SolidBrush(UITheme.BackgroundLight))
                {
                    e.Graphics.FillRectangle(brush, rc);
                }
            }
            else
            {
                using (SolidBrush brush = new SolidBrush(UITheme.BackgroundDark))
                {
                    e.Graphics.FillRectangle(brush, rc);
                }
            }
        }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            using (SolidBrush brush = new SolidBrush(UITheme.BackgroundDark))
            {
                e.Graphics.FillRectangle(brush, e.AffectedBounds);
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = UITheme.TextPrimary;
            e.TextFont = UITheme.FontRegular;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            // No border for flat design
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            using (Pen pen = new Pen(UITheme.BorderLight))
            {
                int y = e.Item.Height / 2;
                e.Graphics.DrawLine(pen, 0, y, e.Item.Width, y);
            }
        }

        protected override void OnRenderDropDownButtonBackground(ToolStripItemRenderEventArgs e)
        {
            Rectangle rc = new Rectangle(Point.Empty, e.Item.Size);

            if (e.Item.Selected || e.Item.Pressed)
            {
                using (SolidBrush brush = new SolidBrush(UITheme.BackgroundLight))
                {
                    e.Graphics.FillRectangle(brush, rc);
                }
            }
        }
    }

    /// <summary>
    /// Color scheme for modern menu
    /// </summary>
    public class ModernMenuColors : ProfessionalColorTable
    {
        public override Color MenuItemSelected => UITheme.BackgroundLight;
        public override Color MenuItemSelectedGradientBegin => UITheme.BackgroundLight;
        public override Color MenuItemSelectedGradientEnd => UITheme.BackgroundLight;
        public override Color MenuItemPressedGradientBegin => UITheme.BackgroundMedium;
        public override Color MenuItemPressedGradientEnd => UITheme.BackgroundMedium;
        public override Color MenuBorder => UITheme.BorderDark;
        public override Color MenuItemBorder => Color.Transparent;
        public override Color ToolStripDropDownBackground => UITheme.BackgroundMedium;
        public override Color ImageMarginGradientBegin => UITheme.BackgroundMedium;
        public override Color ImageMarginGradientMiddle => UITheme.BackgroundMedium;
        public override Color ImageMarginGradientEnd => UITheme.BackgroundMedium;
        public override Color SeparatorDark => UITheme.BorderLight;
        public override Color SeparatorLight => UITheme.BorderLight;
    }
}
