using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace csharp_ft4222_tool_gui
{
    public partial class waveForm : Form
    {
        public waveForm(byte[] dataArray, double timeInterval)
        {
            InitializeComponent();
            InitializeChart();
            DrawGraph(dataArray, timeInterval);
        }

        private void waveForm_Load(object sender, EventArgs e)
        {

        }

        private void InitializeChart()
        {
            //Series series = new Series
            //{
            //    Name = "DataSeries",
            //    ChartType = SeriesChartType.Line // 使用折線圖
            //};
            //chart1.Series.Add(series);
            //this.Controls.Add(chart1);
            //this.Text = "Data Graph";
            //series1.ChartType = SeriesChartType.Line // 使用折線圖
        }

        private void DrawGraph(byte[] dataArray, double timeInterval)
        {
            Chart chart = this.Controls.OfType<Chart>().First();
            Series series = chart1.Series["Wave"];

            series.Points.Clear();
            for (int i = 0; i < dataArray.Length; i++)
            {
                if (dataArray[i] == 4)
                    series.Points.AddXY(i * timeInterval, 1);
                else
                    series.Points.AddXY(i * timeInterval, 0);
            }
            chart1.ChartAreas[0].AxisX.Minimum = 0;
            chart1.ChartAreas[0].AxisX.Maximum = timeInterval * (dataArray.Length + 1);
            chart1.ChartAreas[0].AxisX.Interval = 20;
            chart1.ChartAreas[0].AxisX.LabelStyle.IsEndLabelVisible = true;
            chart1.ChartAreas[0].AxisY.Minimum = 0;
            chart1.ChartAreas[0].AxisY.Maximum = 1;
            chart1.ChartAreas[0].AxisY.Interval = 1;
            chart1.ChartAreas[0].AxisX.Title = "Time (ms)";
            chart1.ChartAreas[0].AxisY.Title = "Value";
            chart1.ChartAreas[0].AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chart1.ChartAreas[0].AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray;
        }
    }
}
