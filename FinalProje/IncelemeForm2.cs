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
    public partial class IncelemeForm2 : Form
    {
        public IncelemeForm2()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void IncelemeForm2_Paint(object sender, PaintEventArgs e)
        {
            // Arka planı açık griden koyu griye geçişli boyar
            LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle, Color.LightGray, Color.DarkGray, 90F);
            e.Graphics.FillRectangle(brush, this.ClientRectangle);
        }
    }
}
