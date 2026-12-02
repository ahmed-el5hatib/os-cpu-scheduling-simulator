using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SchedulerSim.Core;

namespace SchedulerSim.App
{
    // A panel that draws the Gantt chart: one colored box per slice, with the time under each boundary.
    public class GanttPanel : Panel
    {
        private List<GanttSlice> slices = new List<GanttSlice>();

        private const int PixelsPerTimeUnit = 30;   // width of one time unit
        private const int BoxTop = 20;
        private const int BoxHeight = 50;
        private const int LeftMargin = 15;

        public GanttPanel()
        {
            AutoScroll = true;          // scroll bar appears if the chart is wider than the window
            DoubleBuffered = true;      // no flicker
            BackColor = Color.White;
        }

        // Called by the form after a simulation to show a new chart.
        public void ShowChart(List<GanttSlice> newSlices)
        {
            slices = newSlices;
            int lastTime = slices.Count > 0 ? slices[slices.Count - 1].End : 0;
            AutoScrollMinSize = new Size(LeftMargin * 2 + lastTime * PixelsPerTimeUnit, 0);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.TranslateTransform(AutoScrollPosition.X, 0);   // follow the horizontal scroll bar

            foreach (GanttSlice s in slices)
            {
                int x = LeftMargin + s.Start * PixelsPerTimeUnit;
                int width = (s.End - s.Start) * PixelsPerTimeUnit;
                Rectangle box = new Rectangle(x, BoxTop, width, BoxHeight);

                // Idle time is gray, every process gets its own color.
                Color color = s.Pid == "Idle" ? Color.LightGray : ColorFor(s.Pid);
                using (Brush brush = new SolidBrush(color))
                    g.FillRectangle(brush, box);
                g.DrawRectangle(Pens.Black, box);

                // Process name in the middle of the box.
                StringFormat center = new StringFormat();
                center.Alignment = StringAlignment.Center;
                center.LineAlignment = StringAlignment.Center;
                g.DrawString(s.Pid, Font, Brushes.Black, box, center);

                // Start time under the left edge of the box.
                g.DrawString(s.Start.ToString(), Font, Brushes.Black, x - 4, BoxTop + BoxHeight + 4);
            }

            // End time of the last slice.
            if (slices.Count > 0)
            {
                GanttSlice last = slices[slices.Count - 1];
                g.DrawString(last.End.ToString(), Font, Brushes.Black,
                             LeftMargin + last.End * PixelsPerTimeUnit - 4, BoxTop + BoxHeight + 4);
            }
        }

        // Gives each PID a fixed color, so the same process has the same color everywhere.
        private static Color ColorFor(string pid)
        {
            Color[] palette = {
                Color.LightSkyBlue, Color.LightGreen, Color.Khaki, Color.LightSalmon,
                Color.Plum, Color.PaleTurquoise, Color.Wheat, Color.LightPink
            };
            int hash = 0;
            foreach (char c in pid) hash += c;
            return palette[hash % palette.Length];
        }
    }
}
