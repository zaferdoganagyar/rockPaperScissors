using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace rockpaperscissors
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            lbl_kulskor.Text = kulskor.ToString();
            lbl_pcskor.Text = pcskor.ToString();
            lbl_durum.Text = "SEÇİM YAPINIZ.";
        }
        int pcskor = 0;
        int kulskor = 0;
        
        private void kulbtntas_Click(object sender, EventArgs e)
        {
            colorswhite();
            Random rnd = new Random();
            int kuldeger;
            kuldeger = rnd.Next(1, 4);
            if(kuldeger == 1)
            {
                lbl_durum.Text = "BERABERLİK";
                kulbtntas.BackColor = Color.Gray;
                btn_pctas.BackColor = Color.Gray;
            }
            else if(kuldeger == 2)
            {
                lbl_durum.Text = "BİLGİSAYAR KAZANDI";
                kulbtntas.BackColor = Color.Red;
                btn_pckgt.BackColor = Color.Green;
                pcskor++;
                lbl_pcskor.Text = pcskor.ToString();
            }
            else
            {
                lbl_durum.Text = "KULLANICI KAZANDI";
                kulbtntas.BackColor = Color.Green;
                btn_pcmks.BackColor = Color.Red;
                kulskor++;
                lbl_kulskor.Text = kulskor.ToString();
            }
        }
        private void kulbtnkgt_Click(object sender, EventArgs e)
        {
            colorswhite();
            Random rnd = new Random();
            int kuldeger;
            kuldeger = rnd.Next(1, 4);
            if (kuldeger == 1)
            {
                lbl_durum.Text = "KULLANICI KAZANDI";
                kulbtnkgt.BackColor = Color.Green;
                btn_pctas.BackColor = Color.Red;
                kulskor++;
                lbl_kulskor.Text = kulskor.ToString();
            }
            else if (kuldeger == 2)
            {
                lbl_durum.Text = "BERABERE";
                kulbtnkgt.BackColor = Color.Gray;
                btn_pckgt.BackColor = Color.Gray;
            }
            else
            {
                lbl_durum.Text = "BİLGİSAYAR KAZANDI.";
                kulbtnkgt.BackColor = Color.Red;
                btn_pcmks.BackColor = Color.Green;
                pcskor++;
                lbl_pcskor.Text = pcskor.ToString();
            }
        }
        private void kulbtnmks_Click_1(object sender, EventArgs e)
        {
            colorswhite();
            Random rnd = new Random();
            int kuldeger;
            kuldeger = rnd.Next(1, 4);
            if (kuldeger == 1)
            {
                lbl_durum.Text = "BİLGİSAYAR KAZANDI";
                kulbtnmks.BackColor = Color.Red;
                btn_pctas.BackColor = Color.Green;
                pcskor++;
                lbl_pcskor.Text = pcskor.ToString();
            }
            else if (kuldeger == 2)
            {
                lbl_durum.Text = "KULLANICI KAZANDI";
                kulbtnmks.BackColor = Color.Green;
                btn_pckgt.BackColor = Color.Red;
                kulskor++;
                lbl_kulskor.Text = kulskor.ToString();
            }
            else
            {
                lbl_durum.Text = "BERABERE";
                kulbtnmks.BackColor = Color.Gray;
                btn_pcmks.BackColor = Color.Gray;
            }
        }

        private void colorswhite()
        {
            btn_pctas.BackColor = Color.White;
            btn_pckgt.BackColor = Color.White;
            btn_pcmks.BackColor = Color.White;
            kulbtntas.BackColor = Color.White;
            kulbtntas.BackColor = Color.White;
            kulbtnkgt.BackColor = Color.White;
            kulbtnmks.BackColor = Color.White;
        }

        //ÇÖPLÜK
        private void kulbtnmks_Click(object sender, EventArgs e)
        {
           
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        
    }
}
