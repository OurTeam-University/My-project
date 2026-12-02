using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Data_managerment
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

            // ត្រូវប្រាកដថា ទំហំ Width និង Height របស់ pictureBox1 ប៉ុនគ្នា (រាងការ៉េ) ទើបវាចេញមូលស្អាត (ឧទាហរណ៍ 85x85)
            pictureBox1.Width = 85;
            pictureBox1.Height = 85;

            // បង្កើត GraphicsPath ដើម្បីកាត់ PictureBox ឲ្យទៅជារង្វង់
            System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
            gp.AddEllipse(0, 0, pictureBox1.Width - 1, pictureBox1.Height - 1);

            // កំណត់ Region របស់ PictureBox ទៅតាម GraphicsPath ដែលបានបង្កើត
            pictureBox1.Region = new Region(gp);
        }
    }
    }

