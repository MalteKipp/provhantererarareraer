using System;
using System.Diagnostics;
using static System.Formats.Asn1.AsnWriter;


namespace provhantererarareraer
{

    public partial class Form1 : Form
    {

        int score = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void checkedListBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkedListBox5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }




        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) //tog hjälp av internet
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://xkcd.com/1425/",
                UseShellExecute = true
            });
        }

        private void button1_Click(object sender, EventArgs e)
        {


            bool Question1 = checkedListBox1.GetItemChecked(2);
            bool Question2 = checkedListBox2.GetItemChecked(0);
            bool Question3 = checkedListBox3.GetItemChecked(0);
            bool Question4 = checkedListBox4.GetItemChecked(0);
            bool Question5 = checkedListBox5.GetItemChecked(3);
            bool Question6 = checkedListBox6.GetItemChecked(2);
            bool Question7 = checkedListBox7.GetItemChecked(1);

            score = 0;

            if (Question1)
            {
                score += 1;
            }

            if (Question2)
            {
                score += 1;
            }
            if (Question3)
            {
                score += 1;
            }
            if (Question4)
            {
                score += 1;
            }
            if (Question5)
            {
                score += 1;
            }
            if (Question6)
            {
                score += 1;
            }
            if (Question7)
            {
                score += 1;
            }

            panel1.Visible = false;
            label14.Visible = true;
            label14.Location = new Point(168, 197);
            label14.Text = ("Din score är: " + score + "/7");
            linkLabel3.Visible = true;

        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://provhanterare.xo.je/?i=1",
                UseShellExecute = true
            });
        }
    }
}
