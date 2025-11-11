using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SimpleLinearRegression
{
    public partial class Form1 : Form
    {
        // Sample training data: Hours studied vs. Exam score
        double[] hours = { 1, 2, 3, 4, 5 };
        double[] scores = { 2, 4, 5, 4, 5 }; // sample "fake" data

        double slope;
        double intercept;

        public Form1()
        {
            InitializeComponent();
            TrainModel();
            DrawChart();
        }

        // Train linear regression model
        void TrainModel()
        {
            double xMean = hours.Average();
            double yMean = scores.Average();

            double numerator = 0, denominator = 0;
            for (int i = 0; i < hours.Length; i++)
            {
                numerator += (hours[i] - xMean) * (scores[i] - yMean);
                denominator += Math.Pow(hours[i] - xMean, 2);
            }

            slope = numerator / denominator;
            intercept = yMean - slope * xMean;
        }

        // Draw points and regression line
        void DrawChart()
        {
            Bitmap bmp = new Bitmap(chartBox.Width, chartBox.Height);
            Graphics g = Graphics.FromImage(bmp);
            g.Clear(Color.White);

            Pen axisPen = new Pen(Color.Black, 2);
            Pen linePen = new Pen(Color.Red, 2);
            Brush pointBrush = Brushes.Blue;

            int margin = 40;
            int w = bmp.Width - margin * 2;
            int h = bmp.Height - margin * 2;

            // Draw axes
            g.DrawLine(axisPen, margin, h + margin, w + margin, h + margin);
            g.DrawLine(axisPen, margin, margin, margin, h + margin);

            // Scale and draw data points
            for (int i = 0; i < hours.Length; i++)
            {
                int x = margin + (int)(hours[i] / 5.0 * w);
                int y = margin + h - (int)(scores[i] / 6.0 * h);
                g.FillEllipse(pointBrush, x - 4, y - 4, 8, 8);
            }

            // Draw regression line
            int x1 = margin;
            int x2 = w + margin;
            int y1 = margin + h - (int)((slope * 0 + intercept) / 6.0 * h);
            int y2 = margin + h - (int)((slope * 5 + intercept) / 6.0 * h);

            g.DrawLine(linePen, x1, y1, x2, y2);

            chartBox.Image = bmp;
        }

        private void btnPredict_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtHours.Text, out double h))
            {
                double predicted = slope * h + intercept;
                lblResult.Text = $"Predicted score: {predicted:F2}";
            }
            else
            {
                lblResult.Text = "Please enter a number!";
            }
        }
    }
}
