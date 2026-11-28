using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProje
{
    public partial class IncelemeForm : Form
    {
        public IncelemeForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Paint(object sender, PaintEventArgs e)
        {
            // Arka planı açık griden koyu griye geçişli boyar
            LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle, Color.LightGray, Color.DarkGray, 90F);
            e.Graphics.FillRectangle(brush, this.ClientRectangle);
        }

        private void IncelemeForm_Paint(object sender, PaintEventArgs e)
        {
            // Arka planı açık griden koyu griye geçişli boyar
            LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle, Color.LightGray, Color.DarkGray, 90F);
            e.Graphics.FillRectangle(brush, this.ClientRectangle);
        }
    }
}
