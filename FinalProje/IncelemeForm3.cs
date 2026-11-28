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
    public partial class IncelemeForm3 : Form
    {
        public IncelemeForm3()
        {
            InitializeComponent();
        }

        private void IncelemeForm3_Paint(object sender, PaintEventArgs e)
        {
            // Arka planı açık griden koyu griye geçişli boyar
            LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle, Color.LightGray, Color.DarkGray, 90F);
            e.Graphics.FillRectangle(brush, this.ClientRectangle);
        }
    }
}
