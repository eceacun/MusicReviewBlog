using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace FinalProje
{
    public partial class AnaSayfa : Form
    {
        public AnaSayfa()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void projelerimToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            // Video simülasyonuna tıklandığında YouTube linkini varsayılan tarayıcıda açar
            System.Diagnostics.Process.Start("https://youtu.be/N9SZaOJEWXU?si=niOLR-K5SA5pvB25");
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            // Video simülasyonuna tıklandığında YouTube linkini varsayılan tarayıcıda açar
            System.Diagnostics.Process.Start("https://youtu.be/yQr8yxLv-TY?si=qloDEjIrmH8NxlDa");
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            // Video simülasyonuna tıklandığında YouTube linkini varsayılan tarayıcıda açar
            System.Diagnostics.Process.Start("https://youtu.be/lwCjs3cjluM?si=AHK9pkJGNw1jq1L6");
        }

        private void AnaSayfa_Paint(object sender, PaintEventArgs e)
        {
            // Arka planı açık griden koyu griye geçişli boyar
            LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle, Color.LightGray, Color.DarkGray, 90F);
            e.Graphics.FillRectangle(brush, this.ClientRectangle);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            // Fare butonun üzerine geldiğinde rengini koyu gri yapar
            Button btn = (Button)sender;
            btn.BackColor = Color.DarkGray;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            // Fare butonun üzerinden çekildiğinde rengini eski haline (örn: beyaz) döndürür
            Button btn = (Button)sender;
            btn.BackColor = Color.White;
        }

        private void button3_MouseEnter(object sender, EventArgs e)
        {
            // Fare butonun üzerine geldiğinde rengini koyu gri yapar
            Button btn = (Button)sender;
            btn.BackColor = Color.DarkGray;
        }

        private void button3_MouseLeave(object sender, EventArgs e)
        {
            // Fare butonun üzerinden çekildiğinde rengini eski haline (örn: beyaz) döndürür
            Button btn = (Button)sender;
            btn.BackColor = Color.White;
        }

        private void button2_MouseEnter(object sender, EventArgs e)
        {
            // Fare butonun üzerine geldiğinde rengini koyu gri yapar
            Button btn = (Button)sender;
            btn.BackColor = Color.DarkGray;
        }

        private void button2_MouseLeave(object sender, EventArgs e)
        {
            // Fare butonun üzerinden çekildiğinde rengini eski haline (örn: beyaz) döndürür
            Button btn = (Button)sender;
            btn.BackColor = Color.White;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // "İncelemeye Git" butonuna tıklandığında IncelemeForm sayfası açılır
            IncelemeForm frm = new IncelemeForm();
            frm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // "İncelemeye Git" butonuna tıklandığında IncelemeForm sayfası açılır
            IncelemeForm2 frm = new IncelemeForm2();
            frm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // "İncelemeye Git" butonuna tıklandığında IncelemeForm sayfası açılır
            IncelemeForm3 frm = new IncelemeForm3();
            frm.Show();
        }
    }
}
