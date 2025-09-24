using System.Drawing.Text;

namespace TicTacToe
{
    public partial class Form1 : Form
    {
        bool Xtur = true;
        bool Otur = false;
        int box1 = 2;
        int box2 = 3;
        int box3 = 4;
        int box4 = 5;
        int box5 = 6;
        int box6 = 7;
        int box7 = 8;
        int box8 = 9;
        int box9 = 10;

        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (Xtur == true)
            {
                pictureBox1.Visible = true;
                pictureBox1.Image = Properties.Resources.X;
                Xtur = false;
                Otur = true;
                pictureBox1.Enabled = false;
                box1 = 0;
                check();
            }
            else if (Otur == true)
            {
                pictureBox1.Visible = true;
                pictureBox1.Image = Properties.Resources.circle;
                Xtur = true;
                Otur = false;
                pictureBox1.Enabled = false;
                box1 = 1;
                check();
            }

            
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (Xtur == true)
            {
                pictureBox2.Visible = true;
                pictureBox2.Image = Properties.Resources.X;
                Xtur = false;
                Otur = true;
                pictureBox2.Enabled = false;
                box2 = 0;
                check();
            }
            else if (Otur == true)
            {
                pictureBox2.Visible = true;
                pictureBox2.Image = Properties.Resources.circle;
                Xtur = true;
                Otur = false;
                pictureBox2.Enabled = false;
                box2 = 1;
                check();
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            if (Xtur == true)
            {
                pictureBox3.Visible = true;
                pictureBox3.Image = Properties.Resources.X;
                Xtur = false;
                Otur = true;
                pictureBox3.Enabled = false;
                box3 = 0;
                check();
            }
            else if (Otur == true)
            {
                pictureBox3.Visible = true;
                pictureBox3.Image = Properties.Resources.circle;
                Xtur = true;
                Otur = false;
                pictureBox3.Enabled = false;
                box3 = 1;
                check();
            }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            if (Xtur == true)
            {
                pictureBox4.Visible = true;
                pictureBox4.Image = Properties.Resources.X;
                Xtur = false;
                Otur = true;
                pictureBox4.Enabled = false;
                box4 = 0;
                check();
            }
            else if (Otur == true)
            {
                pictureBox4.Visible = true;
                pictureBox4.Image = Properties.Resources.circle;
                Xtur = true;
                Otur = false;
                pictureBox4.Enabled = false;
                box4 = 1;
                check();
            }
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            if (Xtur == true)
            {
                pictureBox5.Visible = true;
                pictureBox5.Image = Properties.Resources.X;
                Xtur = false;
                Otur = true;
                pictureBox5.Enabled = false;
                box5 = 0;
                check();
            }
            else if (Otur == true)
            {
                pictureBox5.Visible = true;
                pictureBox5.Image = Properties.Resources.circle;
                Xtur = true;
                Otur = false;
                pictureBox5.Enabled = false;
                box5 = 1;
                check();
            }
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            if (Xtur == true)
            {
                pictureBox6.Visible = true;
                pictureBox6.Image = Properties.Resources.X;
                Xtur = false;
                Otur = true;
                pictureBox6.Enabled = false;
                box6 = 0;
                check();
            }
            else if (Otur == true)
            {
                pictureBox6.Visible = true;
                pictureBox6.Image = Properties.Resources.circle;
                Xtur = true;
                Otur = false;
                pictureBox6.Enabled = false;
                box6 = 1;
                check();
            }
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            if (Xtur == true)
            {
                pictureBox7.Visible = true;
                pictureBox7.Image = Properties.Resources.X;
                Xtur = false;
                Otur = true;
                pictureBox7.Enabled = false;
                box7 = 0;
                check();
            }
            else if (Otur == true)
            {
                pictureBox7.Visible = true;
                pictureBox7.Image = Properties.Resources.circle;
                Xtur = true;
                Otur = false;
                pictureBox7.Enabled = false;
                box7 = 1;
                check();
            }
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            if (Xtur == true)
            {
                pictureBox8.Visible = true;
                pictureBox8.Image = Properties.Resources.X;
                Xtur = false;
                Otur = true;
                pictureBox8.Enabled = false;
                box8 = 0;
                check();
            }
            else if (Otur == true)
            {
                pictureBox8.Visible = true;
                pictureBox8.Image = Properties.Resources.circle;
                Xtur = true;
                Otur = false;
                pictureBox8.Enabled = false;
                box8 = 1;
                check();
            }
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            if (Xtur == true)
            {
                pictureBox9.Visible = true;
                pictureBox9.Image = Properties.Resources.X;
                Xtur = false;
                Otur = true;
                pictureBox9.Enabled = false;
                box9 = 0;
                check();
            }
            else if (Otur == true)
            {
                pictureBox9.Visible = true;
                pictureBox9.Image = Properties.Resources.circle;
                Xtur = true;
                Otur = false;
                pictureBox9.Enabled = false;
                box9 = 1;
                check();
            }
        }
            private void check()
            {
            if (box1 == box2 && box2 == box3)
            {
                if (box1 == 0)
                    MessageBox.Show("Grattis X!");
                if (box1 == 1)
                    MessageBox.Show("Grattis O!");
                box1 = 2;
                box2 = 3;
                box3 = 4;
                box4 = 5;
                box5 = 6;
                box6 = 7;
                box7 = 8;
                box8 = 9;
                box9 = 10;
                pictureBox1.Enabled = true;
                pictureBox2.Enabled = true;
                pictureBox3.Enabled = true;
                pictureBox4.Enabled = true;
                pictureBox5.Enabled = true;
                pictureBox6.Enabled = true;
                pictureBox7.Enabled = true;
                pictureBox8.Enabled = true;
                pictureBox9.Enabled = true;
                pictureBox1.Image = null;
                pictureBox2.Image = null;
                pictureBox3.Image = null;
                pictureBox4.Image = null;
                pictureBox5.Image = null;
                pictureBox6.Image = null;
                pictureBox7.Image = null;
                pictureBox8.Image = null;
                pictureBox9.Image = null;
            }

            if (box4 == box5 && box5 == box6)
            {
                if (box4 == 0)
                    MessageBox.Show("Grattis X!");
                if (box4 == 1)
                    MessageBox.Show("Grattis O!");
                box1 = 2;
                box2 = 3;
                box3 = 4;
                box4 = 5;
                box5 = 6;
                box6 = 7;
                box7 = 8;
                box8 = 9;
                box9 = 10;
                pictureBox1.Enabled = true;
                pictureBox2.Enabled = true;
                pictureBox3.Enabled = true;
                pictureBox4.Enabled = true;
                pictureBox5.Enabled = true;
                pictureBox6.Enabled = true;
                pictureBox7.Enabled = true;
                pictureBox8.Enabled = true;
                pictureBox9.Enabled = true;
                pictureBox1.Image = null;
                pictureBox2.Image = null;
                pictureBox3.Image = null;
                pictureBox4.Image = null;
                pictureBox5.Image = null;
                pictureBox6.Image = null;
                pictureBox7.Image = null;
                pictureBox8.Image = null;
                pictureBox9.Image = null;
            }
            
            if (box7 == box8 && box8 == box9)
            {
                if (box7 == 0)
                    MessageBox.Show("Grattis X!");
                if (box7 == 1)
                    MessageBox.Show("Grattis O!");
                box1 = 2;
                box2 = 3;
                box3 = 4;
                box4 = 5;
                box5 = 6;
                box6 = 7;
                box7 = 8;
                box8 = 9;
                box9 = 10;
                pictureBox1.Enabled = true;
                pictureBox2.Enabled = true;
                pictureBox3.Enabled = true;
                pictureBox4.Enabled = true;
                pictureBox5.Enabled = true;
                pictureBox6.Enabled = true;
                pictureBox7.Enabled = true;
                pictureBox8.Enabled = true;
                pictureBox9.Enabled = true;
                pictureBox1.Image = null;
                pictureBox2.Image = null;
                pictureBox3.Image = null;
                pictureBox4.Image = null;
                pictureBox5.Image = null;
                pictureBox6.Image = null;
                pictureBox7.Image = null;
                pictureBox8.Image = null;
                pictureBox9.Image = null;
            }

            if (box1 == box4 && box4 == box7)
            {
                if (box1 == 0)
                    MessageBox.Show("Grattis X!");
                if (box1 == 1)
                    MessageBox.Show("Grattis O!");
                box1 = 2;
                box2 = 3;
                box3 = 4;
                box4 = 5;
                box5 = 6;
                box6 = 7;
                box7 = 8;
                box8 = 9;
                box9 = 10;
                pictureBox1.Enabled = true;
                pictureBox2.Enabled = true;
                pictureBox3.Enabled = true;
                pictureBox4.Enabled = true;
                pictureBox5.Enabled = true;
                pictureBox6.Enabled = true;
                pictureBox7.Enabled = true;
                pictureBox8.Enabled = true;
                pictureBox9.Enabled = true;
                pictureBox1.Image = null;
                pictureBox2.Image = null;
                pictureBox3.Image = null;
                pictureBox4.Image = null;
                pictureBox5.Image = null;
                pictureBox6.Image = null;
                pictureBox7.Image = null;
                pictureBox8.Image = null;
                pictureBox9.Image = null;
            }

            if (box2 == box5 && box5 == box8)
            {
                if (box2 == 0)
                    MessageBox.Show("Grattis X!");
                if (box2 == 1)
                    MessageBox.Show("Grattis O!");
                box1 = 2;
                box2 = 3;
                box3 = 4;
                box4 = 5;
                box5 = 6;
                box6 = 7;
                box7 = 8;
                box8 = 9;
                box9 = 10;
                pictureBox1.Enabled = true;
                pictureBox2.Enabled = true;
                pictureBox3.Enabled = true;
                pictureBox4.Enabled = true;
                pictureBox5.Enabled = true;
                pictureBox6.Enabled = true;
                pictureBox7.Enabled = true;
                pictureBox8.Enabled = true;
                pictureBox9.Enabled = true;
                pictureBox1.Image = null;
                pictureBox2.Image = null;
                pictureBox3.Image = null;
                pictureBox4.Image = null;
                pictureBox5.Image = null;
                pictureBox6.Image = null;
                pictureBox7.Image = null;
                pictureBox8.Image = null;
                pictureBox9.Image = null;
            }

            if (box3 == box6 && box6 == box9)
            {
                if (box3 == 0)
                    MessageBox.Show("Grattis X!");
                if (box3 == 1)
                    MessageBox.Show("Grattis O!");
                box1 = 2;
                box2 = 3;
                box3 = 4;
                box4 = 5;
                box5 = 6;
                box6 = 7;
                box7 = 8;
                box8 = 9;
                box9 = 10;
                pictureBox1.Enabled = true;
                pictureBox2.Enabled = true;
                pictureBox3.Enabled = true;
                pictureBox4.Enabled = true;
                pictureBox5.Enabled = true;
                pictureBox6.Enabled = true;
                pictureBox7.Enabled = true;
                pictureBox8.Enabled = true;
                pictureBox9.Enabled = true;
                pictureBox1.Image = null;
                pictureBox2.Image = null;
                pictureBox3.Image = null;
                pictureBox4.Image = null;
                pictureBox5.Image = null;
                pictureBox6.Image = null;
                pictureBox7.Image = null;
                pictureBox8.Image = null;
                pictureBox9.Image = null;
            }

            if (box1 == box5 && box5 == box9)
            {
                if (box1 == 0)
                    MessageBox.Show("Grattis X!");
                if (box1 == 1)
                    MessageBox.Show("Grattis O!");
                box1 = 2;
                box2 = 3;
                box3 = 4;
                box4 = 5;
                box5 = 6;
                box6 = 7;
                box7 = 8;
                box8 = 9;
                box9 = 10;
                pictureBox1.Enabled = true;
                pictureBox2.Enabled = true;
                pictureBox3.Enabled = true;
                pictureBox4.Enabled = true;
                pictureBox5.Enabled = true;
                pictureBox6.Enabled = true;
                pictureBox7.Enabled = true;
                pictureBox8.Enabled = true;
                pictureBox9.Enabled = true;
                pictureBox1.Image = null;
                pictureBox2.Image = null;
                pictureBox3.Image = null;
                pictureBox4.Image = null;
                pictureBox5.Image = null;
                pictureBox6.Image = null;
                pictureBox7.Image = null;
                pictureBox8.Image = null;
                pictureBox9.Image = null;
            }

            if (box3 == box5 && box5 == box7)
            {
               if (box3 == 0)
                MessageBox.Show("Grattis X!");
                if (box3 == 1)
                    MessageBox.Show("Grattis O!");
                box1 = 2;
                box2 = 3;
                box3 = 4;
                box4 = 5;
                box5 = 6;
                box6 = 7;
                box7 = 8;
                box8 = 9;
                box9 = 10;
                pictureBox1.Enabled = true;
                pictureBox2.Enabled = true;
                pictureBox3.Enabled = true;
                pictureBox4.Enabled = true;
                pictureBox5.Enabled = true;
                pictureBox6.Enabled = true;
                pictureBox7.Enabled = true;
                pictureBox8.Enabled = true;
                pictureBox9.Enabled = true;
                pictureBox1.Image = null;
                pictureBox2.Image = null;
                pictureBox3.Image = null;
                pictureBox4.Image = null;
                pictureBox5.Image = null;
                pictureBox6.Image = null;
                pictureBox7.Image = null;
                pictureBox8.Image = null;
                pictureBox9.Image = null;
            }
            
            if (pictureBox1.Enabled == false && pictureBox2.Enabled == false && pictureBox3.Enabled == false && pictureBox4.Enabled == false && pictureBox5.Enabled == false && pictureBox6.Enabled == false && pictureBox7.Enabled == false && pictureBox8.Enabled == false && pictureBox9.Enabled == false)
            {
                box1 = 2;
                box2 = 3;
                box3 = 4;
                box4 = 5;
                box5 = 6;
                box6 = 7;
                box7 = 8;
                box8 = 9;
                box9 = 10;
                pictureBox1.Enabled = true;
                pictureBox2.Enabled = true;
                pictureBox3.Enabled = true;
                pictureBox4.Enabled = true;
                pictureBox5.Enabled = true;
                pictureBox6.Enabled = true;
                pictureBox7.Enabled = true;
                pictureBox8.Enabled = true;
                pictureBox9.Enabled = true;
                pictureBox1.Image = null;
                pictureBox2.Image = null;
                pictureBox3.Image = null;
                pictureBox4.Image = null;
                pictureBox5.Image = null;
                pictureBox6.Image = null;
                pictureBox7.Image = null;
                pictureBox8.Image = null;
                pictureBox9.Image = null;

                MessageBox.Show("Ingen vann!");

            }
        }


        }       
    }

